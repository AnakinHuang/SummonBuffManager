using System;
using AnakinsQoL.Internal;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Bounded HUD transaction. Audited icon, duration and hit-test sites in
// DrawBuffIcon only. A committed automatic frame may dispatch one native
// cancellation request; no direct Buff or projectile writes.
internal sealed class NativeCompactDrawBuffer : IDisposable
{
    private const string IconHash = "57D548916F3CD5FA0F5D54E5D6C76E3AF8D7CCDC2066B8CBB2015B04208EB47E";
    private const string OuterHash = "43D2A3482FA90A65C43B38522CD9D7D587DFCC66B7269E0223DDD3A98BFCAAB1";
    private const string EquipmentHash = "247024D8348DFCE3B8AD1B2C3D821E2BF4BCAA7E95E91A29C4506D3810C3FF38";
    private readonly bool equipmentMode, reviewedQoTEquipment;
    internal bool ReviewedQoTEquipment => equipmentMode && reviewedQoTEquipment;
    internal bool TrustedHudHookAllowlist { get; }
    internal HudCompatibilityMode RequestedMode { get; }
    internal HudCompatibilityMode EffectiveMode { get; }
    internal bool NativeFirstEnabled => NativeCompactPolicy.NativeFirst(EffectiveMode);
    internal bool OwnershipEnabled => NativeCompactPolicy.OwnLayout(EffectiveMode);
    internal bool EquipmentLayoutCompatibility => OwnershipEnabled;
    internal bool ExperimentalEquipmentLayout => NativeCompactPolicy.ReflowLayout(EffectiveMode);
    internal bool ManagementSearchActive => management?.CanKeepSearch == true;
    private ulong lastCommittedTick;
    private bool hasCommitted;
    internal bool RecentCommit => PublicApiPolicy.RecentCommit(hasCommitted, lastCommittedTick, Main.GameUpdateCount);
    internal bool PanelVisible(bool status) => management?.VisiblePanel(status) == true;
    internal void ProcessManagementInput() => management?.ProcessInput();
    private readonly GroupManagementPanel management;
    internal void CloseManagement(string reason) => management?.Close(reason);
    internal void ReserveManagementInput() => management?.ReserveInput();
    private readonly Action<string> log;
    private readonly List<DrawCommand> commands = new(256);
    private readonly Dictionary<int, string> typeGate = new();
    private readonly HashSet<int> passthroughTypes = new();
    private readonly Dictionary<string, bool> trustedBuffOwners = new(StringComparer.Ordinal);
    internal bool PassthroughSlot { get; private set; }
    private bool nativeHiddenVeto;
    internal NativeHudReservation NativeIconReservation { get; private set; }
    internal NativeHudReservation NativeDurationReservation { get; private set; }
    // Per-probe slot/type only. Do not replay or infer foreign callbacks.
    private readonly Dictionary<int, int> deferredNativeSlots = new();
    private ILHook hook;
    private bool buffering, failed, disposed;
    private string frameTypeRejection;
    private readonly NativeBuffFrame liveFrame = new();
    private int transitionCount, nativeExpiryCount;

    internal void ObserveBuffList() => liveFrame.Capture(Main.LocalPlayer.buffType, Main.LocalPlayer.buffTime);

    internal string VerifyTransition(string reason, IReadOnlyList<NativeVisibilitySample> samples)
    {
        if (reason != "membership-mismatch") return reason;
        var player = Main.LocalPlayer;
        bool changed = liveFrame.Changed(samples, player.buffType, player.buffTime,
            out int slot, out int observed, out int live);
        if (!changed || ++transitionCount <= 16)
        {
            string kind = changed ? "buff-list-changed" : "membership-mismatch";
            int ticks = slot >= 0 && slot < player.buffTime.Length ? player.buffTime[slot] : -1;
            log($"[SBM][HUD][COMPACT] {kind} slot={slot} observed={observed} live={live} calls={samples.Count} before={liveFrame.InitialType(slot)} ticks={ticks} observedKey={BuffKey(observed)} liveKey={BuffKey(live)}");
        }
        return changed ? "buff-list-changed" : reason;
    }

    // A missing translation or stale registry entry must never break recovery.
    private static string BuffKey(int type)
    {
        if (type <= 0) return "-";
        try { return BuffSnapshot.StableKey(type).Replace("\r", "").Replace("\n", ""); }
        catch { return type.ToString(); }
    }

    private NativeDrawCount[] DrawCounts() => commands.GroupBy(c => c.Slot)
        .Select(g => new NativeDrawCount(g.Key, g.Count(c => c.IsIcon), g.Count(c => !c.IsIcon))).ToArray();
    private int slot = -1, compactFrames, fallbackFrames, events;
    private int hoverFrames, blockedNativeHits, consumedLeft, consumedRight;
    private string lastState;
    private bool? lastQoTReuse;
    internal bool Failed => failed;
    internal string LastReason { get; private set; }
    private bool collisionRestored;
    internal void ResetForPreflight(bool clearLog = true)
    {
        CloseManagement("preflight");
        if (clearLog) lastState = null;
        LastReason = null;
        hasCommitted = false;
    }
    internal bool RecoverCollision()
    {
        if (!failed || !collisionRestored || !NativeCompactPolicy.RetryCollision(LastReason, EquipmentLayoutCompatibility)) return false;
        collisionRestored = false;
        failed = false;
        ResetForPreflight(clearLog: !OwnershipEnabled);
        return true;
    }

    private readonly record struct DrawCommand(int Slot, SpriteBatch Batch, Texture2D Texture,
        DynamicSpriteFont Font, string Text, Vector2 Position, Rectangle? Source, Color Color,
        float Rotation, Vector2 Origin, float Scale, SpriteEffects Effects, float Depth)
    {
        internal bool IsIcon => Texture != null;
        internal void Draw(Vector2 delta, bool roundIcon = false, float iconOpacity = 1f)
        {
            if (IsIcon)
            {
                var tint = Color * iconOpacity;
                if (!roundIcon || !RoundedIcon.TryDrawNative(Batch, Texture, Source, Position + delta,
                    tint, Rotation, Origin, Scale, Effects, Depth))
                    Batch.Draw(Texture, Position + delta, Source, tint, Rotation, Origin, Scale, Effects, Depth);
            }
            else
                Batch.DrawString(Font, Text, Position + delta, Color, Rotation, Origin, Scale, Effects, Depth);
        }
    }

