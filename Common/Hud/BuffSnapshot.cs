using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common.Hud;

internal static class BuffSnapshot
{
    // Content identity, never localized name. Registry maps are built lazily
    // after content setup, once per load, and cleared on unload.
    private static readonly HashSet<int> VanillaSummons = new()
    {
        BuffID.Pygmies, BuffID.Ravens, BuffID.HornetMinion, BuffID.ImpMinion,
        BuffID.PirateMinion, BuffID.DeadlySphere, BuffID.FlinxMinion,
        BuffID.AbigailMinion, BuffID.EmpressBlade, BuffID.BabySlime,
        BuffID.SpiderMinion, BuffID.TwinEyesMinion, BuffID.UFOMinion,
        BuffID.StardustMinion, BuffID.StardustDragonMinion, BuffID.StormTiger,
        BuffID.Smolstar, BuffID.VampireFrog, BuffID.BabyBird, BuffID.SharknadoMinion
    };
    private static readonly HashSet<int> VanillaArmor = new()
    {
        BuffID.BeetleEndurance1, BuffID.BeetleEndurance2, BuffID.BeetleEndurance3,
        BuffID.BeetleMight1, BuffID.BeetleMight2, BuffID.BeetleMight3,
        BuffID.LeafCrystal, BuffID.ShadowDodge, BuffID.StardustGuardianMinion,
        BuffID.TitaniumStorm, BuffID.SolarShield1, BuffID.SolarShield2, BuffID.SolarShield3,
        BuffID.NebulaUpDmg1, BuffID.NebulaUpDmg2, BuffID.NebulaUpDmg3,
        BuffID.NebulaUpLife1, BuffID.NebulaUpLife2, BuffID.NebulaUpLife3,
        BuffID.NebulaUpMana1, BuffID.NebulaUpMana2, BuffID.NebulaUpMana3
    };
    private static readonly HashSet<int> VanillaAccessories = new()
    {
        BuffID.Merfolk, BuffID.Werewolf, BuffID.BrainOfConfusionBuff, BuffID.PaladinsShield
    };
    private static readonly HashSet<int> VanillaPlaceables = new()
    {
        BuffID.Campfire, BuffID.HeartLamp, BuffID.StarInBottle, BuffID.CatBast,
        BuffID.Sunflower, BuffID.PeaceCandle, BuffID.Sharpened, BuffID.AmmoBox,
        BuffID.Clairvoyance, BuffID.Bewitched, BuffID.WarTable
    };
    // Exact source-reviewed CLR identities; no blanket owner/namespace rule.
    // Buffs such as BossEffects remain governed by native debuff metadata.
    private static readonly HashSet<string> CalamityArmor = new(StringComparer.Ordinal)
    {
        "CalamityMod.Buffs.StatBuffs.TarragonCloak",
        "CalamityMod.Buffs.StatBuffs.TarragonImmunity",
        "CalamityMod.Buffs.StatBuffs.ReaverRage",
        "CalamityMod.Buffs.StatBuffs.SilvaRevival",
        "CalamityMod.Buffs.StatBuffs.BloodflareBloodFrenzy"
    };
    private static readonly HashSet<string> CalamityAccessories = new(StringComparer.Ordinal)
    {
        "CalamityMod.Buffs.StatBuffs.AbyssalDivingSuitBuff",
        "CalamityMod.Buffs.StatBuffs.ProfanedCrystalBuff",
        "CalamityMod.Buffs.StatBuffs.PhantomicShield",
        "CalamityMod.Buffs.StatBuffs.PhantomicEmpowerment",
        "CalamityMod.Buffs.StatBuffs.PhantomicRegen",
        "CalamityMod.Buffs.StatBuffs.AbsorberRegen",
        "CalamityMod.Buffs.StatBuffs.AquaticHeartBuff",
        "CalamityMod.Buffs.StatBuffs.AquaticHeartWaterSpeed",
        "CalamityMod.Buffs.StatBuffs.IceShieldBuff",
        "CalamityMod.Buffs.StatBuffs.DivineBless",
        "CalamityMod.Buffs.Summon.ProfanedSoulGuardians"
    };
    private static readonly HashSet<string> CalamityPlaceables = new(StringComparer.Ordinal)
    {
        "CalamityMod.Buffs.Placeables.BlueCandleBuff",
        "CalamityMod.Buffs.Placeables.CorruptionEffigyBuff",
        "CalamityMod.Buffs.Placeables.CrimsonEffigyBuff",
        "CalamityMod.Buffs.Placeables.EffigyOfDecayBuff",
        "CalamityMod.Buffs.Placeables.PinkCandleBuff",
        "CalamityMod.Buffs.Placeables.PurpleCandleBuff",
        "CalamityMod.Buffs.Placeables.TranquilityCandleBuff",
        "CalamityMod.Buffs.Placeables.YellowCandleBuff"
    };
    private static readonly HashSet<string> StarsSummons = new(StringComparer.Ordinal)
    {
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff1",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff2",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff3",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff4",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff5",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff6",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff7",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff8",
        "StarsAbove.Buffs.Summon.Kifrosse.KifrosseBuff9",
        "StarsAbove.Buffs.Summon.Kifrosse.AmaterasuWinter",
        "StarsAbove.Buffs.Summon.Kifrosse.AmaterasuGrace",
        "StarsAbove.Buffs.Summon.Kifrosse.StalwartSnow"
    };
    private static readonly HashSet<string> CalamityPositive = new(StringComparer.Ordinal)
    {
        "CalamityMod.Buffs.StatBuffs.RageMode",
        "CalamityMod.Buffs.StatBuffs.AdrenalineMode"
    };
    private static HashSet<int> registeredMounts, calamitySummons;
    private static Dictionary<int, BuffKind> reviewedDisplay;
    private static Dictionary<int, HashSet<int>> summonItems;
    private static Dictionary<int, int> uniqueSummonLinks, reviewedSummonLinks;
    private static HashSet<int> directGetterLinks;
    private static int perditionBeacon;
    // CalamityModPublic 1a8cebd, Buffs/Summon/<name>.cs: declared
    // MinionProjectileType. Primary projectile proxy, not logical summon count.
    private static readonly Dictionary<string, string> CalamityPrimaryLinks = new(StringComparer.Ordinal)
    {
        ["AstralProbeBuff"] = "AstralProbeSummon",
        ["DaedalusCrystalBuff"] = "DaedalusCrystal",
        ["EndoHydraBuff"] = "EndoHydraBody",
        ["EndoCooperBuff"] = "EndoCooperBody",
        ["KalandraMirrorBuff"] = "AtzirisDisfavor",
        ["CosmicViperEngineBuff"] = "CosmicViperSummon",
        ["CosmicEnergy"] = "CosmicEnergySpiral",
        ["LiliesOfFinalityBuff"] = "LiliesOfFinalityElster",
        ["MidnightSunBuff"] = "MidnightSunUFO",
        ["PerditionBuff"] = "PerditionBeacon",
        ["KingofConstellationsBuff"] = "BlackDragonHead",
        ["StellarTorusBuff"] = "StellarTorusSummon",
        ["SarosPossessionBuff"] = "SarosAura",
        ["TacticalPlagueEngineBuff"] = "TacticalPlagueJet",
        ["CosmilampBuff"] = "CosmilampMinion",
        ["PoleWarperBuff"] = "PoleWarperSummon",
        ["VoidEaterMarionetteBuff"] = "VoidEaterMarionetteProjectile",
        ["GammaHydraBuff"] = "GammaHead"
    };

