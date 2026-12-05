using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common.Hud;

internal static class BuffSnapshot
{
    // Conservative named native identities. No localized-name guessing or
    // projectile/item static-default heuristics for arbitrary third-party buffs.
    private static readonly HashSet<string> VanillaSummons = new(StringComparer.Ordinal)
    {
        "Pygmies", "Ravens", "HornetMinion", "ImpMinion", "PirateMinion", "DeadlySphere",
        "FlinxMinion", "AbigailMinion", "EmpressBlade", "BabySlime", "SpiderMinion",
        "TwinEyesMinion", "UFOMinion", "StardustMinion", "StardustDragonMinion",
        "StormTiger", "Smolstar", "VampireFrog", "BabyBird", "SharknadoMinion"
    };
    private static readonly HashSet<string> VanillaEquipment = new(StringComparer.Ordinal)
    {
        "BeetleEndurance1", "BeetleEndurance2", "BeetleEndurance3",
        "BeetleMight1", "BeetleMight2", "BeetleMight3",
        "LeafCrystal", "ShadowDodge", "BrainOfConfusionBuff", "TitaniumStorm",
        "SolarShield1", "SolarShield2", "SolarShield3",
        "NebulaUpDmg1", "NebulaUpDmg2", "NebulaUpDmg3",
        "NebulaUpLife1", "NebulaUpLife2", "NebulaUpLife3",
        "NebulaUpMana1", "NebulaUpMana2", "NebulaUpMana3"
    };

    private static bool Has(bool[] flags, int id) => flags != null && id >= 0 && id < flags.Length && flags[id];

    private static HashSet<int> Resolve(List<BuffDefinition> list)
    {
        var result = new HashSet<int>();
        if (list != null)
            foreach (BuffDefinition definition in list)
                if (definition != null && definition.Type > 0 && definition.Type < BuffLoader.BuffCount)
                    result.Add(definition.Type);
        return result;
    }

    internal static BuffGroup[] Capture(Player player, BuffHudConfig config)
    {
        var entries = new List<BuffEntry>();
        var excluded = Resolve(config.ExcludedBuffs);
        var summon = Resolve(config.SummonBuffs);
        var equipment = Resolve(config.EquipmentBuffs);
        var mounts = Resolve(config.MountBuffs);
        var banners = Resolve(config.BannerBuffs);
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int slot = 0; slot < length; slot++)
        {
            int id = player.buffType[slot];
            if (id <= 0 || player.buffTime[slot] <= 0)
                continue;
            string owner = id < BuffID.Count ? "Terraria" : BuffLoader.GetBuff(id)?.Mod.Name;
            BuffKind kind = BuffKind.Unknown;
            if (id < BuffLoader.BuffCount && owner != null)
            {
                string name = id < BuffID.Count ? BuffID.Search.GetName(id) : "";
                bool banner = id == BuffID.MonsterBanner || banners.Contains(id);
                bool isSummon = summon.Contains(id) || VanillaSummons.Contains(name);
                bool isEquipment = equipment.Contains(id) || VanillaEquipment.Contains(name);
                bool pet = Has(Main.vanityPet, id);
                bool light = Has(Main.lightPet, id);
                bool mount = mounts.Contains(id) || (BuffID.Sets.BasicMountData != null &&
                    id < BuffID.Sets.BasicMountData.Length && BuffID.Sets.BasicMountData[id] != null);
                int matches = (banner ? 1 : 0) + (isSummon ? 1 : 0) + (isEquipment ? 1 : 0) +
                    (pet ? 1 : 0) + (light ? 1 : 0) + (mount ? 1 : 0);
                // MonsterBanner is a special native effect even if a native
                // metadata table also marks it as a debuff.
                if (id == BuffID.MonsterBanner)
                    kind = matches == 1 ? BuffKind.Banner : BuffKind.Unknown;
                else if (Has(Main.debuff, id))
                    kind = BuffKind.Debuff;
                else if (matches > 1)
                    kind = BuffKind.Unknown;
                else if (banner)
                    kind = BuffKind.Banner;
                else if (isSummon)
                    kind = BuffKind.Summon;
                else if (isEquipment)
                    kind = BuffKind.Equipment;
                else if (pet)
                    kind = BuffKind.Pet;
                else if (light)
                    kind = BuffKind.LightPet;
                else if (mount)
                    kind = BuffKind.Mount;
                else if (!Has(Main.buffNoTimeDisplay, id) && !Has(Main.buffNoSave, id))
                    kind = BuffKind.Ordinary;
            }
            entries.Add(new BuffEntry(slot, id, owner ?? "", kind, excluded.Contains(id)));
        }
        return BuffGrouping.Build(entries, config.Options);
    }
}
