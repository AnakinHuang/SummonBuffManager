using System;
using System.Collections.Generic;
using System.Globalization;

namespace SummonBuffManager.Common.Hud;

internal readonly record struct NativeDrawCount(int Slot, int Icons, int Times);
internal readonly record struct NativeHookIdentity(bool Detour, bool AssemblyMatches,
    string Mod, string Version, string Type, string Method, string Mvid, int Token, string Hash);

// Validate the complete captured command set before sending any replacement draw.
// No Terraria dependency and no claim that GPU submission can be rolled back.
internal enum NativeHudScope { None, Regular, Equipment }

// Persisted values: 1/2/3 were old Standard/Enhanced/Experimental.
// 4 is a new opt-in, never an alias for the old Experimental value.
public enum HudCompatibilityMode { Conservative = 0, Default = 3, NativeFirst = 4 }

// Per-probe diagnostic state only. Never use this for input or draw eligibility.
internal struct NativeContextLog
{
    private const long StableMilliseconds = 250;
    private string lastReported, pending;
    private long pendingSince;
    private int reported;

    private static bool Routine(string state, string frameContext) =>
        state == frameContext || state is "typing-no-input" or "chat-no-input" or "unfocused-no-input";

    internal bool ShouldReport(string state, string frameContext, long elapsedMilliseconds)
    {
        if (reported >= 32) return false;
        if (state == lastReported)
        {
            pending = null;
            return false;
        }

        // First observation and real context blocks/resumes are immediate.
        if (lastReported != null && Routine(lastReported, frameContext) && Routine(state, frameContext))
        {
            if (state != pending)
            {
                pending = state;
                pendingSince = elapsedMilliseconds;
                return false;
            }
            if (elapsedMilliseconds - pendingSince < StableMilliseconds) return false;
        }

        lastReported = state;
        pending = null;
        reported++;
        return true;
    }
}

internal static class NativeCompactPolicy
{
    internal static HudCompatibilityMode NormalizeMode(HudCompatibilityMode mode) => mode switch
    {
        HudCompatibilityMode.Conservative => HudCompatibilityMode.Conservative,
        HudCompatibilityMode.NativeFirst => HudCompatibilityMode.NativeFirst,
        _ => HudCompatibilityMode.Default
    };

