using System;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Minions;

// Pure selection logic, independent of Terraria. No gameplay mutations.
internal readonly record struct MinionCandidate(
    int Slot, int Identity, int Type, long Sequence, float Slots, int Rank);

// Four effective application scopes, independent of the removal algorithm.
public enum MinionPriorityScope
{
    Both = 0,
    NewSummons = 1,
    CapacityDrop = 2,
    Off = 3
}

internal static class MinionPriorityScopePolicy
{
    internal const MinionPriorityScope Missing = (MinionPriorityScope)int.MinValue;
    internal static bool Staff(MinionPriorityScope scope) =>
        scope is MinionPriorityScope.Both or MinionPriorityScope.NewSummons;
    internal static bool Capacity(MinionPriorityScope scope) =>
        scope is MinionPriorityScope.Both or MinionPriorityScope.CapacityDrop;

    internal static MinionPriorityScope Resolve(MinionPriorityScope saved,
        bool? enabled, bool? staff, bool? capacity)
    {
        if (saved != Missing)
            return saved is MinionPriorityScope.Both or MinionPriorityScope.NewSummons or
                MinionPriorityScope.CapacityDrop or MinionPriorityScope.Off ? saved : MinionPriorityScope.Off;
        if (enabled == false) return MinionPriorityScope.Off;
        return (staff ?? true, capacity ?? true) switch
        {
            (true, true) => MinionPriorityScope.Both,
            (true, false) => MinionPriorityScope.NewSummons,
            (false, true) => MinionPriorityScope.CapacityDrop,
            _ => MinionPriorityScope.Off
        };
    }
}

// Numeric order controls both native and LMC UI. Persisted encoding is independent.
public enum MinionRemovalMode
{
    FILO = 0,
    SmartFILO = 1,
    FIFO = 2,
    SmartFIFO = 3
}

internal static class MinionRemovalModeEncoding
{
    internal static MinionRemovalMode FromWire(long value) => value switch
    {
        0 => MinionRemovalMode.FIFO, 1 => MinionRemovalMode.FILO,
        2 => MinionRemovalMode.SmartFIFO, 3 => MinionRemovalMode.SmartFILO,
        _ => (MinionRemovalMode)(-1)
    };
    internal static int ToWire(MinionRemovalMode mode) => mode switch
    {
        MinionRemovalMode.FIFO => 0, MinionRemovalMode.FILO => 1,
        MinionRemovalMode.SmartFIFO => 2, MinionRemovalMode.SmartFILO => 3,
        _ => -1
    };
}

// Capacity observations are independent of the resolved rule-cache version.
internal static class CapacityCheckPolicy
{
    internal static bool ShouldCheck(bool active, bool previousEnabled, int limit, int previousLimit,
        bool sameConfig, int checkedRevision, int revision) =>
        active && (!previousEnabled || limit < previousLimit || !sameConfig || checkedRevision != revision);
}

internal static class MinionPlanner
{
    internal const double Epsilon = 0.00001;

    // Negative ranks drop before unlisted (zero); positive ranks drop after.
    // The first occurrence wins, and the first list wins across both lists.
    internal static void BuildRanks(IReadOnlyList<int> first, IReadOnlyList<int> last,
        Dictionary<int, int> ranks)
    {
        ranks.Clear();
        for (int i = 0; i < first.Count; i++)
            if (first[i] > 0)
                ranks.TryAdd(first[i], i - first.Count);
        for (int i = 0; i < last.Count; i++)
            if (last[i] > 0)
                ranks.TryAdd(last[i], i + 1);
    }

    internal const int SmartStateLimit = 4096, SmartWorkLimit = 131072;
    internal static bool Smart(MinionRemovalMode mode) =>
        mode is MinionRemovalMode.SmartFIFO or MinionRemovalMode.SmartFILO;

    private static int Compare(MinionCandidate a, MinionCandidate b, bool newest)
    {
        int rank = a.Rank.CompareTo(b.Rank);
        if (rank != 0) return rank;
        int sequence = newest ? b.Sequence.CompareTo(a.Sequence) : a.Sequence.CompareTo(b.Sequence);
        return sequence != 0 ? sequence : a.Slot.CompareTo(b.Slot);
    }

