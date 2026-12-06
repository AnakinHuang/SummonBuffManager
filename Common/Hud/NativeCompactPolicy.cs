using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

internal readonly record struct NativeDrawCount(int Slot, int Icons, int Times);

// Validate the complete captured command set before sending any replacement draw.
// No Terraria dependency and no claim that GPU submission can be rolled back.
internal static class NativeCompactPolicy
{
    internal static bool AllowNativeHit(bool capturing, bool nativeHit) => !capturing && nativeHit;

    internal static string Reject(bool valid, bool hover, IReadOnlyList<NativeVisibilitySample> samples,
        IReadOnlyList<NativeDrawCount> counts, int groups)
    {
        if (!valid) return "invalid-frame";
        if (hover) return "native-hover";
        var slots = new Dictionary<int, NativeDrawCount>();
        foreach (var count in counts)
            if (count.Slot < 0 || !slots.TryAdd(count.Slot, count)) return "command-membership";
        var seen = new HashSet<int>();
        int visible = 0;
        foreach (var sample in samples)
        {
            if (!seen.Add(sample.Native.Slot)) return "command-membership";
            if (sample.PreCount != 1 || sample.PostCount != 1) return "callback-mismatch";
            slots.TryGetValue(sample.Native.Slot, out var count);
            if (!sample.Allowed)
            {
                if (!sample.EmptyHitbox || count.Icons != 0 || count.Times != 0)
                    return "veto-with-draw";
                continue;
            }
            if (sample.EmptyHitbox || sample.Adjusted || count.Icons != 1 || count.Times < 0 || count.Times > 1)
                return "unexpected-native-draw";
            visible++;
        }
        foreach (var slot in slots.Keys)
            if (!seen.Contains(slot)) return "command-membership";
        if (groups <= 0 || groups >= visible) return "no-compaction";
        return null;
    }
}
