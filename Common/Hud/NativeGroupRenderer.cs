using System;
using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Reusable pixel renderer; no native slot writes, input dispatch or hooks.
internal static class NativeGroupRenderer
{
    internal const int IconSize = 32;
    internal const int StepX = 38;
    internal const int StepY = 50;
    private static readonly Color Gold = new(227, 201, 137);

    internal static void DrawIcon(SpriteBatch batch, int type, Rectangle bounds, float opacity)
    {
        if (type < 0)
        {
            SentryRoster.Icon(type).Draw(batch, bounds, Color.White * opacity);
            return;
        }
        if (type <= 0 || type >= BuffLoader.BuffCount || type >= TextureAssets.Buff.Length ||
            TextureAssets.Buff[type] == null)
            return;
        var texture = TextureAssets.Buff[type].Value;
        if (texture == null || texture.IsDisposed) return;
        RoundedIcon.DrawFit(batch, texture, bounds, Color.White * opacity);
    }

    private static UIPanel panelSkin;
    internal static void ClearPanel()
    {
        panelSkin = null;
        BuffDuration.Clear();
    }

    internal static void DrawPanel(SpriteBatch batch, Rectangle bounds, float opacity)
    {
        // Native rounded UIPanel nine-slice, same skin as MSL/LMC.
        // Passive, no UI parent or new input target; reuse one element.
        panelSkin ??= new UIPanel { IgnoresMouseInteraction = true };
        panelSkin.SetPadding(0);
        panelSkin.Left.Set(bounds.X, 0);
        panelSkin.Top.Set(bounds.Y, 0);
        panelSkin.Width.Set(bounds.Width, 0);
        panelSkin.Height.Set(bounds.Height, 0);
        panelSkin.BackgroundColor = new Color(23, 34, 56) * opacity;
        panelSkin.BorderColor = Gold * opacity;
        panelSkin.Recalculate();
        panelSkin.Draw(batch);
    }

    internal static void DrawMarks(SpriteBatch batch, Rectangle bounds, RuleMark mark, float opacity = 1f)
    {
        bool red = (mark & RuleMark.Rejected) != 0;
        bool orange = (mark & RuleMark.Corrected) != 0;
        int x = bounds.Right - 14;
        if (red)
            RuleBadge.DrawAt(batch, new Rectangle(x, bounds.Y, 14, 14), RuleMark.Rejected, opacity);
        if (orange)
            RuleBadge.DrawAt(batch, new Rectangle(x, bounds.Y + (red ? 16 : 0), 14, 14), RuleMark.Corrected, opacity);
    }

    internal static void DrawSummonCounter(SpriteBatch batch, string raw, Rectangle cell, Color color,
        float maximumScale, int stepX, int stepY, float shadowOpacity = 0.8f)
    {
        string text = SummonCountPolicy.DisplayLabel(raw);
        if (text.Length == 0) return;
        DrawSmallCounter(batch, text, cell, color, maximumScale, stepX, stepY, shadowOpacity);
    }

    internal static void DrawDuration(SpriteBatch batch, BuffEntry entry, Rectangle cell,
        bool hasCounter, int pitch, int height)
    {
        string text = BuffDuration.Label(Main.LocalPlayer, entry);
        if (string.IsNullOrEmpty(text)) return;
        if (hasCounter)
        {
            // Start the timer below the entire counter strip, including its shadow.
            int offset = GroupManagementLayout.TimerOffset(height);
            cell.Y += offset;
            height -= offset;
        }
        DrawSmallCounter(batch, text, cell, Color.White, 0.8f, pitch, height, 0.65f);
    }

    // Both captions fit their own strip below the unchanged icon hitbox.
    internal static void DrawSmallCounter(SpriteBatch batch, string text, Rectangle cell, Color color,
        float maximumScale, int stepX, int stepY, float shadowOpacity = 0.8f)
    {
        var font = FontAssets.MouseText.Value;
        Vector2 measured = font.MeasureString(text);
        float size = Math.Min(maximumScale, Math.Min((stepX - 2) / Math.Max(1f, measured.X),
            (stepY - cell.Height - 2) / Math.Max(1f, measured.Y)));
        if (size <= 0f) return;
        var position = new Vector2(MathF.Round(cell.Center.X - measured.X * size / 2f), cell.Bottom + 1);
        batch.DrawString(font, text, position + Vector2.One, Color.Black * shadowOpacity,
            0f, Vector2.Zero, size, SpriteEffects.None, 0f);
        batch.DrawString(font, text, position, color, 0f, Vector2.Zero, size, SpriteEffects.None, 0f);
    }