    private static bool Valid(int id) => id > 0 && id < BuffLoader.BuffCount;
    private static bool Has(bool[] flags, int id) => flags != null && id >= 0 && id < flags.Length && flags[id];

    internal static void ClearContentIndex()
    {
        SummonRosterCounts.ClearReviewedLinks();
        registeredMounts = calamitySummons = null;
        summonItems = null;
        uniqueSummonLinks = reviewedSummonLinks = null;
        directGetterLinks = null;
        perditionBeacon = 0;
        reviewedDisplay = null;
    }

    private static void EnsureContentIndex()
    {
        if (registeredMounts != null)
            return;
        var mounts = new HashSet<int>();
        var summons = new Dictionary<int, HashSet<int>>();
        var calamity = new HashSet<int>();
        var reviewed = new Dictionary<int, BuffKind>();

        if (Mount.mounts != null)
            foreach (var data in Mount.mounts)
            {
                if (data == null) continue;
                if (Valid(data.buff)) mounts.Add(data.buff);
                if (Valid(data.extraBuff)) mounts.Add(data.extraBuff);
            }

        foreach (Item item in ContentSamples.ItemsByType.Values)
        {
            if (item == null || !Valid(item.buffType))
                continue;
            int id = item.buffType;
            if (item.shoot > 0 && !item.sentry &&
                ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out Projectile sample) &&
                sample.minion && !sample.sentry && sample.minionSlots > 0f)
            {
                if (!summons.TryGetValue(id, out var set))
                    summons.Add(id, set = new HashSet<int>());
                set.Add(item.shoot);
            }
        }

