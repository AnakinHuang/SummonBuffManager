using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
        if (type <= 0 || type >= BuffLoader.BuffCount || type >= TextureAssets.Buff.Length ||
            TextureAssets.Buff[type] == null)
            return;
        var texture = TextureAssets.Buff[type].Value;
        if (texture == null || texture.IsDisposed) return;
        float fit = Math.Min((float)bounds.Width / Math.Max(1, texture.Width),
            (float)bounds.Height / Math.Max(1, texture.Height));
        int w = Math.Max(1, (int)(texture.Width * fit));
        int h = Math.Max(1, (int)(texture.Height * fit));
        batch.Draw(texture, new Rectangle(bounds.X + (bounds.Width - w) / 2,
            bounds.Y + (bounds.Height - h) / 2, w, h), Color.White * opacity);
    }

    private static UIPanel panelSkin;
    internal static void ClearPanel() => panelSkin = null;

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

    // Same loader-owned small-icon / real full-icon fallback used by LMC.
    // No file access, image decoding, or texture ownership in the draw path.
    private static bool DrawOwnerIcon(SpriteBatch batch, BuffGroup group, Rectangle bounds, float opacity)
    {
        if (group.Key.Kind != GroupKind.Mod || !ModLoader.TryGetMod(group.Key.Owner, out var source))
            return false;
        var asset = source.SmallModIcon;
        if (asset == null && source.ModIcon != null && !ReferenceEquals(source.ModIcon, Mod.PlaceholderModIcon))
            asset = source.ModIcon;
        var texture = asset?.Value;
        if (texture == null || texture.IsDisposed) return false;
        float fit = Math.Min((float)bounds.Width / Math.Max(1, texture.Width),
            (float)bounds.Height / Math.Max(1, texture.Height));
        int w = Math.Max(1, (int)(texture.Width * fit));
        int h = Math.Max(1, (int)(texture.Height * fit));
        batch.Draw(texture, new Rectangle(bounds.X + (bounds.Width - w) / 2,
            bounds.Y + (bounds.Height - h) / 2, w, h), Color.White * opacity);
        return true;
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

    private static void Stroke(SpriteBatch batch, Rectangle r, Color color)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        // Disjoint strips: corners do not accumulate opacity.
        batch.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, 1), color);
        batch.Draw(pixel, new Rectangle(r.X, r.Bottom - 1, r.Width, 1), color);
        batch.Draw(pixel, new Rectangle(r.X, r.Y + 1, 1, r.Height - 2), color);
        batch.Draw(pixel, new Rectangle(r.Right - 1, r.Y + 1, 1, r.Height - 2), color);
    }

    private static Rectangle Inset(Rectangle r, int pixels) =>
        new(r.X + pixels, r.Y + pixels, r.Width - 2 * pixels, r.Height - 2 * pixels);

    internal static void DrawGroup(SpriteBatch batch, BuffGroup group, Rectangle bounds, float opacity, bool showBadges, string summonSlots = null, bool colorCounters = true)
    {
        bool individual = group.Key.Kind == GroupKind.Individual;
        var mark = RulePresentation.NormalizeMark(group.Mark, group.Problems);
        int type = group.Key.Kind == GroupKind.Custom ? group.CustomIcon : group.Children[0].Type;
        if (!DrawOwnerIcon(batch, group, bounds, opacity))
            DrawIcon(batch, type, bounds, individual ? 1f : opacity);
        if (!individual)
        {
            // Three one-pixel rings inside the original 32px icon/hitbox.
            // Black / collection gold / black, all linked to GroupOpacity.
            Color outline = Color.Black * opacity;
            Stroke(batch, bounds, outline);
            Stroke(batch, Inset(bounds, 1), Gold * opacity);
            Stroke(batch, Inset(bounds, 2), outline);
            Color count = !colorCounters ? Color.White : (mark & RuleMark.Rejected) != 0 || group.IsDebuff ? new Color(255, 150, 150) :
                (mark & RuleMark.Corrected) != 0 ? SummonBuffManager.Accent : Color.White;
            Utils.DrawBorderString(batch, group.Children.Length.ToString(),
                new Vector2(bounds.X + 3, bounds.Y + 3), count, 0.7f);
            if (group.Key.Kind == GroupKind.Summon && !string.IsNullOrEmpty(summonSlots))
            {
                float width = FontAssets.MouseText.Value.MeasureString(summonSlots).X;
                float size = Math.Min(0.75f, (StepX - 2) / Math.Max(1f, width));
                Utils.DrawBorderString(batch, summonSlots, new Vector2(bounds.X, bounds.Bottom + 2), count, size);
            }
        }
        if (showBadges)
            DrawMarks(batch, bounds, mark, individual ? 1f : Math.Min(1f, opacity * 1.2f));
    }
}
