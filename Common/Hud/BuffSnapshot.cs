using System;
using System.Collections.Generic;
using System.Linq;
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
    private static readonly HashSet<string> StarsIdentity = new(StringComparer.Ordinal)
    {
        "StarsAbove.Buffs.AsphodeneBlessing",
        "StarsAbove.Buffs.EridaniBlessing"
    };
    private static readonly HashSet<string> CalamityPositive = new(StringComparer.Ordinal)
    {
        "CalamityMod.Buffs.StatBuffs.RageMode",
        "CalamityMod.Buffs.StatBuffs.AdrenalineMode"
    };
    private static HashSet<int> registeredMounts, calamitySummons;
    private static Dictionary<int, BuffKind> reviewedDisplay;
    private static Dictionary<int, HashSet<int>> summonItems;

    private static bool Valid(int id) => id > 0 && id < BuffLoader.BuffCount;
    private static bool Has(bool[] flags, int id) => flags != null && id >= 0 && id < flags.Length && flags[id];

    internal static void ClearContentIndex()
    {
        registeredMounts = calamitySummons = null;
        summonItems = null;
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
            if (buff.Mod.Name == "StarsAbove")
            {
                if (StarsSummons.Contains(identity)) reviewed[buff.Type] = BuffKind.Summon;
                else if (StarsIdentity.Contains(identity)) reviewed[buff.Type] = BuffKind.Unknown;
                continue;
            }
            if (buff.Mod.Name != "CalamityMod") continue;
            if (CalamityArmor.Contains(identity)) reviewed[buff.Type] = BuffKind.Armor;
            else if (CalamityAccessories.Contains(identity)) reviewed[buff.Type] = BuffKind.Accessory;
            else if (CalamityPlaceables.Contains(identity)) reviewed[buff.Type] = BuffKind.Placeable;
            else if (CalamityPositive.Contains(identity)) reviewed[buff.Type] = BuffKind.Ordinary;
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
        calamitySummons = calamity;
        registeredMounts = mounts;
    }

    private static HashSet<int> Resolve(List<BuffDefinition> list)
    {
        var result = new HashSet<int>();
        if (list != null)
            foreach (BuffDefinition definition in list)
                if (definition != null && Valid(definition.Type))
                    result.Add(definition.Type);
        return result;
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

    internal static BuffGroup[] Capture(Player player, BuffHudConfig config, Action<string> diagnostic = null)
    {
        EnsureContentIndex();
        var entries = new List<BuffEntry>();
        bool[] improveFlags = diagnostic == null ? null : ReadImproveGameFlags(player, diagnostic);
        var excluded = Resolve(config.ExcludedBuffs);
        var summon = Resolve(config.SummonBuffs);
        var equipment = Resolve(config.EquipmentBuffs);
        var mounts = Resolve(config.MountBuffs);
        var positive = Resolve(config.PositiveBuffs);
        var armor = Resolve(config.ArmorBuffs);
        var accessories = Resolve(config.AccessoryBuffs);
        var placeables = Resolve(config.PlaceableBuffs);
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int slot = 0; slot < length; slot++)
        {
            int id = player.buffType[slot];
            if (id <= 0 || player.buffTime[slot] <= 0)
                continue;

            ModBuff modBuff = RegisteredModBuff(id);
            string owner = !Valid(id) ? null : id < BuffID.Count ? "Terraria" : modBuff?.Mod.Name;
            bool known = Valid(id) && owner != null && Main.debuff != null && id < Main.debuff.Length;
            bool nativeDebuff = Has(Main.debuff, id);
            bool noTime = Has(Main.buffNoTimeDisplay, id);
            bool noSave = Has(Main.buffNoSave, id);
            bool pet = Has(Main.vanityPet, id);
            bool light = Has(Main.lightPet, id);
            bool registryMount = registeredMounts.Contains(id) || (BuffID.Sets.BasicMountData != null &&
                id < BuffID.Sets.BasicMountData.Length && BuffID.Sets.BasicMountData[id] != null);
            bool vanillaSummon = VanillaSummons.Contains(id) && !pet && !light;
            bool calamitySummon = calamitySummons.Contains(id);
            bool linked = summonItems.TryGetValue(id, out var candidates);
            // Declared buff/item/projectile relation plus a current owned
            // count. A static minion template alone is not sufficient.
            bool ownedLink = linked && candidates.Any(p => p >= 0 &&
                p < player.ownedProjectileCounts.Length && player.ownedProjectileCounts[p] > 0);
            bool manualPositive = positive.Contains(id), manualSummon = summon.Contains(id),
                manualEquipment = equipment.Contains(id), manualMount = mounts.Contains(id),
                manualArmor = armor.Contains(id), manualAccessory = accessories.Contains(id),
                manualPlaceable = placeables.Contains(id);
            int manualCount = (manualPositive ? 1 : 0) + (manualSummon ? 1 : 0) +
                (manualEquipment ? 1 : 0) + (manualMount ? 1 : 0) + (manualArmor ? 1 : 0) +
                (manualAccessory ? 1 : 0) + (manualPlaceable ? 1 : 0);
            BuffKind manualKind = manualPositive ? BuffKind.Ordinary : manualSummon ? BuffKind.Summon :
                manualEquipment ? BuffKind.Equipment : manualMount ? BuffKind.Mount :
                manualArmor ? BuffKind.Armor : manualAccessory ? BuffKind.Accessory : BuffKind.Placeable;
            BuffKind? reviewed = reviewedDisplay.TryGetValue(id, out var displayKind) ? displayKind : null;
            var decision = BuffClassification.Decide(new BuffEvidence(known, id == BuffID.MonsterBanner,
                nativeDebuff, vanillaSummon || calamitySummon || ownedLink,
                pet, light, registryMount, manualCount, manualKind, reviewed));
            entries.Add(new BuffEntry(slot, id, owner ?? "", decision.Kind, excluded.Contains(id)));

            if (diagnostic != null)
            {
                string name = known ? Lang.GetBuffName(id) : "";
                diagnostic($"slot={slot} id={id} key={StableKey(id)} name=\"{Safe(name)}\" " +
                    $"owner={Safe(owner)} nativeClass={NativeClass(id)} debuff={nativeDebuff} noTime={noTime} noSave={noSave} pet={pet} lightPet={light} " +
                    $"mountRegistry={registryMount} vanillaSummon={vanillaSummon} calamityBase={calamitySummon} " +
                    $"itemLink={linked} ownedLink={ownedLink} " +
                    $"ownerVersion={modBuff?.Mod.Version} clr={modBuff?.GetType().FullName} " +
                    $"improveInfinite={(improveFlags == null ? "unknown" : Has(improveFlags, id).ToString())} " +
                    $"reviewedDisplay={reviewed} manualCount={manualCount} excluded={excluded.Contains(id)} " +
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
        var groups = BuffGrouping.Build(entries, config.Options);
        if (diagnostic != null)
            foreach (var group in groups)
                diagnostic($"group={group.Key.Kind} owner={group.Key.Owner} anchor={group.Anchor} " +
                    $"count={group.Children.Length} members={string.Join(",", group.Children.Select(e => StableKey(e.Type)))}");
        return groups;
    }
}
