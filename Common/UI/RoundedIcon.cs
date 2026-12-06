using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.UI;

namespace AnakinsQoL.Internal;

// Passive source-rectangle strips, no shader, render target, texture copy,
// readback, SpriteBatch state change or ownership of loader assets.
internal static class RoundedIcon
{
    internal static bool DrawFit(SpriteBatch batch, Texture2D texture, Rectangle bounds, Color color)
    {
        if (texture == null || texture.IsDisposed || bounds.Width <= 0 || bounds.Height <= 0)
            return false;
        float fit = Math.Min((float)bounds.Width / texture.Width, (float)bounds.Height / texture.Height);
        int w = Math.Max(1, (int)(texture.Width * fit));
        int h = Math.Max(1, (int)(texture.Height * fit));
        var position = new Vector2(bounds.X + (bounds.Width - w) / 2, bounds.Y + (bounds.Height - h) / 2);
        return DrawMasked(batch, texture, new Rectangle(0, 0, texture.Width, texture.Height),
            position, new Vector2((float)w / texture.Width, (float)h / texture.Height), w, h, color, 0f);
    }

    // Only the already-committed native compact icon may use this route.
    // For unknown transforms, preserve the original command exactly.
    internal static bool TryDrawNative(SpriteBatch batch, Texture2D texture, Rectangle? source,
        Vector2 position, Color color, float rotation, Vector2 origin, float scale,
        SpriteEffects effects, float depth)
    {
        if (texture == null || texture.IsDisposed || rotation != 0f ||
            effects != SpriteEffects.None || !float.IsFinite(scale) || scale <= 0f)
            return false;
        Rectangle area = source ?? new Rectangle(0, 0, texture.Width, texture.Height);
        double w = area.Width * (double)scale, h = area.Height * (double)scale;
        if (w <= 0 || h <= 0 || w > 4096 || h > 4096) return false;
        return DrawMasked(batch, texture, area, position - origin * scale, new Vector2(scale),
            Math.Max(1, (int)Math.Round(w)), Math.Max(1, (int)Math.Round(h)), color, depth);
    }

    private static bool DrawMasked(SpriteBatch batch, Texture2D texture, Rectangle source,
        Vector2 position, Vector2 scale, int width, int height, Color color, float depth)
    {
        if (width <= 0 || height <= 0 || width > 4096 || height > 4096 ||
            source.Width <= 0 || source.Height <= 0 || source.X < 0 || source.Y < 0 ||
            source.Width > texture.Width - source.X || source.Height > texture.Height - source.Y)
            return false;
        int radius = RoundedIconGeometry.Radius(width, height);
        for (int y = 0; y < height;)
        {
            int cut = RoundedIconGeometry.Cut(width, height, radius, y);
            int next = RoundedIconGeometry.NextBand(width, height, radius, y);
            int left = RoundedIconGeometry.MapEdge(cut, width, source.Width);
            int right = RoundedIconGeometry.MapEdge(width - cut, width, source.Width);
            int top = RoundedIconGeometry.MapEdge(y, height, source.Height);
            int bottom = RoundedIconGeometry.MapEdge(next, height, source.Height);
            if (right > left && bottom > top)
            {
                var part = new Rectangle(source.X + left, source.Y + top, right - left, bottom - top);
                batch.Draw(texture, position + new Vector2(left * scale.X, top * scale.Y),
                    part, color, 0f, Vector2.Zero, scale, SpriteEffects.None, depth);
            }
            y = next;
        }
        return true;
    }

    // One rounded, non-overlapping pixel ring. Consecutive equal rows are
    // batched; three nested rings retain the existing black/gold/black alpha.
    internal static void DrawRing(SpriteBatch batch, Texture2D pixel, Rectangle bounds, int radius, Color color)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        radius = Math.Clamp(radius, 0, Math.Min(bounds.Width, bounds.Height) / 2);
        for (int y = 0; y < bounds.Height;)
        {
            var row = RoundedIconGeometry.RingRow(bounds.Width, bounds.Height, radius, y);
            int next = y + 1;
            while (next < bounds.Height &&
                RoundedIconGeometry.RingRow(bounds.Width, bounds.Height, radius, next) == row) next++;
            int height = next - y;
            if (row.InnerCut < 0)
            {
                int width = bounds.Width - 2 * row.OuterCut;
                if (width > 0)
                    batch.Draw(pixel, new Rectangle(bounds.X + row.OuterCut, bounds.Y + y, width, height), color);
            }
            else
            {
                int width = row.InnerCut - row.OuterCut;
                if (width > 0)
                {
                    batch.Draw(pixel, new Rectangle(bounds.X + row.OuterCut, bounds.Y + y, width, height), color);
                    batch.Draw(pixel, new Rectangle(bounds.Right - row.InnerCut, bounds.Y + y, width, height), color);
                }
            }
            y = next;
        }
    }
}

internal sealed class RoundedIconElement : UIElement
{
    private readonly Asset<Texture2D> asset;
    internal RoundedIconElement(Asset<Texture2D> asset)
    {
        this.asset = asset;
        IgnoresMouseInteraction = true;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch) =>
        RoundedIcon.DrawFit(spriteBatch, asset?.Value, GetDimensions().ToRectangle(), Color.White);
}
