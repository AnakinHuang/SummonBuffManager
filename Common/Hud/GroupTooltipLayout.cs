using System;

namespace SummonBuffManager.Common.Hud;

// Pure UI-coordinate layout. Reserve text (including footer) before member rows.
internal readonly record struct GroupTooltipPlacement(int X, int Y, int Width, int Height, int Columns, int Count);
internal static class GroupTooltipLayout
{
    internal const int Padding = 8, Gap = 6, Step = 38, PreferredWidth = 480, Margin = 4;
    internal static int Width(int viewportWidth) => Math.Min(PreferredWidth, Math.Max(0, viewportWidth - 2 * Margin));
    internal static int Space(int viewportHeight, int anchorTop, int anchorBottom) =>
        Math.Max(0, Math.Max(anchorTop - Gap - Margin, viewportHeight - Margin - anchorBottom - Gap));

    internal static bool TryPlan(int w, int h, int anchorX, int anchorTop, int anchorBottom,
        int textHeight, int members, out GroupTooltipPlacement result, int rowStep = Step)
    {
        result = default;
        int width = Width(w);
        int columns = Math.Min(11, (width - 2 * Padding) / Step);
        if (columns <= 0 || members <= 0 || textHeight < 0 || rowStep < Step ||
            anchorTop < 0 || anchorBottom < anchorTop || anchorBottom > h) return false;
        int available = Space(h, anchorTop, anchorBottom);
        int rows = Math.Min((members + columns - 1) / columns,
            (available - 2 * Padding - Gap - textHeight) / rowStep);
        if (rows <= 0) return false;
        int height = 2 * Padding + Gap + textHeight + rows * rowStep;
        int y = anchorBottom + Gap + height <= h - Margin
            ? anchorBottom + Gap : anchorTop - Gap - height;
        int x = Math.Clamp(anchorX, Margin, w - Margin - width);
        if (y < Margin || y + height > h - Margin) return false;
        result = new(x, y, width, height, columns, Math.Min(members, columns * rows));
        return true;
    }
}
