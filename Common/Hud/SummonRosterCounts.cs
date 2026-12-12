using System;
using Terraria;
using Terraria.ID;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// N = observed occupied minion slots; M = additional whole summons within
// shared free slots and reviewed intrinsic limits. No foreign callbacks.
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

    private static int VanillaProxy(int buff) => buff switch
    {
        BuffID.StardustDragonMinion => ProjectileID.StardustDragon2,
        BuffID.AbigailMinion => ProjectileID.AbigailCounter,
        BuffID.StormTiger => ProjectileID.StormTigerGem,
        _ => 0
    };

    // Only a source-reviewed standard staff path is a weapon-specific
    // forecast. No foreign CanUseItem/Shoot invocation or default-cost guess.
    internal static bool TryPreviewStaff(Item item, out float cost)
    {
        cost = 0f;
        if (item == null || item.IsAir || item.sentry || item.type <= 0 ||
            item.type >= ItemLoader.ItemCount || item.shoot <= 0) return false;
        if (item.type < ItemID.Count && SimpleVanilla(item.buffType) == item.shoot &&
            ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out var sample) &&
            sample.minion && !sample.sentry && sample.minionSlots == 1f)
            cost = 1f;
        else if (item.ModItem is ModItem modItem && modItem.Mod.Name == "CalamityMod" &&
            SummonCountPolicy.CalamityVersion(modItem.Mod.Version.ToString()))
        {
            string identity = modItem.GetType().FullName;
            string projectile = ModContent.GetModProjectile(item.shoot)?.GetType().FullName;
            if ((identity == "CalamityMod.Items.Weapons.DraedonsArsenal.PoleWarper" &&
                 projectile == "CalamityMod.Projectiles.DraedonsArsenal.PoleWarperSummon") ||
                (identity == "CalamityMod.Items.Weapons.Summon.CosmicViperEngine" &&
                 projectile == "CalamityMod.Projectiles.Summon.CosmicViperSummon"))
                cost = 1f;
        }
        return cost > 0 && ItemID.Sets.StaffMinionSlotsRequired[item.type] == cost;
    }

    internal static bool IsSummonLike(Item item) => item != null && !item.IsAir &&
        (item.sentry || item.DamageType == DamageClass.Summon ||
         (ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out var sample) && (sample.minion || sample.sentry)));

    private static int? VerifiedAdditional(Player player, int type, Counts counts)
    {
        if (!ContentSamples.ProjectilesByType.TryGetValue(type, out var sample) ||
            !sample.minion || sample.sentry || !float.IsFinite(sample.minionSlots) || sample.minionSlots != 1f ||
            !counts.Observe(type).Shape(1f))
            return null;
        return SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, 1f);
    }

    // One bounded live owner/type scan, and one active Buff claim index per
    // roster. No per-member projectile scans; ambiguous claims fail closed.
    internal sealed class Counts
    {
        private readonly Player player;
        private Dictionary<int, SummonCountPolicy.Observation> active;
        private Dictionary<int, int> claims;
        private double totalSlots;
        private bool scanValid = true;
        internal bool BudgetReliable
        {
            get
            {
                EnsureScan();
                return SummonCountPolicy.BudgetMatches(player.maxMinions, player.slotsMinions, totalSlots, scanValid);
            }
        }
        internal Counts(Player player) => this.player = player;
        internal int? Cached(int type) => type > 0 && type < player.ownedProjectileCounts.Length
            ? player.ownedProjectileCounts[type] : null;
        internal int? Count(int type) => type <= 0 || type >= ProjectileLoader.ProjectileCount ? null : Observe(type).Count;

        internal SummonCountPolicy.Observation Observe(int type)
        {
            if (type <= 0 || type >= ProjectileLoader.ProjectileCount) return default;
            EnsureScan();
            return active.TryGetValue(type, out var actual) ? actual : default;
        }

        private void EnsureScan()
        {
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
                    float index = projectile.ai != null && projectile.ai.Length > 0 ? projectile.ai[0] : float.NaN;
                    active[projectile.type] = previous.Add(projectile.minion && !projectile.sentry, projectile.minionSlots, role, index);
                    if (projectile.minion && !projectile.sentry)
                    {
                        if (SummonCountPolicy.ValidSlotWeight(projectile.minionSlots))
                            totalSlots += projectile.minionSlots;
                        else scanValid = false;
                    }
                }
            }
        }

        private void Claim(int buff, int type)
        {
            if (type <= 0) return;
            claims.TryGetValue(type, out int other);
            claims[type] = SummonCountPolicy.MergeClaim(other, buff);
        }

        internal int ClaimedBuff(int type)
        {
            if (claims == null)
            {
                EnsureReviewedLinks();
                claims = new Dictionary<int, int>();
                int length = Math.Min(player.buffType.Length, player.buffTime.Length);
                for (int i = 0; i < length; i++)
                {
                    if (!SummonCountPolicy.LiveClaim(player.buffType, player.buffTime, i, BuffLoader.BuffCount)) continue;
                    int id = player.buffType[i];
                    if (reviewedLinks.TryGetValue(id, out var link))
                    {
                        foreach (int candidate in link.Types) Claim(id, candidate);
                        continue;
                    }
                    int candidateType = SimpleVanilla(id);
                    if (candidateType == 0) candidateType = VanillaProxy(id);
                    if (candidateType == 0 && id >= BuffID.Count)
                        BuffSnapshot.TrySummonRosterLink(id, out candidateType, out _);
                    Claim(id, candidateType);
                }
            }
            return claims.TryGetValue(type, out int owner) && owner > 0 ? owner : 0;
        }

        internal bool Unambiguous(int buff, int type) => ClaimedBuff(type) == buff;
    }

    internal readonly record struct Reading(int Projectile, string Source, int? Cached, int? Live,
        double? OccupiedSlots = null, int? AdditionalUnits = null, bool Partial = false)
    {
        internal string Label => SummonCountPolicy.Format(OccupiedSlots, AdditionalUnits, Partial);
    }

    internal static bool HasReviewedLink(int buff)
    {
        EnsureReviewedLinks();
        return reviewedLinks.ContainsKey(buff) || SimpleVanilla(buff) > 0 || VanillaProxy(buff) > 0;
    }

    private static int RegisteredProjectile(string mod, string name, string clr)
    {
        return ModContent.TryFind<ModProjectile>(mod, name, out var projectile) &&
            projectile.GetType().FullName == clr ? projectile.Type : 0;
    }

    private enum ComplexKind { Poles, Lilies, Fox, Arms, Mirror, Singleton, Fixed, Optic }
    private readonly record struct ComplexLink(ComplexKind Kind, int[] Types, float Cost = 0f, int Tier = 0);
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
            foreach (int type in link.Types) if (type <= 0) return;
            if (ModContent.TryFind<ModBuff>(mod, name, out var buff) &&
                buff.GetType().FullName == clr) links[buff.Type] = link;
        }
        void Calamity(string buff, ComplexKind kind, string projectileNamespace, float cost, params string[] names)
        {
            var types = new int[names.Length];
            for (int i = 0; i < names.Length; i++)
                types[i] = RegisteredProjectile("CalamityMod", names[i], projectileNamespace + "." + names[i]);
            Add("CalamityMod", buff, "CalamityMod.Buffs.Summon." + buff, new(kind, types, cost));
        }

        links[BuffID.TwinEyesMinion] = new(ComplexKind.Optic,
            new int[] { ProjectileID.Retanimini, ProjectileID.Spazmamini }, 1f);
        if (ModLoader.TryGetMod("CalamityMod", out var calamity) && SummonCountPolicy.CalamityVersion(calamity.Version.ToString()))
        {
            Calamity("PoleWarperBuff", ComplexKind.Poles, "CalamityMod.Projectiles.DraedonsArsenal", 1f, "PoleWarperSummon");
            Calamity("LiliesOfFinalityBuff", ComplexKind.Lilies, "CalamityMod.Projectiles.Summon", 2f, "LiliesOfFinalityElster", "LiliesOfFinalityAriane");
            Calamity("ExoskeletonCannons", ComplexKind.Arms, "CalamityMod.Projectiles.Summon.SmallAresArms", 3f,
                "ExoskeletonPlasmaCannon", "ExoskeletonTeslaCannon", "ExoskeletonLaserCannon", "ExoskeletonGaussNukeCannon");
            Calamity("KalandraMirrorBuff", ComplexKind.Mirror, "CalamityMod.Projectiles.Summon.MirrorofKalandraMinions", 1f,
                "AtzirisDisfavor", "Starforge", "Paradoxica", "WindRipper", "HopeShredder");
            Calamity("MagicHatBuff", ComplexKind.Singleton, "CalamityMod.Projectiles.Summon.Umbrella", 5f,
                "MagicHat", "MagicArrow", "MagicHammer", "MagicAxe", "MagicUmbrella", "MagicRifle");
            Calamity("EndoCooperBuff", ComplexKind.Singleton, "CalamityMod.Projectiles.Summon", 10f, "EndoCooperBody", "EndoCooperLimbs");
            Calamity("CosmicViperEngineBuff", ComplexKind.Fixed, "CalamityMod.Projectiles.Summon", 1f, "CosmicViperSummon");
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
                        new(ComplexKind.Fox, new[] { types[i - 1] }, Tier: i));
            }
        }
        reviewedLinks = links;
    }

    private static Reading? ReviewedComplex(Player player, int buff, Counts counts)
    {
        EnsureReviewedLinks();
        if (!reviewedLinks.TryGetValue(buff, out var link)) return null;
        int primary = link.Types[0];
        string source = link.Kind switch
        {
            ComplexKind.Poles => "reviewed-slots-poles",
            ComplexKind.Lilies => "reviewed-slots-lilies",
            ComplexKind.Fox => "reviewed-slots-fox",
            ComplexKind.Arms => "reviewed-slots-arms",
            ComplexKind.Mirror => "reviewed-slots-mirror",
            ComplexKind.Singleton => "reviewed-slots-singleton",
            ComplexKind.Fixed => "reviewed-slots-fixed",
            _ => "reviewed-slots-optic"
        };
        // Max reviewed shape is six types; value-only stack storage.
        Span<SummonCountPolicy.Observation> values = stackalloc SummonCountPolicy.Observation[link.Types.Length];
        double slots = 0;
        bool complete = true;
        for (int i = 0; i < link.Types.Length; i++)
        {
            int type = link.Types[i];
            if (!counts.Unambiguous(buff, type))
                return new(primary, "ambiguous-slot-claim", counts.Cached(primary), counts.Count(primary));
            values[i] = counts.Observe(type);
            slots += values[i].Slots;
            complete &= SummonCountPolicy.Complete(values[i]);
        }
        int? remaining = null;
        if (complete && slots > 0)
        {
            switch (link.Kind)
            {
                case ComplexKind.Poles:
                    if (SummonCountPolicy.PolePairs(values[0]).HasValue)
                        remaining = SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, link.Cost);
                    break;
                case ComplexKind.Lilies:
                    if (SummonCountPolicy.LilyPair(values[0], values[1]).HasValue) remaining = 0;
                    break;
                case ComplexKind.Fox:
                    int total = 0;
                    foreach (int type in foxTypes) total += counts.Observe(type).Count;
                    if (total != 1 || values[0].Count != 1)
                        return new(primary, "reviewed-fox-tier-unconfirmed", counts.Cached(primary), counts.Count(primary));
                    // Tier nine is terminal; lower-tier upgrade cost has not
                    // been proved for every intermediate runtime state.
                    if (link.Tier == 9 && SummonCountPolicy.FoxTier(values[0], link.Tier, total).HasValue) remaining = 0;
                    break;
                case ComplexKind.Arms:
                    if (SummonCountPolicy.IndexedRemaining(values) is int armRoom)
                        remaining = SummonCountPolicy.CappedAdditional(player.maxMinions, player.slotsMinions, link.Cost, armRoom);
                    break;
                case ComplexKind.Mirror:
                    if (SummonCountPolicy.UniqueSetRemaining(values) is int mirrorRoom)
                        remaining = SummonCountPolicy.CappedAdditional(player.maxMinions, player.slotsMinions, link.Cost, mirrorRoom);
                    break;
                case ComplexKind.Singleton:
                    bool singleton = values[0].Count == 1 && values[0].Shape(link.Cost);
                    for (int i = 1; i < values.Length; i++)
                        singleton &= SummonCountPolicy.EmptyOrShape(values[i], 0f);
                    if (singleton) remaining = 0;
                    break;
                case ComplexKind.Fixed:
                    if (values[0].Shape(link.Cost))
                        remaining = SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, link.Cost);
                    break;
                case ComplexKind.Optic:
                    if (values[0].Shape(.5f) && values[1].Shape(.5f) && values[0].Count == values[1].Count &&
                        ItemID.Sets.StaffMinionSlotsRequired[ItemID.OpticStaff] == 1f)
                        remaining = SummonCountPolicy.Additional(player.maxMinions, player.slotsMinions, link.Cost);
                    break;
            }
        }
        // A known intrinsic zero is independently valid; a computed
        // budget-based result needs matching native/live accounting, even zero.
        if (!counts.BudgetReliable && link.Kind is ComplexKind.Poles or ComplexKind.Arms or ComplexKind.Mirror or ComplexKind.Fixed or ComplexKind.Optic)
            remaining = null;
        return new(primary, source, counts.Cached(primary), counts.Count(primary),
            slots > 0 ? slots : null, remaining, !complete);
    }

    internal static Reading Read(Player player, int buff, Counts counts)
    {
        if (ReviewedComplex(player, buff, counts) is Reading complex) return complex;
        int type = SimpleVanilla(buff);
        bool verified = type > 0;
        string source = verified ? "vanilla-simple-slots" : "unmapped";
        if (!verified)
        {
            type = VanillaProxy(buff);
            if (type > 0) source = "vanilla-partial-slots";
            else if (buff >= BuffID.Count)
                BuffSnapshot.TrySummonRosterLink(buff, out type, out source);
        }
        int? live = counts.Count(type);
        var observed = counts.Observe(type);
        if (type <= 0 || observed.Slots <= 0 || !counts.Unambiguous(buff, type))
            return new(type, source, counts.Cached(type), live);
        bool complete = verified && SummonCountPolicy.Complete(observed);
        int? capacity = complete && counts.BudgetReliable ? VerifiedAdditional(player, type, counts) : null;
        return new(type, source, counts.Cached(type), live,
            observed.Slots, capacity, !complete);
    }

    // Only explicit /sbmhud dump requests allocate diagnostic strings.
    internal static string Describe(int buff, Reading reading, Counts counts)
    {
        EnsureReviewedLinks();
        var text = new StringBuilder();
        void Append(int type)
        {
            if (type <= 0) return;
            var value = counts.Observe(type);
            if (text.Length > 0) text.Append(';');
            text.Append(type).Append(':').Append(value.Count).Append(':').Append(value.Eligible)
                .Append(':').Append(value.Slots.ToString("G", CultureInfo.InvariantCulture))
                .Append(':').Append(value.IndexMask).Append(':').Append(value.InvalidIndex ? '1' : '0')
                .Append(':').Append(counts.Unambiguous(buff, type) ? '1' : '0');
        }
        if (reviewedLinks.TryGetValue(buff, out var link))
            foreach (int type in link.Types) Append(type);
        else Append(reading.Projectile);
        return text.Length == 0 ? "-" : text.ToString();
    }

    internal static string Label(Player player, int buff, Counts counts)
    {
        var sample = HudRuntimeProfile.Begin(HudRuntimeProfile.Path.RosterMember);
        string label = Read(player, buff, counts).Label;
        sample.Complete();
        return label;
    }
}
