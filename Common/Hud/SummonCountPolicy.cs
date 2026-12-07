using System;
using System.Globalization;

namespace SummonBuffManager.Common.Hud;

// Pure production formatter and narrowly bounded metadata pattern check.
internal static class SummonCountPolicy
{
    internal static string Format(int? count, int? capacity, bool approximate)
    {
        if (!count.HasValue || count.Value < 0) return "?/?";
        string number = count.Value.ToString(CultureInfo.InvariantCulture);
        string limit = capacity.HasValue && capacity.Value >= 0
            ? capacity.Value.ToString(CultureInfo.InvariantCulture) : "?";
        return number + (approximate ? "*" : "") + "/" + limit;
    }

    // Presentation only: preserve raw diagnostic labels and exact/proxy semantics.
    internal static string DisplayLabel(string raw) =>
        string.IsNullOrEmpty(raw) || raw == "?/?" ? "" : raw.Replace('?', '-');

    // Explicitly reviewed 2.2.2 source plus the documented 2.2.3/2.2.4
    // Providence-only hotfixes. This is not a range or a future-version grant.
    internal static bool CalamityVersion(string version) =>
        version is "2.2.2" or "2.2.3" or "2.2.4";

    // Additional whole units fitting in the current shared free slots,
    // not total theoretical capacity or permission to replace another minion.
    internal static int? Additional(int capacity, float used, float cost)
    {
        if (capacity < 0 || !float.IsFinite(used) || used < 0f ||
            !float.IsFinite(cost) || cost <= 0f) return null;
        return (int)Math.Clamp(Math.Floor(Math.Max(0d, capacity - (double)used) / cost), 0d, int.MaxValue);
    }

    // Exact logical units are reported only for reviewed complete shapes.
    // A partial pair or changed projectile weight must not be rounded.
    internal readonly record struct Observation(int Count, int Eligible, float MinWeight, float MaxWeight, int North, int South)
    {
        internal Observation Add(bool eligible, float weight, float role)
        {
            if (!eligible || !float.IsFinite(weight) || weight <= 0f)
                return this with { Count = Count + 1 };
            return new(Count + 1, Eligible + 1,
                Eligible == 0 ? weight : Math.Min(MinWeight, weight),
                Eligible == 0 ? weight : Math.Max(MaxWeight, weight),
                North + (role == 1f ? 1 : 0), South + (role == 0f ? 1 : 0));
        }
        internal bool Shape(float weight) => Count > 0 && Count == Eligible &&
            MinWeight == weight && MaxWeight == weight;
    }

    internal static int? PolePairs(Observation value) =>
        value.Shape(0.5f) && value.North == value.South && value.North + value.South == value.Count
            ? value.North : null;
    internal static int? LilyPair(Observation elster, Observation ariane) =>
        elster.Count == 1 && ariane.Count == 1 && elster.Shape(1f) && ariane.Shape(1f) ? 1 : null;
    internal static int? FoxTier(Observation value, int tier, int totalTierEntities) =>
        tier >= 1 && tier <= 9 && value.Count == 1 && totalTierEntities == 1 && value.Shape(tier) ? 1 : null;

    internal static bool TryReadDirectCall(byte[] il, out int token)
    {
        token = 0;
        if (il == null || il.Length != 6 || il[0] != 0x28 || il[5] != 0x2A) return false;
        token = il[1] | il[2] << 8 | il[3] << 16 | il[4] << 24;
        // Generic calls use a MethodSpec token. Semantic target validation
        // is still required by the registry adapter.
        return (token & unchecked((int)0xFF000000)) == 0x2B000000 &&
            (token & 0x00FFFFFF) != 0;
    }
}
