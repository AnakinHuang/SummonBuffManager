using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Client-only, load-scoped registrations, world-scoped copied snapshots.
// Providers call on the normal tML lifecycle/game thread. Registration and
// row publication remain data-only; native hover uses the loader's ordinary
// presentation chain, independently of registration mode.
internal static class StatusBuffRegistry
{
    private readonly record struct Registration(Mod Source, StatusPlacement Placement, string Name, StatusInteraction Interaction);
    private static readonly Dictionary<int, Registration> registrations = new();
    private static int openType;
    private static ulong lastPublishTick;
    private static StatusBuffRow[] rows = Array.Empty<StatusBuffRow>();

    private static bool Flag(bool[] flags, int type) =>
        flags != null && type > 0 && type < flags.Length && flags[type];

    private static bool Owns(Mod source, int type) =>
        !Main.dedServ && source != null && type > 0 && type < BuffLoader.BuffCount &&
        ModLoader.TryGetMod(source.Name, out var loaded) && ReferenceEquals(source, loaded) &&
        ReferenceEquals(ModContent.GetModBuff(type)?.Mod, source);

    internal static bool Register(Mod source, int type, StatusPlacement placement, bool useStatusPanel)
    {
        if (!Owns(source, type)) return false;
        // False is an idempotent opt-out, even for ordinary Buffs that do not
        // meet status-only flags. It never installs a placement override.
        if (!useStatusPanel)
        {
            if (!registrations.ContainsKey(type)) return true;
            return Unregister(source, type);
        }
        return RegisterCore(source, type, placement, StatusInteraction.Panel);
    }

    internal static bool RegisterNativeAction(Mod source, int type, StatusPlacement placement) =>
        Owns(source, type) && RegisterCore(source, type, placement, StatusInteraction.NativeAction);

    private static bool RegisterCore(Mod source, int type, StatusPlacement placement, StatusInteraction interaction)
    {
        if (Flag(Main.debuff, type) || Flag(Main.vanityPet, type) ||
            Flag(Main.lightPet, type) || !Flag(Main.buffNoTimeDisplay, type) || !Flag(Main.buffNoSave, type))
            return false;
        if (registrations.TryGetValue(type, out var existing))
        {
            if (!ReferenceEquals(existing.Source, source)) return false;
            if (existing.Interaction != interaction && openType == type) SetOpen(0);
            registrations[type] = existing with { Placement = placement, Interaction = interaction };
            return true;
        }
        if (registrations.Count >= StatusBuffPolicy.MaxProviders) return false;
        registrations.Add(type, new(source, placement, ModContent.GetModBuff(type).Name, interaction));
        return true;
    }

    internal static bool TryPlacement(int type, out StatusPlacement placement, out string name)
    {
        if (registrations.TryGetValue(type, out var registration))
        {
            placement = registration.Placement;
            name = registration.Name;
            return true;
        }
        placement = default;
        name = "";
        return false;
    }

    internal static string OwnerName(int type) =>
        registrations.TryGetValue(type, out var registration) ? registration.Source.Name : null;

    internal static bool HasLiveStatusSlot(Player player, BuffEntry entry)
    {
        int type = entry.Type, slot = entry.Slot;
        return !Main.dedServ && !Main.gameMenu && player != null &&
            ReferenceEquals(player, Main.LocalPlayer) && player.active && !player.dead &&
            entry.StatusBuff && slot >= 0 && slot < player.buffType.Length && slot < player.buffTime.Length &&
            player.buffType[slot] == type && player.buffTime[slot] > 0 &&
            registrations.TryGetValue(type, out var registration) &&
            entry.Owner == registration.Source.Name && Owns(registration.Source, type) &&
            NativeCompactPolicy.CancellationSlot(player.buffType, player.buffTime, type,
                registered: true, nativeDebuff: Flag(Main.debuff, type)) == slot;
    }

