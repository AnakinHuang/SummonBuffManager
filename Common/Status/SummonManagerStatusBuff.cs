using Terraria;
using Terraria.Localization;
using System.Globalization;
using Terraria.ModLoader;
using SummonBuffManager.Common.Hud;

namespace SummonBuffManager.Common.Status;

// No draw overrides, effects, saved player state or custom cancellation.
public sealed class SummonManagerStatusBuff : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
        Main.debuff[Type] = false;
        Main.vanityPet[Type] = false;
        Main.lightPet[Type] = false;
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        if (!BuffStatistics.TryLocalPlayer(out Player player) || player.dead) return;
        bool enabled = ModContent.GetInstance<BuffHudConfig>().Enabled;
        var culture = CultureInfo.CurrentCulture;
        string Line(string label, string value, string color = "F0A66E") =>
            "[c/E3C989:" + label + ":] [c/" + color + ":" + value + "]";
        var manager = ModContent.GetInstance<BuffHudPreviewSystem>();
        bool retry = manager.StatusRetryScope != NativeHudScope.None;
        bool grouped = enabled && manager.StatusGrouped;
        string state = !enabled ? BuffStatistics.L("StatisticsDisabled") :
            retry ? Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeStateRejected") :
            grouped ? BuffStatistics.L("StatisticsEnabled") :
            manager.StatusRecovering ? Language.GetTextValue("Mods.SummonBuffManager.StatusBuff.Recovering") :
            Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeStateSuspended");
        if (retry) tip = Language.GetTextValue("Mods.SummonBuffManager.StatusBuff.RetryHint");
        string hud = Line(Language.GetTextValue("Mods.SummonBuffManager.StatusBuff.HudGrouping"),
            state, grouped ? "F0A66E" : retry ? "FFAD7F" : "AAAAAA");
        string buffs = Line(BuffStatistics.L("StatisticsCapacity"),
            BuffStatistics.ActiveBuffSlots(player).ToString(culture) + " / " + Player.MaxBuffs.ToString(culture));
        bool slotsKnown = float.IsFinite(player.slotsMinions) && player.slotsMinions >= 0 && player.maxMinions >= 0;
        string summons = Line(BuffStatistics.L("StatisticsSlots"), slotsKnown
            ? player.slotsMinions.ToString("0.##", culture) + " / " + player.maxMinions.ToString(culture)
            : BuffStatistics.L("StatisticsUnavailable"), slotsKnown ? "F0A66E" : "AAAAAA");
        // Same summary + localized gray description structure as LMC.
        // Read only native counters, without building the statistics window rows.
        string sentries = Line(BuffStatistics.L("SentrySlots"),
            ModContent.GetInstance<Minions.SentryPrioritySystem>().Used.ToString(culture) + " / " + player.maxTurrets.ToString(culture));
        tip = hud + "\n" + buffs + "\n" + summons + "\n" + sentries +
            (string.IsNullOrEmpty(tip) ? "" : "\n" + tip);
    }

    public override bool RightClick(int buffIndex)
    {
        ModContent.GetInstance<SummonManagerStatusSystem>().RequestToggle(buffIndex);
        return false;
    }
}
