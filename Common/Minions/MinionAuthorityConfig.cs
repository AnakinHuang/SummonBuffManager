using System.ComponentModel;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace BuffSummonManager.Common.Minions;

[BackgroundColor(73, 53, 42, 216)]
public sealed class MinionAuthorityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("Policy")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool AllowPriority = true;

    public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
    {
        if (whoAmI >= 0 && whoAmI < Main.maxPlayers &&
            whoAmI < Main.countsAsHostForGameplay.Length && Main.countsAsHostForGameplay[whoAmI])
            return true;

        message = NetworkText.FromKey("Mods.BuffSummonManager.Diagnostics.HostOnly");
        return false;
    }
}
