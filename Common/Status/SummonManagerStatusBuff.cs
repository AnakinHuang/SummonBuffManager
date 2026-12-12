using Terraria;
using Terraria.Localization;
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
        bool enabled = ModContent.GetInstance<BuffHudConfig>().Enabled;
        string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.StatusBuff." + key);
        tip = L(enabled ? "HudEnabled" : "HudDisabled") + "\n" +
            L(enabled ? "SwitchToNative" : "SwitchToHud") +
            (string.IsNullOrEmpty(tip) ? "" : "\n" + tip);
    }

    public override bool RightClick(int buffIndex)
    {
        ModContent.GetInstance<SummonManagerStatusSystem>().RequestToggle(buffIndex);
        return false;
    }
}
