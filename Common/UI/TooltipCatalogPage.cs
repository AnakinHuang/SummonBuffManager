using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AnakinsQoL.Internal;

// Pure presentation policy. The caller supplies a copy of the approved catalog.
internal sealed class TooltipCatalogPage
{
    internal const int MaxEntries = 128, MaxEntryLength = 160, DefaultPageSize = 4;
    private readonly string[] entries;
    private int pageSize = DefaultPageSize, page;
    internal int Count => entries.Length;
    internal int PageCount => (Count + pageSize - 1) / pageSize;
    internal int Page => page + 1;
    internal string Text { get; private set; }

    internal static bool Valid(string[] items)
    {
        if (items == null || items.Length == 0 || items.Length > MaxEntries) return false;
        foreach (string item in items)
            if (string.IsNullOrWhiteSpace(item) || item.Length > MaxEntryLength ||
                item.IndexOfAny(new[] { '\r', '\n', '[', ']' }) >= 0) return false;
        return true;
    }

    internal TooltipCatalogPage(string[] items)
    {
        if (!Valid(items)) throw new ArgumentException("Invalid tooltip catalog", nameof(items));
        entries = (string[])items.Clone();
        Refresh();
    }

    internal void Resize(int capacity)
    {
        capacity = Math.Clamp(capacity, 1, DefaultPageSize);
        if (capacity == pageSize) return;
        int first = page * pageSize;
        pageSize = capacity;
        page = Math.Min(first / pageSize, PageCount - 1);
        Refresh();
    }

    internal void Move(int direction)
    {
        int next = Math.Clamp(page + Math.Sign(direction), 0, PageCount - 1);
        if (next == page) return;
        page = next;
        Refresh();
    }

    // Presentation only. The original, plain registered metadata remains
    // the sole paging/admission input. Keep the numeric suffix verbatim.
    private static readonly Regex Row = new(@"^• .+ \((?<id>[0-9]+)(?:\|(?<alias>[A-Za-z0-9_]+))?\)$", RegexOptions.CultureInvariant);
    private static readonly Regex Color = new(@"\[c/(?<rgb>[0-9A-Fa-f]{8}|[0-9A-Fa-f]{6}):(?<name>[^\[\]\r\n]+)\]", RegexOptions.CultureInvariant);

    internal static bool TryIdentity(string row, out ulong id, out string alias)
    {
        id = 0;
        alias = "";
        var match = Row.Match(row ?? "");
        if (!match.Success || !ulong.TryParse(match.Groups["id"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out id) || id == 0)
            return false;
        alias = match.Groups["alias"].Value;
        return true;
    }

    internal static string Decorate(string row, string name)
    {
        if (!TryIdentity(row, out _, out _) || string.IsNullOrWhiteSpace(name) || name.Length > 512)
            return row;
        foreach (char ch in name)
            if (char.IsControl(ch)) return row;
        string remainder = Color.Replace(name, "");
        if (remainder.Contains('[') || remainder.Contains(']')) return row;
        string visible = Color.Replace(name, m => m.Groups["name"].Value);
        if (string.IsNullOrWhiteSpace(visible) || visible.Length > MaxEntryLength) return row;
        string normalized = Color.Replace(name, m => "[c/" + m.Groups["rgb"].Value[^6..] + ":" + m.Groups["name"].Value + "]").Trim();
        return "• " + normalized + row[row.LastIndexOf(" (", StringComparison.Ordinal)..];
    }

    internal string Render(string[] display)
    {
        if (display == null || display.Length != entries.Length) return Text;
        int start = page * pageSize;
        int length = Math.Min(pageSize, Count - start);
        return $"{start + 1}–{start + length} / {Count} ({Page}/{PageCount})\n" +
            string.Join("\n", display, start, length);
    }

    private void Refresh()
    {
        int start = page * pageSize;
        int length = Math.Min(pageSize, Count - start);
        Text = $"{start + 1}–{start + length} / {Count} ({Page}/{PageCount})\n" +
            string.Join("\n", entries, start, length);
    }
}
