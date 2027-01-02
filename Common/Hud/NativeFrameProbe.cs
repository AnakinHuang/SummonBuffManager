using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Explicit bounded native frame observation or manually armed compact session.
// Raw draw parameters and buff state are preserved; compact owns hit testing.
internal sealed class NativeFrameProbe : IDisposable
{
    private delegate void StaticOrig();
    private delegate void StaticDetour(StaticOrig orig);
    private delegate void InstanceOrig(Main self);
    private delegate void InstanceDetour(InstanceOrig orig, Main self);
    private delegate int IconOrig(int hover, int slot, int x, int y);
    private delegate int IconDetour(IconOrig orig, int hover, int slot, int x, int y);

    private delegate bool PreOrig(SpriteBatch batch, int type, int slot, ref BuffDrawParams parameters);
    private delegate bool PreDetour(PreOrig orig, SpriteBatch batch, int type, int slot, ref BuffDrawParams parameters);

    private readonly List<NativeVisibilitySample> visibility = new();
    private int preCount;
    private bool allowed;

    private readonly Stopwatch timer = Stopwatch.StartNew();
    private readonly List<NativeHudSample> samples = new();
    private readonly List<string> details = new();
    private readonly Action<string> log;
    private readonly bool equipmentMode, automaticMode;
    private string FrameContext => equipmentMode ? "equipment" : "regular";
    private Hook outer, icon, pre;
    private NativeCompactDrawBuffer compact;
    private bool nativeHover;
    private bool equipmentReady;
    private string equipmentStopReason, lastEquipmentPreflight;
    private int equipmentPreflightEvents;
    private long nextPreflight;
    private int consecutiveRecovery;
    private bool? observedNativeOrder, observedLayoutCompatibility, observedExperimentalLayout;
    internal void ProcessManagementInput()
    {
        if (Finished || !Eligible()) { compact?.CloseManagement("context"); return; }
        try { compact?.ProcessManagementInput(); }
        catch (Exception ex)
        {
            compact?.CloseManagement("management-input-exception");
            log("[SBM][HUD][COMPACT] management-input-exception " + ex);
        }
    }
    private bool NeedsPreflight => (equipmentMode || automaticMode) && !equipmentReady &&
        compact?.OwnershipEnabled != true;
    internal string CompactReason => NeedsPreflight ? lastEquipmentPreflight ?? "preflight" : compact?.LastReason ?? lastEquipmentPreflight ?? "preflight";
    internal bool CompactCommitted => !NeedsPreflight && compact?.LastReason == "compact" && !Finished;
    internal bool PublicCommitted => CompactCommitted && Eligible() && compact.RecentCommit;
    internal bool PublicPanelVisible(bool status) => PublicCommitted && compact.PanelVisible(status);
    private bool scoped, finished, invalid, hidden, adjusted;
    private int currentSlot = -1, currentType, currentX, currentY, postCount, missingPost, duplicatePost;
    private BuffDrawParams final;
    private static NativeFrameProbe active;
    private NativeContextLog contextLog;
    internal bool Finished => finished || compact?.Failed == true ||
        (!IsCompact && timer.Elapsed.TotalSeconds >= 45);
    internal string TerminationReason => compact?.Failed == true ? compact.LastReason ?? "transaction-failed" :
        finished ? equipmentStopReason ?? "completed" : !IsCompact && timer.Elapsed.TotalSeconds >= 45 ? "timeout" : "manual";
    internal bool IsCompact => compact != null;
    internal bool IsEquipmentCompact => IsCompact && equipmentMode;

