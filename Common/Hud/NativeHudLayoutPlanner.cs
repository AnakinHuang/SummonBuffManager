using System;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

// Shadow layout only. Sampled coordinates do not establish visible hitboxes.
internal readonly record struct NativeHudSample(int Slot, int Type, int X, int Y);
internal readonly record struct NativeHudPosition(GroupKey Key, int X, int Y);

internal static class NativeHudLayoutPlanner
{
    internal static bool TryPlan(bool enabled, IReadOnlyList<NativeHudSample> samples,
        IReadOnlyList<BuffGroup> groups, out NativeHudPosition[] positions, out string reason, bool reuseEquipmentCells = false)
    {
        positions = Array.Empty<NativeHudPosition>();
        reason = "master-disabled";
        if (!enabled) return false;
        reason = "no-sample";
        if (samples.Count == 0) return false;
        var native = new Dictionary<int, int>();
        var coordinates = new HashSet<(int X, int Y)>();
        var cells = new List<NativeHudSample>(samples.Count);
        foreach (var sample in samples)
        {
            reason = "invalid-sample";
            if (sample.Slot < 0 || sample.Type <= 0 || sample.X < 0 || sample.Y < 0)
                return false;
            reason = "duplicate-native-slot";
            if (!native.TryAdd(sample.Slot, sample.Type)) return false;
            reason = "ambiguous-native-coordinate";
            if (coordinates.Add((sample.X, sample.Y))) cells.Add(sample);
            else if (!reuseEquipmentCells) return false;
        }
        var seen = new HashSet<int>();
        var keys = new HashSet<GroupKey>();
        foreach (var group in groups)
        {
            reason = "invalid-group";
            if (group.Children.Length == 0 || !keys.Add(group.Key)) return false;
            foreach (var child in group.Children)
            {
                reason = "membership-mismatch";
                if (!native.TryGetValue(child.Slot, out int type) || type != child.Type ||
                    !seen.Add(child.Slot)) return false;
            }
        }
        reason = "membership-mismatch";
        if (seen.Count != native.Count || groups.Count > samples.Count) return false;
        // Keep the complete slot/type membership; only the destination cells
        // are coalesced for an independently reviewed equipment grid.
        reason = "ambiguous-native-coordinate";
        if (groups.Count > cells.Count) return false;
        var planned = new NativeHudPosition[groups.Count];
        for (int i = 0; i < planned.Length; i++)
            planned[i] = new(groups[i].Key, cells[i].X, cells[i].Y);
        positions = planned;
        reason = "shadow-ready";
        return true;
    }
}
