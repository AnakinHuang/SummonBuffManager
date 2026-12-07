using System;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

// Pure schema helpers shared by the actual Mod.Call adapter and C# fixtures.
internal static class PublicApiPolicy
{
    internal static object[] SlotUsage(double used, int capacity, int nativeCount)
    {
        if (!double.IsFinite(used) || used < 0 || capacity < 0 || nativeCount < 0) return null;
        return new object[] { used, capacity, Math.Max(0d, capacity - used), nativeCount };
    }

    internal static object[] CountRow(int buffId, double? slots, int? additional, bool partial, bool budgetReliable)
    {
        if (buffId <= 0) return null;
        bool known = slots.HasValue && double.IsFinite(slots.Value) && slots.Value > 0;
        if (!known) { slots = null; additional = null; }
        if (partial || additional < 0 || (!budgetReliable && additional > 0)) additional = null;
        return new object[] { buffId, slots, additional, !known ? "Unknown" : partial ? "Partial" : "Exact", budgetReliable };
    }

    internal static bool ValidRows(string[][] rows)
    {
        if (rows == null || rows.Length > 128) return false;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (row == null || row.Length != 5 || string.IsNullOrWhiteSpace(row[0]) || !ids.Add(row[0])) return false;
            foreach (string value in row) if (value == null) return false;
        }
        return true;
    }

    internal static bool ValidCountRow(object[] row)
    {
        if (row == null || row.Length != 5 || row[0] is not int id || id <= 0 ||
            row[3] is not string quality || row[4] is not bool reliable) return false;
        if (quality == "Unknown") return row[1] == null && row[2] == null;
        if (quality is not ("Exact" or "Partial") || row[1] is not double slots ||
            !double.IsFinite(slots) || slots <= 0) return false;
        if (row[2] == null) return true;
        return quality == "Exact" && row[2] is int extra && extra >= 0 && (reliable || extra == 0);
    }

    internal static bool RecentCommit(bool committed, ulong tick, ulong now) =>
        committed && now >= tick && now - tick <= 2UL;

    internal static string HudState(bool enabled, bool visible, bool suspended) =>
        !enabled ? "Disabled" : visible ? "Visible" : suspended ? "Suspended" : "Hidden";
}
