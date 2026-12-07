using System;
using System.Globalization;
using System.Collections.Generic;
using SummonBuffManager.Common.Minions;
using Terraria;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;
using SummonBuffManager.Common;

namespace SummonBuffManager.Common.Hud;

// Data-only API: no hard dependency on LMC and no live state references.
// Native counters are observational; they do not imply a per-summon maximum.
internal static class BuffStatistics
{
    internal static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal static bool TryLocalPlayer(out Player player)
    {
        player = null;
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers)
            return false;
        player = Main.LocalPlayer;
        return player != null && player.active && player.whoAmI == Main.myPlayer;
    }

    internal static int ActiveBuffSlots(Player player)
    {
        int active = 0;
        for (int i = 0; i < player.buffType.Length; i++)
            if (player.buffType[i] > 0 && player.buffType[i] < BuffLoader.BuffCount) active++;
        return active;
    }

    private static string TargetSummary(RemovalPreviewSnapshot preview)
    {
        var targets = (object[][])preview.CopyApi()[7];
        if (targets.Length == 0) return L("StatisticsUnmapped");
        // Sorted IDs are not a victim order; labels name up to two mapped Buffs.
        var names = new List<string>(2);
        for (int i = 0; i < Math.Min(2, targets.Length); i++)
        {
            int buffId = (int)targets[i][0];
            string name = Lang.GetBuffName(buffId);
            names.Add(StatisticsWindowPolicy.PlainName(name, buffId));
        }
        string result = string.Join(" / ", names);
        if (targets.Length > 2)
            result += " " + Language.GetTextValue("Mods.SummonBuffManager.Hud.StatisticsMoreTargets", targets.Length - 2);
        if (preview.Unmapped > 0) result += " / " + L("StatisticsUnmapped");
        return result;
    }

    internal static string[][] GetRows()
    {
        if (!TryLocalPlayer(out Player player)) return Array.Empty<string[]>();
        int active = ActiveBuffSlots(player);
        var culture = CultureInfo.CurrentCulture;
        var rows = new List<string[]>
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
        var priority = ModContent.GetInstance<MinionPrioritySystem>();
        var settings = ModContent.GetInstance<MinionPriorityConfig>();
        var preview = priority.CurrentRemovalPreview(player);
        string Flag(bool value) => L(value ? "StatisticsEnabled" : "StatisticsDisabled");
        string unavailable = L("StatisticsUnavailable");
        string Number(double value) => double.IsFinite(value) && value >= 0 ? value.ToString("0.######", culture) : unavailable;
        void Add(string id, string section, string key, string value) =>
            rows.Add(new[] { id, L(section), L(key), value, L(key + "Tip") });
        // Preserve the six legacy rows, IDs and relative order exactly.
        // New Buff row belongs with the Buff section, before Summons.
        rows.Insert(4, new[] { "Buffs.Free", L("StatisticsBuffs"), L("StatisticsBuffFree"),
            Math.Max(0, Player.MaxBuffs - active).ToString(culture), L("StatisticsBuffFreeTip") });
        Add("Summons.Free", "StatisticsSummons", "StatisticsSummonFree",
            Number(StatisticsWindowPolicy.FreeSlots(player.slotsMinions, player.maxMinions)));
        Add("Summons.Utilization", "StatisticsSummons", "StatisticsUtilization",
            StatisticsWindowPolicy.Utilization(player.slotsMinions, player.maxMinions) is double percent
                ? percent.ToString("0.#", culture) + "%" : unavailable);
        Add("Priority.Enabled", "StatisticsPriority", "StatisticsPriorityEnabled", Flag(priority.PriorityEffective(player)));
        Add("Priority.Mode", "StatisticsPriority", "StatisticsRemovalMode", settings.RemovalMode switch
        {
            MinionRemovalMode.SmartFILO => "SM FILO",
            MinionRemovalMode.SmartFIFO => "SM FIFO",
            _ => settings.RemovalMode.ToString()
        });
        Add("Priority.Staff", "StatisticsPriority", "StatisticsStaff", Flag(priority.StaffEffective(player)));
        Add("Priority.Capacity", "StatisticsPriority", "StatisticsCapacityDrop", Flag(priority.CapacityEffective(player)));
        Add("Priority.Targets", "StatisticsPriority", "StatisticsTargets",
            preview == null ? unavailable : TargetSummary(preview));
        Add("Priority.Prediction", "StatisticsPriority", "StatisticsPrediction",
            preview == null ? unavailable : L(preview.Reference ? "StatisticsReference" : "StatisticsActualPrediction"));
        return rows.ToArray();
    }
}
