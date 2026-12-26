using System;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// The only production cancellation dispatch in SBM. Native callbacks and
// Main.TryRemovingBuff own the actual mutation and normal networking.
internal static class NativeBuffCancellation
{
    private static bool ContextValid(Player player, bool equipment)
    {
        var config = ModContent.GetInstance<BuffHudConfig>();
        if (Main.dedServ || Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers ||
            player == null || player != Main.LocalPlayer || player.whoAmI != Main.myPlayer || !player.active ||
            player.dead || !config.Enabled || !config.NativeIntegration ||
            !NativeCompactPolicy.AllowInteraction(Main.hasFocus, Main.drawingPlayerChat,
                Main.editSign || Main.editChest || PlayerInput.WritingText || Main.CurrentInputTextTakerOverride != null))
            return false;
        return NativeCompactPolicy.AutomaticScope(true, true, Main.playerInventory, Main.EquipPage,
            Main.ingameOptionsWindow || Main.inFancyUI || Main.mapFullscreen || PlayerInput.UsingGamepad,
            player.chest) == (equipment ? NativeHudScope.Equipment : NativeHudScope.Regular);
    }

    private static int Resolve(Player player, int type)
    {
        bool registered = type > 0 && type < BuffLoader.BuffCount && Main.debuff != null &&
            type < Main.debuff.Length && (type < BuffID.Count || ModContent.GetModBuff(type) != null);
        return NativeCompactPolicy.CancellationSlot(player.buffType, player.buffTime, type,
            registered, registered && Main.debuff[type]);
    }

    // Hover must never invoke a mod's right-click hook. It can have side effects.
    // Terraria also protects these two buffs in Main.TryRemovingBuff.
    internal static bool CanOfferCancel(Player player, BuffEntry entry) =>
        !entry.StatusBuff && entry.Type != BuffID.LeafCrystal && entry.Type != BuffID.SoulDrain &&
        !StatusBuffRegistry.Contains(entry.Type) && entry.Slot >= 0 && Resolve(player, entry.Type) == entry.Slot;

    internal static void Request(BuffEntry entry, bool equipment, Action<string> log)
    {
        var player = Main.LocalPlayer;
        int type = entry.Type, slot = -1;
        void Report(string result) => log($"[SBM][HUD][COMPACT] cancellation result={result} scope={(equipment ? "equipment" : "regular")} type={type} snapshotSlot={entry.Slot} currentSlot={slot}");
        try
        {
            if (!ContextValid(player, equipment)) { Report("context-blocked"); return; }
            if (entry.SentryBody)
            {
                if (ModContent.GetInstance<BuffHudConfig>().Options.Summon)
                    ModContent.GetInstance<Minions.SentryPrioritySystem>().Dismiss(player, -type);
                return;
            }
            if (!StatusBuffPolicy.CanDispatchNative(entry.StatusBuff, StatusBuffRegistry.Contains(type),
                    entry.StatusBuff && StatusBuffRegistry.CanInvokeNativeAction(type)))
            { Report("status-action-ineligible"); return; }
            slot = Resolve(player, type);
            if (slot < 0) { Report("ineligible-or-ambiguous"); return; }
            // Match the native DrawBuffIcon right-click path. A veto may
            // itself perform mod-owned behavior; never override it.
            bool accepted = BuffLoader.RightClick(type, slot);
            // The committed status intent is immutable, even if the callback
            // unregisters or changes modes. It can never become cancellation.
            if (entry.StatusBuff) { Report("native-status-action"); return; }
            if (!accepted) { Report("native-veto"); return; }
            // Callbacks may change Buff arrays or context. Never use a
            // stale slot or dispatch a second callback for a moved target.
            if (!ContextValid(player, equipment) || Resolve(player, type) != slot)
            { Report("changed-after-callback"); return; }
            if (!StatusBuffPolicy.MayRemove(entry.StatusBuff, StatusBuffRegistry.Contains(type), accepted))
            { Report("registered-after-callback"); return; }
            Main.TryRemovingBuff(slot, type);
            // Native logic can retain/reapply an effect; this means dispatch,
            // not a claim that the Buff permanently disappeared.
            Report("native-dispatched");
        }
        catch (Exception ex)
        {
            Report("exception");
            log("[SBM][HUD][COMPACT] cancellation-exception " + ex);
        }
    }
}
