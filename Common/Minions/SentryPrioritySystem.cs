using System;
using System.Collections.Generic;
using SummonBuffManager.Common.Hud;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Minions;

// Terraria counts each WipableTurret as one slot. The staff calls
// UpdateMaxTurrets AFTER spawning, unlike FreeUpPetsAndMinions.
public sealed class SentryPrioritySystem : ModSystem
{
    private readonly record struct Spawn(int Identity, int Type, long Order);
    private readonly Dictionary<int, Spawn> spawns = new();
    private readonly Dictionary<int, int> ranks = new();
    private readonly HashSet<int> native = new();
    private readonly List<int> first = new(), last = new();
    private readonly List<MinionCandidate> candidates = new();
    private readonly RemovalPreviewPlan plan = new();
    private readonly Dictionary<int, int> counts = new();
    private readonly Dictionary<int, int> durations = new();
    internal int Remaining(int type) => durations.GetValueOrDefault(type);
    private readonly Dictionary<int, double> predicted = new();
    private long sequence, settled;
    private bool hooked, applying, dirty = true;
    private uint previewTick;
    private int previousCapacity = -1;
    private int lastLimit = -1, revision = -1, held = -1;
    private MinionPriorityConfig resolved;
    private RemovalPreviewSnapshot preview;
    internal int Used { get; private set; }
    internal BuffEntry[] Entries { get; private set; } = Array.Empty<BuffEntry>();
    internal int Count(int type) => counts.GetValueOrDefault(type);

    private static MinionPriorityConfig Settings => ModContent.GetInstance<MinionPriorityConfig>();
    private static bool Allowed => ModContent.GetInstance<MinionAuthorityConfig>().AllowSentryPriority;
    private static bool Staff => Allowed && MinionPriorityScopePolicy.Staff(Settings.SentryApplicationScope);
    private static bool Capacity => Allowed && MinionPriorityScopePolicy.Capacity(Settings.SentryApplicationScope);

    internal bool StaffEffective => hooked && Staff;
    internal bool CapacityEffective => hooked && Capacity;

    public override void Load()
    {
        if (Main.dedServ) return;
        try
        {
            On_Player.UpdateMaxTurrets += UpdateTurrets;
            hooked = true;
        }
        catch (Exception ex) { Mod.Logger.Warn("[SBM] Native turret hook unavailable: " + ex.GetType().Name); }
    }

    public override void Unload()
    {
        if (hooked)
            CleanupPolicy.Attempt(() => { On_Player.UpdateMaxTurrets -= UpdateTurrets; },
                reason => Mod.Logger.Warn("[SBM] cleanup " + reason), "turret hook detach");
        hooked = false;
        Clear();
    }

    public override void OnWorldLoad() => Clear();
    public override void OnWorldUnload() => Clear();

    private void Clear()
    {
        spawns.Clear();
        candidates.Clear();
        counts.Clear();
        durations.Clear();
        native.Clear();
        ranks.Clear();
        plan.Clear();
        Entries = Array.Empty<BuffEntry>();
        sequence = settled = 0;
        Used = 0;
        previousCapacity = lastLimit = revision = held = -1;
        resolved = null;
        applying = false;
        previewTick = 0;
        Invalidate();
    }

    private void Invalidate() { dirty = true; preview = null; }

    internal void RecordSpawn(Projectile p)
    {
        spawns[p.whoAmI] = new(p.identity, p.type, ++sequence);
        Invalidate();
    }

    internal void RecordDeath(Projectile p)
    {
        if (spawns.TryGetValue(p.whoAmI, out var spawn) && spawn.Identity == p.identity)
            spawns.Remove(p.whoAmI);
        Invalidate();
    }

    private void Rules()
    {
        if (revision == MinionPriorityConfig.Revision && ReferenceEquals(resolved, Settings)) return;
        first.Clear();
        last.Clear();
        MinionPrioritySystem.Resolve(Settings.SentryDropFirst, first);
        MinionPrioritySystem.Resolve(Settings.SentryDropLast, last);
        MinionPlanner.BuildRanks(first, last, ranks);
        first.Clear();
        MinionPrioritySystem.Resolve(Settings.SentryNativeOnly, first);
        native.Clear();
        native.UnionWith(first);
        resolved = Settings;
        revision = MinionPriorityConfig.Revision;
    }

