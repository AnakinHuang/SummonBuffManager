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
        if (args.Length == 1 && args[0].Equals("audit", System.StringComparison.OrdinalIgnoreCase))
        {
            system.Audit();
            caller.Reply("[SBM]", SummonBuffManager.Accent);
            caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Hud.Audit"), SummonBuffManager.Accent);
        }
        else
            system.Toggle();
    }
}
