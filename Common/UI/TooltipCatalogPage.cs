using System;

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

    private void Refresh()
    {
        int start = page * pageSize;
        int length = Math.Min(pageSize, Count - start);
        Text = $"{start + 1}–{start + length} / {Count} ({Page}/{PageCount})\n" +
            string.Join("\n", entries, start, length);
    }
}
