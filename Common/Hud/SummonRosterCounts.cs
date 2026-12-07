using System;
using Terraria;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Read-only current player counts. Simple vanilla identities cross-checked
// against SummonersAssociation 1.4; complex types use an explicit reviewed proxy or unknown.
// Numerator for source-reviewed primary or declared mod link is an observed projectile count,
// explicitly marked approximate; denominator is unknown, never a fabricated cap.
internal static class SummonRosterCounts
{
    private static int SimpleVanilla(int buff) => buff switch
    {
        BuffID.BabyBird => ProjectileID.BabyBird,
        BuffID.BabySlime => ProjectileID.BabySlime,
        BuffID.FlinxMinion => ProjectileID.FlinxMinion,
        BuffID.VampireFrog => ProjectileID.VampireFrog,
        BuffID.HornetMinion => ProjectileID.Hornet,
        BuffID.ImpMinion => ProjectileID.FlyingImp,
        BuffID.BatOfLight => ProjectileID.BatOfLight,
        BuffID.Smolstar => ProjectileID.Smolstar,
        BuffID.UFOMinion => ProjectileID.UFOMinion,
        BuffID.Ravens => ProjectileID.Raven,
        BuffID.SharknadoMinion => ProjectileID.Tempest,
        BuffID.DeadlySphere => ProjectileID.DeadlySphere,
        BuffID.StardustMinion => ProjectileID.StardustCellMinion,
        BuffID.EmpressBlade => ProjectileID.EmpressBlade,
        _ => 0
    };

    private static int? VerifiedCapacity(Player player, int type)
    {
        if (!ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ||
            !sample.minion || sample.sentry || !float.IsFinite(sample.minionSlots) || sample.minionSlots <= 0f)
            return null;
        return (int)Math.Clamp(Math.Floor((double)player.maxMinions / sample.minionSlots), 0, int.MaxValue);
    }

    // One bounded live owner/type scan per roster, independent of a stale
    // or negative native count cache. Only registered types are queried.
    internal sealed class Counts
    {
        private readonly Player player;
        private Dictionary<int, SummonCountPolicy.Observation> active;
        internal Counts(Player player) => this.player = player;
        internal int? Cached(int type) => type > 0 && type < player.ownedProjectileCounts.Length
            ? player.ownedProjectileCounts[type] : null;

        internal int? Count(int type) => type <= 0 || type >= ProjectileLoader.ProjectileCount ? null : Observe(type).Count;

        internal SummonCountPolicy.Observation Observe(int type)
        {
            if (type <= 0 || type >= ProjectileLoader.ProjectileCount) return default;
            if (active == null)
            {
                active = new Dictionary<int, SummonCountPolicy.Observation>();
                for (int i = 0; i < Main.maxProjectiles && i < Main.projectile.Length; i++)
                {
                    var projectile = Main.projectile[i];
                    if (projectile == null || !projectile.active || projectile.owner != player.whoAmI)
                        continue;
                    active.TryGetValue(projectile.type, out var previous);
                    float role = projectile.ai != null && projectile.ai.Length > 1 ? projectile.ai[1] : float.NaN;
                    active[projectile.type] = previous.Add(projectile.minion && !projectile.sentry, projectile.minionSlots, role);
                }
            }
            return active.TryGetValue(type, out var actual) ? actual : default;
        }
    }

    internal readonly record struct Reading(int Projectile, string Source, int? Cached, int? Live, string Label);

    // Pinned upstream code, exact registered identities and live shape checks.
    // No foreign callbacks, guessed names or automatic temporal mappings.
    private static int RegisteredProjectile(string mod, string name, string clr)
    {
        return ModContent.TryFind<ModProjectile>(mod, name, out var projectile) &&
            projectile.GetType().FullName == clr ? projectile.Type : 0;
    }