    // Parse old names and numbers without keeping obsolete UI enum members.
    internal static HudCompatibilityMode ParseSavedMode(string value)
    {
        switch (value?.Trim().ToUpperInvariant())
        {
            case "CONSERVATIVE": return HudCompatibilityMode.Conservative;
            case "STANDARD":
            case "ENHANCED":
            case "EXPERIMENTAL":
            case "DEFAULT": return HudCompatibilityMode.Default;
            case "NATIVEFIRST": return HudCompatibilityMode.NativeFirst;
        }
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)
            ? NormalizeMode((HudCompatibilityMode)number) : HudCompatibilityMode.Default;
    }

    internal static HudCompatibilityMode MigrateMode(bool? compatibility, bool? experimental) =>
        compatibility == false ? HudCompatibilityMode.Conservative : HudCompatibilityMode.Default;

    internal static HudCompatibilityMode ResolveSavedMode(HudCompatibilityMode mode, bool? compatibility, bool? experimental) =>
        (int)mode == -1 ? MigrateMode(compatibility, experimental) : NormalizeMode(mode);

    // Only a fully catalog-owned observed extension scope may elevate Default.
    // Explicit Safe never elevates; explicit NativeFirst is independent of catalog.
    internal static HudCompatibilityMode EffectiveMode(HudCompatibilityMode mode, bool catalogPath) =>
        NormalizeMode(mode) == HudCompatibilityMode.Default && catalogPath
            ? HudCompatibilityMode.NativeFirst : NormalizeMode(mode);

    internal static bool OwnLayout(HudCompatibilityMode mode) => NormalizeMode(mode) != HudCompatibilityMode.Conservative;
    internal static bool ReflowLayout(HudCompatibilityMode mode) => OwnLayout(mode);
    internal static bool ExtendedLayout(HudCompatibilityMode mode) => OwnLayout(mode);
    internal static bool AllowPassthrough(HudCompatibilityMode mode, bool verifiedCatalogOwner) =>
        verifiedCatalogOwner || OwnLayout(mode);

    internal static bool ExperimentalOuterHook(HudCompatibilityMode mode, NativeHookIdentity hook) =>
        OwnLayout(mode) && hook.AssemblyMatches &&
        !string.IsNullOrEmpty(hook.Mod) && !string.IsNullOrEmpty(hook.Version);

    internal static bool NativeFirst(HudCompatibilityMode mode) =>
        NormalizeMode(mode) == HudCompatibilityMode.NativeFirst;

    // NativeFirst is not an authorization check on foreign code. This only
    // chooses whether SBM attempts its own structurally verified attachment.
    internal static bool TryExtensionScope(HudCompatibilityMode requested, bool catalogPath, bool legacyAccepted) =>
        legacyAccepted || NativeFirst(EffectiveMode(requested, catalogPath));

    // A genuine native veto with an empty hitbox remains hidden, not a
    // synthesized SBM member. A visible custom veto or changed drawable/hit
    // geometry belongs to the original native slot.
    internal static bool NativeFirstPassthrough(bool nativeFirst, bool allowed, bool empty, bool adjusted) =>
        nativeFirst && (allowed ? empty || adjusted : !empty);

    internal static bool NativeFirstVetoDuration(bool nativeFirst, bool hiddenVeto) =>
        nativeFirst && hiddenVeto;

    internal static bool SuspendCompactInput(bool nativeFirst, bool nativeHover, bool uncertainPassthrough) =>
        nativeHover || (!nativeFirst && uncertainPassthrough);

    internal static bool RetryNativeTransition(bool nativeFirst, bool nativeHover, bool hasPassthrough, string reason) =>
        nativeFirst && nativeHover && hasPassthrough && reason == "membership-mismatch";

    internal static bool AllowNativeHit(bool capturing, bool nativeHit) => !capturing && nativeHit;
    internal static bool AllowInteraction(bool focused, bool chatting, bool textEntry = false) =>
        focused && !chatting && !textEntry;

    // Presentation classification and stale snapshot slots never grant
    // cancellation authority. Resolve only a unique active native type.
    internal static int CancellationSlot(int[] types, int[] times, int type, bool registered, bool nativeDebuff)
    {
        if (!registered || nativeDebuff || type <= 0 || types == null || times == null ||
            types.Length != times.Length) return -1;
        int slot = -1;
        for (int i = 0; i < types.Length; i++)
        {
            if (types[i] != type) continue;
            if (slot >= 0 || times[i] <= 0) return -1;
            slot = i;
        }
        return slot;
    }

    internal static bool CanDispatchCancellation(bool automatic, bool committed, bool interaction, bool rightEdge) =>
        automatic && committed && interaction && rightEdge;

    // Exact installed-binary identities, reviewed from the our team's IL export.
    // No name-only or version-range admission; only the equipment outer may use this gate.
    internal static bool ReviewedEquipmentHook(NativeHookIdentity h) => h.AssemblyMatches &&
        (h.Detour && h.Mod == "ZenithArmor" && h.Version == "0.8.7.6" &&
         h.Type == "ZenithArmor.Content.Items.BrokenHero.HeroArmorBag" && h.Method == "On_Main_DrawInventory" &&
         h.Mvid == "b3fdca8f-29bf-49f3-baef-2cd0311c2c49" && h.Token == 0x0600023E &&
         h.Hash == "F2CDC8C9FA7EB56E21E1E07C9CD05E39B0A8E5812C93263EE58F182418175DE0" ||
         !h.Detour && h.Mod == "HighFPSSupport" && h.Version == "0.6.6.5" &&
         h.Type == "HighFPSSupport.TickRateModifier" && h.Method == "PatchDrawInventory" &&
         h.Mvid == "5b69f4ff-4cfc-4de5-ba85-ac28aab903c0" && h.Token == 0x0600002F &&
         h.Hash == "1FE113EBE0120EBBB42BC01DF5B451C3CA6C0F9307CFF4D01E2780ABC5F0D530");

    // Exact runtime identities recorded by the our team for ImproveGame
    // 1.8.3; only the known equipment coordinate conflict may be relaxed.
    internal static bool ReviewedQoTEquipmentHook(NativeHookIdentity h) =>
        !h.Detour && h.AssemblyMatches && h.Mod == "ImproveGame" && h.Version == "1.8.3" &&
        h.Type == "ImproveGame.Modules.InfiniteBuff.HideGlobalBuff" &&
        h.Mvid == "e07f4050-1e91-4454-8d43-939c04a65a57" &&
        (h.Method == "IL_Main_DrawInventory" && h.Token == 0x0600103B &&
         h.Hash == "CF58AC76958D6E0952D3925D3521E1CB11A102ABAC9C820B1872E0C0416FFABF" ||
         h.Method == "ClickBuff" && h.Token == 0x06001039 &&
         h.Hash == "7ACEE6FF90A5ADBA0B63F25192BAE4B8F5A29EBE8813417A5F55C39DAFE99426");

    // Explicit our team opt-in: allow only these loaded Mod.Code identities,
    // on the audited outer method, not arbitrary hooks from a trusted mod.
    // Version/fingerprint differences remain visible in the hook diagnostic.
    internal static bool NamedOuterHook(NativeHookIdentity h, bool equipment) =>
        h.AssemblyMatches && !string.IsNullOrEmpty(h.Version) &&
        (equipment && h.Detour && h.Mod == "ZenithArmor" &&
         h.Type == "ZenithArmor.Content.Items.BrokenHero.HeroArmorBag" && h.Method == "On_Main_DrawInventory" ||
         equipment && !h.Detour && h.Mod == "HighFPSSupport" &&
         h.Type == "HighFPSSupport.TickRateModifier" && h.Method == "PatchDrawInventory" ||
         !h.Detour && h.Mod == "ImproveGame" &&
         h.Type == "ImproveGame.Modules.InfiniteBuff.HideGlobalBuff" &&
         (h.Method == (equipment ? "IL_Main_DrawInventory" : "IL_Main_DrawInterface_Resources_Buffs") ||
          h.Method == "ClickBuff"));

    // Reviewed sibling integration: only the actual EVS armor inventory
    // manipulators, only on DrawInventory's equipment outer, only when
    // catalog trust is enabled by the caller. Not a general EVS exemption.
    internal static bool NamedSeriesEquipmentHook(NativeHookIdentity h, bool equipment) =>
        equipment && !h.Detour && h.AssemblyMatches && h.Mod == "EquipmentVanitySwitch" &&
        !string.IsNullOrEmpty(h.Version) && !string.IsNullOrEmpty(h.Hash) &&
        h.Type == "EquipmentVanitySwitch.Common.Vanity.ArmorVanityHooks" &&
        (h.Method == "EditInventory" || h.Method == "EditFunctionalInventory");

    // Single release-pinned catalog. Native, LMC and chat all derive pages
    // from this literal; admission derives keys from the same data. Published
    // items use verified Workshop IDs. Reviewed local builds use exact aliases.
    // No display-name matching or live tag query.
    internal const string TrustedCatalog =
        "• Summoners' Association (2561619075)\n" +
        "• Better Zoom (2562953970)\n" +
        "• Advanced World Generation (2562968836)\n" +
        "• Magic Storage (2563309347)\n" +
        "• Cheat Sheet (2563784437)\n" +
        "• Dialogue Panel Rework (2563815443)\n" +
        "• The Stars Above (2563862309)\n" +
        "• Cheat Extensions for Hero's/Cheat Sheet (2564381975)\n" +
        "• HP Awareness (2564503881)\n" +
        "• HERO's Mod (2564645933)\n" +
        "• Antisocial (2564872136)\n" +
        "• Auto Trash (2565540604)\n" +
        "• Ore Excavator (2565639705)\n" +
        "• Chat Source (2566083800)\n" +
        "• Ultimate Potions Mod (2566387467)\n" +
        "• Fargo's Enemy Modifiers (2567580488)\n" +
        "• Better Friendly NPCs (2568214360)\n" +
        "• Fargo's Mutant Mod (2570931073)\n" +
        "• Wing Slot Extra (2597324266)\n" +
        "• AlchemistNPC Lite (2599842771)\n" +
        "• Armor Modifiers & Reforging (2603400287)\n" +
        "• Example Mod (2615761271)\n" +
        "• Recipe Browser (2619954303)\n" +
        "• Boss Checklist (2669644269)\n" +
        "• Lights And Shadows (2670628346)\n" +
        "• Census - Town NPC Checklist (2687866031)\n" +
        "• ArmamentDisplay (2763158325)\n" +
        "• Fargo's Music Mod (2782337219)\n" +
        "• Subworld Library (2785100219)\n" +
        "• Structure Helper (2790924965)\n" +
        "• Colored Damage Types (2793782057)\n" +
        "• Gravitation Don't Flip the Screen (2793971101)\n" +
        "• Quality of Terraria / 更好的体验 (2797518634|ImproveGame)\n" +
        "• Fargo's Best of Both Worlds (2802867430)\n" +
        "• Equipment Modifiers & Reforging (2805399398)\n" +
        "• Player Swap (2806899404)\n" +
        "• Shared World Map (2815010161)\n" +
        "• Fargo's Souls Mod (2815540735)\n" +
        "• Vanilla Calamity Mod Music (2816188633)\n" +
        "• Boss Cursor (2816694149)\n" +
        "• Better Blending (2816941454)\n" +
        "• Atmospheric Torches (2817496179)\n" +
        "• Pylons Prevent Evils (2820025575)\n" +
        "• Fancy Lighting (2822950837)\n" +
        "• Calamity Mod (2824688072)\n" +
        "• Calamity Mod Music (2824688266)\n" +
        "• 灾厄Mod-汉化补丁 (2825151264)\n" +
        "• More Accessory Slots (2825583251)\n" +
        "• DPSExtreme (2827999994)\n" +
        "• UnNerfs Calamity (2828997816)\n" +
        "• Aimbot (2831179995)\n" +
        "• Wikithis (2832487441)\n" +
        "• Exotic Life Fruits (2836321449)\n" +
        "• Catalyst Mod (2838015851)\n" +
        "• Basic Automated (Vein) Mining (2838188064)\n" +
        "• WorldGen Previewer (2843258712)\n" +
        "• Chinese Patch for Fargo's Mutant Mod & Fargo's Souls Mod (2847120725)\n" +
        "• Snatcher from AlchemistNPC (2859362196)\n" +
        "• Smarter Cursor (2877850919)\n" +
        "• Faster UI (2890863160)\n" +
        "• Fargo's Soul Mod Extras (2906451681)\n" +
        "• absoluteAquarian Utilities (2908170107)\n" +
        "• Thorium Mod (2909886416)\n" +
        "• Shoe Slot (2917091521)\n" +
        "• Pinyin Search Support for Recipe Browser (2938711389)\n" +
        "• DragonLens (2939737748)\n" +
        "• Spirit Classic (2982372319)\n" +
        "• Extra Accessory Slot (2984386500)\n" +
        "• In-game Translate (3001536716)\n" +
        "• Concise Mods List (3001692619)\n" +
        "• Disable Meteor Dropping (3009011436)\n" +
        "• Bank Buttons (3010989007)\n" +
        "• True Tooltips (3014421997)\n" +
        "• Magic Builder (3024322683)\n" +
        "• Magic Storage Pinyin Search (3025497808)\n" +
        "• Block's Info Accessories (3026604494)\n" +
        "• Zenith Armor (3036601662|ZenithArmor)\n" +
        "• Calamity - Fargo's Souls DLC (3044249615)\n" +
        "• Cursor Indicator (3045309304)\n" +
        "• UltraSonic (3046264015)\n" +
        "• 瑟银&更多附属汉化补丁(繁体暂时停更) (3055383223)\n" +
        "• High FPS Support (3119712528|HighFPSSupport)\n" +
        "• More Accessories CN (3128243548)\n" +
        "• Generated Housing (3141716573)\n" +
        "• InfraSonic (3148310222)\n" +
        "• Ultimate Potions-汉化 (3170319792)\n" +
        "• Lurrae's Core Mod (3175563903)\n" +
        "• Terratweaks (3175569149)\n" +
        "• MooMoo's MegaMap (3213525145)\n" +
        "• Luminance (3222493606)\n" +
        "• Armor Pockets (3241704749)\n" +
        "• Off Hand Slot (3293218222)\n" +
        "• Mod Folder System (3299699015)\n" +
        "• 环境瓶 (3349758108)\n" +
        "• SilkyUI (3403460014)\n" +
        "• BetterChatBox (3429640606)\n" +
        "• Surge Protector 电涌保护器 (3434540432)\n" +
        "• Auto Reforge Plus (3443694510)\n" +
        "• Spirit Music Mod (3449149200)\n" +
        "• Spirit Reforged (3449158983)\n" +
        "• WeaponOut Lite (3455924006)\n" +
        "• DAYBREAK (3478363753)\n" +
        "• WeaponOutLite-个人汉化 (3488801006)\n" +
        "• 角色创建预设CharCreationPreset (3493069544)\n" +
        "• ExoticFruits汉化 (3542415511)\n" +
        "• Liquid Slopes Patch (3567964103)\n" +
        "• ACCBag饰品包 (3631557282)\n" +
        "• Magic Storage - Mod List Tweaks (3732711988)\n" +
        "• Settings Overhaul (3751487992)\n" +
        "• Magic Storage Enhanced (3767720306)\n" +
        "• tOptimization (3785078221)\n" +
        "• TerraPlayerBot (3817076614)\n" +
        "• Movement Speed Limiter 移动速度限制器 (3849511589|MovementSpeedLimiter)\n" +
        "• Opacity & Transparency Controller 透明度控制器 (3850014669|ProjectileEffectOpacity)\n" +
        "• Live Mod Config 模组实时配置器 (3850561384|LiveModConfig)\n" +
        "• Equipment & Vanity Switch 装备与时装切换器 (3854015368|EquipmentVanitySwitch)\n" +
        "• Hide Projectiles & Effects (Client-Side Lag Reducer) (3858586480)\n" +
        "• Project Zenith 天顶计划 (3860534726|ProjectZenith)\n" +
        "• 星海苍穹 · 个人深度汉化 The Stars Above · Unofficial CN Ultra (3863511478|StarsAboveCNUltra)";

    internal const string TrustedCatalogCommand = "/sbmhud trusted [page]";
    internal const int TrustedPageSize = 12;
    private static readonly HashSet<string> CatalogKeys = BuildCatalogKeys();
    private static HashSet<string> BuildCatalogKeys()
    {
        var result = new HashSet<string>(StringComparer.Ordinal);
        foreach (string line in TrustedCatalog.Split('\n'))
        {
            int start = line.LastIndexOf('(');
            if (start >= 0 && line.EndsWith(")", StringComparison.Ordinal))
                foreach (string key in line.Substring(start + 1, line.Length - start - 2).Split('|'))
                    result.Add(key);
        }
        return result;
    }

    internal static bool TrustedCatalogOwner(string modName, ulong workshopId) =>
        (!string.IsNullOrEmpty(modName) && !ulong.TryParse(modName, out _) && CatalogKeys.Contains(modName)) ||
        (workshopId != 0 && CatalogKeys.Contains(workshopId.ToString(CultureInfo.InvariantCulture)));

    internal static bool AdmitOuterHook(bool exactReviewed, bool namedTrust, NativeHookIdentity hook, bool equipment,
        bool trustedOwner = false) =>
        exactReviewed || (namedTrust && hook.AssemblyMatches &&
            (NamedOuterHook(hook, equipment) || trustedOwner));

    internal static bool EquipmentLayoutAllowed(bool equipmentScope, bool compatibility) => equipmentScope && compatibility;
    internal static bool ExperimentalEquipmentAllowed(bool equipmentScope, bool compatibility, bool experimental) =>
        EquipmentLayoutAllowed(equipmentScope, compatibility) && experimental;

    // Vanilla chest indices and four vanilla personal banks are ordinary inventory contexts.
    // Unknown negative custom storage (including HeroArmorBag) retains isolation.
    internal static bool EquipmentStorageClear(int chest) => chest >= -5;

    internal static NativeHudScope AutomaticScope(bool enabled, bool hasPlayer, bool inventory,
        int page, bool blocked, int chest)
    {
        if (!enabled || !hasPlayer || blocked) return NativeHudScope.None;
        if (!inventory) return NativeHudScope.Regular;
        return page == 2 && EquipmentStorageClear(chest)
            ? NativeHudScope.Equipment : NativeHudScope.None;
    }

    // Only an observed coordinate collision may be retried after a completed
    // rollback. Never retry a rejected callback, asset, hook or GPU exception.
    internal static bool LayoutRejectionCanRetry(string reason) =>
        reason is "ambiguous-native-coordinate" or "unreviewed-equipment-grid" or
            "equipment-cell-out-of-bounds" or "equipment-counter-out-of-bounds" or "overlapping-compact-cells";
    internal static bool RetryCollision(string reason, bool layoutCompatibility = false) =>
        reason == "ambiguous-native-coordinate" || reason == "context-changed" || reason == "no-sample" ||
        reason == "native-first-slot-retry" || reason == "native-first-membership-transition" ||
        (layoutCompatibility && LayoutRejectionCanRetry(reason));
    internal static bool RetryPassive(string reason, bool layoutCompatibility = false) =>
        RetryCollision(reason, layoutCompatibility) || reason == "master-disabled" || reason == "no-sample" || reason == "context-changed";
    // A presentation-order change is not permission to bypass a pending
    // collision cooldown or a latched hard rejection.
    internal static bool OrderNeedsPreflight(bool ready, bool? previous, bool current) =>
        ready && previous.HasValue && previous.Value != current;
    internal const long PassiveRetryMilliseconds = 1000;
    // Routine geometry gets two immediate recovery attempts. Persistent
    // inability to construct a valid frame stays native during a short
    // cooldown rather than spending every draw on a doomed transaction.
    internal static long OwnershipRetryDelay(bool ownership, int consecutiveFailures) =>
        ownership && consecutiveFailures < 3 ? 0 : PassiveRetryMilliseconds;
    internal static bool PassiveDue(long now, long deadline) => now >= deadline;

    internal const int EquipmentStep = 46, EquipmentCounterHeight = 14;

    internal static bool EquipmentCellFits(int x, int y, int w, int h, int viewportW, int viewportH) =>
        x >= 0 && y >= 0 && w > 0 && h > 0 && w <= EquipmentStep && h <= EquipmentStep &&
        w <= viewportW && h <= viewportH && x <= viewportW - w && y <= viewportH - h;

    // Only observed cells participate; never deduplicate permitted Buffs or
    // infer new coordinates. Reviewed QoT repeats must be consecutive.
    internal static bool EquipmentGrid(IReadOnlyList<NativeVisibilitySample> samples, bool reuseEquipmentCells = false, bool includeVeto = false)
    {
        int x = 0, y = 0, top = 0, rows = 0, fullRows = 0;
        foreach (var s in samples)
        {
            if (!s.Allowed && !includeVeto) continue;
            int nx = s.Native.X, ny = s.Native.Y;
            if (nx < 0 || ny < 0) return false;
            if (rows == 0) { x = nx; y = top = ny; rows = 1; continue; }
            if (reuseEquipmentCells && nx == x && ny == y) continue;
            if (nx == x && ny == y + EquipmentStep)
            {
                if (fullRows != 0 && rows >= fullRows) return false;
                y = ny; rows++; continue;
            }
            if (nx != x - EquipmentStep || ny != top || (fullRows != 0 && rows != fullRows)) return false;
            fullRows = rows; rows = 1; x = nx; y = ny;
        }
        return true;
    }

    // For an admitted equipment context, its raw grid may be valid even
    // during a visibility transition where the permitted cells have gaps.
    // Experimental mode relaxes grid shape only, not membership, assets or
    // destination-cell capacity. The final asset/overlap check remains mandatory.
    internal static bool EquipmentLayoutAccepted(IReadOnlyList<NativeVisibilitySample> samples,
        bool compatibility, bool experimental) =>
        EquipmentGrid(samples) || (compatibility &&
            (experimental || EquipmentGrid(samples, true, includeVeto: true)));

    internal static string Reject(bool valid, bool hover, IReadOnlyList<NativeVisibilitySample> samples,
        IReadOnlyList<NativeDrawCount> counts, int groups)
    {
        if (!valid) return "invalid-frame";
        if (hover) return "native-hover";
        var slots = new Dictionary<int, NativeDrawCount>();
        foreach (var count in counts)
            if (count.Slot < 0 || !slots.TryAdd(count.Slot, count)) return "command-membership";
        var seen = new HashSet<int>();
        int visible = 0;
        foreach (var sample in samples)
        {
            if (!seen.Add(sample.Native.Slot)) return "command-membership";
            if (sample.PreCount != 1 || sample.PostCount != 1) return "callback-mismatch";
            slots.TryGetValue(sample.Native.Slot, out var count);
            // Explicit native pass-through is never grouped or captured.
            // It still participates in membership and callback validation.
            if (sample.Passthrough)
            {
                if (count.Icons != 0 || count.Times != 0) return "passthrough-captured";
                continue;
            }
            if (!sample.Allowed)
            {
                if (!sample.EmptyHitbox || count.Icons != 0 || count.Times != 0)
                    return "veto-with-draw";
                continue;
            }
            if (sample.EmptyHitbox || sample.Adjusted || count.Icons != 1 || count.Times < 0 || count.Times > 1)
                return "unexpected-native-draw";
            visible++;
        }
        foreach (var slot in slots.Keys)
            if (!seen.Contains(slot)) return "command-membership";
        // A complete frame need not reduce the count. One visible buff or
        // verified all-hidden buffs are normal transient states, not failures.
        if (groups < 0 || groups > visible || (groups == 0 && visible > 0)) return "invalid-group-count";
        return null;
    }
}
