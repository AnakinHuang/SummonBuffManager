using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

public sealed class BuffHudPreviewCommand : ModCommand
{
    public override CommandType Type => CommandType.Chat;
    public override string Command => "sbmhud";
    public override string Description => Language.GetTextValue("Mods.SummonBuffManager.Hud.Command");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Main.dedServ || Main.gameMenu)
            return;
        var system = ModContent.GetInstance<BuffHudPreviewSystem>();
        if (args.Length == 1 && args[0].Equals("stats", System.StringComparison.OrdinalIgnoreCase))
            ModContent.GetInstance<StatisticsDiagnostics>().RequestPrint();
        else if (args.Length == 1 && args[0].Equals("api", System.StringComparison.OrdinalIgnoreCase))
            ModContent.GetInstance<StatisticsDiagnostics>().RequestAudit();
        else if (args.Length > 0 && args[0].Equals("trace", System.StringComparison.OrdinalIgnoreCase))
        {
            int seconds = 60;
            if (args.Length == 2 && args[1].Equals("stop", System.StringComparison.OrdinalIgnoreCase))
                system.StopEntryTrace();
            else if (args.Length >= 2 && args.Length <= 3 &&
                args[1].Equals("next", System.StringComparison.OrdinalIgnoreCase) &&
                (args.Length == 2 || int.TryParse(args[2], out seconds)) &&
                SummonEntryTracePolicy.ValidDuration(seconds))
            {
                if (!system.ArmEntryTrace(seconds))
                    caller.Reply("[SBM] trace rejected", SummonBuffManager.Accent);
            }
            else if (!(args.Length == 2 && args[1].Equals("status", System.StringComparison.OrdinalIgnoreCase)))
            {
                caller.Reply("/sbmhud trace next [45|60] | status | stop", SummonBuffManager.Accent);
                return;
            }
            caller.Reply("[SBM] trace=" + system.EntryTraceStatus(), SummonBuffManager.Accent);
        }
        else if (args.Length > 0 && args[0].Equals("profile", System.StringComparison.OrdinalIgnoreCase))
        {
            var action = HudRuntimeProfilePolicy.ParseCommand(args, out int seconds);
            Mod.Logger.Info($"[SBM][HUD][PROFILE] command-action={action} argc={args.Length} seconds={seconds} modMVID={typeof(BuffHudPreviewCommand).Module.ModuleVersionId}");
            switch (action)
            {
                case HudRuntimeProfilePolicy.CommandAction.Start:
                    if (!system.StartRuntimeProfile(seconds))
                        caller.Reply("[SBM] profile rejected (45/60 seconds; no concurrent entry trace)", SummonBuffManager.Accent);
                    break;
                case HudRuntimeProfilePolicy.CommandAction.Status:
                    break;
                case HudRuntimeProfilePolicy.CommandAction.Stop:
                    system.StopRuntimeProfile("manual-stop");
                    break;
                default:
                    caller.Reply("/sbmhud profile start [45|60] | status | stop", SummonBuffManager.Accent);
                    return;
            }
            caller.Reply("[SBM] profile=" + system.RuntimeProfileStatus(), SummonBuffManager.Accent);
        }
        else if (args.Length > 0 && args[0].Equals("trusted", System.StringComparison.OrdinalIgnoreCase))
        {
            string[] items = NativeCompactPolicy.TrustedCatalog.Split('\n');
            int pages = (items.Length + NativeCompactPolicy.TrustedPageSize - 1) / NativeCompactPolicy.TrustedPageSize;
            int page = 1;
            if (args.Length > 2 || (args.Length == 2 && !int.TryParse(args[1], out page)) ||
                page < 1 || page > pages)
            {
                caller.Reply(NativeCompactPolicy.TrustedCatalogCommand + " (1-" + pages + ")", SummonBuffManager.Accent);
                return;
            }
            caller.Reply($"[SBM] {items.Length} | {page}/{pages}", SummonBuffManager.Accent);
            items = AnakinsQoL.Internal.TooltipCatalogPager.FormatEntries(items, 480);
            int start = (page - 1) * NativeCompactPolicy.TrustedPageSize;
            int end = System.Math.Min(items.Length, start + NativeCompactPolicy.TrustedPageSize);
            for (int i = start; i < end; i++)
                caller.Reply(items[i], Microsoft.Xna.Framework.Color.White);
        }
        else if (args.Length == 1 && args[0].Equals("audit", System.StringComparison.OrdinalIgnoreCase))
        {
            system.Audit();
            caller.Reply("[SBM]", SummonBuffManager.Accent);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.Audit"), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("probe", System.StringComparison.OrdinalIgnoreCase))
        {
            caller.Reply("[SBM]", SummonBuffManager.Accent);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                (system.StartProbe() ? "ProbeStarted" : "ProbeUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("dump", System.StringComparison.OrdinalIgnoreCase))
        {
            bool ok = system.Dump();
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                (ok ? "DumpComplete" : "DumpFailed")), SummonBuffManager.Accent);
        }
        else if (args.Length > 0 && args[0].Equals("catalog", System.StringComparison.OrdinalIgnoreCase))
        {
            int page = 1;
            if (args.Length < 2 || args.Length > 3 ||
                (args.Length == 3 && (!int.TryParse(args[2], out page) || page < 1)))
            {
                caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.CatalogUsage"), SummonBuffManager.Accent);
                return;
            }
            bool ok = system.Catalog(args[1], page);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                (ok ? "DumpComplete" : "CatalogUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 2 && args[0].Equals("native", System.StringComparison.OrdinalIgnoreCase) &&
            args[1].Equals("status", System.StringComparison.OrdinalIgnoreCase))
            caller.Reply("[SBM] " + system.NativeStatus(), SummonBuffManager.Accent);
        else if (args.Length == 2 && args[0].Equals("native", System.StringComparison.OrdinalIgnoreCase) &&
            args[1].Equals("retry", System.StringComparison.OrdinalIgnoreCase))
        {
            system.RetryNativeIntegration();
            caller.Reply("[SBM] " + Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeRetry"), SummonBuffManager.Accent);
        }
        else if (args.Length == 2 && args[0].Equals("compact", System.StringComparison.OrdinalIgnoreCase) &&
            args[1].Equals("equipment", System.StringComparison.OrdinalIgnoreCase))
        {
            if (system.EquipmentCompactActive)
            {
                system.StopFrameProbe();
                caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.CompactStopped"), SummonBuffManager.Accent);
            }
            else
                caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                    (system.StartFrameProbe(true, true) ? "EquipmentCompactStarted" : "CompactUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("compact", System.StringComparison.OrdinalIgnoreCase))
        {
            if (system.ManualRegularCompactActive)
            {
                system.StopFrameProbe();
                caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.CompactStopped"), SummonBuffManager.Accent);
            }
            else
                caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                    (system.StartFrameProbe(true) ? "CompactStarted" : "CompactUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 2 && args[0].Equals("frame", System.StringComparison.OrdinalIgnoreCase) &&
            args[1].Equals("equipment", System.StringComparison.OrdinalIgnoreCase))
        {
            caller.Reply("[SBM]", SummonBuffManager.Accent);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                (system.StartFrameProbe(equipmentMode: true) ? "EquipmentFrameStarted" : "ProbeUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("frame", System.StringComparison.OrdinalIgnoreCase))
        {
            caller.Reply("[SBM]", SummonBuffManager.Accent);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                (system.StartFrameProbe() ? "FrameStarted" : "ProbeUnavailable")), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("stop", System.StringComparison.OrdinalIgnoreCase))
        {
            system.PauseNativeIntegration();
            caller.Reply("[SBM] " + system.NativeStatus(), SummonBuffManager.Accent);
        }
        else if (!ModContent.GetInstance<BuffHudConfig>().Enabled)
        {
            system.Close();
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.PreviewDisabled"), SummonBuffManager.Accent);
        }
        else if (args.Length == 1 && args[0].Equals("render", System.StringComparison.OrdinalIgnoreCase))
            system.ToggleRender();
        else
            system.Toggle();
    }
}
