using System;

namespace SummonBuffManager.Common.Hud;

// Diagnostic evidence only: never convert observed projectile weights into
// logical summon units or a per-type limit.
internal static class SummonAccountingPolicy
{
    internal readonly record struct WeightEvidence(int Count, int Valid, int Invalid, double Sum, double Min, double Max)
    {
        internal WeightEvidence Add(float weight)
        {
            if (!float.IsFinite(weight) || weight < 0f)
                return this with { Count = Count + 1, Invalid = Invalid + 1 };
            return new(Count + 1, Valid + 1, Invalid, Sum + weight,
                Valid == 0 ? weight : Math.Min(Min, weight),
                Valid == 0 ? weight : Math.Max(Max, weight));
        }
    }

    internal static bool SlotCandidate(bool minion, bool sentry) => minion && !sentry;

    // Nearest-rank percentile of sorted nonnegative samples. Eight replay
    // samples describe a microbenchmark, not a frame-time distribution.
    internal static long NearestRank(long[] sorted, int percent)
    {
        if (sorted == null || sorted.Length == 0 || percent < 1 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent));
        return sorted[(int)Math.Ceiling(sorted.Length * (double)percent / 100) - 1];
    }
}