    internal NativeCompactDrawBuffer(MethodInfo draw, MethodInfo outer, MethodInfo preDraw, Action<string> log, bool equipmentMode = false, bool automaticMode = false)
    {
        this.log = log;
        this.equipmentMode = equipmentMode;
        if (automaticMode) management = new GroupManagementPanel(log);
        if (!Fingerprint(draw, IconHash) || !Fingerprint(outer, equipmentMode ? EquipmentHash : OuterHash))
            throw new InvalidOperationException("Unreviewed native IL fingerprint");
        TrustedHudHookAllowlist = ModContent.GetInstance<BuffHudConfig>().TrustedHudHookAllowlist;
        RequestedMode = NativeCompactPolicy.NormalizeMode(ModContent.GetInstance<BuffHudConfig>().CompatibilityMode);
        reviewedQoTEquipment = CheckExistingHooks(draw, outer, preDraw, equipmentMode, TrustedHudHookAllowlist,
            RequestedMode, log, out bool catalogPath);
        EffectiveMode = NativeCompactPolicy.EffectiveMode(RequestedMode, catalogPath);
        log($"[SBM][HUD][COMPACT] ownership requested={RequestedMode} effective={EffectiveMode} catalog-path={catalogPath}");
        log($"[SBM][HUD][COMPACT] named-hook-allowlist={TrustedHudHookAllowlist} qot-layout-reviewed={reviewedQoTEquipment}");
        hook = new ILHook(draw, Edit, null, false);
        try { hook.Apply(); }
        catch
        {
            var owned = hook;
            hook = null;
            disposed = failed = true;
            if (!CleanupPolicy.Attempt(() => owned?.Dispose(), log, "failed compact install detach"))
                throw new IncompleteCleanupException("Native compact install cleanup incomplete");
            throw;
        }
    }

