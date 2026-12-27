using System;
using System.Globalization;

namespace SummonBuffManager.Common.Hud;

// Pure production formatter and narrowly bounded metadata pattern check.
internal static class SummonCountPolicy
{
    // One stable readout per icon. Both slot budgets still have their
    // own labeled lines on the combined tooltip, including at zero.
    internal static string SlotRatio(GroupKind kind, float usedMinions, int maxMinions,
        int usedSentries, int maxSentries) => kind switch
    {
        GroupKind.Sentries => usedSentries + "/" + maxSentries,
        GroupKind.Summon when usedMinions == 0f && usedSentries > 0 => usedSentries + "/" + maxSentries,
        GroupKind.Summon or GroupKind.Minions => usedMinions.ToString("0.##") + "/" + maxMinions,
        _ => null
    };

    internal static string Format(double? count, int? capacity, bool approximate)
    {
        if (!count.HasValue || !double.IsFinite(count.Value) || count.Value < 0) return "?/?";
        string number = count.Value.ToString("0.######", CultureInfo.InvariantCulture);
        if (count.Value > 0 && number == "0") number = count.Value.ToString("G6", CultureInfo.InvariantCulture);
        string limit = capacity.HasValue && capacity.Value >= 0
            ? capacity.Value.ToString(CultureInfo.InvariantCulture) : "?";
        return number + (approximate ? "*" : "") + "/" + limit;
    }

    // Presentation only: preserve raw diagnostic labels and exact/proxy semantics.
    internal static string DisplayLabel(string raw) =>
        string.IsNullOrEmpty(raw) || raw == "?/?" ? "" : raw.Replace('?', '-');

    // The caller verifies the loaded owner and the staff's declared slot cost.
    internal static bool KnownStaffPair(string staff, string projectile) =>
        (staff, projectile) is
            ("CalamityMod.Items.Weapons.DraedonsArsenal.PoleWarper", "CalamityMod.Projectiles.DraedonsArsenal.PoleWarperSummon") or
            ("CalamityMod.Items.Weapons.Summon.CosmicViperEngine", "CalamityMod.Projectiles.Summon.CosmicViperSummon");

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
    internal readonly record struct Observation(int Count, int Eligible, float MinWeight, float MaxWeight, int North, int South, double Slots = 0d, int IndexMask = 0, bool InvalidIndex = false)
    {
        internal Observation Add(bool eligible, float weight, float role, float index = float.NaN)
        {
            if (!eligible || !float.IsFinite(weight) || weight < 0f)
                return this with { Count = Count + 1 };
            int bit = float.IsFinite(index) && index >= 0f && index < 4f && index == (int)index
                ? 1 << (int)index : 0;
            return new(Count + 1, Eligible + 1,
                Eligible == 0 ? weight : Math.Min(MinWeight, weight),
                Eligible == 0 ? weight : Math.Max(MaxWeight, weight),
                North + (role == 1f ? 1 : 0), South + (role == 0f ? 1 : 0),
                Slots + weight, IndexMask | bit, InvalidIndex || bit == 0 || (IndexMask & bit) != 0);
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

    // Read-only budget calculation; never treat free slots as an unknown M.
    internal static int? CappedAdditional(int capacity, float used, float cost, int remaining)
    {
        int? budget = Additional(capacity, used, cost);
        return remaining < 0 || !budget.HasValue ? null : Math.Min(budget.Value, remaining);
    }

    // Native used budget must agree with the same live owner scan before
    // calculating additional units. Small float accumulation noise is allowed.
    internal static bool ValidSlotWeight(float weight) => float.IsFinite(weight) && weight >= 0f;

    internal static bool BudgetMatches(int capacity, float used, double observed, bool scanValid = true) =>
        scanValid && capacity >= 0 && float.IsFinite(used) && used >= 0f &&
        double.IsFinite(observed) && observed >= 0d &&
        Math.Abs(used - observed) <= Math.Max(0.00001d, Math.Abs(used) * 0.000001d);

    internal static bool LiveClaim(int[] types, int[] times, int slot, int buffCount) =>
        types != null && times != null && slot >= 0 && slot < types.Length && slot < times.Length &&
        types[slot] > 0 && types[slot] < buffCount && times[slot] > 0;

    internal static int MergeClaim(int prior, int buff) => prior == 0 || prior == buff ? buff : -1;

    internal static bool Complete(Observation value) => value.Count == value.Eligible;
    internal static bool EmptyOrShape(Observation value, float weight) =>
        value.Count == 0 || value.Shape(weight);

    internal static int? IndexedRemaining(ReadOnlySpan<Observation> values)
    {
        int mask = 0, total = 0;
        foreach (var value in values)
        {
            if (!EmptyOrShape(value, 3f) || value.InvalidIndex || (mask & value.IndexMask) != 0)
                return null;
            mask |= value.IndexMask;
            total += value.Count;
        }
        return total <= 4 && total == System.Numerics.BitOperations.PopCount((uint)mask) ? 4 - total : null;
    }

    // MirrorofKalandra.CanUseItem stops at HopeShredder even with earlier gaps.
    internal static int? UniqueSetRemaining(ReadOnlySpan<Observation> values)
    {
        if (values.Length != 5) return null;
        int total = 0;
        foreach (var value in values)
        {
            if (value.Count > 1 || !EmptyOrShape(value, 1f)) return null;
            total += value.Count;
        }
        return values[4].Count == 1 ? 0 : 5 - total;
    }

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