    // Registration controls placement and interaction, never ownership of
    // native tooltip content. Use the same tML chain as ordinary Buff hover,
    // including GlobalBuff extensions, with the original name and description.
    internal static bool TryNativeTooltip(Player player, BuffEntry entry, out string name, out string description)
    {
        name = description = "";
        if (!HasLiveStatusSlot(player, entry)) return false;
        int type = entry.Type;
        try
        {
            string nativeName = Lang.GetBuffName(type) ?? "";
            string nativeDescription = Main.GetBuffTooltip(player, type) ?? "";
            name = nativeName;
            description = nativeDescription;
            int rare = Main.meleeBuff[type] ? -10 : 0;
            try
            {
                BuffLoader.ModifyBuffText(type, ref name, ref description, ref rare);
            }
            catch (Exception ex)
            {
                HudTooltipText.ReportFailure("status-native-callback", ex);
                // Do not publish a partially modified tooltip after an error.
                // Keep native localized content instead; no generic SBM body.
                name = nativeName;
                description = nativeDescription;
            }
            return HasLiveStatusSlot(player, entry);
        }
        catch (Exception ex)
        {
            HudTooltipText.ReportFailure("status-native-content", ex);
            name = description = "";
            return false;
        }
    }

    internal static bool Contains(int type) => registrations.ContainsKey(type);
    internal static StatusInteraction Interaction(int type) =>
        registrations.TryGetValue(type, out var registration) ? registration.Interaction : StatusInteraction.Panel;
    internal static bool UsesPanel(int type) =>
        registrations.TryGetValue(type, out var registration) && registration.Interaction == StatusInteraction.Panel;
    internal static bool UsesNativeAction(int type) =>
        registrations.TryGetValue(type, out var registration) && registration.Interaction == StatusInteraction.NativeAction;
    internal static bool CanInvokeNativeAction(int type) =>
        registrations.TryGetValue(type, out var registration) &&
        registration.Interaction == StatusInteraction.NativeAction && Owns(registration.Source, type);

    internal static bool Unregister(Mod source, int type)
    {
        if (!registrations.TryGetValue(type, out var existing) || !ReferenceEquals(existing.Source, source)) return false;
        if (openType == type) SetOpen(0);
        registrations.Remove(type);
        return true;
    }

    private static bool Active(int type)
    {
        if (Main.dedServ || Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers ||
            !Contains(type) || !ModContent.GetInstance<BuffHudConfig>().Enabled ||
            !ModContent.GetInstance<BuffHudConfig>().NativeIntegration) return false;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active || player.dead) return false;
        int length = Math.Min(player.buffType.Length, player.buffTime.Length);
        for (int i = 0; i < length; i++)
            if (player.buffType[i] == type && player.buffTime[i] > 0) return true;
        return false;
    }

    internal static bool IsOpen(Mod source, int type) =>
        openType == type && UsesPanel(type) && registrations.TryGetValue(type, out var existing) &&
        ReferenceEquals(existing.Source, source) && Active(type);

    internal static bool Publish(Mod source, int type, string[][] values)
    {
        if (!IsOpen(source, type)) return false;
        if (!StatusBuffPolicy.TryCopy(values, out var copy))
        {
            rows = Array.Empty<StatusBuffRow>();
            return false;
        }
        if (!rows.AsSpan().SequenceEqual(copy.AsSpan())) rows = copy;
        lastPublishTick = Main.GameUpdateCount;
        return true;
    }

    internal static bool PublishV2(Mod source, int type, string[][] values)
    {
        if (!IsOpen(source, type)) return false;
        if (!StatusBuffPolicy.TryCopyV2(values, out var copy))
        {
            rows = Array.Empty<StatusBuffRow>();
            return false;
        }
        if (!rows.AsSpan().SequenceEqual(copy.AsSpan())) rows = copy;
        lastPublishTick = Main.GameUpdateCount;
        return true;
    }

    internal static void SetOpen(int type)
    {
        int next = UsesPanel(type) ? type : 0;
        if (openType == next) return;
        openType = next;
        lastPublishTick = 0;
        rows = Array.Empty<StatusBuffRow>();
    }

    internal static StatusBuffRow[] Rows(int type) =>
        openType == type && UsesPanel(type) && Main.GameUpdateCount >= lastPublishTick &&
        Main.GameUpdateCount - lastPublishTick <= 180UL ? rows : Array.Empty<StatusBuffRow>();

    internal static void ClearWorld()
    {
        openType = 0;
        lastPublishTick = 0;
        rows = Array.Empty<StatusBuffRow>();
    }

    internal static void ClearAll()
    {
        ClearWorld();
        registrations.Clear();
    }
}