    // Inspect only the concrete native entry points at session start. Other
    // native hooks and dynamic installation during this manual session are not certified.
    private static bool CheckExistingHooks(MethodInfo draw, MethodInfo outer, MethodInfo preDraw, bool equipmentMode, bool namedTrust, HudCompatibilityMode mode, Action<string> log, out bool catalogPath)
    {
        bool trustedSeen = false, otherSeen = false;
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        var post = typeof(BuffLoader).GetMethod("PostDraw", flags);
        if (post == null) throw new InvalidOperationException("Native PostDraw missing");
        string rejected = null;
        int qotLayout = 0, qotClick = 0;
        var trustedOwners = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var method in new[] { draw, outer, preDraw, post })
        {
            var info = DetourManager.GetDetourInfo(method);
            foreach (var detour in info.Detours)
            {
                if (!detour.IsApplied) continue;
                var entry = detour.Entry;
                var identity = HookIdentity(entry, true, "ZenithArmor");
                bool exactReviewed = equipmentMode && NativeCompactPolicy.ReviewedEquipmentHook(identity);
                bool catalog = namedTrust && TrustedOuterOwner(identity, trustedOwners, log);
                trustedSeen |= catalog; otherSeen |= !catalog;
                bool reviewed = method == outer && (NativeCompactPolicy.AdmitOuterHook(
                    exactReviewed, namedTrust, identity, equipmentMode, catalog) ||
                    NativeCompactPolicy.ExperimentalOuterHook(mode, identity));
                string description = DescribeHook(entry, identity);
                string admission = !reviewed ? "requires-native-first" : exactReviewed ? "reviewed" : catalog ? "trusted" : "default-outer";
                if (equipmentMode || namedTrust || !reviewed)
                    log($"[SBM][HUD][COMPACT] hook target={method.Name} kind=detour reviewed={reviewed} admission={admission} {description}");
                if (!reviewed) rejected ??= "unreviewed-detour:" + method.Name + "/" + description;
            }
            foreach (var il in info.ILHooks)
            {
                if (!il.IsApplied) continue;
                var manipulator = il.ManipulatorMethod;
                if (equipmentMode && method == outer && manipulator.DeclaringType == typeof(EquipmentNavigation) &&
                    manipulator.Name == nameof(EquipmentNavigation.PatchBuffLink)) continue;
                bool qotIdentity = manipulator.DeclaringType?.FullName == "ImproveGame.Modules.InfiniteBuff.HideGlobalBuff";
                var identity = HookIdentity(manipulator, false, qotIdentity ? "ImproveGame" : "HighFPSSupport");
                bool reviewedOuter = method == outer && NativeCompactPolicy.QoTOuter(identity, equipmentMode);
                // Reuse cells only for a single matched layout/click pair on DrawInventory.
                if (equipmentMode && method == outer && NativeCompactPolicy.ReviewedQoTEquipmentHook(identity))
                {
                    if (manipulator.Name == "IL_Main_DrawInventory") qotLayout++;
                    else if (manipulator.Name == "ClickBuff") qotClick++;
                }
                bool exactReviewed = reviewedOuter || (equipmentMode && NativeCompactPolicy.ReviewedEquipmentHook(identity));
                bool seriesPath = method == outer && namedTrust &&
                    NativeCompactPolicy.NamedSeriesEquipmentHook(identity, equipmentMode);
                bool catalog = namedTrust &&
                    (seriesPath || TrustedOuterOwner(identity, trustedOwners, log));
                trustedSeen |= catalog; otherSeen |= !catalog;
                bool reviewed = method == outer && (NativeCompactPolicy.AdmitOuterHook(
                    exactReviewed, namedTrust, identity, equipmentMode, catalog) ||
                    NativeCompactPolicy.ExperimentalOuterHook(mode, identity));
                string description = DescribeHook(manipulator, identity);
                string admission = !reviewed ? "requires-native-first" : exactReviewed ? "reviewed" :
                    seriesPath ? "trusted-series-outer" : catalog ? "trusted" : "default-outer";
                if (equipmentMode || namedTrust || !reviewed)
                    log($"[SBM][HUD][COMPACT] hook target={method.Name} kind=il reviewed={reviewed} admission={admission} {description}");
                if (!reviewed) rejected ??= "unreviewed-il:" + method.Name + "/" + description;
            }
        }
        // GlobalBuff drawing is another actual extension of this scope,
        // not permission inferred from merely loading a catalog Mod.
        string globalRejection = GlobalGate(namedTrust, trustedOwners, log, ref trustedSeen, ref otherSeen);
        rejected ??= globalRejection;
        catalogPath = trustedSeen && !otherSeen;
        if (!NativeCompactPolicy.TryExtensionScope(mode, catalogPath, rejected == null))
            throw new InvalidOperationException(rejected);
        if (rejected != null)
            log($"[SBM][HUD][COMPACT] native-first extension scope admitted; first legacy gate={rejected}");
        return equipmentMode && qotLayout == 1 && qotClick == 1;
    }

    private static NativeHookIdentity HookIdentity(MethodBase method, bool detour, string expectedMod)
    {
        try
        {
            if (method == null) return default;
            var assembly = method.DeclaringType?.Assembly;
            bool matches = ModLoader.TryGetMod(expectedMod, out var mod) && assembly != null && mod.Code == assembly;
            if (!matches && assembly != null)
            {
                mod = ModLoader.Mods.FirstOrDefault(candidate => candidate.Code == assembly);
                matches = mod != null && mod.Code == assembly;
            }
            // Optional diagnostics must never decide whether the owner matches.
            byte[] bytes = null;
            int token = 0;
            string module = null;
            try
            {
                module = method.Module.ModuleVersionId.ToString("D");
                token = method.MetadataToken;
                bytes = method.GetMethodBody()?.GetILAsByteArray();
            }
            catch (Exception) { }
            return new NativeHookIdentity(detour, matches, matches ? mod.Name : assembly?.GetName().Name,
                matches ? mod.Version.ToString() : null, method.DeclaringType?.FullName, method.Name,
                module, token,
                bytes == null ? null : Convert.ToHexString(SHA256.HashData(bytes)));
        }
        catch (Exception) { return default; }
    }

    // Local tML metadata only, once per owner per installation. No Steam
    // request or third-party callbacks. Unknown local modules stay unlisted.
    private static bool TrustedOuterOwner(NativeHookIdentity identity, Dictionary<string, bool> cache, Action<string> log)
    {
        if (!identity.AssemblyMatches || string.IsNullOrEmpty(identity.Mod)) return false;
        if (cache.TryGetValue(identity.Mod, out bool trusted)) return trusted;
        ulong workshopId = 0;
        trusted = false;
        if (ModLoader.TryGetMod(identity.Mod, out var owner))
        {
            try
            {
                const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Public;
                var file = typeof(Mod).GetProperty("File", flags | BindingFlags.Instance)?.GetValue(owner);
                var method = typeof(Terraria.Social.Steam.WorkshopHelper).GetMethod("GetPublishIdLocal", flags | BindingFlags.Static);
                if (file != null && method != null)
                {
                    object[] args = { file, 0UL };
                    if (method.Invoke(null, args) is true && args[1] is ulong id)
                    {
                        workshopId = id;
                    }
                }
            }
            catch (Exception) { workshopId = 0; }
            workshopId = ReviewedHudCopies.Resolve(workshopId, owner.Name);
            trusted = NativeCompactPolicy.TrustedCatalogOwner(identity.Mod, workshopId);
        }
        cache[identity.Mod] = trusted;
        log($"[SBM][HUD][COMPACT] catalog-owner={identity.Mod} workshopId={workshopId} trusted={trusted}");
        return trusted;
    }

    private static string DescribeHook(MethodBase method, NativeHookIdentity identity)
    {
        string assembly = method?.DeclaringType?.Assembly.GetName().Name ?? "unknown";
        string version = identity.Version;
        if (version == null && ModLoader.TryGetMod(assembly, out var mod) &&
            mod.Code == method?.DeclaringType?.Assembly)
            version = mod.Version.ToString();
        return $"assembly={assembly} version={version ?? "unknown"} type={method?.DeclaringType?.FullName ?? "unknown"} " +
            $"method={method?.Name ?? "unknown"} mvid={identity.Mvid ?? "unknown"} token=0x{identity.Token:X8} il={identity.Hash ?? "unknown"}";
    }

    private static bool Fingerprint(MethodInfo method, string expected)
    {
        var il = method.GetMethodBody()?.GetILAsByteArray();
        return il != null && Convert.ToHexString(SHA256.HashData(il)) == expected;
    }

    private static bool Overrides(Type type, Type root, string name)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public;
        var method = root.GetMethod(name, flags);
        if (method == null) throw new InvalidOperationException("Native draw extension signature missing: " + name);
        var implementation = type.GetMethod(name, flags, null,
            method.GetParameters().Select(parameter => parameter.ParameterType).ToArray(), null);
        return implementation != null && implementation.DeclaringType != root;
    }

    private static string GlobalGate(bool namedTrust, Dictionary<string, bool> owners, Action<string> log,
        ref bool trustedSeen, ref bool otherSeen)
    {
        string rejected = null;
        foreach (var buff in ModContent.GetContent<GlobalBuff>())
        {
            var type = buff.GetType();
            if (type == typeof(NativeFrameDrawObserver)) continue;
            bool pre = Overrides(type, typeof(GlobalBuff), "PreDraw");
            bool post = Overrides(type, typeof(GlobalBuff), "PostDraw");
            if (!pre && !post) continue;
            var version = buff.Mod.Version;
            var identity = new NativeHookIdentity(false, buff.Mod.Code == type.Assembly, buff.Mod.Name,
                version.ToString(), type.FullName, null, null, 0, null);
            bool catalog = namedTrust && TrustedOuterOwner(identity, owners, log);
            trustedSeen |= catalog; otherSeen |= !catalog;
            // Source-reviewed QoT implementation: only clears hitbox/vetoes;
            // no extra drawing. Narrow candidate contract, not a binary proof.
            if (pre && !post && buff.Mod.Name == "ImproveGame" &&
                type.FullName == "ImproveGame.Modules.InfiniteBuff.HideGlobalBuff" &&
                buff.Mod.Code == type.Assembly)
                continue;
            rejected ??= "unreviewed-global:" + buff.Mod.Name + "/" + type.FullName;
            log($"[SBM][HUD][COMPACT] global-draw owner={buff.Mod.Name} type={type.FullName} catalog={catalog} pre={pre} post={post}");
        }
        return rejected;
    }

    private string ClassifyType(int type)
    {
        if (type <= 0) return null;
        if (typeGate.TryGetValue(type, out string reason)) return reason;
        var buff = ModContent.GetModBuff(type);
        if (buff != null && (Overrides(buff.GetType(), typeof(ModBuff), "PreDraw") ||
            Overrides(buff.GetType(), typeof(ModBuff), "PostDraw")))
        {
            bool verifiedOwner = false;
            if (TrustedHudHookAllowlist && buff.Mod.Code == buff.GetType().Assembly)
            {
                var identity = new NativeHookIdentity(false, true, buff.Mod.Name,
                    buff.Mod.Version.ToString(), buff.GetType().FullName, null, null, 0, null);
                verifiedOwner = TrustedOuterOwner(identity, trustedBuffOwners, log);
            }
            if (NativeCompactPolicy.AllowPassthrough(EffectiveMode, verifiedOwner))
            {
                passthroughTypes.Add(type);
                log($"[SBM][HUD][COMPACT] native-slot-passthrough type={type} owner={buff.Mod.Name} trusted={verifiedOwner}");
            }
            else reason = "unreviewed-buff:" + buff.Mod.Name + "/" + buff.Name;
        }
        typeGate[type] = reason;
        return reason;
    }

    private string ActiveTypeGate()
    {
        foreach (int type in Main.LocalPlayer.buffType)
        {
            string reason = ClassifyType(type);
            if (reason != null) return reason;
        }
        return null;
    }

    private static bool Signature(MethodReference m, string owner, string name, bool instance,
        params string[] parameters) =>
        m.DeclaringType.FullName == owner && m.Name == name && m.HasThis == instance &&
        m.ReturnType.FullName == "System.Void" &&
        m.Parameters.Select(p => p.ParameterType.FullName).SequenceEqual(parameters);

    private void Edit(ILContext il)
    {
        const string batch = "Microsoft.Xna.Framework.Graphics.SpriteBatch";
        const string vec = "Microsoft.Xna.Framework.Vector2";
        const string color = "Microsoft.Xna.Framework.Color";
        const string effects = "Microsoft.Xna.Framework.Graphics.SpriteEffects";
        var sites = il.Body.Instructions.Where(i =>
            (i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt) &&
            i.Operand is MethodReference m &&
            (m.Name == "Draw" || m.Name == "DrawString")).ToArray();
        var icons = sites.Where(i => Signature((MethodReference)i.Operand, batch, "Draw", true,
            "Microsoft.Xna.Framework.Graphics.Texture2D", vec,
            "System.Nullable`1<Microsoft.Xna.Framework.Rectangle>", color, "System.Single", vec,
            "System.Single", effects, "System.Single")).ToArray();
        var times = sites.Where(i => Signature((MethodReference)i.Operand,
            "ReLogic.Graphics.DynamicSpriteFontExtensionMethods", "DrawString", false,
            batch, "ReLogic.Graphics.DynamicSpriteFont", "System.String", vec, color,
            "System.Single", vec, "System.Single", effects, "System.Single")).ToArray();
        var hits = il.Body.Instructions.Where(i =>
            (i.OpCode == OpCodes.Call || i.OpCode == OpCodes.Callvirt) &&
            i.Operand is MethodReference m && m.HasThis &&
            m.DeclaringType.FullName == "Microsoft.Xna.Framework.Rectangle" &&
            m.Name == "Contains" && m.ReturnType.FullName == "System.Boolean" &&
            m.Parameters.Count == 1 &&
            m.Parameters[0].ParameterType.FullName == "Microsoft.Xna.Framework.Point").ToArray();
        if (sites.Length != 2 || icons.Length != 1 || times.Length != 1 || hits.Length != 1)
            throw new InvalidOperationException("Expected one icon, duration and rectangle hit-test call");
        var cursor = new ILCursor(il);
        cursor.Goto(icons[0], MoveType.AfterLabel);
        cursor.EmitDelegate<Action<SpriteBatch, Texture2D, Vector2, Rectangle?, Color, float, Vector2, float, SpriteEffects, float>>(Icon);
        cursor.Remove();
        cursor.Goto(times[0], MoveType.AfterLabel);
        cursor.EmitDelegate<Action<SpriteBatch, DynamicSpriteFont, string, Vector2, Color, float, Vector2, float, SpriteEffects, float>>(Time);
        cursor.Remove();
        // Preserve native draw parameters; only the UI branch result changes
        // during the scoped capture. The outer hover accumulator stays empty.
        cursor.Goto(hits[0], MoveType.After);
        cursor.EmitDelegate<Func<bool, bool>>(NativeHit);
    }

    private bool NativeHit(bool hit)
    {
        if (buffering && !PassthroughSlot && hit) blockedNativeHits++;
        return NativeCompactPolicy.AllowNativeHit(buffering && !PassthroughSlot, hit);
    }

    internal bool Begin()
    {
        if (failed) return false;
        collisionRestored = false;
        try
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            string reason = !config.Enabled ? "master-disabled" :
                !Main.LocalPlayer.buffType.Any(type => type > 0) && !SentryRoster.Visible(config) ? "no-active-buffs" : ActiveTypeGate();
            if (reason != null)
            {
                CloseManagement(reason);
                if (reason != "master-disabled" && reason != "no-active-buffs") failed = true;
                Report(false, reason, 0, 0);
                return false;
            }
            commands.Clear();
            if (NativeFirstEnabled)
                foreach (int oldSlot in deferredNativeSlots.Keys.ToArray())
                    if (oldSlot >= Main.LocalPlayer.buffType.Length ||
                        Main.LocalPlayer.buffType[oldSlot] != deferredNativeSlots[oldSlot])
                        deferredNativeSlots.Remove(oldSlot);
            slot = -1;
            PassthroughSlot = false;
            frameTypeRejection = null;
            buffering = true;
            return true;
        }
        catch (Exception ex)
        {
            CloseManagement("gate-exception");
            failed = true;
            LastReason = "gate-exception";
            log("[SBM][HUD][COMPACT] gate-exception " + ex);
            return false;
        }
    }

    internal void SetSlot(int value)
    {
        if (disposed) return;
        slot = value;
        PassthroughSlot = false;
        nativeHiddenVeto = false;
        NativeIconReservation = NativeDurationReservation = default;
        if (value >= 0 && value < Main.LocalPlayer.buffType.Length)
        {
            try
            {
                int type = Main.LocalPlayer.buffType[value];
                string rejection = ClassifyType(type);
                // A newly introduced type after Begin must not silently enter
                // a managed group. Preserve its native draw and reject the
                // candidate if this type is outside the admitted policy.
                if (buffering && rejection != null) frameTypeRejection ??= rejection;
                bool expired = buffering && NativeFirstEnabled &&
                    NativeBuffFrame.Expired(Main.LocalPlayer.buffType, Main.LocalPlayer.buffTime, value, type);
                if (expired && ++nativeExpiryCount <= 16)
                    log($"[SBM][HUD][COMPACT] native-expired slot={value} type={type} key={BuffKey(type)} ticks={Main.LocalPlayer.buffTime[value]}");
                PassthroughSlot = expired || passthroughTypes.Contains(type) || (buffering && rejection != null) ||
                    (NativeFirstEnabled && deferredNativeSlots.TryGetValue(value, out int deferredType) && deferredType == type);
            }
            catch (Exception)
            {
                if (buffering) frameTypeRejection ??= "type-classification-exception";
                PassthroughSlot = buffering;
            }
        }
    }

    // Called after the native aggregate PreDraw, before its icon/time/hit sites.
    // Do not mutate draw params, callback results or original native input.
    internal void ObserveNativePre(int current, bool allowed, bool empty, bool adjusted)
    {
        if (!buffering || slot != current || !NativeFirstEnabled) return;
        nativeHiddenVeto = !allowed && empty;
        if (NativeCompactPolicy.NativeFirstPassthrough(true, allowed, empty, adjusted))
            PassthroughSlot = true;
    }

    // A late anomaly cannot restore native hit testing that already ran.
    // Restore this whole captured frame once, then use native drawing/input
    // for only this slot/type on subsequent frames of the current probe.
    internal void ObserveNativeLate(int current, int type, int preCount, int postCount,
        bool allowed, bool empty, bool adjusted, bool passthrough)
    {
        if (!buffering || passthrough || preCount != 1 || postCount != 1 ||
            !NativeCompactPolicy.NativeFirstPassthrough(NativeFirstEnabled, allowed, empty, adjusted))
            return;
        DeferNativeSlot(current, type);
        frameTypeRejection ??= "native-first-slot-retry";
    }

    private string DeferNativeSlot(int current, int type)
    {
        if (!NativeFirstEnabled || current < 0 || type <= 0) return null;
        deferredNativeSlots[current] = type;
        return "native-first-slot-retry";
    }

    private void Icon(SpriteBatch batch, Texture2D texture, Vector2 position, Rectangle? source,
        Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float depth)
    {
        var command = new DrawCommand(slot, batch, texture, null, null, position, source,
            color, rotation, origin, scale, effects, depth);
        if (buffering && !PassthroughSlot) commands.Add(command);
        else
        {
            command.Draw(Vector2.Zero);
            if (buffering && NativeFirstEnabled && PassthroughSlot && texture != null)
                NativeIconReservation = ObservedDrawBounds(position, origin, scale, rotation, effects,
                    source?.Width ?? texture.Width, source?.Height ?? texture.Height);
        }
    }

    private static NativeHudReservation ObservedDrawBounds(Vector2 position, Vector2 origin,
        float scale, float rotation, SpriteEffects effects, float width, float height) =>
        rotation == 0f && effects == SpriteEffects.None && scale > 0f
            ? NativeHudReservation.FromBounds(position.X - (double)origin.X * scale,
                position.Y - (double)origin.Y * scale, (double)width * scale, (double)height * scale)
            : default;

    private void Time(SpriteBatch batch, DynamicSpriteFont font, string text, Vector2 position,
        Color color, float rotation, Vector2 origin, float scale, SpriteEffects effects, float depth)
    {
        var command = new DrawCommand(slot, batch, null, font, text, position, null,
            color, rotation, origin, scale, effects, depth);
        // tML can still draw duration after a hidden/vetoed icon. Preserve
        // that actual native command, but do not manufacture a visible member.
        if (buffering && slot >= 0 && NativeCompactPolicy.NativeFirstVetoDuration(NativeFirstEnabled, nativeHiddenVeto))
            PassthroughSlot = true;
        if (buffering && !PassthroughSlot) commands.Add(command);
        else
        {
            command.Draw(Vector2.Zero);
            if (buffering && NativeFirstEnabled && PassthroughSlot && font != null)
            {
                // Geometry observation only; an unmeasurable foreign duration
                // must not throw a new SBM error after the native draw.
                try
                {
                    var size = font.MeasureString(text);
                    NativeDurationReservation = ObservedDrawBounds(position, origin, scale, rotation, effects, size.X, size.Y);
                }
                catch (Exception) { NativeDurationReservation = default; }
            }
        }
    }

    internal void Finish(bool valid, bool hover, IReadOnlyList<NativeVisibilitySample> samples, bool allowInteraction, bool contextValid = true)
    {
        buffering = false;
        slot = -1;
        PassthroughSlot = false;
        string reason = "invalid-frame";
        BuffGroup[] groups = Array.Empty<BuffGroup>();
        NativeHudPosition[] positions = Array.Empty<NativeHudPosition>();
        BuffHudConfig config = null;
        int hovered = -1;
        Rectangle anchor = Rectangle.Empty;
        try
        {
            config = ModContent.GetInstance<BuffHudConfig>();
            if (!config.Enabled) reason = "master-disabled";
            else if (!contextValid) reason = "context-changed";
            else if (frameTypeRejection != null) reason = frameTypeRejection;
            else if (valid && samples.Count == 0 && commands.Count == 0 &&
                !Main.LocalPlayer.buffType.Any(type => type > 0) && SentryRoster.Visible(config))
                reason = null;
            else if (valid && NativeVisibilityPlanner.TryPlan(true, samples,
                BuffSnapshot.CaptureLive(Main.LocalPlayer, config), config.Options,
                out groups, out positions, out reason, EquipmentLayoutCompatibility, ExperimentalEquipmentLayout,
                OwnershipEnabled, equipmentMode, Main.screenWidth, Main.screenHeight,
                NativeCompactPolicy.ExtendedLayout(EffectiveMode),
                NativeFirstEnabled ? Main.LocalPlayer.buffType : null, NativeFirstEnabled ? Main.LocalPlayer.buffTime : null))
            {
                var counts = DrawCounts();
                bool hasPassthrough = samples.Any(s => s.Passthrough);
                reason = NativeCompactPolicy.Reject(valid, hover && !OwnershipEnabled && !hasPassthrough, samples, counts, groups.Length);
                // A native hover or uncertain custom hitbox belongs to the
                // native/foreign UI. Never let SBM consume the same input.
                if (NativeCompactPolicy.SuspendCompactInput(NativeFirstEnabled, hover,
                    samples.Any(s => s.Passthrough && (s.EmptyHitbox || s.Adjusted))))
                    allowInteraction = false;
                bool gridAccepted = !equipmentMode || NativeCompactPolicy.EquipmentLayoutAccepted(samples, EquipmentLayoutCompatibility, ExperimentalEquipmentLayout);
                if (reason == null && !gridAccepted) reason = "unreviewed-equipment-grid";
                var reserved = NativeHudLayoutPlanner.Reservations(samples, equipmentMode);
                if (reason == null) reason = CheckAssets(groups, positions, reserved, out hovered, out anchor);
                // The first allocation uses observed cells. Only a geometry
                // rejection may try a second, bounded native-oriented layout.
                if ((OwnershipEnabled || hasPassthrough) && gridAccepted &&
                    NativeCompactPolicy.LayoutRejectionCanRetry(reason) &&
                    NativeHudLayoutPlanner.TryReflow(samples.Where(s => s.Allowed && !s.Passthrough).Select(s => s.Native).ToArray(),
                        groups, equipmentMode, Main.screenWidth, Main.screenHeight, out var reflow,
                        NativeCompactPolicy.ExtendedLayout(EffectiveMode), reserved))
                {
                    positions = reflow;
                    reason = CheckAssets(groups, positions, reserved, out hovered, out anchor);
                }
            }
            if (reason == null && SentryRoster.Visible(config))
                AddSentries(config, samples, ref groups, ref positions, ref hovered, ref anchor);
            if (reason == "membership-mismatch")
            {
                // A list change must never mask a bad callback or partial capture.
                reason = NativeCompactPolicy.ValidateCommands(samples, DrawCounts(), out _) ??
                    VerifyTransition(reason, samples);
                if (NativeCompactPolicy.RetryNativeTransition(NativeFirstEnabled, hover,
                    samples.Any(s => s.Passthrough), reason))
                    reason = "native-first-membership-transition";
            }
        }
        catch (Exception ex)
        {
            failed = true;
            reason = "prepare-exception";
            log("[SBM][HUD][COMPACT] prepare-exception " + ex);
        }

        // All preparation and rejection takes place BEFORE any draw submission.
        // If GPU submission itself throws, do not replay into a partly drawn frame.
        try
        {
            if (reason != null)
            {
                CloseManagement(reason);
                foreach (var command in commands) command.Draw(Vector2.Zero);
                // A real rejected transaction ends the trial instead of
                // continually switching layouts. The next frame is native.
                if (reason != "master-disabled") failed = true;
                Report(false, reason, samples.Count, groups.Length);
                collisionRestored = NativeCompactPolicy.RetryCollision(reason, EquipmentLayoutCompatibility);
            }
            else
            {
                DrawCompact(config, groups, positions, samples);
                if (config.ShowHudConflictMarkers)
                    DrawConflictMarkers(samples);
                if (equipmentMode)
                {
                    bool reuse = EquipmentLayoutCompatibility && samples.Count(s => s.Allowed) >
                        samples.Where(s => s.Allowed).Select(s => (s.Native.X, s.Native.Y)).Distinct().Count();
                    if (lastQoTReuse != reuse)
                    {
                        lastQoTReuse = reuse;
                        log($"[SBM][HUD][COMPACT] equipment-layout-reuse={reuse} experimental={ExperimentalEquipmentLayout} calls={samples.Count} groups={groups.Length}");
                    }
                }
                Report(true, "compact", samples.Count, groups.Length);
                BuffEntry? pendingCancellation = null;
                if (allowInteraction && hovered >= 0 && !StatisticsWindowSystem.PointerOwned)
                    pendingCancellation = PresentHover(groups[hovered], anchor, config);
                if (allowInteraction || ManagementSearchActive)
                {
                    // A roster drawing failure should close only that roster,
                    // not disable the already committed native HUD.
                    try
                    {
                        var member = management?.DrawCommitted(Main.spriteBatch, groups, anchor, config, equipmentMode, allowInteraction);
                        if (member.HasValue) pendingCancellation = member;
                    }
                    catch (Exception ex)
                    {
                        pendingCancellation = null;
                        CloseManagement("management-exception");
                        log("[SBM][HUD][COMPACT] management-exception " + ex);
                    }
                }
                else CloseManagement("input-suspended");
                // No state change until the entire replacement frame and
                // its roster have been drawn. One consumed edge, one target.
                if (pendingCancellation is BuffEntry target)
                    NativeBuffCancellation.Request(target, equipmentMode, log);
            }
        }
        catch (Exception ex)
        {
            CloseManagement("submission-exception");
            failed = true;
            collisionRestored = false;
            LastReason = "submission-exception";
            log("[SBM][HUD][COMPACT] submission-exception; next frame native; no replay " + ex);
        }
        finally { commands.Clear(); }
    }

    private static readonly System.Reflection.FieldInfo minimapOffset = typeof(Main).GetField("mH",
        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);

    // The native plan already passed its exact slot and draw checks.
    // Try a spare cell, then one adjacent cell on the same native grid.
    // Reject only the additional group if it would cover another HUD cell.
    private void AddSentries(BuffHudConfig config, IReadOnlyList<NativeVisibilitySample> samples,
        ref BuffGroup[] groups, ref NativeHudPosition[] positions, ref int hovered, ref Rectangle anchor)
    {
        var next = SentryRoster.Present(groups, config);
        if (next.Length == groups.Length) { groups = next; return; }
        var reserved = NativeHudLayoutPlanner.Reservations(samples, equipmentMode);
        var trial = new NativeHudPosition[next.Length];
        for (int i = 0; i < positions.Length; i++)
            trial[i] = new(next[i].Key, positions[i].X, positions[i].Y);
        var cells = new List<Point>(3);
        if (samples.Count > positions.Length)
        {
            var occupied = new HashSet<Point>();
            foreach (var pos in positions) occupied.Add(new Point(pos.X, pos.Y));
            foreach (var sample in samples)
            {
                if (!sample.Allowed || sample.Passthrough) continue;
                var point = new Point(sample.Native.X, sample.Native.Y);
                if (!occupied.Add(point)) continue;
                cells.Add(point);
                if (cells.Count == 3) break;
            }
        }
        if (positions.Length == 0)
        {
            // The native first cell when the player has no active Buffs.
            if (samples.Count != 0) return;
            if (!equipmentMode) cells.Add(new Point(32, 76));
            else if (minimapOffset?.GetValue(null) is int offset) cells.Add(new Point(Main.screenWidth - 84, offset + 421));
        }
        else
        {
            var end = positions[^1];
            var origin = positions[0];
            if (equipmentMode)
            {
                if (end.Y + 92 <= Main.screenHeight) cells.Add(new Point(end.X, end.Y + 46));
                cells.Add(new Point(end.X - 46, origin.Y));
            }
            else
            {
                if (end.X - origin.X < 10 * NativeGroupRenderer.StepX)
                    cells.Add(new Point(end.X + NativeGroupRenderer.StepX, end.Y));
                cells.Add(new Point(origin.X, end.Y + NativeGroupRenderer.StepY));
            }
        }
        foreach (var cell in cells)
        {
            trial[^1] = new(next[^1].Key, cell.X, cell.Y);
            if (!NativeHudLayoutPlanner.SummonFootprint(cell.X, cell.Y, equipmentMode)
                .FitsViewport(Main.screenWidth, Main.screenHeight)) continue;
            if (CheckAssets(next, trial, reserved, out int hit, out Rectangle bounds) != null) continue;
            groups = next;
            positions = trial;
            hovered = hit;
            anchor = bounds;
            return;
        }
    }

    private string CheckAssets(BuffGroup[] groups, NativeHudPosition[] positions,
        IReadOnlyList<NativeHudReservation> reserved, out int hovered, out Rectangle anchor)
    {
        hovered = -1;
        anchor = Rectangle.Empty;
        var mouse = new Point(Main.mouseX, Main.mouseY);
        if (groups.Length != positions.Length || commands.Any(c => c.Batch != Main.spriteBatch ||
            (c.IsIcon ? c.Texture.IsDisposed : c.Font == null)))
            return "invalid-assets";
        var occupied = new List<Rectangle>(groups.Length + reserved.Count);
        foreach (var cell in reserved)
            occupied.Add(new Rectangle(cell.X, cell.Y, cell.Width, cell.Height));
        for (int i = 0; i < groups.Length; i++)
        {
            var group = groups[i];
            var p = positions[i];
            if (group.Key != p.Key) return "plan-mismatch";
            int width = NativeGroupRenderer.IconSize, height = width;
            if (group.Key.Kind == GroupKind.Individual)
            {
                var icon = commands.First(c => c.IsIcon && c.Slot == group.Children[0].Slot);
                width = Math.Max(width, icon.Source?.Width ?? icon.Texture.Width);
                height = Math.Max(height, icon.Source?.Height ?? icon.Texture.Height);
                // Equipment pitch and viewport bounds assume native axis-aligned cells.
                if (equipmentMode && (icon.Rotation != 0f || icon.Origin != Vector2.Zero ||
                    icon.Scale != 1f || icon.Effects != SpriteEffects.None ||
                    width != NativeGroupRenderer.IconSize || height != NativeGroupRenderer.IconSize))
                    return DeferNativeSlot(group.Children[0].Slot, group.Children[0].Type) ?? "unreviewed-equipment-transform";
                if (equipmentMode)
                    foreach (var duration in commands.Where(c => c.Slot == group.Children[0].Slot && !c.IsIcon))
                    {
                        var size = duration.Font.MeasureString(duration.Text);
                        if (!float.IsFinite(size.X) || !float.IsFinite(size.Y) || size.X <= 0f || size.Y <= 0f ||
                            !float.IsFinite(duration.Scale) || duration.Scale <= 0f || duration.Rotation != 0f ||
                            duration.Effects != SpriteEffects.None)
                            return DeferNativeSlot(group.Children[0].Slot, group.Children[0].Type) ?? "unreviewed-equipment-duration";
                    }
            }
            else
            {
                if (!GroupIcons.TryResolve(group, out _))
                    return "invalid-group-texture";
            }
            bool hasLowerCounter = group.IsSummon ||
                (group.Key.Kind == GroupKind.Individual &&
                 commands.Any(c => c.Slot == group.Children[0].Slot && !c.IsIcon));
            int extra = hasLowerCounter ? (equipmentMode ? NativeCompactPolicy.EquipmentCounterHeight : 18) : 0;
            var cell = new Rectangle(p.X, p.Y, width, height + extra);
            if (equipmentMode && !NativeCompactPolicy.EquipmentCellFits(cell.X, cell.Y, cell.Width, cell.Height, Main.screenWidth, Main.screenHeight))
                return "equipment-cell-out-of-bounds";
            if (!equipmentMode && OwnershipEnabled &&
                (cell.X < 0 || cell.Y < 0 || cell.Right > Main.screenWidth || cell.Bottom > Main.screenHeight))
                return "equipment-cell-out-of-bounds";
            var footprint = cell;
            if (group.IsSummon)
            {
                var counter = NativeHudLayoutPlanner.SummonFootprint(p.X, p.Y, equipmentMode);
                if (!counter.FitsViewport(Main.screenWidth, Main.screenHeight))
                    return "equipment-counter-out-of-bounds";
                footprint = new Rectangle(counter.X, counter.Y, counter.Width, counter.Height);
            }
            if (occupied.Any(other => other.Intersects(footprint))) return "overlapping-compact-cells";
            occupied.Add(footprint);
            // Keep the original anchor and hit rectangle, not the visual reservation.
            anchor = i == 0 ? cell : Rectangle.Union(anchor, cell);
            if (cell.Contains(mouse)) hovered = i;
        }
        if (TextureAssets.MagicPixel.Value.IsDisposed || FontAssets.MouseText.Value == null || FontAssets.ItemStack.Value == null)
            return "invalid-assets";
        return null;
    }

    private void DrawCompact(BuffHudConfig config, BuffGroup[] groups, NativeHudPosition[] positions,
        IReadOnlyList<NativeVisibilitySample> samples)
    {
        float opacity = Math.Clamp(config.GroupOpacity, 10, 100) / 100f;
        float individualOpacity = Math.Clamp(config.IndividualOpacity, 10, 100) / 100f;
        var player = Main.LocalPlayer;
        var removal = RemovalPreviewPresentation.Current(player);
        for (int i = 0; i < groups.Length; i++)
        {
            var group = groups[i];
            var p = positions[i];
            var bounds = new Rectangle(p.X, p.Y, NativeGroupRenderer.IconSize, NativeGroupRenderer.IconSize);
            if (group.Key.Kind == GroupKind.Individual)
            {
                int child = group.Children[0].Slot;
                var native = samples.First(s => s.Native.Slot == child).Native;
                var delta = new Vector2(p.X - native.X, p.Y - native.Y);
                foreach (var command in commands)
                    if (command.Slot == child)
                    {
                        if (equipmentMode && !command.IsIcon)
                        {
                            NativeGroupRenderer.DrawCaption(command.Batch, command.Text, bounds, command.Color,
                                NativeCompactPolicy.EquipmentStep, NativeCompactPolicy.EquipmentStep, command.Depth);
                        }
                        else command.Draw(delta, roundIcon: true, iconOpacity: individualOpacity);
                    }
                if (config.ShowOuterRuleBadges)
                    NativeGroupRenderer.DrawMarks(Main.spriteBatch, bounds, group.Mark, Math.Min(1f, individualOpacity * 1.2f));
            }
            else
                NativeGroupRenderer.DrawGroup(Main.spriteBatch, group, bounds, opacity,
                    config.ShowOuterRuleBadges, group.IsSummon ? SentryRoster.Ratio(player, group.Key.Kind) : null, config.ColorCountersByRule,
                    equipmentMode ? NativeCompactPolicy.EquipmentStep : NativeGroupRenderer.StepX,
                    equipmentMode ? NativeCompactPolicy.EquipmentStep : NativeGroupRenderer.StepY);
            if (RemovalPreviewPresentation.ShowOuter(config, group, removal))
                RemovalPreviewPresentation.Draw(Main.spriteBatch, bounds, group.Key.Kind == GroupKind.Individual ? individualOpacity : opacity);
        }
    }

    // Mark only real, native-passthrough occupied cells. Never claim
    // to detect an arbitrary foreign interface's geometry. Marker is
    // decorative only; it adds no click target or mouse ownership.
    private static void DrawConflictMarkers(IReadOnlyList<NativeVisibilitySample> samples)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        var color = new Color(255, 110, 110) * 0.85f;
        foreach (var sample in samples)
        {
            if (!sample.Passthrough) continue;
            var rect = sample.Reservation.Valid ? sample.Reservation :
                new NativeHudReservation(sample.Native.X, sample.Native.Y, 32, 32);
            if (!rect.Valid || rect.X >= Main.screenWidth || rect.Y >= Main.screenHeight) continue;
            int w = Math.Min(Math.Min(rect.Width, 46), Main.screenWidth - rect.X);
            int h = Math.Min(Math.Min(rect.Height, 50), Main.screenHeight - rect.Y);
            if (w < 2 || h < 2) continue;
            for (int x = 0; x < w; x += 7)
            {
                int length = Math.Min(4, w - x);
                Main.spriteBatch.Draw(pixel, new Rectangle(rect.X + x, rect.Y, length, 1), color);
                Main.spriteBatch.Draw(pixel, new Rectangle(rect.X + x, rect.Y + h - 1, length, 1), color);
            }
            for (int y = 0; y < h; y += 7)
            {
                int length = Math.Min(4, h - y);
                Main.spriteBatch.Draw(pixel, new Rectangle(rect.X, rect.Y + y, 1, length), color);
                Main.spriteBatch.Draw(pixel, new Rectangle(rect.X + w - 1, rect.Y + y, 1, length), color);
            }
        }
    }

    // Only a same-frame committed visible cell owns the HUD interaction.
    // Right-click toggles a group or requests cancellation of one individual.
    private BuffEntry? PresentHover(BuffGroup group, Rectangle anchor, BuffHudConfig config)
    {
        hoverFrames++;
        Main.LocalPlayer.mouseInterface = true;
        BuffEntry? pending = null;
        if (Main.mouseLeft && Main.mouseLeftRelease)
        {
            Main.mouseLeftRelease = false;
            consumedLeft++;
        }
        if (Main.mouseRight && Main.mouseRightRelease)
        {
            Main.mouseRightRelease = false;
            consumedRight++;
            if (NativeCompactPolicy.CanDispatchCancellation(management != null, true, true, true))
            {
                var action = StatusBuffPolicy.RightClick(group.Key.Kind,
                    group.Key.Kind == GroupKind.Status ? StatusBuffRegistry.Interaction(group.Key.Type) : StatusInteraction.Panel);
                if (action is BuffRightClickAction.Cancel or BuffRightClickAction.NativeAction)
                    pending = group.Children[0];
                else if (action == BuffRightClickAction.OpenPanel)
                    management?.Toggle(group.Key);
            }
        }
        if (group.Key.Kind == GroupKind.Individual)
            BuffHudPreviewState.ShowBuffTooltip(Main.LocalPlayer, group.Children[0], compact: true, interactive: management != null);
        else if (management?.IsOpenFor(group.Key) != true)
            NativeGroupRenderState.ShowGroupTooltip(Main.spriteBatch, group, config, anchor,
                management == null ? "CompactReadOnlyHint" : "CompactManageHint");
        return pending;
    }

    internal void Abort()
    {
        CloseManagement("native-scope-incomplete");
        buffering = false;
        slot = -1;
        PassthroughSlot = false;
        frameTypeRejection = null;
        commands.Clear();
        collisionRestored = false;
        LastReason = "native-scope-incomplete";
        failed = true;
    }

    private void Report(bool replacement, string reason, int calls, int groups)
    {
        LastReason = reason;
        hasCommitted = replacement;
        if (replacement) lastCommittedTick = Main.GameUpdateCount;
        if (replacement) compactFrames++; else fallbackFrames++;
        string state = replacement + "/" + reason;
        if (state == lastState) return;
        lastState = state;
        if (failed || events++ < 32)
            log($"[SBM][HUD][COMPACT] scope={(equipmentMode ? "equipment" : "regular")} replacement={replacement} reason={reason} calls={calls} groups={groups}");
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = failed = true;
        buffering = false;
        hasCommitted = false;
        commands.Clear();
        var owned = hook;
        hook = null;
        bool ok = CleanupPolicy.Attempt(() => CloseManagement("dispose"), log, "management close");
        ok &= CleanupPolicy.Attempt(() => owned?.Dispose(), log, "compact IL hook detach");
        log($"[SBM][HUD][COMPACT] totals scope={(equipmentMode ? "equipment" : "regular")} compactFrames={compactFrames} fallbackFrames={fallbackFrames} transitions={transitionCount} nativeExpired={nativeExpiryCount} hoverFrames={hoverFrames} blockedNativeHits={blockedNativeHits} consumedLeft={consumedLeft} consumedRight={consumedRight}");
        if (!ok) throw new IncompleteCleanupException("Native compact cleanup incomplete");
    }
}
