using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using SummonBuffManager.Common.Hud;

namespace SummonBuffManager.Common.Minions;

// All decisions run on the local projectile owner. Native Kill handles sync.
// Never edit slotsMinions, maxMinions, buffs, AI, or projectile active flags.
public sealed class MinionPrioritySystem : ModSystem
{
    private readonly record struct SpawnRecord(int Identity, int Type, long Sequence);

    private readonly Dictionary<int, SpawnRecord> spawns = new();
    private readonly Dictionary<int, int> ranks = new();
    private readonly HashSet<int> nativeOnly = new();
    private readonly List<int> first = new();
    private readonly List<int> last = new();
    private readonly List<MinionCandidate> candidates = new(32);
    private long sequence;
    private readonly List<MinionCandidate> previewCandidates = new(32);
    private readonly RemovalPreviewPlan previewPlan = new();
    private RemovalPreviewSnapshot preview;
    private ulong previewNextTick;
    private bool previewFailed;
    private long previewGeneration;
    private readonly record struct PreviewStamp(int Owner, int Limit, float Used, int Item, int Shoot, int Alt, int Revision, MinionRemovalMode Mode, long Generation);
    private PreviewStamp publishedStamp;
    private int previousLimit = -1;
    private int resolvedRevision = -1;
    private MinionPriorityConfig resolvedConfig;
    private bool previousEnabled;
    private bool fifoConflict;
    private bool staffHook;
    private bool applying;

    private static MinionPriorityConfig Settings => ModContent.GetInstance<MinionPriorityConfig>();
    private static bool Enabled => ModContent.GetInstance<MinionAuthorityConfig>().AllowPriority && Settings.Enabled;

