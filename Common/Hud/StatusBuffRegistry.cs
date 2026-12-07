using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Client-only, load-scoped registrations, world-scoped copied snapshots.
// Providers call on the normal tML lifecycle/game thread; no callbacks run
// inside a HUD draw transaction. Mod identity is attribution, not a sandbox.
internal static class StatusBuffRegistry
{
    private readonly record struct Registration(Mod Source, StatusPlacement Placement, string Name);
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
        if (Flag(Main.debuff, type) || Flag(Main.vanityPet, type) ||
            Flag(Main.lightPet, type) || !Flag(Main.buffNoTimeDisplay, type) || !Flag(Main.buffNoSave, type))
            return false;
        if (registrations.TryGetValue(type, out var existing))
        {
            if (!ReferenceEquals(existing.Source, source)) return false;
            registrations[type] = existing with { Placement = placement };
            return true;
        }
        if (registrations.Count >= StatusBuffPolicy.MaxProviders) return false;
        registrations.Add(type, new(source, placement, ModContent.GetModBuff(type).Name));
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

    internal static bool Contains(int type) => registrations.ContainsKey(type);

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
        openType == type && registrations.TryGetValue(type, out var existing) &&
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

    internal static void SetOpen(int type)
    {
        int next = Contains(type) ? type : 0;
        if (openType == next) return;
        openType = next;
        lastPublishTick = 0;
        rows = Array.Empty<StatusBuffRow>();
    }

    internal static StatusBuffRow[] Rows(int type) =>
        openType == type && Contains(type) && Main.GameUpdateCount >= lastPublishTick &&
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
