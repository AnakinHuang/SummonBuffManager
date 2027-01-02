using System;
using System.Collections.Generic;

namespace SummonBuffManager.Common.Hud;

// Shadow layout only. Sampled coordinates do not establish visible hitboxes.
internal readonly record struct NativeHudSample(int Slot, int Type, int X, int Y);
internal readonly record struct NativeHudPosition(GroupKey Key, int X, int Y);
internal readonly record struct NativeHudReservation(int X, int Y, int Width, int Height)
{
    internal bool Valid => Width > 0 && Height > 0 &&
        X >= 0 && Y >= 0 && (long)X + Width <= int.MaxValue && (long)Y + Height <= int.MaxValue;
    // Actual observed axis-aligned draw bounds; clip negative offscreen
    // portions, reject nonfinite or unrepresentable geometry.
    internal static NativeHudReservation FromBounds(double x, double y, double width, double height)
    {
        if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(width) || !double.IsFinite(height) ||
            width <= 0 || height <= 0) return default;
        double left = Math.Max(0, Math.Floor(x)), top = Math.Max(0, Math.Floor(y));
        double right = Math.Ceiling(x + width), bottom = Math.Ceiling(y + height);
        if (right <= left || bottom <= top || right > int.MaxValue || bottom > int.MaxValue) return default;
        return new((int)left, (int)top, (int)(right - left), (int)(bottom - top));
    }

    internal bool FitsViewport(int width, int height) =>
        Valid && (long)X + Width <= width && (long)Y + Height <= height;

    internal bool Intersects(NativeHudReservation other) =>
        Valid && other.Valid && X < (long)other.X + other.Width && other.X < (long)X + Width &&
        Y < (long)other.Y + other.Height && other.Y < (long)Y + Height;
}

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

    // Main.DrawBuffIcon uses FontAssets.ItemStack at 0.8. Fit the ink,
    // not the font's empty line spacing. Never squash glyphs on one axis.
    internal const float NativeLabelScale = 0.8f;
    internal static float CaptionScale(int pitch, int strip, float width, int inkHeight)
    {
        if (pitch <= 2 || strip <= 2 || !float.IsFinite(width) || width <= 0 || inkHeight <= 0)
            return 0f;
        return Math.Min(NativeLabelScale, Math.Min((pitch - 2f) / width, (strip - 1f) / inkHeight));
    }

    internal static float CaptionOffset(int strip, int top, int bottom, float scale)
    {
        // Keep the native baseline (icon bottom) whenever it fits.
        float low = -top * scale;
        float high = strip - bottom * scale;
        return Math.Clamp(0f, low, Math.Max(low, high));
    }

    // The centered slot ratio and its one-pixel outline remain within
    // the native pitch. Reserve that complete visual footprint
    // without changing the existing interactive icon/lower-counter rectangle.
    internal static NativeHudReservation SummonFootprint(int x, int y, bool equipment)
    {
        int width = equipment ? NativeCompactPolicy.EquipmentStep : 38;
        int height = equipment ? NativeCompactPolicy.EquipmentStep : 50;
        int inset = (width - 32) / 2;
        return x < inset ? default : new(x - inset, y, width, height);
    }

    internal static NativeHudReservation[] Reservations(IReadOnlyList<NativeVisibilitySample> samples, bool equipment)
    {
        var reserved = new List<NativeHudReservation>();
        foreach (var sample in samples)
        {
            if (!sample.Passthrough) continue;
            var native = new NativeHudReservation(Math.Max(0, sample.Native.X - (equipment ? 7 : 0)),
                sample.Native.Y, equipment ? 46 : 38, equipment ? 46 : 50);
            if (native.Valid) reserved.Add(native);
            if (sample.Reservation.Valid) reserved.Add(sample.Reservation);
            if (sample.IconReservation.Valid) reserved.Add(sample.IconReservation);
            if (sample.DurationReservation.Valid) reserved.Add(sample.DurationReservation);
        }
        return reserved.ToArray();
    }

    // Geometry only, never an alternative membership/authority decision.
    // Normal recovery extends the observed region by one row/column.
    // Experimental ownership may continue farther in the native direction.
    // Every known occupied cell is skipped, no repeated interactive targets.
    internal static bool TryReflow(IReadOnlyList<NativeHudSample> samples,
        IReadOnlyList<BuffGroup> groups, bool equipment, int viewportWidth, int viewportHeight,
        out NativeHudPosition[] positions, bool extended = false, IReadOnlyList<NativeHudReservation> reserved = null)
    {
        positions = Array.Empty<NativeHudPosition>();
        if (groups.Count == 0) return true;
        if (samples.Count == 0 || groups.Count > samples.Count ||
            viewportWidth < (equipment ? 53 : 38) || viewportHeight < (equipment ? 46 : 50) ||
            groups.Count > 256 || samples.Count > 256) return false;
        var members = new Dictionary<int, int>();
        int lowX = int.MaxValue, highX = 0, highY = 0;
        foreach (var sample in samples)
        {
            if (sample.Slot < 0 || sample.Type <= 0 || sample.X < 0 || sample.Y < 0 ||
                !members.TryAdd(sample.Slot, sample.Type)) return false;
            lowX = Math.Min(lowX, sample.X);
            highX = Math.Max(highX, sample.X);
            highY = Math.Max(highY, sample.Y);
        }
        var seen = new HashSet<int>();
        var keys = new HashSet<GroupKey>();
        foreach (var group in groups)
        {
            if (group.Children.Length == 0 || !keys.Add(group.Key)) return false;
            foreach (var entry in group.Children)
                if (!members.TryGetValue(entry.Slot, out int type) || type != entry.Type || !seen.Add(entry.Slot))
                    return false;
        }
        if (seen.Count != members.Count) return false;

        int sx = equipment ? 46 : 38, sy = equipment ? 46 : 50;
        int maxX = viewportWidth - sx, maxY = viewportHeight - sy;
        int x0 = Math.Clamp(samples[0].X, equipment ? 7 : 0, maxX);
        int y0 = Math.Clamp(samples[0].Y, 0, maxY);
        int endY = extended ? maxY : (int)Math.Min(maxY, Math.Max((long)y0, (long)highY) + sy);
        int endX = extended ? (equipment ? 7 : maxX) :
            equipment ? (int)Math.Max(7, Math.Min((long)x0, (long)lowX) - sx) :
            (int)Math.Min(maxX, Math.Max((long)x0, (long)highX) + sx);
        int across = equipment ? (x0 - endX) / sx + 1 : (endX - x0) / sx + 1;
        int down = (endY - y0) / sy + 1;
        long limit = Math.Min(4096L, (long)across * down);
        var result = new List<NativeHudPosition>(groups.Count);
        for (long i = 0; i < limit && result.Count < groups.Count; i++)
        {
            int x = equipment ? x0 - (int)(i / down) * sx : x0 + (int)(i % across) * sx;
            int y = equipment ? y0 + (int)(i % down) * sy : y0 + (int)(i / across) * sy;
            var cell = groups[result.Count].IsSummon
                ? SummonFootprint(x, y, equipment)
                : new NativeHudReservation(x - (equipment ? 7 : 0), y, sx, sy);
            bool free = cell.FitsViewport(viewportWidth, viewportHeight);
            if (free && reserved != null)
                foreach (var other in reserved)
                    if (cell.Intersects(other)) { free = false; break; }
            if (free) result.Add(new(groups[result.Count].Key, x, y));
        }
        if (result.Count != groups.Count) return false;
        positions = result.ToArray();
        return true;
    }
}
