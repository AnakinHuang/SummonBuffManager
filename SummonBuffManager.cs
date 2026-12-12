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
            bool scalarV1 = false;
            try { scalarV1 = lmc.Call("GetScalarEditorApiVersion") is int version && version == 1; }
            catch (Exception ex) { Logger.Warn("[SBM] LMC scalar capability unavailable: " + ex.GetType().Name); }

            if (scalarV1)
            {
                RegisterLmc("integer precision scalar", () =>
                    lmc.Call("RegisterScalarEditor", this, typeof(IntegerPrecisionElement), typeof(int)));
                bool rgb = RegisterLmc("RGB scalar", () =>
                    lmc.Call("RegisterScalarEditor", this, typeof(CustomTitleColorElement), typeof(Color)));
                bool names = RegisterLmc("name scalar", () =>
                    lmc.Call("RegisterScalarEditor", this, typeof(CustomTitleNameElement), typeof(string)));
                if (rgb && names)
                    Logger.Info("[SBM] Registered custom title RGB and name scalar editors with LMC.");
                if (names)
                {
                    bool paired = RegisterLmc("title palette 1", () => lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.CustomGroupName), nameof(BuffHudConfig.CustomGroupColor))) &
                        RegisterLmc("title palette 2", () => lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.Custom2GroupName), nameof(BuffHudConfig.Custom2GroupColor))) &
                        RegisterLmc("title palette 3", () => lmc.Call("RegisterTextPalette", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.Custom3GroupName), nameof(BuffHudConfig.Custom3GroupColor)));
                    if (paired) Logger.Info("[SBM] Registered three linked name palettes with LMC.");
                }
                bool catalogScalar = RegisterLmc("catalog scalar", () =>
                    lmc.Call("RegisterScalarEditor", this, typeof(TrustedCatalogElement), typeof(bool)));
                if (catalogScalar && RegisterLmc("paged trusted HUD catalog", () =>
                    lmc.Call("RegisterTooltipCatalog", this, typeof(BuffHudConfig),
                        nameof(BuffHudConfig.TrustedHudHookAllowlist), NativeCompactPolicy.TrustedCatalog.Split('\n'))))
                    Logger.Info("[SBM] Registered paged trusted HUD catalog with LMC.");
            }
            else Logger.Warn("[SBM] LMC scalar API unavailable; native editors remain available.");
        }
    }

    // Failure of one optional declaration must not prevent unrelated registrations.
    private bool RegisterLmc(string kind, Func<object> register)
    {
        try
        {
            if (register() is true) return true;
            Logger.Warn("[SBM] LMC optional " + kind + " registration unavailable.");
        }
        catch (Exception ex) { Logger.Warn("[SBM] LMC optional " + kind + " registration failed: " + ex.GetType().Name); }
        return false;
    }

    public override object Call(params object[] args)
    {
        if (args is { Length: 2 } && args[0] is "GetServerConfigGuestEditV1" &&
            args[1] is nameof(BuffCapacityConfig) or nameof(global::SummonBuffManager.Common.Minions.MinionAuthorityConfig))
            return global::SummonBuffManager.Common.Minions.MinionAuthorityConfig.GuestEditsAllowed;
        if (args is { Length: 1 } && args[0] is "GetStatisticsApiVersionV2" or "GetStatusBuffRowsApiVersionV2") return 2;
        if (args is { Length: 1 } && args[0] is "GetStatisticsRowsV2") return BuffStatistics.GetRowsV2();
        if (args is { Length: 4 } && args[0] is "PublishStatusBuffRowsV2" &&
            args[1] is Mod v2Provider && args[2] is int v2Type)
            return StatusBuffRegistry.PublishV2(v2Provider, v2Type, args[3] as string[][]);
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
        var owned = exactHook;
        exactHook = null;
        void Warn(string stage) => Logger.Warn("[SBM] cleanup " + stage);
        CleanupPolicy.Attempt(StatusBuffRegistry.ClearAll, Warn, "status registry");
        CleanupPolicy.Attempt(() => owned?.Dispose(), Warn, "exact capacity hook detach");
    }
}
