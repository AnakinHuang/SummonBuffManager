using System;
using Microsoft.Xna.Framework;
using SummonBuffManager.Common.Minions;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Only presentation gets these rows. The native membership check, captured
// draw commands, V1 buff IDs and the player's buff arrays stay unchanged.
internal static class SentryRoster
{
    private static SentryPrioritySystem System => ModContent.GetInstance<SentryPrioritySystem>();
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);
    internal static bool Visible(BuffHudConfig config) =>
        config.Enabled && config.Options.Summon && System.Entries.Length > 0;

    internal static BuffGroup[] Present(BuffGroup[] groups, BuffHudConfig config)
    {
        if (!Visible(config)) return groups;
        var kind = config.Options.SplitSummons ? GroupKind.Sentries : GroupKind.Summon;
        var entries = System.Entries;
        int parent = Array.FindIndex(groups, g => g.Key.Kind == kind);
        if (parent >= 0)
        {
            var result = (BuffGroup[])groups.Clone();
            var group = groups[parent];
            result[parent] = group with { Children = MergeMembers(group.Children, entries) };
            return result;
        }
        var added = new BuffGroup(new GroupKey(kind, "", 0, -1), entries, int.MaxValue, false);
        return BuffGrouping.AddSentryCollection(groups, added, config.Options);
    }

    // The native plan still validates the positive Buff slot. Only the
    // displayed roster folds that row into the matching live sentry body.
    // Keep the negative projectile ID for the timer, preview and single
    // dismissal, and keep any rule warnings on the same member.
    private static BuffEntry[] MergeMembers(BuffEntry[] native, BuffEntry[] bodies)
    {
        int kept = native.Length;
        foreach (var member in native)
            if (FindBody(member, bodies) >= 0) kept--;

        var merged = new BuffEntry[kept + bodies.Length];
        bodies.CopyTo(merged, kept);
        if (kept == native.Length)
        {
            native.CopyTo(merged, 0);
            return merged;
        }

        int next = 0;
        foreach (var member in native)
        {
            int index = FindBody(member, bodies);
            if (index < 0)
            {
                merged[next++] = member;
                continue;
            }
            var body = merged[kept + index];
            merged[kept + index] = body with { Mark = body.Mark | member.Mark, Problems = body.Problems | member.Problems };
        }
        return merged;
    }

    private static int FindBody(BuffEntry member, BuffEntry[] bodies)
    {
        if (member.Kind != BuffKind.Sentry || member.Type <= 0 ||
            !BuffSnapshot.TrySentryBody(member.Type, out int projectile)) return -1;
        for (int i = 0; i < bodies.Length; i++)
            if (bodies[i].Type == -projectile) return i;
        return -1;
    }

    internal static string Ratio(Player player, GroupKind kind) =>
        SummonCountPolicy.SlotRatio(kind, player.slotsMinions, player.maxMinions, System.Used, player.maxTurrets);

    internal static string Footer(Player player, GroupKind kind)
    {
        string minions = "[c/E3C989:" + L("MinionSlots") + "] " + player.slotsMinions.ToString("0.##") + " / " + player.maxMinions;
        string sentries = "[c/E3C989:" + L("SentrySlots") + "] " + System.Used + " / " + player.maxTurrets;
        return kind == GroupKind.Minions ? minions : kind == GroupKind.Sentries ? sentries : minions + "\n" + sentries;
    }

    internal static string Name(int id) => Lang.GetProjectileName(-id).Value;

    internal static string Counter(Player player, int id)
    {
        int type = -id;
        int count = System.Count(type);
        int additional = Math.Max(0, player.maxTurrets - System.Used);
        if (BuffSnapshot.IsSingleSentry(type))
            additional = Math.Min(additional, Math.Max(0, 1 - count));
        return count + "/" + additional;
    }

    internal static string Duration(int id, bool compact)
    {
        int ticks = System.Remaining(-id);
        return ticks <= 2 ? null : Lang.LocalizedDuration(TimeSpan.FromSeconds(ticks / 60), compact, !compact);
    }

    internal static GroupIcons.Icon Icon(int id)
    {
        int type = -id;
        if (type <= 0 || type >= TextureAssets.Projectile.Length || type >= Main.projFrames.Length) return default;
        var asset = TextureAssets.Projectile[type];
        if (asset?.Value is not { IsDisposed: false } image) return default;
        int height = image.Height / Math.Max(1, Main.projFrames[type]);
        return new(asset, new Rectangle(0, 0, image.Width, height));
    }

    internal static bool Hover(Player player, BuffEntry entry, bool interactive)
    {
        var config = ModContent.GetInstance<BuffHudConfig>();
        string text = Name(entry.Type) + "\n" + Footer(player, GroupKind.Sentries);
        if (Duration(entry.Type, false) is string time)
            text += "\n[c/E3C989:" + L("NextSentryExpiry") + "] " + time;
        var prediction = System.Current(player);
        bool marked = config.ShowSentryRemovalBadges && prediction != null && prediction.TryFreed(entry.Type, out _);
        if (marked && prediction.TryFreed(entry.Type, out double amount))
            text += "\n" + RemovalPreviewPresentation.Body(prediction, amount, false, true);
        if (interactive && config.ShowUsageHints && System.CanDismiss(-entry.Type)) text += "\n" + L("SentryCancelHint");
        HudTooltipText.ShowWithHeadings(text, RemovalPreviewPresentation.AppendHeading("", marked),
            BuffHudPreviewState.OwnerLine(entry.Owner));
        return true;
    }
}