    public override void Load()
    {
        if (Main.dedServ)
            return;
        try
        {
            On_Player.FreeUpPetsAndMinions += BeforeStaffSummon;
            staffHook = true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM] Native staff hook unavailable: " + ex.GetType().Name);
        }
    }

    public override void PostSetupContent()
    {
        fifoConflict = ModLoader.HasMod("FIFO_Minions");
        if (fifoConflict)
            Mod.Logger.Warn("[SBM] FIFO Minions is loaded: SBM staff replacement yields to it; capacity-drop policy remains available.");
    }

    public override void OnWorldLoad() => ResetTracking();
    public override void OnWorldUnload() => ResetTracking();

    public override void Unload()
    {
        if (staffHook)
            On_Player.FreeUpPetsAndMinions -= BeforeStaffSummon;
        staffHook = false;
        ResetTracking();
        ranks.Clear();
        nativeOnly.Clear();
        first.Clear();
        last.Clear();
        resolvedConfig = null;
        resolvedRevision = -1;
    }

    private void ResetTracking()
    {
        spawns.Clear();
        candidates.Clear();
        sequence = 0;
        previousLimit = -1;
        previousEnabled = false;
        applying = false;
        previewFailed = false;
        ClearRemovalPreview();
    }

    internal void RecordSpawn(Projectile projectile)
    {
        // Invalidate a reused slot even for an unrelated new projectile.
        bool reused = spawns.Remove(projectile.whoAmI);
        if (!projectile.minion || projectile.sentry)
        {
            if (reused) InvalidateRemovalPreview();
            return;
        }
        InvalidateRemovalPreview();

        spawns[projectile.whoAmI] = new SpawnRecord(projectile.identity, projectile.type, ++sequence);
    }

    internal void RecordDeath(Projectile projectile)
    {
        if (spawns.TryGetValue(projectile.whoAmI, out var record) &&
            record.Identity == projectile.identity && record.Type == projectile.type)
        {
            spawns.Remove(projectile.whoAmI);
            InvalidateRemovalPreview();
        }
    }

    private static bool Owns(Player player) =>
        !Main.dedServ && Main.netMode != NetmodeID.Server && !Main.gameMenu &&
        player != null && player.active && !player.dead &&
        player.whoAmI == Main.myPlayer && Main.myPlayer >= 0 && Main.myPlayer < Main.maxPlayers;

    private static bool NativeSpecial(int type) =>
        // Native dragon link surgery, paired optics, guardian and stacking minions.
        // Vanilla tiger gem and Abigail counter reserve slots; keep their
        // associated bodies native as well. NeedsUUID covers declared linked types.
        type is ProjectileID.Retanimini or ProjectileID.Spazmamini or ProjectileID.StardustGuardian or
            ProjectileID.StormTigerGem or ProjectileID.AbigailMinion or ProjectileID.AbigailCounter ||
        ProjectileID.Sets.StardustDragon[type] || ProjectileID.Sets.StormTiger[type] || ProjectileID.Sets.NeedsUUID[type] ||
        ProjectileID.Sets.MinionCannotBeFreed[type];

    // The two reviewed Lily bodies depend on one another. Do not treat
    // either as an independently sacrificial slot in any SBM mode.
    // Exact registered names only; conservative exclusion across versions.
    private static bool CoupledModType(int type)
    {
        var content = ModContent.GetModProjectile(type);
        return content != null && content.Mod.Name == "CalamityMod" &&
            content.GetType().FullName is "CalamityMod.Projectiles.Summon.LiliesOfFinalityElster" or
                "CalamityMod.Projectiles.Summon.LiliesOfFinalityAriane";
    }

    private static bool StandardType(int type) =>
        type > 0 && type < ProjectileLoader.ProjectileCount &&
        ProjectileID.Sets.MinionSacrificable[type] && !NativeSpecial(type) &&
        !ProjectileID.Sets.LightPet[type] && !ProjectileID.Sets.MinionShot[type] && !CoupledModType(type);

    private static bool Counts(Projectile p, int owner, bool staff) =>
        p.active && p.owner == owner && p.minion && !p.sentry &&
        (staff || p.type is not (ProjectileID.StardustDragon1 or ProjectileID.StardustDragon4));

    private static bool WeightValid(float slots) => float.IsFinite(slots) && slots >= 0f;

    private void ResolveRules()
    {
        var config = Settings;
        int revision = MinionPriorityConfig.Revision;
        if (ReferenceEquals(config, resolvedConfig) && revision == resolvedRevision)
            return;

        first.Clear();
        last.Clear();
        nativeOnly.Clear();
        Resolve(config.DropFirst, first);
        Resolve(config.DropLast, last);
        if (config.NativeOnly != null)
            foreach (var definition in config.NativeOnly)
                if (definition != null && definition.Type > 0 &&
                    definition.Type < ProjectileLoader.ProjectileCount)
                    nativeOnly.Add(definition.Type);

        MinionPlanner.BuildRanks(first, last, ranks);
        resolvedConfig = config;
        resolvedRevision = revision;
    }

    private static void Resolve(List<ProjectileDefinition> definitions, List<int> destination)
    {
        if (definitions == null)
            return;
        foreach (var definition in definitions)
            if (definition != null && definition.Type > 0 && definition.Type < ProjectileLoader.ProjectileCount)
                destination.Add(definition.Type);
    }

    // Shared read-only candidate collection; preview passes its own list.
    // Include native-only and unknown minions in the measured slot total.
    private double Measure(int owner, bool staff, bool collect, List<MinionCandidate> destination = null)
    {
        double total = 0;
        destination ??= candidates;
        if (collect)
            destination.Clear();

        for (int i = 0; i < Main.maxProjectiles; i++)
        {
            Projectile p = Main.projectile[i];
            if (!Counts(p, owner, staff))
                continue;
            if (!WeightValid(p.minionSlots))
                return double.NaN;

            total += p.minionSlots;
            if (!collect || p.minionSlots <= 0 || !StandardType(p.type) || nativeOnly.Contains(p.type) ||
                !spawns.TryGetValue(i, out var record) ||
                record.Identity != p.identity || record.Type != p.type)
                continue;

            ranks.TryGetValue(p.type, out int rank);
            destination.Add(new MinionCandidate(i, p.identity, p.type, record.Sequence, p.minionSlots, rank));
        }

        return total;
    }

    private bool StillMatches(MinionCandidate candidate, int owner, bool staff)
    {
        Projectile p = Main.projectile[candidate.Slot];
        return Counts(p, owner, staff) && p.identity == candidate.Identity && p.type == candidate.Type &&
            Math.Abs(p.minionSlots - candidate.Slots) <= MinionPlanner.Epsilon &&
            StandardType(p.type) && !nativeOnly.Contains(p.type) &&
            spawns.TryGetValue(candidate.Slot, out var record) && record.Sequence == candidate.Sequence &&
            record.Identity == candidate.Identity && record.Type == candidate.Type;
    }

    private void Debug(string reason, double deficit, int count)
    {
        if (Settings.DebugMode)
            Mod.Logger.Info($"[SBM] Minion priority: {reason}, mode={Settings.RemovalMode}, deficit={deficit:F4}, planned/removed={count}.");
    }

    private void Apply(Player player, double target, bool staff)
    {
        if (applying || target < 0 || !Owns(player) || !Enabled)
            return;

        applying = true;
        try
        {
            ResolveRules();
            double total = Measure(player.whoAmI, staff, collect: true);
            if (!double.IsFinite(total))
            {
                Debug("invalid slot weight; native fallback", 0, 0);
                return;
            }

            double deficit = total - target;
            if (deficit <= MinionPlanner.Epsilon)
                return;

            var mode = Settings.RemovalMode;
            int revision = MinionPriorityConfig.Revision;
            int limit = player.maxMinions;
            int count = MinionPlanner.Select(candidates, deficit, mode);
            if (count == 0)
            {
                Debug("insufficient eligible slots; native fallback", deficit, 0);
                return;
            }

            // Validate the whole plan before the first irreversible native Kill.
            for (int i = 0; i < count; i++)
                if (!StillMatches(candidates[i], player.whoAmI, staff))
                {
                    Debug("stale plan; native fallback", deficit, 0);
                    return;
                }

            double plannedSlots = 0;
            for (int i = 0; i < count; i++) plannedSlots += candidates[i].Slots;
            if (Settings.DebugMode)
                Mod.Logger.Info($"[SBM] Minion priority plan: mode={mode}, path={(staff ? "staff" : "capacity")}, deficit={deficit:F4}, victims={count}, plannedSlots={plannedSlots:F4}, excess={Math.Max(0d, plannedSlots - deficit):F4}.");
            int removed = 0;
            double expected = total;
            for (int i = 0; i < count; i++)
            {
                // OnKill callbacks may alter other projectiles. Re-measure rather
                // than assuming the previous plan is still needed.
                if (!Owns(player) || !Enabled || player.maxMinions != limit ||
                    MinionPriorityConfig.Revision != revision || Settings.RemovalMode != mode ||
                    !(staff ? Settings.HandleNewSummons : Settings.HandleCapacityDrop))
                    break;
                double current = Measure(player.whoAmI, staff, collect: false);
                if (!double.IsFinite(current) || current - target <= MinionPlanner.Epsilon)
                    break;
                // Callback cascades or newly spawned minions invalidate smart
                // slot accounting. Yield instead of chasing a changing roster.
                if (MinionPlanner.Smart(mode) && Math.Abs(current - expected) > MinionPlanner.Epsilon)
                {
                    Debug("roster changed during smart plan; native fallback", current - target, removed);
                    break;
                }

                var candidate = candidates[i];
                if (!StillMatches(candidate, player.whoAmI, staff))
                    break;

                Projectile p = Main.projectile[candidate.Slot];
                p.Kill();
                if (p.active && p.identity == candidate.Identity && p.type == candidate.Type)
                    break; // Native/mod veto or nonstandard kill: never force deactivate.
                removed++;
                expected = current - candidate.Slots;
                if (Settings.DebugMode)
                    Mod.Logger.Info($"[SBM] Removed {ProjectileID.Search.GetName(candidate.Type)} (slots={candidate.Slots:F4}, sequence={candidate.Sequence}, rank={candidate.Rank}).");
            }
            if (Settings.DebugMode)
            {
                double remaining = Measure(player.whoAmI, staff, collect: false);
                Mod.Logger.Info($"[SBM] Minion priority result: mode={mode}, path={(staff ? "staff" : "capacity")}, removed={removed}, observedFreed={total - remaining:F4}, remainingDeficit={Math.Max(0d, remaining - target):F4}.");
            }
            Debug(staff ? "staff replacement" : "capacity reduction", deficit, removed);
        }
        finally
        {
            applying = false;
            candidates.Clear();
        }
    }

    private void BeforeStaffSummon(On_Player.orig_FreeUpPetsAndMinions orig, Player player, Item item)
    {
        if (!fifoConflict && Owns(player) && Enabled && Settings.HandleNewSummons &&
            player.altFunctionUse != 2 && item != null && item.type > 0 &&
            item.type < ItemLoader.ItemCount && !item.sentry && StandardType(item.shoot))
        {
            float required = ItemID.Sets.StaffMinionSlotsRequired[item.type];
            if (float.IsFinite(required) && required > 0 && required <= player.maxMinions)
                Apply(player, player.maxMinions - (double)required, staff: true);
        }

        // Keep native pet handling, special cases, slot validation and hooks.
        orig(player, item);
    }

    private void InvalidateRemovalPreview()
    {
        previewGeneration = unchecked(previewGeneration + 1);
        preview = null;
    }

    private void ClearRemovalPreview()
    {
        InvalidateRemovalPreview();
        previewNextTick = 0;
        previewPlan.Clear();
        previewCandidates.Clear();
    }

    private bool CanPreview(Player player)
    {
        if (previewFailed || !Owns(player) || !Main.hasFocus || !Enabled || !Settings.HandleNewSummons ||
            !staffHook || fifoConflict || applying || player.altFunctionUse == 2)
            return false;
        var hud = ModContent.GetInstance<BuffHudConfig>();
        return hud.Enabled && (hud.ShowSummonRemovalBadges || hud.ShowGroupRemovalBadges) &&
            ModContent.GetInstance<BuffHudPreviewSystem>().RemovalPreviewVisible;
    }

    private PreviewStamp Stamp(Player player) => new(player.whoAmI, player.maxMinions, player.slotsMinions,
        player.HeldItem.type, player.HeldItem.shoot, player.altFunctionUse, MinionPriorityConfig.Revision,
        Settings.RemovalMode, previewGeneration);

    internal RemovalPreviewSnapshot CurrentRemovalPreview(Player player)
    {
        // Cheap freshness/permission checks only: no scans, mapping or planning during draw.
        if (preview == null || !CanPreview(player) || !ReferenceEquals(Settings, resolvedConfig) ||
            Stamp(player) != publishedStamp || Main.GameUpdateCount >= previewNextTick)
            return null;
        return preview;
    }

    private void UpdateRemovalPreview(Player player)
    {
        if (!CanPreview(player))
        {
            if (previewNextTick != 0) ClearRemovalPreview();
            return;
        }
        ulong now = Main.GameUpdateCount;
        if (now < previewNextTick) return;
        previewNextTick = now + RemovalPreviewPlan.RefreshTicks;
        preview = null;
        var stamp = Stamp(player);
        var item = player.HeldItem;
        bool reference = !SummonRosterCounts.TryPreviewStaff(item, out float cost);
        if (reference)
        {
            // Unknown minion/sentry staff, summon-class item or special UI: no
            // fabricated held-weapon forecast. For other items use a full-load reference.
            if (SummonRosterCounts.IsSummonLike(item)) return;
            cost = 1f;
        }
        else if (!StandardType(item.shoot) || item.sentry || cost != ItemID.Sets.StaffMinionSlotsRequired[item.type])
            return;

        // This is after the actual capacity transition, so resolving rules
        // here cannot consume a pending gameplay capacity revision.
        ResolveRules();
        double total = Measure(player.whoAmI, staff: true, collect: true, destination: previewCandidates);
        if (!SummonCountPolicy.BudgetMatches(player.maxMinions, player.slotsMinions, total)) return;
        double deficit = RemovalPreviewPlan.Deficit(player.maxMinions, total, cost, reference);
        if (deficit <= MinionPlanner.Epsilon) return;
        int count = previewPlan.Select(previewCandidates, deficit, stamp.Mode);
        if (count == 0) return;
        var claims = new SummonRosterCounts.Counts(player);
        var byBuff = new Dictionary<int, double>();
        int unmapped = 0;
        double freed = 0d;
        for (int i = 0; i < count; i++)
        {
            var victim = previewPlan.Victim(i);
            if (!StillMatches(victim, player.whoAmI, staff: true)) return;
            freed += victim.Slots;
            int buff = claims.ClaimedBuff(victim.Type);
            if (buff <= 0 || StatusBuffRegistry.Contains(buff))
            {
                unmapped++;
                continue;
            }
            byBuff.TryGetValue(buff, out double value);
            byBuff[buff] = value + victim.Slots;
        }
        publishedStamp = stamp;
        preview = new RemovalPreviewSnapshot(byBuff, stamp.Mode, reference, deficit, freed, count, unmapped);
    }

    public override void PreUpdateProjectiles()
    {
        if (Main.dedServ || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers)
            return;
        Player player = Main.LocalPlayer;
        if (!Owns(player))
        {
            if (previousLimit != -1 || spawns.Count != 0)
                ResetTracking();
            return;
        }

        bool active = Enabled && Settings.HandleCapacityDrop;
        int limit = Math.Max(0, player.maxMinions);
        bool shouldCheck = active && (!previousEnabled || limit < previousLimit ||
            resolvedRevision != MinionPriorityConfig.Revision);
        previousLimit = limit;
        previousEnabled = active;

        if (shouldCheck)
            Apply(player, limit, staff: false);

        // Optional presentation may never interfere with actual priority.
        try { UpdateRemovalPreview(player); }
        catch (Exception ex)
        {
            ClearRemovalPreview();
            previewFailed = true;
            Mod.Logger.Warn("[SBM][HUD][REMOVAL] disabled for this world: " + ex.GetType().Name);
        }
    }
}
