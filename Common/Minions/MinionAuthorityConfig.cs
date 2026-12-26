using System.ComponentModel;
using Terraria;
using Terraria.Localization;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace SummonBuffManager.Common.Minions;

[BackgroundColor(73, 53, 42, 216)]
public sealed class MinionAuthorityConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("ServerSettings")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool RestrictServerConfigChanges = true;

    [Header("Policy")]
    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool AllowPriority = true;

    [DefaultValue(true)]
    [BackgroundColor(101, 70, 50, 224)]
    public bool AllowSentryPriority = true;

    public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message)
    {
        if (pendingConfig is MinionAuthorityConfig pending &&
            CanRequest(whoAmI, pending.RestrictServerConfigChanges))
            return base.AcceptClientChanges(pendingConfig, whoAmI, ref message);

        message = NetworkText.FromKey("Mods.SummonBuffManager.Authority.HostOnly");
        return false;
    }

    // One authoritative protection for both ServerSide pages.
    internal static bool GuestEditsAllowed =>
        ModContent.GetInstance<MinionAuthorityConfig>()?.RestrictServerConfigChanges == false;

    internal static bool CanRequest(int whoAmI, bool? proposedRestriction = null)
    {
        if (Main.netMode != NetmodeID.Server || whoAmI < 0 || whoAmI >= Main.maxPlayers ||
            whoAmI >= Main.player.Length || !Main.player[whoAmI].active)
            return false;

        var current = ModContent.GetInstance<MinionAuthorityConfig>();
        if (current == null)
            return false;
        bool host = whoAmI < Main.countsAsHostForGameplay.Length && Main.countsAsHostForGameplay[whoAmI];
        return host || (!current.RestrictServerConfigChanges &&
            (!proposedRestriction.HasValue || proposedRestriction.Value == current.RestrictServerConfigChanges));
    }
}