    // Only the outer HUD ratio uses the narrow strip under a collection.
    // Roster members and timers keep their own independent layout.
    private static void DrawSlotRatio(SpriteBatch batch, string text, Rectangle cell, Color color,
        int stepX, int stepY)
    {
        var font = FontAssets.MouseText.Value;
        int top = int.MaxValue, bottom = int.MinValue;
        // Use the same baseline across both icons and changing slot counts.
        foreach (char ch in "0123456789/.,")
        {
            if (!font.SpriteCharacters.TryGetValue(ch, out var glyph)) continue;
            top = Math.Min(top, glyph.Padding.Y);
            bottom = Math.Max(bottom, glyph.Padding.Y + glyph.Glyph.Height);
        }
        if (bottom <= top)
        {
            DrawSmallCounter(batch, text, cell, color, 0.8f, stepX, stepY);
            return;
        }
        float width = font.MeasureString(text).X;
        int strip = stepY - cell.Height;
        var (sx, sy) = NativeHudLayoutPlanner.RatioScale(stepX, strip, width, bottom - top);
        if (sx <= 0f || sy <= 0f) return;
        var scale = new Vector2(sx, sy);
        var position = new Vector2(MathF.Round(cell.Center.X - width * sx / 2f),
            cell.Bottom + MathF.Round((strip - (bottom - top) * sy) / 2f) - top * sy);
        Color edge = Color.Black * 0.85f;
        void Paint(Vector2 at, Color tint) =>
            batch.DrawString(font, text, at, tint, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        Paint(position - Vector2.UnitX, edge);
        Paint(position + Vector2.UnitX, edge);
        Paint(position - Vector2.UnitY, edge);
        Paint(position + Vector2.UnitY, edge);
        Paint(position, color);
    }

    private static Rectangle Inset(Rectangle r, int pixels) =>
        new(r.X + pixels, r.Y + pixels, r.Width - 2 * pixels, r.Height - 2 * pixels);

    internal static void DrawGroup(SpriteBatch batch, BuffGroup group, Rectangle bounds, float opacity, bool showBadges, string summonSlots = null, bool colorCounters = true, int stepX = StepX, int stepY = StepY)
    {
        bool individual = group.Key.Kind == GroupKind.Individual;
        var mark = RulePresentation.NormalizeMark(group.Mark, group.Problems);
        if (GroupIcons.TryResolve(group, out var icon))
            GroupIcons.Draw(batch, icon, bounds, opacity, !individual, 3);
        if (!individual)
        {
            // Three one-pixel rings inside the original 32px icon/hitbox.
            // Black / collection gold / black, all linked to GroupOpacity.
            Color outline = Color.Black * opacity;
            int radius = RoundedIconGeometry.Radius(bounds.Width, bounds.Height);
            var pixel = TextureAssets.MagicPixel.Value;
            RoundedIcon.DrawRing(batch, pixel, bounds, radius, outline);
            RoundedIcon.DrawRing(batch, pixel, Inset(bounds, 1), radius - 1, Gold * opacity);
            RoundedIcon.DrawRing(batch, pixel, Inset(bounds, 2), radius - 2, outline);
            // A status cell shares the frame, never the group count or occupancy.
            if (group.Key.Kind == GroupKind.Status) return;
            Color count = !colorCounters ? Color.White : (mark & RuleMark.Rejected) != 0 || group.IsDebuff ? new Color(255, 150, 150) :
                (mark & RuleMark.Corrected) != 0 ? SummonBuffManager.Accent : Color.White;
            string countText = group.Children.Length.ToString();
            var font = FontAssets.MouseText.Value;
            var measured = font.MeasureString(countText);
            float countScale = Math.Min(.85f, Math.Min((bounds.Width - 6) / Math.Max(1f, measured.X),
                (bounds.Height - 6) / Math.Max(1f, measured.Y)));
            if (countScale > 0f)
            {
                var position = new Vector2(bounds.X + 3, bounds.Y + 3);
                batch.DrawString(font, countText, position + Vector2.One, Color.Black * .8f,
                    0f, Vector2.Zero, countScale, SpriteEffects.None, 0f);
                batch.DrawString(font, countText, position, count,
                    0f, Vector2.Zero, countScale, SpriteEffects.None, 0f);
            }
            if (group.IsSummon && !string.IsNullOrEmpty(summonSlots))
            {
                DrawSlotRatio(batch, summonSlots, bounds, count, stepX, stepY);
            }
        }
        if (showBadges)
            DrawMarks(batch, bounds, mark, Math.Min(1f, opacity * 1.2f));
    }
}
