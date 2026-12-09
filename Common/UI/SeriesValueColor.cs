using Microsoft.Xna.Framework;

namespace AnakinsQoL.Internal;

// Presentation only; use stable provider identity, never translated text or
// the host window palette. Unknown providers retain the caller's fallback.
internal static class SeriesValueColor
{
    internal static Color ForOwner(string owner, Color fallback) => owner switch
    {
        "SummonBuffManager" => new Color(240, 166, 110),
        "MovementSpeedLimiter" => new Color(110, 215, 180),
        "LiveModConfig" => new Color(131, 185, 245),
        "ProjectileEffectOpacity" => new Color(189, 163, 245),
        "EquipmentVanitySwitch" => new Color(242, 154, 174),
        _ => fallback
    };
}
