using System;

namespace SummonBuffManager.Common;

// tModLoader 1.4.4: Player.MaxBuffs = 44 + maximum extra request.
internal static class CapacityPolicy
{
    internal const int NativeSlots = 44;
    internal const int Maximum = 200;
    internal const int Default = 99;

    internal static int Normalize(int total) => Math.Clamp(total, NativeSlots, Maximum);

    internal static uint Extra(int total) => (uint)(Normalize(total) - NativeSlots);
}
