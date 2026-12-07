using System;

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
        if (partial || additional < 0) additional = null;
        return new object[] { buffId, slots, additional, !known ? "Unknown" : partial ? "Partial" : "Exact", budgetReliable };
    }

    internal static bool RecentCommit(bool committed, ulong tick, ulong now) =>
        committed && now >= tick && now - tick <= 2UL;

    internal static string HudState(bool enabled, bool visible, bool suspended) =>
        !enabled ? "Disabled" : visible ? "Visible" : suspended ? "Suspended" : "Hidden";
}
