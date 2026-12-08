using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using SummonBuffManager.Common;
using SummonBuffManager.Common.Hud;

namespace SummonBuffManager;

public sealed class SummonBuffManager : Mod
{
    private ExactCapacityHook exactHook;
    internal static readonly Color Accent = new(240, 166, 110);

    public override uint ExtraPlayerBuffSlots => CapacityPolicy.Extra(RequestedCapacity);

    internal static int RequestedCapacity => CapacityPolicy.Normalize(
        ModContent.GetInstance<BuffCapacityConfig>()?.TotalBuffSlots ?? CapacityPolicy.Default);

    public override void Load()
    {
        var config = ModContent.GetInstance<BuffCapacityConfig>();
        if (config.ExactCapacity)
            exactHook = new ExactCapacityHook(RequestedCapacity);
    }

    public override void PostSetupContent()
    {
        int requested = RequestedCapacity;
        int actual = Player.MaxBuffs;
        bool exact = ModContent.GetInstance<BuffCapacityConfig>().ExactCapacity;
        // The loader has already decided the capacity. Never write to live arrays.
        if ((exact && (exactHook == null || !exactHook.Applied || actual != requested)) || actual < requested)
            throw new InvalidOperationException($"SBM capacity verification failed: requested {requested}, actual {actual}, exact {exact}. Disable experimental exact mode and reload; check other capacity mods.");

        Logger.Info($"[SBM] Buff capacity: requested {requested}, actual {actual}, exact mode {exact}.");
        if (actual > requested)
            Logger.Warn("[SBM] A different mod requested more buff slots; native maximum mode preserves the larger capacity.");
        if (ModLoader.HasMod("LansUnlimitedBuffSlots"))
            Logger.Warn("[SBM] Lan's Unlimited Buff Slots is loaded. Its independent buff-pruning behavior may still remove buffs; SBM does not suppress it.");
        // The optional LMC registration declares a scalar editor; it never
        // executes the native UI from LMC and introduces no mod dependency.
        if (!Main.dedServ && ModLoader.TryGetMod("LiveModConfig", out var lmc))
        {
            try
            {
                if (lmc.Call("GetScalarEditorApiVersion") is int version && version == 1 &&
                    lmc.Call("RegisterScalarEditor", this, typeof(CustomTitleColorElement), typeof(Color)) is true &&
                    lmc.Call("RegisterScalarEditor", this, typeof(CustomTitleNameElement), typeof(string)) is true)
                {
                    Logger.Info("[SBM] Registered custom title RGB and name scalar editors with LMC.");
                    bool paired = (lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.CustomGroupName), nameof(BuffHudConfig.CustomGroupColor)) is true) &
                        (lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.Custom2GroupName), nameof(BuffHudConfig.Custom2GroupColor)) is true) &
                        (lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.Custom3GroupName), nameof(BuffHudConfig.Custom3GroupColor)) is true);
                    if (paired) Logger.Info("[SBM] Registered three linked name palettes with LMC.");
                    else Logger.Info("[SBM] Optional LMC text palette API unavailable; scalar editors remain available.");
                }
                else Logger.Warn("[SBM] LMC scalar editor registration unavailable; native RGB editor remains available.");
            }
            catch (Exception ex) { Logger.Warn("[SBM] LMC scalar editor registration failed: " + ex.GetType().Name); }
            // Keep the optional new catalog independent of older scalar/palette APIs.
            try
            {
                if (lmc.Call("RegisterScalarEditor", this, typeof(TrustedCatalogElement), typeof(bool)) is true &&
                    lmc.Call("RegisterTooltipCatalog", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.TrustedHudHookAllowlist), NativeCompactPolicy.TrustedCatalog.Split('\n')) is true)
                    Logger.Info("[SBM] Registered paged trusted HUD catalog with LMC.");
                else Logger.Warn("[SBM] LMC paged trusted HUD catalog unavailable; native and chat catalog remain available.");
            }
            catch (Exception ex) { Logger.Warn("[SBM] Optional paged catalog registration failed: " + ex.GetType().Name); }
        }
    }

    public override object Call(params object[] args)
    {
        if (args is { Length: 2 } && args[0] is "GetServerConfigGuestEditV1" &&
            args[1] is nameof(BuffCapacityConfig) or nameof(global::SummonBuffManager.Common.Minions.MinionAuthorityConfig))
            return global::SummonBuffManager.Common.Minions.MinionAuthorityConfig.GuestEditsAllowed;
        if (args is { Length: 1 } && args[0] is "GetStatusBuffApiVersion") return 1;
        if (args is { Length: 1 } && args[0] is "GetStatusBuffNativeActionApiVersion") return 1;
        if (args is { Length: >= 1 } && args[0] is "RegisterStatusBuffNativeActionV1")
            return StatusBuffPolicy.TryParseNativeAction(args, out var nativePlacement) &&
                args[1] is Mod nativeOwner && args[2] is int nativeType &&
                StatusBuffRegistry.RegisterNativeAction(nativeOwner, nativeType, nativePlacement);
        if (args is { Length: >= 1 } && args[0] is "RegisterStatusBuffV1")
            return StatusPlacement.TryParse(args, out var placement, out bool useStatusPanel) &&
                args[1] is Mod owner && args[2] is int registeredType &&
                StatusBuffRegistry.Register(owner, registeredType, placement, useStatusPanel);
        if (args is { Length: 3 } && args[1] is Mod source && args[2] is int type)
        {
            if (args[0] is "UnregisterStatusBuffV1") return StatusBuffRegistry.Unregister(source, type);
            if (args[0] is "IsStatusBuffPanelOpenV1") return StatusBuffRegistry.IsOpen(source, type);
        }
        if (args is { Length: 4 } && args[0] is "PublishStatusBuffRowsV1" &&
            args[1] is Mod provider && args[2] is int buffType && args[3] is string[][] data)
            return StatusBuffRegistry.Publish(provider, buffType, data);
        if (args is { Length: 1 } && args[0] is "GetBuffStatisticsApiVersion" or "GetStatisticsApiVersion") return 1;
        if (args is { Length: 1 } && args[0] is "GetBuffStatisticsRowsV1" or "GetStatisticsRowsV1") return BuffStatistics.GetRows();
        if (args is { Length: 1 } && args[0] is "GetSummonApiVersion" or "GetHudApiVersion") return 1;
        if (args is { Length: 1 } && args[0] is "GetBuffCapacityV1") return PublicSummonApi.BuffCapacity();
        if (args is { Length: 1 } && args[0] is "GetSummonSlotUsageV1") return PublicSummonApi.SlotUsage();
        if (args is { Length: 2 } && args[0] is "GetSummonCountV1" && args[1] is int buffId)
            return PublicSummonApi.Count(buffId);
        if (args is { Length: 1 } && args[0] is "GetSummonRosterV1") return PublicSummonApi.Roster();
        if (args is { Length: 1 } && args[0] is "GetRemovalPreviewV1") return PublicSummonApi.RemovalPreview();
        if (args is { Length: 1 } && args[0] is "GetHudSurfaceIdsV1") return PublicSummonApi.SurfaceIds();
        if (args is { Length: 2 } && args[0] is "GetHudStateV1" && args[1] is string surfaceId)
            return PublicSummonApi.HudState(surfaceId);
        return null;
    }

    public override void Unload()
    {
        StatusBuffRegistry.ClearAll();
        exactHook?.Dispose();
        exactHook = null;
    }
}
