using System;
using System.Collections.Generic;
using System.Linq;

namespace SummonBuffManager.Common.Hud;

// Pure geometry and section-row planning. No input or player-state mutation.
internal readonly record struct ManagementBounds(int X, int Y, int Width, int Height)
{
    internal int Right => X + Width;
    internal int Bottom => Y + Height;
}
internal readonly record struct ManagementRow(BuffKind Kind, int SectionCount, BuffEntry[] Members)
{
    internal bool IsHeader => Members.Length == 0;
    internal int Height => IsHeader ? GroupManagementLayout.SectionHeight : GroupManagementLayout.RowHeight;
}

internal static class GroupManagementLayout
{
    internal const int Margin = 8, Gap = 10, MaxWidth = 420, MaxHeight = 342,
        MinWidth = 180, MinHeight = 194, Top = 78, Bottom = 32, ScrollGutter = 24,
        Pitch = 40, SectionHeight = 30, RowHeight = 54;

    internal static bool TryPlace(int width, int height, ManagementBounds anchor, bool equipment,
        out ManagementBounds result)
    {
        result = default;
        if (width < MinWidth + 2 * Margin || height < MinHeight + 2 * Margin ||
            anchor.Width <= 0 || anchor.Height <= 0 || anchor.X < 0 || anchor.Y < 0 ||
            anchor.Right > width || anchor.Bottom > height) return false;
        var below = new ManagementBounds(Margin, anchor.Bottom + Gap, width - 2 * Margin,
            height - Margin - anchor.Bottom - Gap);
        var above = new ManagementBounds(Margin, Margin, width - 2 * Margin, anchor.Y - Gap - Margin);
        var left = new ManagementBounds(Margin, Margin, anchor.X - Gap - Margin, height - 2 * Margin);
        var right = new ManagementBounds(anchor.Right + Gap, Margin, width - Margin - anchor.Right - Gap,
            height - 2 * Margin);
        var candidates = equipment ? new[] { left, above, below, right } : new[] { below, right, above, left };
        foreach (var candidate in candidates)
        {
            if (candidate.Width < MinWidth || candidate.Height < MinHeight) continue;
            int w = Math.Min(MaxWidth, candidate.Width), h = Math.Min(MaxHeight, candidate.Height);
            int x = equipment && candidate == left ? candidate.Right - w :
                Math.Clamp(anchor.X, candidate.X, candidate.Right - w);
            int y = candidate == above ? candidate.Bottom - h :
                Math.Clamp(anchor.Y, candidate.Y, candidate.Bottom - h);
            result = new(x, y, w, h);
            return true;
        }
        return false;
    }

    internal static bool MatchesSearch(string query, string name, string identity, string owner)
    {
        string text = (name ?? "") + " " + (identity ?? "") + " " + (owner ?? "");
        return (query ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries)
            .All(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    internal static int Columns(int width) => Math.Max(1, (width - 2 * Margin - ScrollGutter) / Pitch);
    internal const int IconSize = 32;
    // Center the actual icon footprint (not the pitch cells) inside the
    // content area, excluding the reserved scrollbar gutter.
    internal static int CenteredRowInset(int width, int count)
    {
        int available = Math.Max(0, width - 2 * Margin - ScrollGutter);
        if (count <= 0) return 0;
        int footprint = (count - 1) * Pitch + IconSize;
        return Math.Max(0, (available - footprint) / 2);
    }

    internal static int BodyHeight(int height) => Math.Max(0, height - Top - Bottom);

    internal static ManagementRow[] Rows(BuffEntry[] members, int columns)
    {
        columns = Math.Max(1, columns);
        var rows = new List<ManagementRow>();
        var sections = members.OrderBy(e => e.Slot).GroupBy(e => e.Kind)
            .OrderBy(g => g.Key == BuffKind.Debuff ? int.MaxValue : (int)g.Key).ToArray();
        foreach (var section in sections)
        {
            var values = section.ToArray();
            if (sections.Length > 1)
                rows.Add(new(section.Key, values.Length, Array.Empty<BuffEntry>()));
            for (int i = 0; i < values.Length; i += columns)
                rows.Add(new(section.Key, values.Length, values.Skip(i).Take(columns).ToArray()));
        }
        return rows.ToArray();
    }

    // Whole rows only: no partially drawn icon or active hitbox beyond the body.
    internal static int EndRow(ManagementRow[] rows, int first, int height)
    {
        int end = Math.Clamp(first, 0, rows.Length);
        while (end < rows.Length && rows[end].Height <= height)
            height -= rows[end++].Height;
        return end;
    }

    internal static int MaxFirstRow(ManagementRow[] rows, int height)
    {
        int first = rows.Length;
        while (first > 0 && rows[first - 1].Height <= height)
            height -= rows[--first].Height;
        return Math.Min(first, Math.Max(0, rows.Length - 1));
    }

    internal static int ScrollRow(int current, int delta, int max) =>
        Math.Clamp(current + delta, 0, Math.Max(0, max));

    internal static int TrackRow(int offset, int travel, int max) =>
        travel <= 0 || max <= 0 ? 0 : (int)Math.Round(Math.Clamp(offset, 0, travel) * (double)max / travel);
}
