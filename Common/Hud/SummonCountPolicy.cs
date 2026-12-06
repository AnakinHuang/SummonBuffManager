using System;
using System.Globalization;

namespace SummonBuffManager.Common.Hud;

// Pure production formatter and narrowly bounded metadata pattern check.
internal static class SummonCountPolicy
{
    internal static string Format(int? count, int? capacity, bool approximate)
    {
        if (!count.HasValue || count.Value < 0) return "?/?";
        string number = count.Value.ToString(CultureInfo.InvariantCulture);
        string limit = capacity.HasValue && capacity.Value >= 0
            ? capacity.Value.ToString(CultureInfo.InvariantCulture) : "?";
        return number + (approximate ? "*" : "") + "/" + limit;
    }

    internal static bool TryReadDirectCall(byte[] il, out int token)
    {
        token = 0;
        if (il == null || il.Length != 6 || il[0] != 0x28 || il[5] != 0x2A) return false;
        token = il[1] | il[2] << 8 | il[3] << 16 | il[4] << 24;
        // Generic calls use a MethodSpec token. Semantic target validation
        // is still required by the registry adapter.
        return (token & unchecked((int)0xFF000000)) == 0x2B000000 &&
            (token & 0x00FFFFFF) != 0;
    }
}
