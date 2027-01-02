using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SummonBuffManager.Common.Minions;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// A separate passive semantic mark: never feeds RuleMark, cancellation or
// counter tint. All rendering surfaces consume the same cached prediction.
internal static class RemovalPreviewPresentation
{
    private static readonly Color Outline = new(12, 18, 29);
    private static readonly Color Fill = new(102, 107, 115);
    private static readonly Color Cross = new(255, 110, 110);
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);
    internal static string Heading => "［" + L("RemovalPreviewHeading") + "］";

    internal static RemovalPreviewSnapshot Current(Player player) =>
        ModContent.GetInstance<MinionPrioritySystem>().CurrentRemovalPreview(player);

    internal static bool ShowMember(BuffHudConfig config, BuffEntry entry, RemovalPreviewSnapshot snapshot) =>
        entry.SentryBody
            ? config.ShowSentryRemovalBadges && ModContent.GetInstance<SentryPrioritySystem>().Current(Main.LocalPlayer)?.TryFreed(entry.Type, out _) == true
            : config.ShowSummonRemovalBadges && !entry.StatusBuff && snapshot != null && snapshot.TryFreed(entry.Type, out _);

    internal static bool ShowOuter(BuffHudConfig config, BuffGroup group, RemovalPreviewSnapshot snapshot)
    {
        if (group.IsSummon && config.ShowSentryGroupRemovalBadges)
        {
            var sentry = ModContent.GetInstance<SentryPrioritySystem>().Current(Main.LocalPlayer);
            if (ShowGroupPreview(config, sentry, sentry: true) && TryGroupSlots(group, sentry, out _)) return true;
        }
        if (snapshot == null || group.Key.Kind == GroupKind.Status) return false;
        if (group.Key.Kind == GroupKind.Individual)
            return group.Children.Length == 1 && ShowMember(config, group.Children[0], snapshot);
        if (!ShowGroupPreview(config, snapshot)) return false;
        foreach (var member in group.Children)
            if (!member.StatusBuff && snapshot.TryFreed(member.Type, out _)) return true;
        return false;
    }

    // The hypothetical one-slot preview belongs to individual summons.
    // A group uses its own capacity and policy on every rendering surface.
    internal static bool ShowGroupPreview(BuffHudConfig config, RemovalPreviewSnapshot snapshot, bool sentry = false) =>
        snapshot is { FullCapacity: true } && (sentry ? config.ShowSentryGroupRemovalBadges : config.ShowGroupRemovalBadges);

    // Tooltip only; distinct native Buff identity avoids duplicate slot totals.
    internal static bool TryGroupSlots(BuffGroup group, RemovalPreviewSnapshot snapshot, out double total)
    {
        total = 0;
        if (snapshot == null || group.Key.Kind == GroupKind.Status) return false;
        var seen = new HashSet<int>();
        foreach (var member in group.Children)
            if (!member.StatusBuff && snapshot.TryFreed(member.Type, out double freed) && seen.Add(member.Type))
                total += freed;
        return total > 0;
    }

    internal static string AppendHeading(string previous, bool predicted) => !predicted ? previous :
        (string.IsNullOrEmpty(previous) ? "" : previous + "\n") + "[c/FF6E6E:" + Heading + "]";

    internal static string Body(RemovalPreviewSnapshot snapshot, double freed, bool group, bool sentry = false)
    {
        string mode = snapshot.Mode switch
        {
            MinionRemovalMode.SmartFILO => "SM FILO",
            MinionRemovalMode.SmartFIFO => "SM FIFO",
            _ => snapshot.Mode.ToString()
        };
        string text = L(sentry ? group ? "SentryPreviewGroupBody" : "SentryPreviewBody" : group ? "RemovalPreviewGroupBody" : "RemovalPreviewBody") + "\n" +
            Language.GetTextValue("Mods.SummonBuffManager.Hud.RemovalPreviewMode", mode) + "\n" +
            Language.GetTextValue("Mods.SummonBuffManager.Hud.RemovalPreviewFreed", freed.ToString("0.######"));
        return snapshot.Reference ? text + "\n" + L("RemovalPreviewReference") : text;
    }

    internal static void Draw(SpriteBatch batch, Rectangle cell, float opacity)
    {
        float alpha = Math.Min(1f, opacity * 1.2f);
        var bounds = new Rectangle(cell.X, cell.Bottom - 14, 14, 14);
        DrawAt(batch, bounds, alpha);
    }

    private static void DrawAt(SpriteBatch batch, Rectangle bounds, float alpha)
    {
        RuleBadge.DrawFrame(batch, bounds, Fill, alpha);
        var pixel = TextureAssets.MagicPixel.Value;
        // Smaller centered six-pixel cross; preserve two-pixel stroke and dark outline.
        for (int i = 0; i < 5; i++)
        {
            batch.Draw(pixel, new Rectangle(bounds.X + 3 + i, bounds.Y + 3 + i, 4, 4), Outline * alpha);
            batch.Draw(pixel, new Rectangle(bounds.X + 7 - i, bounds.Y + 3 + i, 4, 4), Outline * alpha);
        }
        for (int i = 0; i < 5; i++)
        {
            batch.Draw(pixel, new Rectangle(bounds.X + 4 + i, bounds.Y + 4 + i, 2, 2), Cross * alpha);
            batch.Draw(pixel, new Rectangle(bounds.X + 8 - i, bounds.Y + 4 + i, 2, 2), Cross * alpha);
        }
    }

    // Read-only staging list, dynamic without rebuilding rows each refresh.
    internal sealed class ListBadge : UIElement
    {
        private readonly int buffId;
        private readonly bool inner;
        private readonly BuffGroup group;
        internal ListBadge(int buffId, bool inner, BuffGroup group) { this.buffId = buffId; this.inner = inner; this.group = group; }
        protected override void DrawSelf(SpriteBatch batch)
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            var snapshot = Current(Main.LocalPlayer);
            bool show = inner && buffId < 0
                ? config.ShowSentryRemovalBadges && ModContent.GetInstance<SentryPrioritySystem>().Current(Main.LocalPlayer)?.TryFreed(buffId, out _) == true
                : inner ? config.ShowSummonRemovalBadges && snapshot != null && snapshot.TryFreed(buffId, out _) :
                group != null && ShowOuter(config, group, snapshot);
            if (show)
            {
                float opacity = Math.Clamp(group != null && group.Key.Kind != GroupKind.Individual ?
                    config.GroupOpacity : config.IndividualOpacity, 10, 100) / 100f;
                DrawAt(batch, GetDimensions().ToRectangle(), Math.Min(1f, opacity * 1.2f));
            }
        }
    }
}