        foreach (ModBuff buff in ModContent.GetContent<ModBuff>())
        {
            string identity = buff.GetType().FullName;
            // ZenithStatus.Refresh maintains precisely these five armor indicators.
            // Keep the HUD whitelist independent of classification and cancellation.
            if (buff.Mod.Name == "ProjectZenith" && BuffClassification.ZenithArmorStatus(identity))
            {
                reviewed[buff.Type] = BuffKind.Armor;
                continue;
            }
            if (buff.Mod.Name is "ThoriumMod" or "FargowiltasSouls")
            {
                int id = buff.Type;
                if (buff.Mod.Code == buff.GetType().Assembly && !mounts.Contains(id) &&
                    !Has(Main.debuff, id) && !Has(Main.vanityPet, id) && !Has(Main.lightPet, id) &&
                    Has(Main.buffNoSave, id) && Has(Main.buffNoTimeDisplay, id) &&
                    BuffClassification.CrossoverStatus(buff.Mod.Name, buff.Mod.Version.ToString(), identity) is { } kind)
                    reviewed[id] = kind;
                continue;
            }
            if (buff.Mod.Name == "StarsAbove")
            {
                if (StarsSummons.Contains(identity)) reviewed[buff.Type] = BuffKind.Summon;
                continue;
            }
            if (buff.Mod.Name != "CalamityMod") continue;
            if (CalamityArmor.Contains(identity)) reviewed[buff.Type] = BuffKind.Armor;
            else if (CalamityAccessories.Contains(identity)) reviewed[buff.Type] = BuffKind.Accessory;
            else if (CalamityPlaceables.Contains(identity)) reviewed[buff.Type] = BuffKind.Placeable;
            else if (CalamityPositive.Contains(identity)) reviewed[buff.Type] = BuffKind.Ordinary;
            else if (identity == "CalamityMod.Buffs.Summon.ExoskeletonCannons" &&
                SummonCountPolicy.CalamityVersion(buff.Mod.Version.ToString())) reviewed[buff.Type] = BuffKind.Summon;
            // Source-reviewed exact base class. Inspect CLR type metadata
            // only; no invocation of protected properties or mod methods.
            for (Type t = buff.GetType(); t != null; t = t.BaseType)
                if (t.FullName == "CalamityMod.Buffs.Summon.BaseSummonBuff")
                {
                    calamity.Add(buff.Type);
                    break;
                }
        }

