using System;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Read the live slot even when membership and row geometry are cached.
// Only the localized short string is reused, never a visibility decision.
internal static class BuffDuration
{
    private static (int Seconds, string Text)[] labels = Array.Empty<(int, string)>();
    private static GameCulture culture;

    internal static void Clear()
    {
        labels = Array.Empty<(int, string)>();
        culture = null;
    }

    private static bool Timed(BuffEntry entry) =>
        !entry.StatusBuff && entry.Type > 0 && entry.Type < BuffLoader.BuffCount &&
        entry.Type < Main.buffNoTimeDisplay.Length && !Main.buffNoTimeDisplay[entry.Type];

    // Reserve the second line for timed summons throughout their lifetime.
    // Crossing the final two ticks must not move the next row under the mouse.
    internal static int RowStep(BuffEntry[] members, bool summon, int minimum)
    {
        int step = minimum;
        foreach (var entry in members)
        {
            if (entry.SentryBody) return GroupManagementLayout.RowHeight + GroupManagementLayout.TimerHeight;
            if (!Timed(entry)) continue;
            if (summon || entry.Kind == BuffKind.Summon)
                return GroupManagementLayout.RowHeight + GroupManagementLayout.TimerHeight;
            step = GroupManagementLayout.RowHeight;
        }
        return step;
    }

    internal static bool TryRead(Player player, BuffEntry entry, out int ticks)
    {
        ticks = 0;
        return player == Main.LocalPlayer && Timed(entry) &&
            OwnStatusPolicy.LiveSlot(player.buffType, player.buffTime, entry.Type, entry.Slot) &&
            Main.TryGetBuffTime(entry.Slot, out ticks) && ticks > 2;
    }

    internal static string Label(Player player, BuffEntry entry)
    {
        if (entry.SentryBody) return SentryRoster.Duration(entry.Type, true);
        if (!TryRead(player, entry, out int ticks)) return null;
        int seconds = ticks / 60;
        if (culture != Language.ActiveCulture || labels.Length != player.buffType.Length)
        {
            culture = Language.ActiveCulture;
            labels = new (int, string)[player.buffType.Length];
        }
        ref var cached = ref labels[entry.Slot];
        if (cached.Text == null || cached.Seconds != seconds)
            cached = (seconds, Lang.LocalizedDuration(TimeSpan.FromSeconds(seconds), true, false));
        return cached.Text;
    }
}
