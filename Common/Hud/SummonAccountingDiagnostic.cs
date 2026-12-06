using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Explicit dump only, on the local game thread. No hooks, gameplay writes,
// retained projectile references, frame sampling or changes to roster labels.
internal static class SummonAccountingDiagnostic
{
    private const int RowLimit = 256;
    private const int ReplaySamples = 8;
    private readonly record struct ProjectileKey(int Type, bool Minion, bool Sentry);

    internal static void Run(Player player, BuffHudConfig config, BuffGroup[] groups, Action<string> log)
    {
        var weights = new Dictionary<ProjectileKey, SummonAccountingPolicy.WeightEvidence>();
        var candidates = new SummonAccountingPolicy.WeightEvidence();
        int scanned = Math.Min(Main.maxProjectiles, Main.projectile.Length);
        int owned = 0;
        for (int i = 0; i < scanned; i++)
        {
            var projectile = Main.projectile[i];
            if (projectile == null || !projectile.active || projectile.owner != player.whoAmI)
                continue;
            owned++;
            var key = new ProjectileKey(projectile.type, projectile.minion, projectile.sentry);
            weights.TryGetValue(key, out var evidence);
            weights[key] = evidence.Add(projectile.minionSlots);
            if (SummonAccountingPolicy.SlotCandidate(key.Minion, key.Sentry))
                candidates = candidates.Add(projectile.minionSlots);
        }

        log(FormattableString.Invariant($"schema=III-B.4a netMode={Main.netMode} nativeUsed={player.slotsMinions:R} nativeMax={player.maxMinions} nativeMaxTurrets={player.maxTurrets} scanned={scanned} owned={owned} candidateCount={candidates.Count} candidateValid={candidates.Valid} candidateInvalid={candidates.Invalid} candidateWeightSum={candidates.Sum:R} distinctRows={weights.Count} shownRows={Math.Min(weights.Count, RowLimit)} truncated={weights.Count > RowLimit}"));
        foreach (var pair in weights.OrderBy(p => p.Key.Type).ThenBy(p => p.Key.Minion).ThenBy(p => p.Key.Sentry).Take(RowLimit))
        {
            var key = pair.Key;
            var e = pair.Value;
            string name = key.Type > 0 && key.Type < ProjectileID.Count
                ? ProjectileID.Search.GetName(key.Type)
                : key.Type >= ProjectileID.Count && key.Type < ProjectileLoader.ProjectileCount
                    ? ModContent.GetModProjectile(key.Type)?.FullName : null;
            int? cache = key.Type > 0 && key.Type < player.ownedProjectileCounts.Length
                ? player.ownedProjectileCounts[key.Type] : null;
            string range = e.Valid == 0 ? "min=? max=?" : FormattableString.Invariant($"min={e.Min:R} max={e.Max:R}");
            log(FormattableString.Invariant($"projectile={name ?? "unknown"} type={key.Type} minion={key.Minion} sentry={key.Sentry} active={e.Count} nativeCacheByType={cache} validWeights={e.Valid} invalidWeights={e.Invalid} weightSum={e.Sum:R} {range}"));
        }

        // These are bounded synchronous replays of the production CPU routines
        // against the same world state, not timings of Draw or Update frames.
        // Existing dump has already warmed the content index. Do not include
        // diagnostic logging or the roster evidence scan in the measurements.
        Profile("snapshot", () => { BuffSnapshot.Capture(player, config); }, log);
        var buffs = groups.SelectMany(g => g.Children.Where(e => e.Kind == BuffKind.Summon || g.Key.Kind == GroupKind.Summon))
            .Select(e => e.Type).Take(RowLimit).ToArray();
        Profile("roster", () =>
        {
            var counts = new SummonRosterCounts.Counts(player);
            foreach (int buff in buffs)
                SummonRosterCounts.Read(player, buff, counts);
        }, log);
        log($"result=ok rosterReplayMembers={buffs.Length} mode=synchronous-replay");
    }

    private static void Profile(string path, Action work, Action<string> log)
    {
        var ticks = new long[ReplaySamples];
        var bytes = new long[ReplaySamples];
        for (int i = 0; i < ReplaySamples; i++)
        {
            long before = GC.GetAllocatedBytesForCurrentThread();
            long start = Stopwatch.GetTimestamp();
            work();
            ticks[i] = Stopwatch.GetTimestamp() - start;
            bytes[i] = GC.GetAllocatedBytesForCurrentThread() - before;
        }
        string rawTicks = string.Join(",", ticks);
        string rawBytes = string.Join(",", bytes);
        Array.Sort(ticks);
        Array.Sort(bytes);
        log(FormattableString.Invariant($"profile={path} mode=synchronous-replay samples={ReplaySamples} frequency={Stopwatch.Frequency} minTicks={ticks[0]} p50Ticks={SummonAccountingPolicy.NearestRank(ticks, 50)} maxTicks={ticks[^1]} minBytes={bytes[0]} p50Bytes={SummonAccountingPolicy.NearestRank(bytes, 50)} maxBytes={bytes[^1]} rawTicks={rawTicks} rawBytes={rawBytes}"));
    }
}