        foreach (int id in VanillaArmor) reviewed[id] = BuffKind.Armor;
        foreach (int id in VanillaAccessories) reviewed[id] = BuffKind.Accessory;
        foreach (int id in VanillaPlaceables) reviewed[id] = BuffKind.Placeable;
        reviewedDisplay = reviewed;
        summonItems = summons;
        var useCounts = new Dictionary<int, int>();
        foreach (var set in summons.Values)
            foreach (int projectile in set)
                useCounts[projectile] = useCounts.TryGetValue(projectile, out int uses) ? uses + 1 : 1;
        uniqueSummonLinks = new Dictionary<int, int>();
        foreach (var pair in summons)
            if (pair.Value.Count == 1)
                foreach (int projectile in pair.Value)
                    if (useCounts[projectile] == 1) uniqueSummonLinks[pair.Key] = projectile;
        reviewedSummonLinks = new Dictionary<int, int>();
        foreach (var pair in CalamityPrimaryLinks)
            if (ModContent.TryFind<ModBuff>("CalamityMod", pair.Key, out var buff) &&
                calamity.Contains(buff.Type) &&
                ModContent.TryFind<ModProjectile>("CalamityMod", pair.Value, out var projectile))
                reviewedSummonLinks[buff.Type] = projectile.Type;
        directGetterLinks = new HashSet<int>();
        var registeredProjectiles = new Dictionary<Type, int>();
        foreach (var projectile in ModContent.GetContent<ModProjectile>())
            if (projectile.Mod.Name == "CalamityMod") registeredProjectiles[projectile.GetType()] = projectile.Type;
        foreach (int id in calamity)
        {
            var buff = ModContent.GetModBuff(id);
            if (buff != null && TryDirectPrimaryType(buff.GetType(), out var type) &&
                registeredProjectiles.TryGetValue(type, out int projectile))
            {
                reviewedSummonLinks[id] = projectile;
                directGetterLinks.Add(id);
            }
        }
        // Some Calamity sentries (Perdition Beacon) inherit the minion base
        // classes solely to maintain a Buff. Require an exact primary link
        // and a sentry-only projectile before overriding that display hint.
        foreach (var link in reviewedSummonLinks)
        {
            if (reviewed.ContainsKey(link.Key) || summons.ContainsKey(link.Key) ||
                !ContentSamples.ProjectilesByType.TryGetValue(link.Value, out var body) ||
                !body.sentry || body.minion || body.minionSlots != 0f ||
                ProjectileID.Sets.SentryShot[link.Value]) continue;
            reviewed[link.Key] = BuffKind.Sentry;
            calamity.Remove(link.Key);

            // Perdition.CanUseItem requires ownedProjectileCounts[Item.shoot] < 1.
            // Only the per-type counter is capped. Keep shared sentry slots intact.
            if (body.ModProjectile?.GetType().FullName == "CalamityMod.Projectiles.Summon.PerditionBeacon" &&
                ModContent.TryFind<ModItem>("CalamityMod", "Perdition", out var weapon) &&
                ContentSamples.ItemsByType.TryGetValue(weapon.Type, out var staff) &&
                staff.sentry && staff.shoot == link.Value && staff.buffType == link.Key)
            {
                string version = weapon.Mod.Version.ToString();
                if (SummonCountPolicy.CalamityVersion(version) || version == "22.22.22.22")
                    perditionBeacon = link.Value;
            }
        }
        calamitySummons = calamity;
        registeredMounts = mounts;
    }

    // Source-reviewed primary projectile or unambiguous item declaration.
    // This is a display proxy only, never a claim of unique logical ownership.
    // Only inspect the exact straight-line getter body from the reviewed
    // BaseSummonBuff contract (call ModContent.ProjectileType<T>; ret).
    // Never invoke a foreign getter, run IL, or infer from arbitrary code.
    private static bool TryDirectPrimaryType(Type buffType, out Type projectileType)
    {
        projectileType = null;
        try
        {
            var getter = buffType.GetProperty("MinionProjectileType",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetGetMethod(true);
            var il = getter?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || !SummonCountPolicy.TryReadDirectCall(il, out int token)) return false;
            var called = getter.Module.ResolveMethod(token, getter.DeclaringType.GetGenericArguments(),
                getter.GetGenericArguments()) as MethodInfo;
            if (called == null || called.DeclaringType != typeof(ModContent) ||
                called.Name != "ProjectileType" || !called.IsStatic || !called.IsGenericMethod ||
                called.ReturnType != typeof(int) || called.GetParameters().Length != 0) return false;
            var args = called.GetGenericArguments();
            if (args.Length != 1 || !typeof(ModProjectile).IsAssignableFrom(args[0])) return false;
            projectileType = args[0];
            return true;
        }
        catch (Exception)
        {
            // Optional metadata discovery is not a gameplay dependency.
            return false;
        }
    }

    internal static bool IsSingleSentry(int type)
    {
        EnsureContentIndex();
        return type > 0 && type == perditionBeacon;
    }

    internal static bool TrySentryBody(int buff, out int projectile)
    {
        EnsureContentIndex();
        projectile = 0;
        return Reviewed(buff) == BuffKind.Sentry && reviewedSummonLinks.TryGetValue(buff, out projectile);
    }

    internal static bool TrySummonRosterLink(int buff, out int projectile, out string source)
    {
        EnsureContentIndex();
        if (reviewedSummonLinks.TryGetValue(buff, out projectile))
        {
            source = directGetterLinks.Contains(buff) ? "calamity-direct-getter" : "calamity-reviewed-name";
            return true;
        }
        if (uniqueSummonLinks.TryGetValue(buff, out projectile))
        {
            source = "unique-item-declaration";
            return true;
        }
        source = "unmapped";
        return false;
    }

    // Domain API admission is independent of display rules and group choices.
    // No arbitrary foreign callback or manual Summon classification.
    internal static bool HasSummonEvidence(Player player, int buff)
    {
        if (!Valid(buff)) return false;
        EnsureContentIndex();
        return !Has(Main.debuff, buff) && !Has(Main.vanityPet, buff) && !Has(Main.lightPet, buff) &&
            !RegistryMount(buff) && !StatusBuffRegistry.Contains(buff) &&
            (SummonRosterCounts.HasReviewedLink(buff) || VanillaSummons.Contains(buff) ||
             calamitySummons.Contains(buff) || Reviewed(buff) == BuffKind.Summon ||
             TrySummonRosterLink(buff, out _, out _) ||
             (summonItems.TryGetValue(buff, out var candidates) && AnyOwned(candidates, player.ownedProjectileCounts)));
    }

    // Private shared empty set is never mutated; nonempty rules are resolved
    // fresh on every capture, including in-place config edits and reloads.
    private static readonly HashSet<int> EmptyRuleSet = new();
    private static HashSet<int> Resolve(List<BuffDefinition> list)
    {
        HashSet<int> result = null;
        if (list != null)
            foreach (BuffDefinition definition in list)
                if (definition != null)
                {
                    int id = definition.Type;
                    if (Valid(id)) (result ??= new HashSet<int>()).Add(id);
                }
        return result ?? EmptyRuleSet;
    }

    private static bool AnyOwned(HashSet<int> candidates, int[] counts)
    {
        foreach (int p in candidates)
            if (p >= 0 && p < counts.Length && counts[p] > 0) return true;
        return false;
    }

    // Resolve generic equipment rules only through already verified subtype
    // evidence. A typed rule supersedes the generic rule for that identity.
    private sealed class ManualRules
    {
        private readonly HashSet<int> positive, summon, sentry, equipment, mounts, armor, accessories, placeables;
        internal readonly HashSet<int> Excluded;
        private readonly HashSet<int>[] custom;
        internal ManualRules(BuffHudConfig config)
        {
            Excluded = Resolve(config.ExcludedBuffs);
            custom = new[] { Resolve(config.CustomBuffs), Resolve(config.Custom2Buffs), Resolve(config.Custom3Buffs) };
            positive = Resolve(config.PositiveBuffs);
            summon = Resolve(config.SummonBuffs);
            sentry = Resolve(config.SentryBuffs);
            equipment = Resolve(config.EquipmentBuffs);
            mounts = Resolve(config.MountBuffs);
            armor = Resolve(config.ArmorBuffs);
            accessories = Resolve(config.AccessoryBuffs);
            placeables = Resolve(config.PlaceableBuffs);
        }
        internal int CustomMask(int id) => (custom[0].Contains(id) ? 1 : 0) |
            (custom[1].Contains(id) ? 2 : 0) | (custom[2].Contains(id) ? 4 : 0);
        internal IEnumerable<int> ManualIds => positive.Concat(summon).Concat(sentry).Concat(equipment).Concat(mounts)
            .Concat(armor).Concat(accessories).Concat(placeables).Distinct().OrderBy(id => id);
        internal bool HasEquipment(int id) => equipment.Contains(id) || armor.Contains(id) || accessories.Contains(id);
        internal (int Count, BuffKind Kind) Category(int id) =>
            BuffClassification.ManualCategory(positive.Contains(id), summon.Contains(id),
                equipment.Contains(id), mounts.Contains(id), armor.Contains(id),
                accessories.Contains(id), placeables.Contains(id), sentry.Contains(id));
    }

    private static bool RegistryMount(int id) => registeredMounts.Contains(id) ||
        (BuffID.Sets.BasicMountData != null && id >= 0 &&
            id < BuffID.Sets.BasicMountData.Length && BuffID.Sets.BasicMountData[id] != null);

    private static BuffKind? Reviewed(int id) =>
        reviewedDisplay.TryGetValue(id, out var kind) ? kind : null;

    // Validate even inactive registered rules, without player-state mutation.
    // Missing mod definitions are retained and resolved after their return.
    internal static string[] ManualRuleIssues(BuffHudConfig config)
    {
        // Avoid building the content index when no loaded manual rule needs validation.
        var rules = new ManualRules(config);
        int[] ids = rules.ManualIds.ToArray();
        if (ids.Length == 0)
            return Array.Empty<string>();
        EnsureContentIndex();
        var result = new List<string>();
        foreach (int id in ids)
        {
            // Explicit status providers never participate in semantic rules.
            if (StatusBuffRegistry.Contains(id)) continue;
            var (count, kind) = rules.Category(id);
            var decision = BuffClassification.Decide(new BuffEvidence(
                RegisteredOwner(id) != null && NativeClass(id) != "Unknown", id == BuffID.MonsterBanner,
                Has(Main.debuff, id), calamitySummons.Contains(id) ||
                (VanillaSummons.Contains(id) && !Has(Main.vanityPet, id) && !Has(Main.lightPet, id)),
                Has(Main.vanityPet, id), Has(Main.lightPet, id),
                RegistryMount(id), count, kind, Reviewed(id)));
            if (decision.Mark == RuleMark.Rejected ||
                (rules.HasEquipment(id) && decision.Kind is not (BuffKind.Armor or BuffKind.Accessory)))
                result.Add(StableKey(id));
        }
        return result.ToArray();
    }

    // Same raw registered-content classification used by DragonLens.
    // Keep this independent of SBM display decisions and provider activation.
    private static string NativeClass(int id) =>
        !Valid(id) || Main.debuff == null || id >= Main.debuff.Length ? "Unknown" :
        Main.debuff[id] ? "Debuff" : "Buff";

    private static ModBuff RegisteredModBuff(int id) =>
        Valid(id) && id >= BuffID.Count ? ModContent.GetModBuff(id) : null;

    private static string RegisteredOwner(int id) =>
        !Valid(id) ? null : id < BuffID.Count ? "Terraria" : RegisteredModBuff(id)?.Mod.Name;

    private static string StableKey(int id)
    {
        if (!Valid(id)) return "Unknown/" + id;
        return id < BuffID.Count ? "Terraria/" + BuffID.Search.GetName(id) :
            RegisteredModBuff(id)?.FullName ?? "Unknown/" + id;
    }

    private static string Safe(string value) =>
        (value ?? "").Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t").Replace("\"", "\\\"");

    // Source-reviewed, optional public getter. Only queried during a
    // requested dump; never used to mutate provider state or infer debuffs.
    private static bool[] ReadImproveGameFlags(Player player, Action<string> diagnostic)
    {
        if (!ModLoader.TryGetMod("ImproveGame", out Mod improveGame))
            return null;
        try
        {
            ModPlayer template = ModContent.GetContent<ModPlayer>().FirstOrDefault(p =>
                p.Mod == improveGame &&
                p.GetType().FullName == "ImproveGame.Modules.InfiniteBuff.InfiniteBuffModPlayer");
            if (template == null || !player.TryGetModPlayer(template, out ModPlayer instance))
            {
                diagnostic("provider=ImproveGame activation=unavailable reason=missing-player-type");
                return null;
            }
            var property = instance.GetType().GetProperty("ActivationFlags",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (property?.PropertyType != typeof(bool[]) || property.GetIndexParameters().Length != 0 ||
                property.GetMethod?.IsPublic != true)
            {
                diagnostic("provider=ImproveGame activation=unavailable reason=signature-mismatch");
                return null;
            }
            var flags = property.GetValue(instance) as bool[];
            if (flags == null)
            {
                diagnostic("provider=ImproveGame activation=unavailable reason=null-result");
                return null;
            }
            diagnostic($"provider=ImproveGame version={improveGame.Version} activation=available " +
                $"flagLength={flags.Length} activeFlags={flags.Count(flag => flag)}");
            return flags;
        }
        catch (Exception ex)
        {
            diagnostic("provider=ImproveGame activation=unavailable reason=" + ex.GetType().Name);
            return null;
        }
    }

    // Explicit, paged registry inspection. Does not build the content
    // classification index, instantiate buffs or run their gameplay hooks.
    // NativeClass is the same baseline as the active-slot diagnostic.
    internal static bool Catalog(string owner, int page, Action<string> diagnostic)
    {
        const int PageSize = 100;
        var ids = new List<int>();
        int buffs = 0, debuffs = 0, unknown = 0;
        for (int id = 1; id < BuffLoader.BuffCount; id++)
        {
            if (!string.Equals(RegisteredOwner(id), owner, StringComparison.OrdinalIgnoreCase))
                continue;
            ids.Add(id);
            switch (NativeClass(id))
            {
                case "Buff": buffs++; break;
                case "Debuff": debuffs++; break;
                default: unknown++; break;
            }
        }
        int pages = (ids.Count + PageSize - 1) / PageSize;
        diagnostic($"owner={Safe(owner)} registered={ids.Count} nativeBuffs={buffs} nativeDebuffs={debuffs} nativeUnknown={unknown} page={page} pages={pages}");
        if (ids.Count == 0 && page == 1)
            return true;
        if (page < 1 || page > pages)
            return false;
        foreach (int id in ids.Skip((page - 1) * PageSize).Take(PageSize))
        {
            var buff = RegisteredModBuff(id);
            diagnostic($"id={id} key={Safe(StableKey(id))} owner={Safe(RegisteredOwner(id))} " +
                $"name=\"{Safe(Lang.GetBuffName(id))}\" nativeClass={NativeClass(id)} " +
                $"noTime={Has(Main.buffNoTimeDisplay, id)} noSave={Has(Main.buffNoSave, id)} " +
                $"pet={Has(Main.vanityPet, id)} lightPet={Has(Main.lightPet, id)} " +
                $"ownerVersion={buff?.Mod.Version} clr={Safe(buff?.GetType().FullName)}");
        }
        return true;
    }

    // Production UI call sites only; explicit dump/replay continues to call Capture directly.
    internal static BuffGroup[] CaptureLive(Player player, BuffHudConfig config)
    {
        var sample = HudRuntimeProfile.Begin(HudRuntimeProfile.Path.Snapshot);
        var result = Capture(player, config);
        sample.Complete();
        return result;
    }

    internal static BuffGroup[] Capture(Player player, BuffHudConfig config, Action<string> diagnostic = null)
    {
        EnsureContentIndex();
        var entries = new List<BuffEntry>();
        bool[] improveFlags = diagnostic == null ? null : ReadImproveGameFlags(player, diagnostic);
        var rules = new ManualRules(config);
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        var options = config.Options;
        if (diagnostic != null)
            for (int customId = 1; customId <= 3; customId++)
            {
                var list = config.CustomMembers(customId);
                if (list == null) continue;
                foreach (var definition in list)
                {
                    int type = definition?.Type ?? 0;
                    bool active = Valid(type) && Enumerable.Range(0, length).Any(slot =>
                        player.buffType[slot] == type && player.buffTime[slot] > 0);
                    diagnostic($"customGroup={customId} customDefinition={Safe(definition?.ToString())} type={type} resolved={Valid(type)} nativeSlotActive={active} enabled={(options.EnabledCustomMask & (1 << (customId - 1))) != 0} winner={CustomGroupPolicy.Selected(rules.CustomMask(type), options)} excluded={rules.Excluded.Contains(type)}");
                }
            }
        for (int slot = 0; slot < length; slot++)
        {
            int id = player.buffType[slot];
            if (id <= 0 || player.buffTime[slot] <= 0)
                continue;

            ModBuff modBuff = RegisteredModBuff(id);
            string owner = !Valid(id) ? null : id < BuffID.Count ? "Terraria" : modBuff?.Mod.Name;
            bool known = Valid(id) && owner != null && Main.debuff != null && id < Main.debuff.Length;
            bool nativeDebuff = Has(Main.debuff, id);
            if (options.Enabled && known && !nativeDebuff && StatusBuffRegistry.TryPlacement(id, out var placement, out string statusName))
            {
                entries.Add(new BuffEntry(slot, id, owner, BuffKind.Unknown, StatusBuff: true, Placement: placement, StatusName: statusName));
                diagnostic?.Invoke($"slot={slot} id={id} key={StableKey(id)} owner={Safe(owner)} kind=Status reason=registered-status-provider");
                continue;
            }
            bool noTime = Has(Main.buffNoTimeDisplay, id);
            bool noSave = Has(Main.buffNoSave, id);
            bool pet = Has(Main.vanityPet, id);
            bool light = Has(Main.lightPet, id);
            bool registryMount = RegistryMount(id);
            bool vanillaSummon = VanillaSummons.Contains(id) && !pet && !light;
            bool calamitySummon = calamitySummons.Contains(id);
            bool linked = summonItems.TryGetValue(id, out var candidates);
            // Declared buff/item/projectile relation plus a current owned
            // count. A static minion template alone is not sufficient.
            bool ownedLink = linked && AnyOwned(candidates, player.ownedProjectileCounts);
            var (manualCount, manualKind) = rules.Category(id);
            BuffKind? reviewed = Reviewed(id);
            var decision = BuffClassification.Decide(new BuffEvidence(known, id == BuffID.MonsterBanner,
                nativeDebuff, vanillaSummon || calamitySummon || ownedLink,
                pet, light, registryMount, manualCount, manualKind, reviewed));
            bool invalidEquipment = rules.HasEquipment(id) &&
                (decision.Mark == RuleMark.Rejected || decision.Kind is not (BuffKind.Armor or BuffKind.Accessory));
            int customMask = known ? rules.CustomMask(id) : 0;
            int customWinner = CustomGroupPolicy.Selected(customMask, options);
            bool excluded = rules.Excluded.Contains(id);
            var mark = invalidEquipment ? decision.Mark | RuleMark.Rejected : decision.Mark;
            if (config.Enabled && excluded && customWinner == 0)
                mark |= RuleMark.Corrected;
            var problems = config.Enabled ? BuffClassification.Problems(decision, invalidEquipment, false) : RuleProblem.None;
            var entry = new BuffEntry(slot, id, owner ?? "", decision.Kind, excluded,
                invalidEquipment, mark, customMask, problems, decision.Mark == RuleMark.Corrected);
            entries.Add(entry);

            if (diagnostic != null)
            {
                // Report the same effective entry as Build; avoid resolving
                // it twice in the ordinary per-frame capture path.
                entry = RulePresentation.ResolveEntry(entry, options);
                string name = known ? Lang.GetBuffName(id) : "";
                diagnostic($"slot={slot} id={id} key={StableKey(id)} name=\"{Safe(name)}\" " +
                    $"owner={Safe(owner)} nativeClass={NativeClass(id)} debuff={nativeDebuff} noTime={noTime} noSave={noSave} pet={pet} lightPet={light} " +
                    $"mountRegistry={registryMount} vanillaSummon={vanillaSummon} calamityBase={calamitySummon} " +
                    $"itemLink={linked} ownedLink={ownedLink} " +
                    $"ownerVersion={modBuff?.Mod.Version} clr={modBuff?.GetType().FullName} " +
                    $"improveInfinite={(improveFlags == null ? "unknown" : Has(improveFlags, id).ToString())} " +
                    $"reviewedDisplay={reviewed} manualCount={manualCount} excluded={rules.Excluded.Contains(id)} invalidEquipmentRule={invalidEquipment} ruleMark={entry.Mark} problems={entry.Problems} categoryResolved={entry.ManualCategoryResolved} placementMasked={RulePresentation.PlacementMasked(entry, options)} customMask={customMask} customWinner={customWinner} enabledCustomMask={options.EnabledCustomMask} " +
                    $"kind={decision.Kind} reason={decision.Reason} ticks={player.buffTime[slot]}");
            }
        }

        if (diagnostic != null && improveFlags != null)
        {
            var active = entries.Select(entry => entry.Type).ToHashSet();
            // Do not create synthetic entries for provider-only states.
            int limit = Math.Min(improveFlags.Length, BuffLoader.BuffCount);
            for (int id = 1; id < limit; id++)
                if (improveFlags[id] && !active.Contains(id))
                    diagnostic($"provider=ImproveGame key={StableKey(id)} nativeSlot=absent");
        }
        var groups = BuffGrouping.BuildOrdered(entries, options);
        for (int i = 0; i < groups.Length; i++)
            if (groups[i].Key.Kind == GroupKind.Custom)
            {
                int customId = groups[i].Key.Type;
                int icon = config.CustomIcon(customId)?.Type ?? 0;
                if (!Valid(icon)) icon = 0; // Empty/invalid definition selects the shared native default.
                groups[i] = groups[i] with { CustomName = config.CustomName(customId) ?? "", CustomIcon = icon,
                    CustomColorHex = config.CustomColorHex(customId) };
            }
        if (diagnostic != null)
            foreach (var group in groups)
                diagnostic($"group={group.Key.Kind} owner={group.Key.Owner} customId={(group.Key.Kind == GroupKind.Custom ? group.Key.Type : 0)} anchor={group.Anchor} " +
                    $"count={group.Children.Length} mark={group.Mark} problems={group.Problems} members={string.Join(",", group.Children.Select(e => StableKey(e.Type)))}");
        return groups;
    }
}