    internal NativeFrameProbe(Action<string> log, bool compactMode = false, bool equipmentMode = false, bool automaticMode = false)
    {
        this.log = log;
        this.equipmentMode = equipmentMode;
        this.automaticMode = automaticMode;
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
            BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var method = typeof(Main).GetMethod(equipmentMode ? "DrawInventory" : "DrawInterface_Resources_Buffs",
            flags, null, Type.EmptyTypes, null);
        var draw = typeof(Main).GetMethod("DrawBuffIcon", flags, null,
            new[] { typeof(int), typeof(int), typeof(int), typeof(int) }, null);
        if (method == null || method.ReturnType != typeof(void) || draw == null ||
            !draw.IsStatic || draw.ReturnType != typeof(int) || active != null)
            throw new InvalidOperationException("Native frame signatures unavailable");
        var preDraw = typeof(BuffLoader).GetMethod("PreDraw", flags, null,
            new[] { typeof(SpriteBatch), typeof(int), typeof(int), typeof(BuffDrawParams).MakeByRefType() }, null);
        if (preDraw == null || !preDraw.IsStatic || preDraw.ReturnType != typeof(bool))
            throw new InvalidOperationException("Native PreDraw signature unavailable");
        try
        {
            if (compactMode) compact = new NativeCompactDrawBuffer(draw, method, preDraw, log, equipmentMode, automaticMode);
            pre = new Hook(preDraw, (PreDetour)ObservePre);
            icon = new Hook(draw, (IconDetour)ObserveIcon);
            outer = method.IsStatic ? new Hook(method, (StaticDetour)ObserveStatic) :
                new Hook(method, (InstanceDetour)ObserveInstance);
            active = this;
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private static string ContextBlock(bool equipmentMode = false)
    {
        if (Main.dedServ || Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers ||
            Main.LocalPlayer == null || !Main.LocalPlayer.active) return "no-player";
        if (equipmentMode)
        {
            if (!Main.playerInventory || Main.EquipPage != 2) return "await-equipment";
        }
        else if (Main.playerInventory) return "inventory";
        if (Main.ingameOptionsWindow || Main.inFancyUI) return "options";
        if (Main.mapFullscreen) return "fullscreen-map";
        if (PlayerInput.UsingGamepad) return "gamepad";
        return null;
    }

    private static bool TextEntryActive() => Main.editSign || Main.editChest ||
        PlayerInput.WritingText || Main.CurrentInputTextTakerOverride != null;

    // The reviewed ZenithArmor outer can draw/consume inventory input when its
    // custom chest is open. Isolate custom storage, not vanilla chests/banks.
    // Passive frame observation and Regular Compact remain unchanged.
    private string SessionContextBlock()
    {
        if (automaticMode)
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            if (!config.Enabled || !config.NativeIntegration) return "master-disabled";
        }
        string block = ContextBlock(equipmentMode);
        if (block == null && compact != null &&
            (compact.TrustedHudHookAllowlist != ModContent.GetInstance<BuffHudConfig>().TrustedHudHookAllowlist ||
             compact.RequestedMode != NativeCompactPolicy.NormalizeMode(ModContent.GetInstance<BuffHudConfig>().CompatibilityMode)))
            return "compatibility-changed";
        if (block == null && IsEquipmentCompact && !NativeCompactPolicy.EquipmentStorageClear(Main.LocalPlayer.chest))
            return "storage-open";
        return block;
    }

    private bool Eligible() => SessionContextBlock() == null &&
        (IsCompact || NativeCompactPolicy.AllowInteraction(Main.hasFocus, Main.drawingPlayerChat, TextEntryActive()));

    internal void ReportContext()
    {
        if ((!IsCompact && !equipmentMode) || Finished) return;
        string state = SessionContextBlock();
        if (state == null)
            state = !Main.hasFocus ? "unfocused-no-input" :
                Main.drawingPlayerChat ? "chat-no-input" :
                TextEntryActive() ? "typing-no-input" : FrameContext;
        if ((equipmentMode || automaticMode) && !Eligible())
            ResetPreflight();
        if ((state == FrameContext || compact?.ManagementSearchActive == true) && Eligible() && !NeedsPreflight && compact?.LastReason == "compact")
        {
            try { compact.ReserveManagementInput(); }
            catch (Exception ex)
            {
                compact.CloseManagement("management-input-exception");
                log("[SBM][HUD][COMPACT] management-input-exception " + ex);
            }
        }
        else compact?.CloseManagement("context");
        // Only log delivery is debounced; eligibility and input above remain immediate.
        if (contextLog.ShouldReport(state, FrameContext, timer.ElapsedMilliseconds))
            log((IsCompact ? "[SBM][HUD][COMPACT]" : "[SBM][HUD][FRAME]") + " context=" + state);
    }

    private void ObserveStatic(StaticOrig orig)
    {
        if (!Begin()) { orig(); return; }
        bool completed = false;
        try { orig(); completed = true; }
        finally { End(completed); }
    }

    private void ObserveInstance(InstanceOrig orig, Main self)
    {
        if (!Begin()) { orig(self); return; }
        bool completed = false;
        try { orig(self); completed = true; }
        finally { End(completed); }
    }

    private void ResetPreflight()
    {
        if (equipmentReady || compact?.LastReason == "compact") compact?.ResetForPreflight();
        equipmentReady = false;
        lastEquipmentPreflight = null;
        nextPreflight = 0;
        consecutiveRecovery = 0;
    }

    private bool Begin()
    {
        if (Finished || scoped) return false;
        if (!Eligible())
        {
            compact?.CloseManagement("context");
            if (equipmentMode || automaticMode) ResetPreflight();
            return false;
        }
        if (compact != null)
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            bool order = config.NativeOrder;
            bool compat = compact.EquipmentLayoutCompatibility, experimental = compact.ExperimentalEquipmentLayout;
            if (observedLayoutCompatibility.HasValue &&
                (observedLayoutCompatibility.Value != compat || observedExperimentalLayout != experimental))
            {
                ResetPreflight();
                log($"[SBM][HUD][COMPACT] scope={FrameContext} equipment-layout-enabled={compat} experimental={experimental}");
            }
            observedLayoutCompatibility = compat;
            observedExperimentalLayout = experimental;
            if (!compact.OwnershipEnabled && (equipmentMode || automaticMode) &&
                NativeCompactPolicy.OrderNeedsPreflight(equipmentReady, observedNativeOrder, order))
                ResetPreflight();
            if (config.DebugMode && observedNativeOrder != order)
                log($"[SBM][HUD][COMPACT] scope={FrameContext} nativeOrder={order} automatic={automaticMode} preflightPending={NeedsPreflight}");
            observedNativeOrder = order;
            // Conservative retains passive observation. Other modes
            // validate the first captured frame before committing it.
            if (automaticMode && !NativeCompactPolicy.PassiveDue(timer.ElapsedMilliseconds, nextPreflight))
                return false;
            if (!NeedsPreflight && !compact.Begin())
            {
                if (compact.LastReason == "no-active-buffs") consecutiveRecovery = 0;
                return false;
            }
            if (automaticMode) compact.ObserveBuffList();
            samples.Clear(); visibility.Clear(); details.Clear();
            invalid = hidden = adjusted = nativeHover = false;
            missingPost = duplicatePost = 0;
        }
        scoped = true;
        return true;
    }