    // Lower rank is an explicit user priority, not a soft scoring bonus.
    // Exhaust earlier insufficient ranks; optimize only the first sufficient
    // rank. Never return a partial plan if the eligible total is insufficient.
    internal static int Select(List<MinionCandidate> candidates, double deficit,
        MinionRemovalMode mode = MinionRemovalMode.FILO)
    {
        if (!double.IsFinite(deficit) || deficit <= Epsilon ||
            mode is not (MinionRemovalMode.FIFO or MinionRemovalMode.FILO or MinionRemovalMode.SmartFIFO or MinionRemovalMode.SmartFILO))
            return 0;
        double available = 0;
        foreach (var candidate in candidates)
        {
            if (!float.IsFinite(candidate.Slots) || candidate.Slots <= 0) return 0;
            available += candidate.Slots;
        }
        if (available + Epsilon < deficit) return 0;
        bool newest = mode is MinionRemovalMode.FILO or MinionRemovalMode.SmartFILO;
        candidates.Sort((a, b) => Compare(a, b, newest));
        double freed = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            freed += candidates[i].Slots;
            if (freed + Epsilon < deficit) continue;
            if (!Smart(mode)) return i + 1;
            int first = i;
            while (first > 0 && candidates[first - 1].Rank == candidates[i].Rank) first--;
            int end = i + 1;
            while (end < candidates.Count && candidates[end].Rank == candidates[i].Rank) end++;
            double earlier = 0;
            for (int j = 0; j < first; j++) earlier += candidates[j].Slots;
            return first + OptimizeRank(candidates, first, end, deficit - earlier, i + 1);
        }
        return 0;
    }

    private sealed record Plan(Plan Previous, int Index, int Count, double Total);

    // Minimize excess freed slots, then number of victims, then preserve the
    // chosen spawn order lexicographically on ties.
    // Epsilon is used for sufficiency and cost comparisons, never to quantize
    // arbitrary modded weights. Bounded sparse subset search is event-only.
    private static bool Earlier(Plan a, Plan b)
    {
        // Paths run newest-to-oldest by sorted index. The earliest
        // differing index wins; no temporary arrays or recursive walk.
        bool earlier = false;
        while (a.Index >= 0 && b.Index >= 0)
        {
            if (a.Index != b.Index) earlier = a.Index < b.Index;
            a = a.Previous;
            b = b.Previous;
        }
        return earlier;
    }

    private static bool Better(Plan a, Plan b) =>
        a.Total < b.Total - Epsilon ||
        (Math.Abs(a.Total - b.Total) <= Epsilon &&
            (a.Count < b.Count || (a.Count == b.Count && Earlier(a, b))));

    private static int OptimizeRank(List<MinionCandidate> candidates, int first, int end,
        double required, int prefixEnd)
    {
        var root = new Plan(null, -1, 0, 0);
        Plan best = root;
        for (int i = first; i < prefixEnd; i++)
            best = new(best, i, best.Count + 1, best.Total + candidates[i].Slots);
        // Always retain a sufficient strict plan; even if the search budget is
        // exhausted, consider every single victim before the bounded search.
        for (int i = first; i < end; i++)
        {
            double weight = candidates[i].Slots;
            if (weight + Epsilon < required) continue;
            var single = new Plan(root, i, 1, weight);
            if (Better(single, best)) best = single;
        }
        if (best.Count == 1 && Math.Abs(best.Total - required) <= Epsilon)
            return Promote(candidates, first, end, best);

        var states = new List<Plan> { root };
        var indices = new Dictionary<double, int> { [0d] = 0 };
        // Keep the snapshot local to this selection. Replacements in states
        // must not become inputs again for the same candidate.
        Plan[] before = Array.Empty<Plan>();
        int work = 0;
        bool bounded = false;
        for (int i = first; i < end && !bounded; i++)
        {
            int previousCount = states.Count;
            if (before.Length < previousCount) before = new Plan[states.Capacity];
            states.CopyTo(before);
            for (int j = 0; j < previousCount; j++)
            {
                if (++work > SmartWorkLimit) { bounded = true; break; }
                Plan previous = before[j];
                double total = previous.Total + candidates[i].Slots;
                int count = previous.Count + 1;
                if (total + Epsilon >= required)
                {
                    if (total <= best.Total + Epsilon)
                    {
                        var proposal = new Plan(previous, i, count, total);
                        if (Better(proposal, best)) best = proposal;
                    }
                    continue;
                }
                if (indices.TryGetValue(total, out int existing))
                {
                    if (count <= states[existing].Count)
                    {
                        var proposal = new Plan(previous, i, count, total);
                        if (Better(proposal, states[existing])) states[existing] = proposal;
                    }
                    continue;
                }
                if (states.Count >= SmartStateLimit) { bounded = true; break; }
                indices.Add(total, states.Count);
                states.Add(new(previous, i, count, total));
            }
        }
        return Promote(candidates, first, end, best);
    }

    // Keep the caller's prefix contract and stable kill order. The rest of
    // the rank is retained after the chosen prefix, not silently discarded.
    private static int Promote(List<MinionCandidate> candidates, int first, int end, Plan plan)
    {
        var selected = new bool[end - first];
        for (Plan node = plan; node.Index >= 0; node = node.Previous)
            selected[node.Index - first] = true;
        var ordered = new List<MinionCandidate>(end - first);
        for (int i = first; i < end; i++) if (selected[i - first]) ordered.Add(candidates[i]);
        for (int i = first; i < end; i++) if (!selected[i - first]) ordered.Add(candidates[i]);
        for (int i = first; i < end; i++) candidates[i] = ordered[i - first];
        return plan.Count;
    }
}
