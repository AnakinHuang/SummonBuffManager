using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SummonBuffManager.Common;

// Explicit, read-only diagnostic. No polling, packet, or extra gameplay action.
public sealed class CapacityStatusCommand : ModCommand
{
    public override CommandType Type => CommandType.Chat;
    public override string Command => "bsmstatus";
    public override string Description => L("Description");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        Player player = caller.Player;
        int requested = SummonBuffManager.RequestedCapacity;
        int actual = Player.MaxBuffs;
        bool exact = ModContent.GetInstance<BuffCapacityConfig>().ExactCapacity;
        bool arraysMatch = player.buffType.Length == actual && player.buffTime.Length == actual;
        int active = arraysMatch ? player.CountBuffs() : -1;
        caller.Reply("[SBM]", SummonBuffManager.Accent);
        caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Diagnostics.Capacity", requested, actual, active), SummonBuffManager.Accent);
        caller.Reply(Language.GetTextValue("Mods.SummonBuffManager.Diagnostics.Arrays", player.buffType.Length, player.buffTime.Length,
            L(arraysMatch ? "Match" : "Mismatch")), SummonBuffManager.Accent);
        caller.Reply(L(exact ? "Exact" : "Native"), SummonBuffManager.Accent);
        if (actual > requested)
            caller.Reply(L("LargerProvider"), SummonBuffManager.Accent);
        if (ModLoader.HasMod("LansUnlimitedBuffSlots"))
            caller.Reply(L("PruningConflict"), SummonBuffManager.Accent);
    }

    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Diagnostics." + key);
}
