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
        int stepX, int stepY)
    {
        string text = SummonCountPolicy.DisplayLabel(raw);
        if (text.Length == 0) return;
        DrawCaption(batch, text, cell, color, stepX, stepY);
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
        DrawCaption(batch, text, cell, Color.White, pitch, height);
    }

    // The native resource-pack font already supplies its own edge. Keep spaces
    // in the advance width, but skip their empty glyphs when measuring ink.
    internal static void DrawCaption(SpriteBatch batch, string text, Rectangle cell, Color color,
        int pitch, int stepY, float depth = 0f)
    {
        if (string.IsNullOrEmpty(text)) return;
        var font = FontAssets.ItemStack.Value;
        float width = font.MeasureString(text).X;
        int top = int.MaxValue, bottom = int.MinValue;
        foreach (char ch in text)
        {
            if (char.IsWhiteSpace(ch) || !font.SpriteCharacters.TryGetValue(ch, out var glyph)) continue;
            top = Math.Min(top, glyph.Padding.Y);
            bottom = Math.Max(bottom, glyph.Padding.Y + glyph.Glyph.Height);
        }
        if (bottom <= top) { top = 0; bottom = font.LineSpacing; }
        int strip = stepY - cell.Height;
        float scale = NativeHudLayoutPlanner.CaptionScale(pitch, strip, width, bottom - top);
        if (scale <= 0f) return;
        var position = new Vector2(MathF.Round(cell.Center.X - width * scale / 2f),
            cell.Bottom + NativeHudLayoutPlanner.CaptionOffset(strip, top, bottom, scale));
        batch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, depth);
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
            var font = group.IsSummon ? FontAssets.ItemStack.Value : FontAssets.MouseText.Value;
            var measured = font.MeasureString(countText);
            float countScale = Math.Min(group.IsSummon ? NativeHudLayoutPlanner.NativeLabelScale : .85f, Math.Min((bounds.Width - 6) / Math.Max(1f, measured.X),
                (bounds.Height - 6) / Math.Max(1f, measured.Y)));
            if (countScale > 0f)
            {
                var position = new Vector2(bounds.X + 3, bounds.Y + 3);
                if (!group.IsSummon)
                    batch.DrawString(font, countText, position + Vector2.One, Color.Black * .8f,
                        0f, Vector2.Zero, countScale, SpriteEffects.None, 0f);
                batch.DrawString(font, countText, position, count,
                    0f, Vector2.Zero, countScale, SpriteEffects.None, 0f);
            }
            if (group.IsSummon && !string.IsNullOrEmpty(summonSlots))
            {
                DrawCaption(batch, summonSlots, bounds, count, stepX, stepY);
            }
        }
        if (showBadges)
            DrawMarks(batch, bounds, mark, Math.Min(1f, opacity * 1.2f));
    }
}