    private void End(bool completed)
    {
        scoped = false;
        currentSlot = -1;
        if (compact != null)
        {
            if (!completed) { compact.Abort(); finished = true; return; }
            if (NeedsPreflight)
            {
                try
                {
                    var config = ModContent.GetInstance<BuffHudConfig>();
                    string reason = "invalid-frame";
                    if (!config.Enabled || (automaticMode && !config.NativeIntegration)) reason = "master-disabled";
                    else if (automaticMode && !Eligible()) reason = "context-changed";
                    else if (!invalid && visibility.Count == 0 && SessionContextBlock() == null &&
                        !Array.Exists(Main.LocalPlayer.buffType, t => t > 0) && SentryRoster.Visible(config)) reason = null;
                    else if (!invalid && SessionContextBlock() == null && NativeVisibilityPlanner.TryPlan(true, visibility,
                        BuffSnapshot.CaptureLive(Main.LocalPlayer, config), config.Options, out _, out _, out reason,
                        compact.EquipmentLayoutCompatibility, compact.ExperimentalEquipmentLayout,
                        compact.OwnershipEnabled, equipmentMode, Main.screenWidth, Main.screenHeight,
                        NativeCompactPolicy.ExtendedLayout(compact.EffectiveMode)))
                        reason = !equipmentMode || NativeCompactPolicy.EquipmentLayoutAccepted(visibility, compact.EquipmentLayoutCompatibility, compact.ExperimentalEquipmentLayout) ? null : "unreviewed-equipment-grid";
                    if (automaticMode) reason = compact.VerifyTransition(reason, visibility);
                    equipmentReady = reason == null;
                    string state = reason ?? "ready";
                    if (state != lastEquipmentPreflight)
                    {
                        lastEquipmentPreflight = state;
                        if (equipmentPreflightEvents++ < 32 || (reason != null && !NativeCompactPolicy.RetryPassive(reason, compact.EquipmentLayoutCompatibility)))
                        {
                            log($"[SBM][HUD][COMPACT] scope={FrameContext} preflight={equipmentReady} reason={state} calls={visibility.Count} replacement=false nativeOrder={config.NativeOrder}");
                            if (config.DebugMode)
                            {
                                int visibleCount = 0, vetoes = 0;
                                var cells = new HashSet<(int X, int Y)>();
                                foreach (var item in visibility)
                                {
                                    if (!item.Allowed) { vetoes++; continue; }
                                    if (item.PreCount != 1 || item.PostCount != 1 || item.EmptyHitbox || item.Adjusted) continue;
                                    visibleCount++;
                                    cells.Add((item.Native.X, item.Native.Y));
                                }
                                log($"[SBM][HUD][COMPACT] scope={FrameContext} preflight-evidence nativeOrder={config.NativeOrder} calls={visibility.Count} vetoes={vetoes} visible={visibleCount} unique={cells.Count} repeated={visibleCount - cells.Count} reason={state}");
                            }
                        }
                    }
                    if (equipmentReady) compact.ResetForPreflight();
                    else if (automaticMode && NativeCompactPolicy.RetryPassive(reason, compact.EquipmentLayoutCompatibility))
                        nextPreflight = timer.ElapsedMilliseconds + NativeCompactPolicy.PassiveRetryMilliseconds;
                    else if (reason != "master-disabled" && reason != "no-sample")
                    { equipmentStopReason = reason; finished = true; }
                }
                catch (Exception ex)
                {
                    equipmentStopReason = "equipment-preflight-exception";
                    finished = true;
                    log("[SBM][HUD][COMPACT] equipment-preflight-exception " + ex);
                }
                return;
            }
            bool contextValid = (!(equipmentMode || automaticMode) || SessionContextBlock() == null) &&
                (!automaticMode || Eligible());
            compact.Finish(!invalid, nativeHover, visibility,
                NativeCompactPolicy.AllowInteraction(Main.hasFocus, Main.drawingPlayerChat, TextEntryActive()), contextValid);
            string retryReason = compact.LastReason;
            if (automaticMode && compact.RecoverCollision())
            {
                // Only an already restored recoverable transaction may retry.
                // A repeated capacity/geometry failure has a bounded cooldown.
                equipmentReady = false;
                lastEquipmentPreflight = retryReason;
                consecutiveRecovery = Math.Min(3, consecutiveRecovery + 1);
                nextPreflight = timer.ElapsedMilliseconds +
                    NativeCompactPolicy.OwnershipRetryDelay(compact.OwnershipEnabled, consecutiveRecovery);
            }
            else if (compact.LastReason == "compact")
            {
                consecutiveRecovery = 0;
                nextPreflight = 0;
            }
            return;
        }
        finished = true;
        if (!completed || (equipmentMode && ContextBlock(true) != null))
        {
            details.Add($"summary reason={(!completed ? "native-scope-incomplete" : "context-changed")} replacement=false");
            return;
        }
        try
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            var groups = BuffSnapshot.CaptureLive(Main.LocalPlayer, config);
            bool planned = NativeHudLayoutPlanner.TryPlan(config.Enabled, samples, groups,
                out var positions, out string reason);
            string gate = !config.Enabled ? "master-disabled" : invalid ? "invalid-call" :
                missingPost != 0 ? "missing-postdraw" : duplicatePost != 0 ? "duplicate-postdraw" :
                hidden ? "empty-hitbox" : adjusted ? "adjusted-draw-params" :
                !planned ? reason : "candidate-only";
            details.Add($"summary calls={samples.Count} groups={groups.Length} shadow={planned} reason={gate} missingPost={missingPost} duplicatePost={duplicatePost} replacement=false");
            bool visiblePlanned = false;
            BuffGroup[] visibleGroups = Array.Empty<BuffGroup>();
            NativeHudPosition[] visiblePositions = Array.Empty<NativeHudPosition>();
            string visibleReason = "invalid-call";
            if (!invalid)
                visiblePlanned = NativeVisibilityPlanner.TryPlan(config.Enabled, visibility, groups, config.Options,
                    out visibleGroups, out visiblePositions, out visibleReason);
            int vetoes = 0, empty = 0, eligibleVisible = 0;
            var rawCells = new HashSet<(int X, int Y)>();
            var visibleCells = new HashSet<(int X, int Y)>();
            foreach (var item in visibility)
            {
                if (item.PreCount == 1 && !item.Allowed) vetoes++;
                if (item.EmptyHitbox) empty++;
                rawCells.Add((item.Native.X, item.Native.Y));
                if (item.PreCount == 1 && item.PostCount == 1 && item.Allowed && !item.EmptyHitbox && !item.Adjusted)
                {
                    eligibleVisible++;
                    visibleCells.Add((item.Native.X, item.Native.Y));
                }
            }
            details.Add($"visibility calls={visibility.Count} vetoes={vetoes} empty={empty} groups={visibleGroups.Length} ready={visiblePlanned} reason={visibleReason} replacement=false");
            details.Add($"coordinates raw={samples.Count} unique={rawCells.Count} repeated={samples.Count - rawCells.Count} eligibleVisible={eligibleVisible} visibleUnique={visibleCells.Count} visibleRepeated={eligibleVisible - visibleCells.Count} screen={Main.screenWidth}x{Main.screenHeight} replacement=false");
            if (visiblePlanned)
                foreach (var p in visiblePositions)
                    details.Add($"visible-plan group={p.Key.Kind} owner={p.Key.Owner} type={p.Key.Type} at={p.X},{p.Y}");
            if (planned)
                foreach (var p in positions)
                    details.Add($"plan group={p.Key.Kind} owner={p.Key.Owner} type={p.Key.Type} at={p.X},{p.Y}");
        }
        catch (Exception ex) { details.Add("summary reason=unavailable type=" + ex.GetType().Name + " replacement=false"); }
    }

    private int ObserveIcon(IconOrig orig, int hover, int slot, int x, int y)
    {
        if (!scoped || finished) return orig(hover, slot, x, y);
        if (currentSlot >= 0 || samples.Count >= 256 || slot < 0 ||
            slot >= Main.LocalPlayer.buffType.Length)
        {
            invalid = true;
            return orig(hover, slot, x, y);
        }
        currentSlot = slot;
        currentX = x; currentY = y;
        compact?.SetSlot(slot);
        bool passthrough = compact?.PassthroughSlot == true;
        NativeHudReservation nativeIcon = default, nativeDuration = default;
        currentType = Main.LocalPlayer.buffType[slot];
        postCount = 0;
        preCount = 0;
        allowed = false;
        int result;
        try { result = orig(hover, slot, x, y); }
        finally
        {
            passthrough |= compact?.PassthroughSlot == true;
            nativeIcon = compact?.NativeIconReservation ?? default;
            nativeDuration = compact?.NativeDurationReservation ?? default;
            currentSlot = -1;
            compact?.SetSlot(-1);
        }
        try
        {
            samples.Add(new(slot, currentType, x, y));
            bool empty = postCount == 1 && (final.MouseRectangle.Width <= 0 || final.MouseRectangle.Height <= 0);
            bool geometry = postCount == 1 && (final.Position != new Vector2(x, y) ||
                final.MouseRectangle.X != x || final.MouseRectangle.Y != y ||
                final.MouseRectangle.Width != final.SourceRectangle.Width ||
                final.MouseRectangle.Height != final.SourceRectangle.Height);
            Rectangle nativeRect = postCount == 1 ? final.MouseRectangle : Rectangle.Empty;
            compact?.ObserveNativeLate(slot, currentType, preCount, postCount, allowed, empty, geometry, passthrough);
            visibility.Add(new(new(slot, currentType, x, y), preCount, postCount, allowed, empty, geometry,
                passthrough, new NativeHudReservation(nativeRect.X, nativeRect.Y, nativeRect.Width, nativeRect.Height),
                nativeIcon, nativeDuration));
            if (compact != null)
            {
                nativeHover |= result >= 0;
                return result;
            }
            if (postCount == 0) missingPost++;
            else if (postCount != 1) duplicatePost++;
            if (postCount == 1)
            {
                Rectangle hit = final.MouseRectangle;
                if (hit.Width <= 0 || hit.Height <= 0) hidden = true;
                if (final.Position != new Vector2(x, y) || hit.X != x || hit.Y != y ||
                    hit.Width != final.SourceRectangle.Width || hit.Height != final.SourceRectangle.Height)
                    adjusted = true;
                details.Add($"slot={slot} type={currentType} native={x},{y} pos={final.Position.X},{final.Position.Y} hit={hit.X},{hit.Y},{hit.Width},{hit.Height} alpha={final.DrawColor.A} hover={hover}->{result} preCount={preCount} allowed={allowed} postCount={postCount} empty={empty} adjusted={geometry}");
            }
            else details.Add($"slot={slot} type={currentType} native={x},{y} preCount={preCount} allowed={allowed} postCount={postCount}");
        }
        catch (Exception) { invalid = true; }
        return result;
    }

    private bool ObservePre(PreOrig orig, SpriteBatch batch, int type, int slot, ref BuffDrawParams parameters)
    {
        bool result = orig(batch, type, slot, ref parameters);
        if (scoped && currentSlot == slot)
        {
            if (currentType != type) invalid = true;
            preCount++;
            allowed = result;
            if (compact?.NativeFirstEnabled == true && currentType == type && preCount == 1)
            {
                bool empty = parameters.MouseRectangle.Width <= 0 || parameters.MouseRectangle.Height <= 0;
                bool geometry = parameters.Position != new Vector2(currentX, currentY) ||
                    parameters.MouseRectangle.X != currentX || parameters.MouseRectangle.Y != currentY ||
                    parameters.MouseRectangle.Width != parameters.SourceRectangle.Width ||
                    parameters.MouseRectangle.Height != parameters.SourceRectangle.Height ||
                    parameters.TextPosition != new Vector2(currentX, currentY + parameters.SourceRectangle.Height) ||
                    (equipmentMode && (parameters.SourceRectangle.Width != 32 || parameters.SourceRectangle.Height != 32));
                compact.ObserveNativePre(slot, result, empty, geometry);
            }
        }
        return result;
    }

    internal static void ObservePost(int type, int slot, BuffDrawParams drawParams)
    {
        var probe = active;
        if (probe == null || !probe.scoped || probe.currentSlot != slot) return;
        if (probe.currentType != type) { probe.invalid = true; return; }
        probe.postCount++;
        probe.final = drawParams;
    }

    internal void Flush()
    {
        foreach (string detail in details)
            log("[SBM][HUD][FRAME] " + (equipmentMode ? "scope=equipment " : "scope=regular ") + detail);
        details.Clear();
    }

    public void Dispose()
    {
        if (ReferenceEquals(active, this)) active = null;
        finished = true;
        scoped = false;
        var oldOuter = outer;
        var oldIcon = icon;
        var oldPre = pre;
        var oldCompact = compact;
        outer = icon = pre = null;
        compact = null;
        bool ok = CleanupPolicy.Attempt(() => oldOuter?.Dispose(), log, "outer hook detach");
        ok &= CleanupPolicy.Attempt(() => oldIcon?.Dispose(), log, "icon hook detach");
        ok &= CleanupPolicy.Attempt(() => oldPre?.Dispose(), log, "pre hook detach");
        ok &= CleanupPolicy.Attempt(() => oldCompact?.Dispose(), log, "compact dispose");
        if (!ok) throw new IncompleteCleanupException("Native frame cleanup incomplete");
    }
}
