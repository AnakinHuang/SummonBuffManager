using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// An additive, opt-in preview. The native buff bar and its input remain intact.
// No rendering detour in the preview. Optional diagnostics forward native calls unchanged.
internal sealed class BuffHudPreviewSystem : ModSystem
{
    private UserInterface ui;
    private GameTime lastUpdate = new();
    private string layerNames = "";
    private NativeBuffProbe probe;

    public override void Load()
    {
        if (!Main.dedServ)
            ui = new UserInterface();
    }

    internal void Toggle()
    {
        if (ui == null || Main.gameMenu)
            return;
        if (ui.CurrentState != null)
            Close();
        else
            ui.SetState(new BuffHudPreviewState(Close, () => ui.MousePosition));
    }

    internal void Close() => ui?.SetState(null);

    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (probe != null)
        {
            probe.Flush();
            if (probe.Finished)
                StopProbe();
        }
        if (ui?.CurrentState == null)
            return;
        if (Main.gameMenu || Main.inFancyUI || Main.mapFullscreen)
        {
            Close();
            return;
        }
        if (Main.hasFocus && !Main.ingameOptionsWindow)
            ui.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (ui == null)
            return;
        // Capture the installed layer names only when an audit is requested.
        if (auditRequested)
        {
            auditRequested = false;
            layerNames = string.Join(" | ", layers.ConvertAll(layer => layer.Name));
            Mod.Logger.Info("[SBM HUD audit] " + layerNames);
        }
        if (ui.CurrentState == null || Main.ingameOptionsWindow)
            return;
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0)
        {
            Close();
            return;
        }
        layers.Insert(index, new LegacyGameInterfaceLayer("SummonBuffManager: HUD Preview", () =>
        {
            ui?.Draw(Main.spriteBatch, lastUpdate);
            return true;
        }, InterfaceScaleType.UI));
    }

    private bool auditRequested;
    internal void Audit()
    {
        auditRequested = true;
        var method = typeof(Main).GetMethod("DrawBuffIcon",
            new[] { typeof(int), typeof(int), typeof(int), typeof(int) });
        var bytes = method?.GetMethodBody()?.GetILAsByteArray();
        string signature = method?.ToString() ?? "missing";
        string digest = bytes == null ? "unavailable" :
            Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
        Mod.Logger.Info("[SBM HUD audit] DrawBuffIcon: " + signature + "; IL SHA256: " + digest);
    }

    internal bool StartProbe()
    {
        StopProbe();
        if (ui == null || Main.gameMenu)
            return false;
        try
        {
            probe = new NativeBuffProbe(message => Mod.Logger.Info(message));
            return true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM HUD probe] unavailable: " + ex.GetType().Name);
            return false;
        }
    }

    internal void StopProbe()
    {
        if (probe == null)
            return;
        try { probe.Flush(); }
        finally
        {
            probe.Dispose();
            probe = null;
        }
        Mod.Logger.Info("[SBM HUD probe] stopped");
    }

    public override void OnWorldUnload()
    {
        StopProbe();
        Close();
        auditRequested = false;
        layerNames = "";
    }

    public override void Unload()
    {
        OnWorldUnload();
        ui = null;
    }
}
