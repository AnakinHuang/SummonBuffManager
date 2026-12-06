using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common;

[BackgroundColor(73, 53, 42, 216)]
public sealed class BuffCapacityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("Capacity")]
    [DefaultValue(CapacityPolicy.Default)]
    [Range(44, 200)]
    [Increment(1)]
    [ReloadRequired]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    public int TotalBuffSlots = CapacityPolicy.Default;

    [DefaultValue(true)]
    [ReloadRequired]
    [BackgroundColor(116, 46, 53)]
    public bool ExactCapacity = true;
}
