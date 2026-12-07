using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using SummonBuffManager.Common.Minions;

namespace SummonBuffManager.Common.Hud;

// Local read-only Mod.Call adapters. Never depend on HUD grouping, call
// foreign summon methods or run the removal planner on demand.
internal static class PublicSummonApi
{
    internal static object[] BuffCapacity()
    {
        if (!BuffStatistics.TryLocalPlayer(out var player)) return null;
        int used = BuffStatistics.ActiveBuffSlots(player);
        return new object[] { SummonBuffManager.RequestedCapacity, Player.MaxBuffs, used,
            Math.Max(0, Player.MaxBuffs - used), ModContent.GetInstance<BuffCapacityConfig>().ExactCapacity };
    }

    internal static object[] SlotUsage()
    {
        if (!BuffStatistics.TryLocalPlayer(out var player)) return null;
        return PublicApiPolicy.SlotUsage(player.slotsMinions, player.maxMinions, player.numMinions);
    }

    private static bool ValidActive(Player player, int buffId)
    {
        if (buffId <= 0 || buffId >= BuffLoader.BuffCount) return false;
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int i = 0; i < length; i++)
            if (player.buffType[i] == buffId && player.buffTime[i] > 0)
                return BuffSnapshot.HasSummonEvidence(player, buffId);
        return false;
    }

    private static object[] CountRow(Player player, int buffId, SummonRosterCounts.Counts counts)
    {
        var reading = SummonRosterCounts.Read(player, buffId, counts);
        return PublicApiPolicy.CountRow(buffId, reading.OccupiedSlots, reading.AdditionalUnits,
            reading.Partial, counts.BudgetReliable);
    }

    internal static object[] Count(int buffId)
    {
        if (!BuffStatistics.TryLocalPlayer(out var player) || !ValidActive(player, buffId)) return null;
        return CountRow(player, buffId, new SummonRosterCounts.Counts(player));
    }

    internal static object[][] Roster()
    {
        if (!BuffStatistics.TryLocalPlayer(out var player)) return Array.Empty<object[]>();
        var counts = new SummonRosterCounts.Counts(player);
        var ids = new SortedSet<int>();
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int i = 0; i < length; i++)
        {
            int id = player.buffType[i];
            if (player.buffTime[i] > 0 && id > 0 && id < BuffLoader.BuffCount &&
                BuffSnapshot.HasSummonEvidence(player, id)) ids.Add(id);
        }
        var result = new object[ids.Count][];
        int index = 0;
        foreach (int id in ids) result[index++] = CountRow(player, id, counts);
        return result;
    }

    internal static object[] RemovalPreview()
    {
        if (!BuffStatistics.TryLocalPlayer(out var player)) return null;
        return ModContent.GetInstance<MinionPrioritySystem>().CurrentRemovalPreview(player)?.CopyApi();
    }

    internal static string[] SurfaceIds() => new[] { "BuffHud", "GroupManagement", "StatusPanel", "Statistics" };

    internal static string HudState(string surfaceId)
    {
        if (surfaceId is not ("BuffHud" or "GroupManagement" or "StatusPanel" or "Statistics")) return null;
        if (!BuffStatistics.TryLocalPlayer(out _)) return "Unavailable";
        return surfaceId == "Statistics" ? ModContent.GetInstance<StatisticsWindowSystem>().PublicState :
            ModContent.GetInstance<BuffHudPreviewSystem>().PublicHudState(surfaceId);
    }
}