    internal static bool Counts(Projectile p) => p.active && p.type > 0 &&
        p.type < ProjectileLoader.ProjectileCount && p.WipableTurret && !ProjectileID.Sets.SentryShot[p.type];

    // An unknown pre-existing body still occupies space. Missing spawn order
    // and native-only entries must never be guessed by the priority planner.
    private bool Collect(bool protectNew, bool roster)
    {
        Rules();
        candidates.Clear();
        if (roster) { counts.Clear(); durations.Clear(); }
        bool placing = false;
        int used = 0;
        foreach (Projectile p in Main.ActiveProjectiles)
        {
            if (!Counts(p)) continue;
            used++;
            if (roster)
            {
                counts[p.type] = counts.GetValueOrDefault(p.type) + 1;
                int ticks = p.timeLeft / Math.Max(1, p.MaxUpdates);
                if (ticks > 2 && ticks < durations.GetValueOrDefault(p.type, int.MaxValue))
                    durations[p.type] = ticks;
            }
            if (!spawns.TryGetValue(p.whoAmI, out var spawn) || spawn.Identity != p.identity || spawn.Type != p.type) continue;
            if (protectNew && spawn.Order > settled) { placing = true; continue; }
            if (!native.Contains(p.type))
                candidates.Add(new(p.whoAmI, p.identity, p.type, spawn.Order, 1f, ranks.GetValueOrDefault(p.type)));
        }
        Used = used;
        return placing;
    }

    private void UpdateTurrets(On_Player.orig_UpdateMaxTurrets orig, Player player)
    {
        if (!applying && MinionPrioritySystem.Owns(player))
        {
            try { Reconcile(player); }
            catch (Exception ex)
            {
                Invalidate();
                Mod.Logger.Warn("[SBM] Retaining native sentry cleanup: " + ex.GetType().Name);
            }
        }
        orig(player);
    }

    internal void Reconcile(Player player)
    {
        if (applying || !MinionPrioritySystem.Owns(player) || player.maxTurrets < 0) return;
        bool placing = Collect(true, false);
        settled = sequence;
        Invalidate();
        if (!(placing ? Staff : Capacity)) return;
        int deficit = Used - player.maxTurrets;
        if (deficit <= 0) return;
        int take = MinionPlanner.Select(candidates, deficit, Settings.SentryRemovalMode);
        applying = true;
        try
        {
            for (int i = 0; i < take; i++)
            {
                var victim = candidates[i];
                var p = Main.projectile[victim.Slot];
                if (!Counts(p) || p.identity != victim.Identity || p.type != victim.Type ||
                    !spawns.TryGetValue(victim.Slot, out var spawn) || spawn.Order != victim.Sequence) break;
                if (Settings.DebugMode)
                    Mod.Logger.Info($"[SBM] sentry placing={placing} mode={Settings.SentryRemovalMode} type={p.type} identity={p.identity}");
                long before = sequence;
                p.Kill();
                if (p.active || sequence != before || player.maxTurrets != Used - deficit) break;
                // A mod's OnKill may also remove a second body.
                if (i + 1 < take && LiveCount() <= player.maxTurrets) break;
            }
        }
        finally { applying = false; }
    }

    internal bool CanDismiss(int type)
    {
        Rules();
        return Allowed && !native.Contains(type) && Count(type) > 0;
    }

    // Manual dismissal is a single, revalidated local body. It must never
    // be routed to TryRemovingBuff with a projectile identity.
    internal void Dismiss(Player player, int type)
    {
        if (applying || !MinionPrioritySystem.Owns(player) || !CanDismiss(type)) return;
        Collect(false, false);
        candidates.RemoveAll(c => c.Type != type);
        if (MinionPlanner.Select(candidates, 1, Settings.SentryRemovalMode) != 1) return;
        var candidate = candidates[0];
        var p = Main.projectile[candidate.Slot];
        if (Counts(p) && p.type == type && p.identity == candidate.Identity) p.Kill();
    }

    private static int LiveCount()
    {
        int total = 0;
        foreach (Projectile p in Main.ActiveProjectiles)
            if (Counts(p)) total++;
        return total;
    }

