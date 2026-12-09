using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

internal sealed class WelcomePlayer : ModPlayer
{
    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.SummonBuffManager.Welcome." + key, args);

    private static void AddBinding(List<string> hints, ModKeybind binding, string key)
    {
        if (binding == null)
            return;
        string[] keys = binding.GetAssignedKeys().Concat(binding.GetAssignedKeys(InputMode.XBoxGamepad))
            .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct().ToArray();
        if (keys.Length > 0)
            hints.Add(L(key, string.Join(" / ", keys)));
    }

    private const int WelcomeDelayTicks = 30;
    private int pendingTicks;
    private static WelcomePlayer pendingOwner;

    internal static void ClearPending()
    {
        if (pendingOwner != null) pendingOwner.pendingTicks = 0;
        pendingOwner = null;
    }
    private bool IsLocalWorldPlayer => !Main.dedServ && !Main.gameMenu &&
        Main.netMode != NetmodeID.Server && Player.whoAmI == Main.myPlayer &&
        Player.active && ReferenceEquals(Player, Main.LocalPlayer);

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer)
            return;
        ClearPending();
        if (!ModContent.GetInstance<BuffHudConfig>().ShowWelcomeMessage) return;
        pendingOwner = this;
        pendingTicks = WelcomeDelayTicks;
    }

    public override void PlayerDisconnect()
    {
        if (ReferenceEquals(pendingOwner, this)) ClearPending();
    }

    public override void PostUpdate()
    {
        if (pendingTicks <= 0 || !ReferenceEquals(pendingOwner, this)) return;
        if (!IsLocalWorldPlayer || !ModContent.GetInstance<BuffHudConfig>().ShowWelcomeMessage)
        {
            ClearPending();
            return;
        }
        if (--pendingTicks != 0) return;
        ClearPending();
        var settings = ModContent.GetInstance<BuffHudConfig>();
        var hints = new List<string>();
        if (settings.Enabled && settings.NativeIntegration)
        {
            hints.Add(L("Groups"));
            hints.Add(L("Cancel"));
        }
        AddBinding(hints, StatisticsWindowSystem.ToggleKey, "Toggle");
        AddBinding(hints, StatisticsWindowSystem.PrintKey, "Print");
        if (settings.Enabled) hints.Add(L("Preview"));
        hints.Add(L("Command"));
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} [c/AAAAAA:- v{Mod.Version}]\n[c/E3C989:{L("Greeting")}]\n{string.Join("\n", hints)}",
            new Color(240, 166, 110));
    }
}

internal sealed class WelcomeLifecycle : ModSystem
{
    public override void OnWorldUnload() => WelcomePlayer.ClearPending();
    public override void Unload() => WelcomePlayer.ClearPending();
}
