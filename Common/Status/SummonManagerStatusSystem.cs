using System;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using SummonBuffManager.Common.Hud;

namespace SummonBuffManager.Common.Status;

// Independent of the HUD switch and optional LMC integration. The normal
// config transaction and existing HUD update own all mode transitions.
internal sealed class SummonManagerStatusSystem : ModSystem
{
    private int buffType;
    private bool registered, attempted, wasEnabled, togglePending;
    private ulong lastAdd;
    private NativeHudScope requestedScope;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        buffType = ModContent.BuffType<SummonManagerStatusBuff>();
        registered = StatusBuffRegistry.RegisterNativeAction(Mod, buffType,
            new StatusPlacement(true, OwnStatusPolicy.PreferredIndex));
        if (registered) Mod.Logger.Info("[SBM][STATUS] native action registered pin=True index=4");
        else Mod.Logger.Warn("[SBM][STATUS] native action registration rejected; native Buff remains available");
    }

    private static bool TryLocal(out Player player)
    {
        player = null;
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers) return false;
        player = Main.LocalPlayer;
        return player != null && player.active && player.whoAmI == Main.myPlayer;
    }

    internal void RequestToggle(int slot)
    {
        if (!TryLocal(out Player p) || p.dead || !ModContent.GetInstance<BuffHudConfig>().ShowStatusBuff ||
            !OwnStatusPolicy.LiveSlot(p.buffType, p.buffTime, buffType, slot)) return;
        // Native draw and committed compact input use the same callback.
        // Coalesce requests until the next game update, outside drawing.
        if (togglePending) return;
        requestedScope = ModContent.GetInstance<BuffHudPreviewSystem>().StatusRetryScope;
        togglePending = true;
    }

    private void ApplyToggle(Player player, BuffHudConfig config)
    {
        if (!togglePending) return;
        togglePending = false;
        if (player.dead || !config.ShowStatusBuff ||
            !OwnStatusPolicy.LiveSlot(player.buffType, player.buffTime, buffType, player.FindBuffIndex(buffType))) return;
        try
        {
            var hud = ModContent.GetInstance<BuffHudPreviewSystem>();
            var click = OwnStatusPolicy.HudClick(requestedScope, hud.StatusRetryScope);
            if (click == HudClickAction.Ignore) return;
            if (click == HudClickAction.Retry)
            {
                hud.RequestScopeCheck(requestedScope);
                return;
            }
            var pending = (BuffHudConfig)ConfigManager.GeneratePopulatedClone(config);
            pending.Enabled = !config.Enabled;
            var result = config.SaveChanges(pending, silent: true, broadcast: false);
            if (result == ConfigSaveResult.Success)
            {
                Mod.Logger.Info("[SBM][STATUS] HUD enabled=" + config.Enabled);
                return;
            }
            Mod.Logger.Warn("[SBM][STATUS] HUD setting save rejected: " + result);
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM][STATUS] HUD setting save failed: " + ex.GetType().Name);
        }
        Main.NewText(Language.GetTextValue("Mods.SummonBuffManager.StatusBuff.SaveFailed"), SummonBuffManager.Accent);
    }

    public override void PostUpdateEverything()
    {
        if (!TryLocal(out Player p) || buffType <= 0) { togglePending = false; return; }
        var config = ModContent.GetInstance<BuffHudConfig>();
        ApplyToggle(p, config);
        int length = Player.MaxBuffs;
        if (length <= 0 || p.buffType.Length != length || p.buffTime.Length != length) return;
        int own = -1, free = 0;
        for (int i = 0; i < length; i++)
        {
            int type = p.buffType[i];
            if (type == 0) free++;
            else if (type == buffType && own < 0) own = i;
        }
        bool show = config.ShowStatusBuff;
        ulong now = Main.GameUpdateCount;
        if (show != wasEnabled) { attempted = false; wasEnabled = show; }
        switch (OwnStatusPolicy.Decide(show, !p.dead, own, free, own >= 0 ? p.buffTime[own] : 0,
            OwnStatusPolicy.Due(attempted, lastAdd, now)))
        {
            case OwnStatusAction.Remove:
                p.DelBuff(own);
                attempted = true;
                lastAdd = now;
                break;
            case OwnStatusAction.Add:
                p.AddBuff(buffType, OwnStatusPolicy.Duration, quiet: true);
                attempted = true;
                lastAdd = now;
                break;
            case OwnStatusAction.Refresh:
                p.AddBuff(buffType, OwnStatusPolicy.Duration, quiet: true);
                break;
        }
    }

    private void ResetWorld()
    {
        attempted = wasEnabled = togglePending = false;
        requestedScope = NativeHudScope.None;
        lastAdd = 0;
    }

    public override void OnWorldLoad() => ResetWorld();
    public override void OnWorldUnload() => ResetWorld();
    public override void Unload()
    {
        if (registered) StatusBuffRegistry.Unregister(Mod, buffType);
        registered = false;
        buffType = 0;
        ResetWorld();
    }
}
