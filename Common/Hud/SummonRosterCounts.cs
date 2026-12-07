using System;
using Terraria;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Read-only current player counts. Simple vanilla identities cross-checked
// against SummonersAssociation 1.4; reviewed complete complex shapes may show
// logical units and additional free-slot units. Other mod links remain approximate primary proxies.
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

    private static int? VerifiedAdditional(Player player, int type, Counts counts)
    {
        if (!ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ||
            !sample.minion || sample.sentry || !float.IsFinite(sample.minionSlots) || sample.minionSlots <= 0f)
            return null;
        var observation = counts.Observe(type);
        if (observation.Count > 0 && !observation.Shape(sample.minionSlots)) return null;
        return SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, sample.minionSlots);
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

    private enum ComplexKind { Poles, Lilies, Fox }
    private readonly record struct ComplexLink(ComplexKind Kind, int Primary, int Partner, int Tier);
    private static Dictionary<int, ComplexLink> reviewedLinks;
    private static int[] foxTypes;

    internal static void ClearReviewedLinks()
    {
        reviewedLinks = null;
        foxTypes = null;
    }

    private static void EnsureReviewedLinks()
    {
        if (reviewedLinks != null) return;
        var links = new Dictionary<int, ComplexLink>();
        void Add(string mod, string name, string clr, ComplexLink link)
        {
            if (link.Primary > 0 && ModContent.TryFind<ModBuff>(mod, name, out var buff) &&
                buff.GetType().FullName == clr) links[buff.Type] = link;
        }
        if (ModLoader.TryGetMod("CalamityMod", out var calamity) && SummonCountPolicy.CalamityVersion(calamity.Version.ToString()))
        {
            int poles = RegisteredProjectile("CalamityMod", "PoleWarperSummon", "CalamityMod.Projectiles.DraedonsArsenal.PoleWarperSummon");
            Add("CalamityMod", "PoleWarperBuff", "CalamityMod.Buffs.Summon.PoleWarperBuff", new(ComplexKind.Poles, poles, 0, 0));
            int elster = RegisteredProjectile("CalamityMod", "LiliesOfFinalityElster", "CalamityMod.Projectiles.Summon.LiliesOfFinalityElster");
            int ariane = RegisteredProjectile("CalamityMod", "LiliesOfFinalityAriane", "CalamityMod.Projectiles.Summon.LiliesOfFinalityAriane");
            if (ariane > 0)
                Add("CalamityMod", "LiliesOfFinalityBuff", "CalamityMod.Buffs.Summon.LiliesOfFinalityBuff", new(ComplexKind.Lilies, elster, ariane, 0));
        }
        if (ModLoader.TryGetMod("StarsAbove", out var stars) && stars.Version.ToString() == "2.1.8.4")
        {
            var types = new int[9];
            bool complete = true;
            for (int i = 1; i <= 9; i++)
            {
                types[i - 1] = RegisteredProjectile("StarsAbove", "Kifrosse" + i, "StarsAbove.Projectiles.Summon.Kifrosse.Kifrosse" + i);
                complete &= types[i - 1] > 0;
            }
            if (complete)
            {
                foxTypes = types;
                for (int i = 1; i <= 9; i++)
                    Add("StarsAbove", "KifrosseBuff" + i, "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff" + i,
                        new(ComplexKind.Fox, types[i - 1], 0, i));
            }
        }
        reviewedLinks = links;
    }

    private static Reading? ReviewedComplex(Player player, int buff, Counts counts)
    {
        if (buff < BuffID.Count) return null;
        EnsureReviewedLinks();
        if (!reviewedLinks.TryGetValue(buff, out var link)) return null;
        int primary = link.Primary;
        int? logical;
        string source;
        if (link.Kind == ComplexKind.Poles)
        {
            logical = SummonCountPolicy.PolePairs(counts.Observe(primary));
            source = "reviewed-pole-pairs";
        }
        else if (link.Kind == ComplexKind.Lilies)
        {
            logical = SummonCountPolicy.LilyPair(counts.Observe(primary), counts.Observe(link.Partner));
            source = "reviewed-lily-pair";
        }
        else
        {
            int total = 0;
            foreach (int type in foxTypes) total += counts.Observe(type).Count;
            logical = SummonCountPolicy.FoxTier(counts.Observe(primary), link.Tier, total);
            source = "reviewed-fox-tier";
            // Stale tier-one/auxiliary state is not a second summon.
            return new(primary, logical.HasValue ? source : "reviewed-fox-tier-unconfirmed",
                counts.Cached(primary), counts.Count(primary), SummonCountPolicy.Format(logical, logical.HasValue ? 0 : null, false));
        }
        int? live = counts.Count(primary);
        int? additional = !logical.HasValue ? null : link.Kind == ComplexKind.Poles
            ? SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, 1f) : 0;
        return new(primary, logical.HasValue ? source : link.Kind == ComplexKind.Poles ? "reviewed-pole-pairs-proxy" : "reviewed-lily-pair-proxy",
            counts.Cached(primary), live, SummonCountPolicy.Format(logical ?? live, additional, !logical.HasValue));
    }

    internal static Reading Read(Player player, int buff, Counts counts)
    {
        if (ReviewedComplex(player, buff, counts) is Reading complex) return complex;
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
        int? capacity = verified ? VerifiedAdditional(player, type, counts) : null;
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
