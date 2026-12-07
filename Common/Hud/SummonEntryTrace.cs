using System;
using System.Collections.Generic;
using System.Diagnostics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Local opt-in update-phase evidence. No detours, packets, persisted state,
// retained projectiles, foreign callbacks or gameplay changes.
internal sealed class SummonEntryTrace
{
    private readonly record struct BuffObservation(int Count, int Slot, int Time);
    private readonly record struct ProjectileKey(int Type, bool Minion, bool Sentry);
    private Dictionary<int, BuffObservation> previousBuffs = new(), buffs = new();
    private Dictionary<ProjectileKey, SummonAccountingPolicy.WeightEvidence> previousProjectiles = new(), projectiles = new();
    private readonly List<string> rows = new();
    private float previousUsed;
    private int previousMax, previousTurrets;
    private long start, elapsed, ticks, bytes;
    private int samples, dropped;
    private bool started;
    internal int Seconds { get; }

    internal SummonEntryTrace(int seconds) => Seconds = seconds;

    internal bool Sample(Player player)
    {
        long now = Environment.TickCount64;
        if (!started)
        {
            started = true;
            start = now;
        }
        elapsed = now - start;
        if (SummonEntryTracePolicy.Expired(elapsed, Seconds, samples))
            return false;

        long beforeBytes = GC.GetAllocatedBytesForCurrentThread();
        long beforeTicks = Stopwatch.GetTimestamp();
        samples++;
        buffs.Clear();
        projectiles.Clear();
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int slot = 0; slot < length; slot++)
        {
            int type = player.buffType[slot], time = player.buffTime[slot];
            if (type <= 0 || time <= 0) continue;
            if (buffs.TryGetValue(type, out var old))
                buffs[type] = old with { Count = old.Count + 1 };
            else buffs[type] = new(1, slot, time);
        }
        int limit = Math.Min(Main.maxProjectiles, Main.projectile.Length);
        for (int i = 0; i < limit; i++)
        {
            var p = Main.projectile[i];
            if (p == null || !p.active || p.owner != player.whoAmI) continue;
            var key = new ProjectileKey(p.type, p.minion, p.sentry);
            projectiles.TryGetValue(key, out var old);
            projectiles[key] = old.Add(p.minionSlots);
        }

        float used = player.slotsMinions;
        int max = player.maxMinions, turrets = player.maxTurrets;
        if (samples == 1 || !used.Equals(previousUsed) || max != previousMax || turrets != previousTurrets)
            Record(FormattableString.Invariant($"kind=slots baseline={samples == 1} usedBefore={previousUsed:R} used={used:R} maxBefore={previousMax} max={max} turrets={turrets}"));
        foreach (var pair in buffs)
        {
            previousBuffs.TryGetValue(pair.Key, out var old);
            if (old.Count != pair.Value.Count)
                BuffChange(pair.Key, old, pair.Value);
        }
        foreach (var pair in previousBuffs)
            if (!buffs.ContainsKey(pair.Key)) BuffChange(pair.Key, pair.Value, default);
        foreach (var pair in projectiles)
        {
            previousProjectiles.TryGetValue(pair.Key, out var old);
            if (old != pair.Value) ProjectileChange(pair.Key, old, pair.Value);
        }
        foreach (var pair in previousProjectiles)
            if (!projectiles.ContainsKey(pair.Key)) ProjectileChange(pair.Key, pair.Value, default);

        (previousBuffs, buffs) = (buffs, previousBuffs);
        (previousProjectiles, projectiles) = (projectiles, previousProjectiles);
        previousUsed = used;
        previousMax = max;
        previousTurrets = turrets;
        ticks += Stopwatch.GetTimestamp() - beforeTicks;
        bytes += GC.GetAllocatedBytesForCurrentThread() - beforeBytes;
        return true;
    }

    private void BuffChange(int type, BuffObservation before, BuffObservation after)
    {
        if (!SummonEntryTracePolicy.CanRecord(rows.Count)) { dropped++; return; }
        string name = type < BuffID.Count ? BuffID.Search.GetName(type) :
            type < BuffLoader.BuffCount ? ModContent.GetModBuff(type)?.FullName : null;
        Record($"kind=buff type={type} key={name ?? "unknown"} before={before.Count} after={after.Count} slotBefore={before.Slot} slotAfter={after.Slot} timeAfter={after.Time}");
    }

    private void ProjectileChange(ProjectileKey key, SummonAccountingPolicy.WeightEvidence before,
        SummonAccountingPolicy.WeightEvidence after)
    {
        if (!SummonEntryTracePolicy.CanRecord(rows.Count)) { dropped++; return; }
        string name = key.Type > 0 && key.Type < ProjectileID.Count ? ProjectileID.Search.GetName(key.Type) :
            key.Type >= ProjectileID.Count && key.Type < ProjectileLoader.ProjectileCount
                ? ModContent.GetModProjectile(key.Type)?.FullName : null;
        Record(FormattableString.Invariant($"kind=projectile type={key.Type} key={name ?? "unknown"} minion={key.Minion} sentry={key.Sentry} before={before.Count} after={after.Count} weightBefore={before.Sum:R} weightAfter={after.Sum:R} min={after.Min:R} max={after.Max:R} invalid={after.Invalid}"));
    }

    private void Record(string row)
    {
        if (!SummonEntryTracePolicy.CanRecord(rows.Count)) { dropped++; return; }
        rows.Add($"sample={samples} elapsedMs={elapsed} gameTick={Main.GameUpdateCount} " + row);
    }

    internal void Flush(string reason, Action<string> log)
    {
        log($"schema=III-B.4a-entry reason={reason} seconds={Seconds} samples={samples} rows={rows.Count} dropped={dropped} phase=PostUpdateEverything");
        foreach (string row in rows) log(row);
        log(FormattableString.Invariant($"result=complete reason={reason} elapsedMs={elapsed} samples={samples} rows={rows.Count} dropped={dropped} scanTicks={ticks} frequency={Stopwatch.Frequency} scanBytes={bytes}"));
    }
}