    internal RemovalPreviewSnapshot Current(Player player) =>
        hooked && !dirty && !applying && MinionPrioritySystem.Owns(player) && Staff &&
        Main.hasFocus && player.altFunctionUse != 2 && held == player.HeldItem.type &&
        lastLimit == player.maxTurrets && revision == MinionPriorityConfig.Revision &&
        ReferenceEquals(Settings, resolved) && !PreviewDue ? preview : null;

    // Sample and read on the same side of Main's tick increment. Subtract
    // unsigned ticks so the six-tick window also spans a counter rollover.
    private bool PreviewDue => unchecked(Main.GameUpdateCount - previewTick) >= RemovalPreviewPlan.RefreshTicks;

    internal void Refresh(Player player)
    {
        Collect(false, true);
        preview = null;
        held = player.HeldItem.type;
        lastLimit = player.maxTurrets;
        previewTick = Main.GameUpdateCount;
        dirty = false;
        if (counts.Count == 0) { Entries = Array.Empty<BuffEntry>(); return; }

        // Presentation-only sentry IDs use a disjoint namespace. No buff,
        // buff slot, or cancellation target is added to the player.
        // A body can be replaced in a different projectile slot without
        // changing the roster. Keep the member under the pointer stable.
        bool sameTypes = Entries.Length == counts.Count;
        if (sameTypes)
            foreach (var entry in Entries)
                if (!counts.ContainsKey(-entry.Type)) { sameTypes = false; break; }
        if (!sameTypes)
        {
            var entries = new BuffEntry[counts.Count];
            int index = 0;
            foreach (int type in counts.Keys)
                entries[index++] = new(-1, -type, ModContent.GetModProjectile(type)?.Mod.Name ?? "Terraria", BuffKind.Sentry);
            Entries = entries;
        }

        var hud = ModContent.GetInstance<BuffHudConfig>();
        if (!Staff || !hud.Enabled || !hud.Options.Summon ||
            (!hud.ShowSentryRemovalBadges && (!hud.ShowSentryGroupRemovalBadges ||
                !RemovalPreviewPlan.IsFull(lastLimit, Used)))) return;
        var item = player.HeldItem;
        bool staff = item.sentry || (item.shoot > 0 && ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out var model) && model.sentry);
        double deficit = RemovalPreviewPlan.ResolveDeficit(lastLimit, Used, staff ? 1f : 0f, out bool reference);
        int take = plan.Select(candidates, deficit, Settings.SentryRemovalMode);
        if (take == 0) return;
        predicted.Clear();
        for (int i = 0; i < take; i++)
        {
            int id = -plan.Victim(i).Type;
            predicted[id] = predicted.GetValueOrDefault(id) + 1;
        }
        preview = new(predicted, Settings.SentryRemovalMode, reference, deficit, take, take, 0,
            RemovalPreviewPlan.IsFull(lastLimit, Used));
    }

    public override void PostUpdatePlayers()
    {
        if (Main.dedServ || (uint)Main.myPlayer >= Main.maxPlayers) return;
        var player = Main.LocalPlayer;
        if (!MinionPrioritySystem.Owns(player))
        {
            if (previousCapacity >= 0 || lastLimit >= 0 || spawns.Count > 0) Clear();
            return;
        }
        // Normal placement and capacity changes already went through the
        // native hook. Handle late changes from modded equipment as well.
        if (hooked && Capacity && previousCapacity >= 0 && player.maxTurrets < previousCapacity &&
            settled == sequence && LiveCount() > player.maxTurrets)
            player.UpdateMaxTurrets();
        previousCapacity = player.maxTurrets;
        settled = sequence;
    }

    // Terraria increments GameUpdateCount just after PostUpdatePlayers.
    // Publishing there dropped the heading, badges and tooltip body for
    // one tick every six. Publish after projectile updates, like minions.
    public override void PostUpdateEverything()
    {
        if (Main.dedServ || (uint)Main.myPlayer >= Main.maxPlayers) return;
        var player = Main.LocalPlayer;
        if (!MinionPrioritySystem.Owns(player)) return;
        if (dirty || PreviewDue || lastLimit != player.maxTurrets ||
            player.HeldItem.type != held || revision != MinionPriorityConfig.Revision || !ReferenceEquals(resolved, Settings))
            Refresh(player);
    }
}
