using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using SummonBuffManager.Common;

namespace SummonBuffManager;

public sealed class SummonBuffManager : Mod
{
    private ExactCapacityHook exactHook;
    internal static readonly Color Accent = new(240, 166, 110);

    public override uint ExtraPlayerBuffSlots => CapacityPolicy.Extra(RequestedCapacity);

    internal static int RequestedCapacity => CapacityPolicy.Normalize(
        ModContent.GetInstance<BuffCapacityConfig>()?.TotalBuffSlots ?? CapacityPolicy.Maximum);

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
    }

    public override void Unload()
    {
        exactHook?.Dispose();
        exactHook = null;
    }
}