    private static Reading? ReviewedComplex(int buff, Counts counts)
    {
        if (buff < BuffID.Count) return null;
        var content = ModContent.GetModBuff(buff);
        if (content == null) return null;
        string identity = content.GetType().FullName;
        int primary;
        int? logical;
        string source;
        if (content.Mod.Name == "CalamityMod" && content.Mod.Version.ToString() == "2.2.2")
        {
            if (identity == "CalamityMod.Buffs.Summon.PoleWarperBuff")
            {
                primary = RegisteredProjectile("CalamityMod", "PoleWarperSummon", "CalamityMod.Projectiles.DraedonsArsenal.PoleWarperSummon");
                if (primary == 0) return null;
                logical = SummonCountPolicy.PolePairs(counts.Observe(primary));
                source = "reviewed-pole-pairs";
            }
            else if (identity == "CalamityMod.Buffs.Summon.LiliesOfFinalityBuff")
            {
                primary = RegisteredProjectile("CalamityMod", "LiliesOfFinalityElster", "CalamityMod.Projectiles.Summon.LiliesOfFinalityElster");
                int ariane = RegisteredProjectile("CalamityMod", "LiliesOfFinalityAriane", "CalamityMod.Projectiles.Summon.LiliesOfFinalityAriane");
                if (primary == 0 || ariane == 0) return null;
                logical = SummonCountPolicy.LilyPair(counts.Observe(primary), counts.Observe(ariane));
                source = "reviewed-lily-pair";
            }
            else return null;
        }
        else if (content.Mod.Name == "StarsAbove" && content.Mod.Version.ToString() == "2.1.8.4")
        {
            const string prefix = "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff";
            if (!identity.StartsWith(prefix, StringComparison.Ordinal) || identity.Length != prefix.Length + 1 ||
                identity[^1] < '1' || identity[^1] > '9') return null;
            int tier = identity[^1] - '0';
            primary = 0;
            int total = 0;
            for (int i = 1; i <= 9; i++)
            {
                int type = RegisteredProjectile("StarsAbove", "Kifrosse" + i, "StarsAbove.Projectiles.Summon.Kifrosse.Kifrosse" + i);
                if (type == 0) return null;
                if (i == tier) primary = type;
                total += counts.Observe(type).Count;
            }
            logical = SummonCountPolicy.FoxTier(counts.Observe(primary), tier, total);
            source = "reviewed-fox-tier";
            // Stale tier-one/auxiliary state is not a second summon.
            return new(primary, logical.HasValue ? source : source + "-unconfirmed",
                counts.Cached(primary), counts.Count(primary), SummonCountPolicy.Format(logical, null, false));
        }
        else return null;
        // Incomplete pair: retain the existing explicitly approximate primary
        // proxy, not a fabricated logical count or per-weapon capacity.
        int? live = counts.Count(primary);
        return new(primary, logical.HasValue ? source : source + "-proxy",
            counts.Cached(primary), live, SummonCountPolicy.Format(logical ?? live, null, !logical.HasValue));
    }

    internal static Reading Read(Player player, int buff, Counts counts)
    {
        if (ReviewedComplex(buff, counts) is Reading complex) return complex;
        int type = SimpleVanilla(buff);
        bool verified = type > 0;
        string source = verified ? "vanilla-simple" : "unmapped";
        if (!verified)
        {
            type = buff switch
            {
                BuffID.StardustDragonMinion => ProjectileID.StardustDragon2,
                BuffID.AbigailMinion => ProjectileID.AbigailCounter,
                BuffID.StormTiger => ProjectileID.StormTigerGem,
                _ => 0
            };
            if (type > 0) source = "vanilla-proxy";
            else if (buff >= BuffID.Count)
                BuffSnapshot.TrySummonRosterLink(buff, out type, out source);
        }
        int? live = counts.Count(type);
        int? capacity = verified ? VerifiedCapacity(player, type) : null;
        return new(type, source, counts.Cached(type), live, SummonCountPolicy.Format(live, capacity, !verified));
    }

    internal static string Label(Player player, int buff, Counts counts)
    {
        var sample = HudRuntimeProfile.Begin(HudRuntimeProfile.Path.RosterMember);
        string label = Read(player, buff, counts).Label;
        sample.Complete();
        return label;
    }
}
