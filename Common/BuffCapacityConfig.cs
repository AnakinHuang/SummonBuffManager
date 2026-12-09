using SummonBuffManager.Common.Hud;
using System.ComponentModel;
using Terraria.Localization;
using SummonBuffManager.Common.Minions;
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
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int TotalBuffSlots = CapacityPolicy.Default;

    [DefaultValue(true)]
    [ReloadRequired]
    [BackgroundColor(116, 46, 53)]
    public bool ExactCapacity = true;

    public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
    {
        if (pendingConfig is BuffCapacityConfig && MinionAuthorityConfig.CanRequest(whoAmI))
            return base.AcceptClientChanges(pendingConfig, whoAmI, ref message);
        message = NetworkText.FromKey("Mods.SummonBuffManager.Authority.HostOnly");
        return false;
    }
}
