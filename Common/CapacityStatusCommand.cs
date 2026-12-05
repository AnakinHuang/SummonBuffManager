using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace BuffSummonManager.Common;

// Explicit, read-only diagnostic. No polling, packet, or extra gameplay action.
public sealed class CapacityStatusCommand : ModCommand
{
    public override CommandType Type => CommandType.Chat;
    public override string Command => "bsmstatus";
    public override string Description => L("Description");

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        Player player = caller.Player;
        int requested = BuffSummonManager.RequestedCapacity;
        int actual = Player.MaxBuffs;
        bool exact = ModContent.GetInstance<BuffCapacityConfig>().ExactCapacity;
        bool arraysMatch = player.buffType.Length == actual && player.buffTime.Length == actual;
        int active = arraysMatch ? player.CountBuffs() : -1;
        caller.Reply("[BSM]", BuffSummonManager.Accent);
        caller.Reply(Language.GetTextValue("Mods.BuffSummonManager.Diagnostics.Capacity", requested, actual, active), BuffSummonManager.Accent);
        caller.Reply(Language.GetTextValue("Mods.BuffSummonManager.Diagnostics.Arrays", player.buffType.Length, player.buffTime.Length,
            L(arraysMatch ? "Match" : "Mismatch")), BuffSummonManager.Accent);
        caller.Reply(L(exact ? "Exact" : "Native"), BuffSummonManager.Accent);
        if (actual > requested)
            caller.Reply(L("LargerProvider"), BuffSummonManager.Accent);
        if (ModLoader.HasMod("LansUnlimitedBuffSlots"))
            caller.Reply(L("PruningConflict"), BuffSummonManager.Accent);
    }

    private static string L(string key) => Language.GetTextValue("Mods.BuffSummonManager.Diagnostics." + key);
}
