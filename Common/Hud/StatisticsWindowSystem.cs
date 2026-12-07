using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// Independent local-only read-only window. No native hooks, shared docking,
// or forced preview planning. Same UI lifecycle and saved controls as MSL.
internal sealed class StatisticsWindowSystem : ModSystem
{
    internal static ModKeybind ToggleKey { get; private set; }
    internal static ModKeybind PrintKey { get; private set; }
    private UserInterface ui;
    private GameTime lastUpdate = new();
    private ulong lastCommitted;
    private bool committed, escapeWasDown, consumeEscape;

    public override void Load()
    {
        if (Main.dedServ) return;
        ToggleKey = KeybindLoader.RegisterKeybind(Mod, "ToggleBuffStatistics", Keys.None);
        PrintKey = KeybindLoader.RegisterKeybind(Mod, "PrintBuffStatistics", Keys.None);
        ui = new UserInterface();
    }

    internal static bool CanUseKeys() => BuffStatistics.TryLocalPlayer(out _) &&
        Main.hasFocus && !Main.drawingPlayerChat && !Main.editSign && !Main.editChest &&
        !Main.inFancyUI && !Main.mapFullscreen && !Main.ingameOptionsWindow &&
        !PlayerInput.WritingText && Main.CurrentInputTextTakerOverride == null && !PlayerInput.UsingGamepad;

    private bool CanPresent() => CanUseKeys() && ui?.CurrentState is StatisticsWindowState state && state.FitsViewport;

    // Only this mod's own overlapping surfaces yield their input.
    internal static bool PointerOwned => !Main.dedServ &&
        ModContent.GetInstance<StatisticsWindowSystem>().OwnsPointer;
    private bool OwnsPointer => CanPresent() && ui.CurrentState is StatisticsWindowState state && state.OwnsPointer;

    internal string PublicState => ui == null ? "Unavailable" : ui.CurrentState == null ? "Hidden" :
        PublicApiPolicy.HudState(true, CanPresent() && PublicApiPolicy.RecentCommit(committed, lastCommitted, Main.GameUpdateCount),
            !CanPresent() || !committed || !PublicApiPolicy.RecentCommit(committed, lastCommitted, Main.GameUpdateCount));

    internal void Toggle()
    {
        if (ui == null || !CanUseKeys()) return;
        if (ui.CurrentState != null) { Close(); return; }
        try { ui.SetState(new StatisticsWindowState(Mod, Close, () => ui.MousePosition)); }
        catch (Exception ex) { Fail(ex); }
    }

    private void Fail(Exception ex)
    {
        Mod.Logger.Warn("[SBM] Statistics window closed after " + ex.GetType().Name);
        Close();
    }

    private void Close()
    {
        committed = false;
        if (ui?.CurrentState is StatisticsWindowState state) state.Persist();
        ui?.SetState(null);
    }

    public override void PostUpdateInput()
    {
        if (Main.dedServ) return;
        bool down = Main.hasFocus && Keyboard.GetState().IsKeyDown(Keys.Escape);
        if (!down) consumeEscape = false;
        if (down && !escapeWasDown && CanPresent() &&
            ui?.CurrentState is StatisticsWindowState state && state.OwnsPointer)
        {
            Close();
            consumeEscape = true;
        }
        escapeWasDown = down;
        if (consumeEscape)
        {
            PlayerInput.Triggers.Current.Inventory = false;
            PlayerInput.Triggers.JustPressed.Inventory = false;
        }
    }

    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (ui?.CurrentState == null) return;
        if (!BuffStatistics.TryLocalPlayer(out _) || Main.inFancyUI || Main.mapFullscreen || Main.ingameOptionsWindow)
        { Close(); return; }
        if (!CanPresent())
        {
            committed = false;
            if (ui.CurrentState is StatisticsWindowState state) state.Suspend();
            return;
        }
        try { ui.Update(gameTime); }
        catch (Exception ex) { Fail(ex); }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (!CanPresent()) { committed = false; return; }
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0) { committed = false; return; }
        layers.Insert(index, new LegacyGameInterfaceLayer("SummonBuffManager: Statistics", () =>
        {
            committed = false;
            if (!CanPresent()) return true;
            try
            {
                ui.Draw(Main.spriteBatch, lastUpdate);
                lastCommitted = Main.GameUpdateCount;
                committed = true;
            }
            catch (Exception ex) { Fail(ex); }
            return true;
        }, InterfaceScaleType.UI));
    }

    public override void OnWorldUnload()
    {
        Close();
        escapeWasDown = consumeEscape = false;
    }

    public override void Unload()
    {
        OnWorldUnload();
        ToggleKey = PrintKey = null;
        ui = null;
    }
}

internal sealed class StatisticsWindowKeyPlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (!StatisticsWindowSystem.CanUseKeys() || Player.whoAmI != Main.myPlayer) return;
        if (StatisticsWindowSystem.PrintKey?.JustPressed == true)
            ModContent.GetInstance<StatisticsDiagnostics>().RequestPrint();
        if (StatisticsWindowSystem.ToggleKey?.JustPressed == true)
            ModContent.GetInstance<StatisticsWindowSystem>().Toggle();
    }
}
