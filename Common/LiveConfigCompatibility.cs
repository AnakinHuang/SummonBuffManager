using System;
using Terraria;
using Terraria.ModLoader;
using SummonBuffManager.Common.Hud;
using SummonBuffManager.Common.Minions;

namespace SummonBuffManager.Common;

// Optional, versioned, data-only integration matching the MSL provider.
public sealed class LiveConfigCompatibility : ModSystem
{
    public override void PostSetupContent()
    {
        if (Main.dedServ || !ModLoader.TryGetMod("LiveModConfig", out Mod liveConfig))
            return;
        try
        {
            if (liveConfig.Call("GetReadOnlyPanelApiVersion") is int version && version == 1 &&
                liveConfig.Call("RegisterReadOnlyPanel", Mod, "BuffStatistics",
                    "Mods.SummonBuffManager.Hud.StatisticsTitle",
                    new[] { nameof(BuffCapacityConfig), nameof(MinionPriorityConfig),
                        nameof(MinionAuthorityConfig), nameof(BuffHudConfig) },
                    "GetBuffStatisticsRowsV1") is not true)
                Mod.Logger.Warn("[SBM] Live Mod Config did not accept read-only panel registration.");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM] Optional Live Mod Config panel registration failed: " + ex.GetType().Name);
        }
    }
}
