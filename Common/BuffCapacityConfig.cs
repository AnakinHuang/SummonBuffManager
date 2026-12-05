using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace BuffSummonManager.Common;

[BackgroundColor(73, 53, 42, 216)]
public sealed class BuffCapacityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("Capacity")]
    [DefaultValue(200)]
    [Range(44, 200)]
    [Increment(1)]
    [ReloadRequired]
    [BackgroundColor(101, 70, 50, 224)]
    [SliderColor(240, 166, 110)]
    public int TotalBuffSlots = 200;

    [DefaultValue(false)]
    [ReloadRequired]
    [BackgroundColor(116, 46, 53)]
    public bool ExactCapacity;
}
