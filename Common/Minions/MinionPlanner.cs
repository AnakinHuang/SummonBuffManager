using System;
using System.Collections.Generic;

namespace BuffSummonManager.Common.Minions;

// Pure selection logic, independent of Terraria. No gameplay mutations.
internal readonly record struct MinionCandidate(
    int Slot, int Identity, int Type, long Sequence, float Slots, int Rank);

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

    internal static int Compare(MinionCandidate a, MinionCandidate b)
    {
        int rank = a.Rank.CompareTo(b.Rank);
        if (rank != 0)
            return rank;
        int sequence = a.Sequence.CompareTo(b.Sequence);
        return sequence != 0 ? sequence : a.Slot.CompareTo(b.Slot);
    }

    // Returns the prefix length of a sufficient sorted plan, or zero.
    // Never return a partial plan when protected/untracked minions prevent it.
    internal static int Select(List<MinionCandidate> candidates, double deficit)
    {
        if (!double.IsFinite(deficit) || deficit <= Epsilon)
            return 0;

        candidates.Sort(Compare);
        double freed = 0;
        for (int i = 0; i < candidates.Count; i++)
        {
            float weight = candidates[i].Slots;
            if (!float.IsFinite(weight) || weight <= 0)
                return 0;

            freed += weight;
            if (freed + Epsilon >= deficit)
                return i + 1;
        }
        return 0;
    }
}
