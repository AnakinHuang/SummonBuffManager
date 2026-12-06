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

    internal static void DrawGroup(SpriteBatch batch, BuffGroup group, Rectangle bounds, float opacity, bool showBadges, string summonSlots = null, bool colorCounters = true)
    {
        bool individual = group.Key.Kind == GroupKind.Individual;
        int type = group.Key.Kind == GroupKind.Custom ? group.CustomIcon : group.Children[0].Type;
        if (!DrawOwnerIcon(batch, group, bounds, opacity))
            DrawIcon(batch, type, bounds, individual ? 1f : opacity);
        if (!individual)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            Color edge = Gold * opacity;
            batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 1), edge);
            batch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), edge);
            batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 1, bounds.Height), edge);
            batch.Draw(pixel, new Rectangle(bounds.Right - 1, bounds.Y, 1, bounds.Height), edge);
            Color count = !colorCounters ? Color.White : (group.Mark & RuleMark.Rejected) != 0 || group.IsDebuff ? new Color(255, 150, 150) :
                (group.Mark & RuleMark.Corrected) != 0 ? SummonBuffManager.Accent : Color.White;
            Utils.DrawBorderString(batch, group.Children.Length.ToString(),
                new Vector2(bounds.X + 1, bounds.Y + 1), count, 0.7f);
            if (group.Key.Kind == GroupKind.Summon && !string.IsNullOrEmpty(summonSlots))
            {
                float width = FontAssets.MouseText.Value.MeasureString(summonSlots).X;
                float size = Math.Min(0.75f, (StepX - 2) / Math.Max(1f, width));
                Utils.DrawBorderString(batch, summonSlots, new Vector2(bounds.X, bounds.Bottom + 2), count, size);
            }
        }
        if (showBadges)
            DrawMarks(batch, bounds, group.Mark, individual ? 1f : Math.Min(1f, opacity * 1.2f));
    }
}
