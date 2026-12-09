using AnakinsQoL.Internal;
using System.Linq;
using System;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

// V1 copies data only. No UI objects, delegates, assets or mutable game data.
internal readonly record struct StatusBuffRow(string Id, string Section, string Label, string Value, string Tooltip, StatisticsValueState State = StatisticsValueState.Normal);
internal readonly record struct StatusDisplayRow(bool Header, StatusBuffRow Row);
internal enum StatusInteraction { Panel, NativeAction }
internal enum BuffRightClickAction { Cancel, OpenPanel, NativeAction }

internal static class StatusBuffPolicy
{
    internal const int MaxProviders = 32, MaxRows = 256, RowHeight = 30;
    // Separate additive capability; legacy V1 parsing and false opt-out stay unchanged.
    internal static bool TryParseNativeAction(object[] args, out StatusPlacement placement)
    {
        placement = default;
        return args is { Length: 5 } &&
            StatusPlacement.TryParse(args, out placement, out _);
    }

    internal static BuffRightClickAction RightClick(GroupKind kind, StatusInteraction interaction) =>
        kind == GroupKind.Individual ? BuffRightClickAction.Cancel :
        kind == GroupKind.Status && interaction == StatusInteraction.NativeAction ?
            BuffRightClickAction.NativeAction : BuffRightClickAction.OpenPanel;

    internal static bool CanDispatchNative(bool statusEntry, bool registeredStatus, bool nativeAction) =>
        statusEntry ? registeredStatus && nativeAction : !registeredStatus;

    // Registered native actions never enter native removal, regardless of veto.
    internal static bool MayRemove(bool statusEntry, bool registeredStatus, bool nativeAccepted) =>
        !statusEntry && !registeredStatus && nativeAccepted;

    // Presentation-only composition, preserving native text and rich tags.
    // An intentionally empty provider description is not a generic fallback.
    internal static string ComposeNativeTooltip(string name, string description) =>
        string.IsNullOrEmpty(name) ? description ?? "" :
        string.IsNullOrEmpty(description) ? name : name + "\n" + description;

    private static bool IdValid(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > 80) return false;
        foreach (char c in value)
            if (!(c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '-')) return false;
        return true;
    }

    private static bool TextValid(string value, int max, bool required, bool multiline = false)
    {
        if (value == null || value.Length > max || (required && string.IsNullOrWhiteSpace(value))) return false;
        int lines = 1;
        foreach (char c in value)
        {
            if (multiline && c == '\n') { if (++lines > 4) return false; }
            else if (char.IsControl(c)) return false;
        }
        return true;
    }

    // UICommon tooltips may parse native chat tags. Render provider input as plain text.
    private static string Plain(string value) => value.Replace('[', '［').Replace(']', '］');

    internal static bool TryCopy(string[][] source, out StatusBuffRow[] result)
    {
        result = Array.Empty<StatusBuffRow>();
        if (source == null || source.Length > MaxRows) return false;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var copy = new StatusBuffRow[source.Length];
        for (int i = 0; i < copy.Length; i++)
        {
            var row = source[i];
            if (row == null || row.Length != 5 || !IdValid(row[0]) || !ids.Add(row[0]) ||
                !TextValid(row[1], 80, true) || !TextValid(row[2], 96, true) ||
                !TextValid(row[3], 128, false) || !TextValid(row[4], 384, false, true)) return false;
            copy[i] = new(row[0], Plain(row[1]), Plain(row[2]), Plain(row[3]), Plain(row[4]));
        }
        result = copy;
        return true;
    }

    internal static bool TryCopyV2(string[][] source, out StatusBuffRow[] result)
    {
        result = Array.Empty<StatusBuffRow>();
        if (!StatisticsRows.TryCopy(source, MaxRows, out var copy)) return false;
        result = copy.Select(r => new StatusBuffRow(r[0], Plain(r[1]), Plain(r[2]), Plain(r[3]), Plain(r[4]),
            Enum.Parse<StatisticsValueState>(r[5]))).ToArray();
        return true;
    }

    internal static StatusDisplayRow[] Filter(StatusBuffRow[] source, string query)
    {
        var result = new List<StatusDisplayRow>();
        string section = null;
        foreach (var row in source.GroupBy(r => r.Section, StringComparer.Ordinal).SelectMany(group => group))
        {
            if (!GroupManagementLayout.MatchesSearch(query, row.Label, row.Id,
                    row.Section + " " + row.Value + " " + row.Tooltip)) continue;
            if (section != row.Section)
            {
                section = row.Section;
                if (section.Length != 0) result.Add(new(true, row));
            }
            result.Add(new(false, row));
        }
        return result.ToArray();
    }

    internal static int MaxFirst(int length, int bodyHeight) =>
        Math.Max(0, length - Math.Max(1, bodyHeight / RowHeight));
}
