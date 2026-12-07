using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SummonBuffManager.Common.Minions;

// Pure dry-run buffer. Input ordering and the live planner's list are never
// mutated. Identical inputs reuse the selected prefix (including no plan).
internal sealed class RemovalPreviewPlan
{
    internal const ulong RefreshTicks = 6;
    private readonly List<MinionCandidate> previous = new(32);
    private readonly List<MinionCandidate> ordered = new(32);
    private double lastDeficit = double.NaN;
    private MinionRemovalMode lastMode;
    private int count;

    internal static double Deficit(int capacity, double used, float cost, bool reference)
    {
        if (capacity < 0 || !double.IsFinite(used) || used < 0 ||
            !float.IsFinite(cost) || cost <= 0 || cost > capacity)
            return 0;
        if (reference && used < capacity - MinionPlanner.Epsilon) return 0;
        return Math.Max(0d, used - (capacity - (double)cost));
    }

    internal int Select(IReadOnlyList<MinionCandidate> input, double deficit, MinionRemovalMode mode)
    {
        bool same = lastDeficit == deficit && lastMode == mode && previous.Count == input.Count;
        for (int i = 0; same && i < input.Count; i++) same = previous[i] == input[i];
        if (same) return count;
        previous.Clear();
        ordered.Clear();
        foreach (var candidate in input) { previous.Add(candidate); ordered.Add(candidate); }
        lastDeficit = deficit;
        lastMode = mode;
        count = MinionPlanner.Select(ordered, deficit, mode);
        return count;
    }

    internal MinionCandidate Victim(int i) => i >= 0 && i < count ? ordered[i] : throw new ArgumentOutOfRangeException(nameof(i));

    internal void Clear()
    {
        previous.Clear();
        ordered.Clear();
        lastDeficit = double.NaN;
        count = 0;
    }
}

// Immutable-to-consumers snapshot, published only after all victims validate.
internal sealed class RemovalPreviewSnapshot
{
    private readonly Dictionary<int, double> byBuff;
    internal MinionRemovalMode Mode { get; }
    internal bool Reference { get; }
    internal double Deficit { get; }
    internal double Freed { get; }
    internal int Victims { get; }
    internal int Unmapped { get; }
    internal RemovalPreviewSnapshot(Dictionary<int, double> values, MinionRemovalMode mode, bool reference,
        double deficit, double freed, int victims, int unmapped)
    {
        byBuff = new(values);
        Mode = mode; Reference = reference; Deficit = deficit; Freed = freed; Victims = victims; Unmapped = unmapped;
    }
    internal bool TryFreed(int buff, out double slots) => byBuff.TryGetValue(buff, out slots) && slots > 0d;
    internal string Describe()
    {
        var text = new StringBuilder(FormattableString.Invariant($"state=ready mode={Mode} reference={Reference} deficit={Deficit:G} freed={Freed:G} victims={Victims} unmapped={Unmapped} buffs="));
        foreach (var pair in byBuff) text.Append(pair.Key).Append(':').Append(pair.Value.ToString("G", CultureInfo.InvariantCulture)).Append(';');
        return text.ToString();
    }
}
