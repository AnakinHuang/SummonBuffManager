namespace SummonBuffManager.Common.Hud;

// Presentation-only lifetime and input policy, independent of HUD ownership.
internal enum OwnStatusAction { None, Add, Refresh, Remove }
internal enum HudClickAction { Toggle, Retry, Ignore }

internal static class OwnStatusPolicy
{
    internal const int PreferredIndex = 4;
    internal const int Duration = 3600;
    internal const ulong RetryTicks = 60;

    internal static bool Due(bool attempted, ulong last, ulong now) =>
        !attempted || now < last || now - last >= RetryTicks;

    internal static OwnStatusAction Decide(bool show, bool alive, int own, int free, int remaining, bool due)
    {
        if (!show || !alive) return own >= 0 ? OwnStatusAction.Remove : OwnStatusAction.None;
        if (own >= 0) return remaining <= 120 ? OwnStatusAction.Refresh : OwnStatusAction.None;
        return free > 0 && due ? OwnStatusAction.Add : OwnStatusAction.None;
    }

    // A queued retry is never converted to a setting change across a context switch.
    internal static HudClickAction HudClick(NativeHudScope requested, NativeHudScope current)
    {
        if (requested != current) return HudClickAction.Ignore;
        return requested == NativeHudScope.None ? HudClickAction.Toggle : HudClickAction.Retry;
    }

    internal static bool LiveSlot(int[] types, int[] times, int type, int slot) =>
        types != null && times != null && type > 0 && slot >= 0 &&
        slot < types.Length && slot < times.Length && types[slot] == type && times[slot] > 0;
}
