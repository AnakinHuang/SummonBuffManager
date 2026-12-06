using System;
using System.Globalization;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using SummonBuffManager.Common;

namespace SummonBuffManager.Common.Hud;

// Data-only API: no hard dependency on LMC and no live state references.
// Native counters are observational; they do not imply a per-summon maximum.
internal static class BuffStatistics
{
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal static string[][] GetRows()
    {
        if (Main.dedServ || Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers)
            return Array.Empty<string[]>();
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return Array.Empty<string[]>();
        int active = 0;
        for (int i = 0; i < player.buffType.Length; i++)
            if (player.buffType[i] > 0 && player.buffType[i] < BuffLoader.BuffCount) active++;
        var culture = CultureInfo.CurrentCulture;
        return new[]
        {
            new[] { "Buffs.Requested", L("StatisticsBuffs"), L("StatisticsRequested"),
                SummonBuffManager.RequestedCapacity.ToString(culture), L("StatisticsRequestedTip") },
            new[] { "Buffs.Actual", L("StatisticsBuffs"), L("StatisticsActual"),
                Player.MaxBuffs.ToString(culture), L("StatisticsActualTip") },
            new[] { "Buffs.Mode", L("StatisticsBuffs"), L("StatisticsMode"),
                Language.GetTextValue("Mods.SummonBuffManager.Diagnostics." +
                    (ModContent.GetInstance<BuffCapacityConfig>().ExactCapacity ? "Exact" : "Native")), L("StatisticsModeTip") },
            new[] { "Buffs.Capacity", L("StatisticsBuffs"), L("StatisticsCapacity"),
                active.ToString(culture) + " / " + Player.MaxBuffs.ToString(culture), L("StatisticsCapacityTip") },
            new[] { "Summons.Slots", L("StatisticsSummons"), L("StatisticsSlots"),
                player.slotsMinions.ToString("0.##", culture) + " / " + player.maxMinions.ToString(culture), L("StatisticsSlotsTip") },
            new[] { "Summons.Count", L("StatisticsSummons"), L("StatisticsCount"),
                player.numMinions.ToString(culture), L("StatisticsCountTip") }
        };
    }
}
