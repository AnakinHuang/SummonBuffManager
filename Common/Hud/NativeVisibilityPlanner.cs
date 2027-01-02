using System;
using System.Collections.Generic;
using System.Linq;

namespace SummonBuffManager.Common.Hud;

// Pure candidate plan. A veto with an empty hitbox is not proof that
// custom drawing did not occur. Never authorize suppression here.
internal readonly record struct NativeVisibilitySample(NativeHudSample Native,
    int PreCount, int PostCount, bool Allowed, bool EmptyHitbox, bool Adjusted,
    bool Passthrough = false, NativeHudReservation Reservation = default,
    NativeHudReservation IconReservation = default, NativeHudReservation DurationReservation = default);

// Compare slot identities, not remaining durations. The same storage is reused
// for the automatic probe's lifetime. Only inspect mismatches before a replay.
internal sealed class NativeBuffFrame
{
    private int[] before = Array.Empty<int>();

    private static int ActiveType(int[] types, int[] times, int slot) =>
        times[slot] > 0 ? types[slot] : 0;

    internal int InitialType(int slot) => slot >= 0 && slot < before.Length ? before[slot] : 0;

    internal void Capture(int[] types, int[] times)
    {
        int length = types != null && times != null && types.Length == times.Length ? types.Length : 0;
        if (before.Length != length) before = new int[length];
        for (int i = 0; i < length; ++i)
            before[i] = ActiveType(types, times, i);
    }

    // Both native bars can still draw an expired type. Never manufacture a
    // managed member for that icon. Its native drawing and hitbox remain reserved.
    internal static bool Expired(int[] types, int[] times, int slot, int type) =>
        types != null && times != null && types.Length == times.Length &&
        slot >= 0 && slot < types.Length && type > 0 && types[slot] == type && times[slot] <= 0;

    internal bool Changed(IReadOnlyList<NativeVisibilitySample> samples, int[] types, int[] times,
        out int slot, out int previous, out int current)
    {
        slot = -1;
        previous = current = 0;
        if (before.Length == 0 || types == null || times == null ||
            before.Length != types.Length || before.Length != times.Length) return false;
        var seen = new HashSet<int>();
        foreach (var item in samples)
        {
            var n = item.Native;
            if (n.Type <= 0 || n.Slot < 0 || n.Slot >= types.Length || !seen.Add(n.Slot) ||
                n.X < 0 || n.Y < 0 || item.PreCount != 1 || item.PostCount != 1 ||
                (!item.Passthrough && (item.Allowed ? item.EmptyHitbox || item.Adjusted : !item.EmptyHitbox)))
                return false;
            int live = ActiveType(types, times, n.Slot);
            if (live != n.Type && slot < 0)
                (slot, previous, current) = (n.Slot, n.Type, live);
        }
        for (int i = 0; i < types.Length; ++i)
        {
            int live = ActiveType(types, times, i);
            if (live <= 0 || seen.Contains(i)) continue;
            // A stable live slot omitted by a foreign draw is not a transition.
            if (live == before[i])
            {
                (slot, previous, current) = (i, 0, live);
                return false;
            }
            if (slot < 0) (slot, previous, current) = (i, before[i], live);
        }
        return slot >= 0;
    }
}

internal static class NativeVisibilityPlanner
{
    internal static bool TryPlan(bool enabled, IReadOnlyList<NativeVisibilitySample> samples,
        IReadOnlyList<BuffGroup> allGroups, GroupOptions options,
        out BuffGroup[] visibleGroups, out NativeHudPosition[] positions, out string reason, bool reuseEquipmentCells = false, bool experimentalEquipment = false,
        bool ownership = false, bool equipment = false, int viewportWidth = 0, int viewportHeight = 0,
        bool extended = false, int[] nativeTypes = null, int[] nativeTimes = null)
    {
        visibleGroups = Array.Empty<BuffGroup>();
        positions = Array.Empty<NativeHudPosition>();
        reason = "master-disabled";
        if (!enabled || !options.Enabled) return false;
        reason = "no-sample";
        if (samples.Count == 0) return false;
        var entries = new Dictionary<int, BuffEntry>();
        var keys = new HashSet<GroupKey>();
        foreach (var group in allGroups)
        {
            reason = "invalid-group";
            if (!keys.Add(group.Key) || group.Children.Length == 0) return false;
            foreach (var entry in group.Children)
                if (!entries.TryAdd(entry.Slot, entry)) return false;
        }
        var seen = new HashSet<int>();
        int nativeOnly = 0;
        var visible = new List<NativeHudSample>();
        var children = new List<BuffEntry>();
        foreach (var item in samples)
        {
            var sample = item.Native;
            reason = "invalid-sample";
            if (sample.Slot < 0 || sample.Type <= 0 || sample.X < 0 || sample.Y < 0) return false;
            reason = "membership-mismatch";
            if (!seen.Add(sample.Slot)) return false;
            if (!entries.TryGetValue(sample.Slot, out var entry))
            {
                if (!item.Passthrough || !NativeBuffFrame.Expired(nativeTypes, nativeTimes, sample.Slot, sample.Type))
                    return false;
                nativeOnly++;
            }
            else if (entry.Type != sample.Type) return false;
            reason = "callback-mismatch";
            if (item.PreCount != 1 || item.PostCount != 1) return false;
            if (item.Passthrough) continue;
            if (!item.Allowed)
            {
                reason = "custom-draw-veto";
                if (!item.EmptyHitbox) return false;
                continue;
            }
            reason = "adjusted-visible";
            if (item.EmptyHitbox || item.Adjusted) return false;
            visible.Add(sample);
            children.Add(entry);
        }
        reason = "membership-mismatch";
        if (seen.Count != entries.Count + nativeOnly) return false;
        if (visible.Count == 0)
        {
            reason = "all-hidden-candidate";
            return true;
        }
        var groups = BuffGrouping.Build(children, options);
        // Restore metadata by exact numbered identity, not the first custom group.
        var custom = allGroups.Where(g => g.Key.Kind == GroupKind.Custom).ToDictionary(g => g.Key);
        for (int i = 0; i < groups.Length; i++)
            if (groups[i].Key.Kind == GroupKind.Custom)
            {
                if (!custom.TryGetValue(groups[i].Key, out var source))
                {
                    reason = "custom-identity-mismatch";
                    return false;
                }
                groups[i] = groups[i] with { CustomName = source.CustomName, CustomIcon = source.CustomIcon, CustomColorHex = source.CustomColorHex };
            }
        // Validate the raw grid including vetoed calls for known layout
        // changes. Only permitted members and their observed cells are used.
        bool reuse = reuseEquipmentCells && (ownership && !equipment ||
            NativeCompactPolicy.EquipmentLayoutAccepted(samples, true, experimentalEquipment));
        if (!NativeHudLayoutPlanner.TryPlan(true, visible, groups, out positions, out reason, reuse))
        {
            if ((!ownership && !samples.Any(s => s.Passthrough)) || !reuse ||
                !NativeCompactPolicy.LayoutRejectionCanRetry(reason) ||
                !NativeHudLayoutPlanner.TryReflow(visible, groups, equipment, viewportWidth, viewportHeight,
                    out positions, extended, NativeHudLayoutPlanner.Reservations(samples, equipment)))
                return false;
        }
        visibleGroups = groups;
        reason = "visible-candidate-only";
        return true;
    }
}
