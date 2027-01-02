using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using SummonBuffManager.Common.Minions;

namespace SummonBuffManager.Common.Hud;

// An additive, opt-in preview. The native buff bar and its input remain intact.
// No rendering detour in the preview. Optional diagnostics forward native calls unchanged.
internal sealed class BuffHudPreviewSystem : ModSystem
{
    private UserInterface ui;
    private GameTime lastUpdate = new();
    private string layerNames = "";
    private NativeBuffProbe probe;
    private NativeFrameProbe frameProbe;
    private int dumpSequence;
    private int nextEntryTraceSeconds, entryTraceSequence;
    private SummonEntryTrace entryTrace;
    private bool closePending;
    // A failed detach is not permission to stack another native hook.
    private bool teardownFailed;
    private void CleanupWarning(string reason) => Mod.Logger.Warn("[SBM][HUD] cleanup " + reason);
    private bool autoRequested, autoOwned, autoSuppressed;
    private bool? observedHookAllowlist;
    private HudCompatibilityMode? observedLayoutSettings;
    private string lastInstallFailure = "hook-unavailable";
    private readonly Dictionary<NativeHudScope, string> autoRejected = new();
    private string nativeState = "Stopped", nativeReason = "not-enabled";
    private NativeHudScope nativeScope;
    private string lastDebugContext;
    private (string State, NativeHudScope Scope, string Reason, bool Master, bool Integration,
        bool Order, HudCompatibilityMode Compatibility, bool HookAllowlist, int Chest, int Width, int Height)? lastDebugKey;
    private long nextDebugSample;
    private string lastRejectionNotice;

    public override void Load()
    {
        if (!Main.dedServ)
            ui = new UserInterface();
    }

    public override void PostSetupContent()
    {
        if (!Main.dedServ)
            GroupIcons.Load(message => Mod.Logger.Warn("[SBM][HUD] " + message));
    }

    internal void Toggle()
    {
        if (ui == null || !HasPlayer())
            return;
        if (!ModContent.GetInstance<BuffHudConfig>().Enabled)
        {
            Close();
            return;
        }
        if (closePending) CloseNow();
        if (ui.CurrentState != null)
            Close();
        else
        {
            try
            {
                if (CompactActive) StopFrameProbe("preview-switch");
                if (ModContent.GetInstance<BuffHudConfig>().DebugMode)
                    Dump(includeAccounting: false, armTooltip: false);
                ui.SetState(new BuffHudPreviewState(Close, () => ui.MousePosition));
            }
            catch (Exception ex) { FailPreview(ex); }
        }
    }

    internal void ToggleRender()
    {
        if (ui == null || !HasPlayer() || !ModContent.GetInstance<BuffHudConfig>().Enabled)
            return;
        try
        {
            if (closePending) CloseNow();
            if (ui.CurrentState is NativeGroupRenderState)
                Close();
            else
            {
                if (CompactActive) StopFrameProbe("preview-switch");
                ui.SetState(new NativeGroupRenderState(() => ui.MousePosition));
            }
        }
        catch (Exception ex) { FailPreview(ex); }
    }

    internal void Close() => closePending = true;

    private void CloseNow()
    {
        closePending = false;
        try
        {
            if (ui?.CurrentState != null)
                ui.SetState(null);
        }
        finally { HudTooltipText.Clear(); }
    }

    private static bool HasPlayer() => !Main.dedServ && !Main.gameMenu && Main.myPlayer >= 0 &&
        Main.myPlayer < Main.maxPlayers && Main.LocalPlayer != null && Main.LocalPlayer.active;

    private static bool CanPresent() => HasPlayer() && Main.hasFocus && !Main.gameMenu && !Main.inFancyUI &&
        !Main.mapFullscreen && !Main.ingameOptionsWindow && !Main.drawingPlayerChat &&
        !Main.editSign && !Main.editChest && !PlayerInput.WritingText &&
        Main.CurrentInputTextTakerOverride == null && !PlayerInput.UsingGamepad;

    private void FailPreview(Exception ex)
    {
        if (!closePending)
            Mod.Logger.Error("[SBM][HUD][EXCEPTION] reason=preview-exception " + ex);
        Close();
    }

    internal string EntryTraceStatus() => entryTrace != null ? "active" :
        nextEntryTraceSeconds != 0 ? $"armed-next-world-{nextEntryTraceSeconds}s" : "idle";

    internal bool ArmEntryTrace(int seconds)
    {
        if (!HasPlayer() || entryTrace != null || HudRuntimeProfile.Active || !SummonEntryTracePolicy.ValidDuration(seconds))
            return false;
        nextEntryTraceSeconds = seconds;
        Mod.Logger.Info($"[SBM][HUD][ENTRY] armed-next-world seconds={seconds}");
        return true;
    }

    internal void StopEntryTrace()
    {
        nextEntryTraceSeconds = 0;
        FinishEntryTrace("manual-stop", HasPlayer());
    }

    public override void OnWorldLoad()
    {
        StatusBuffRegistry.ClearWorld();
        if (Main.dedServ || nextEntryTraceSeconds == 0) return;
        entryTrace = new SummonEntryTrace(nextEntryTraceSeconds);
        nextEntryTraceSeconds = 0;
        entryTraceSequence++;
        Mod.Logger.Info($"[SBM][HUD][ENTRY] trace={entryTraceSequence} armed-world seconds={entryTrace.Seconds} modMVID={typeof(BuffHudPreviewSystem).Module.ModuleVersionId}");
    }

    internal string RuntimeProfileStatus()
    {
        string status = HudRuntimeProfile.Status;
        Mod.Logger.Info($"[SBM][HUD][PROFILE] command-status={status} modMVID={typeof(BuffHudPreviewSystem).Module.ModuleVersionId}");
        return status;
    }

    internal bool StartRuntimeProfile(int seconds)
    {
        if (!HasPlayer() || entryTrace != null || nextEntryTraceSeconds != 0 || !HudRuntimeProfile.Start(seconds))
        {
            Mod.Logger.Info($"[SBM][HUD][PROFILE] rejected seconds={seconds} hasPlayer={HasPlayer()} traceActive={entryTrace != null} traceArmed={nextEntryTraceSeconds != 0} profile={HudRuntimeProfile.Status}");
            return false;
        }
        Mod.Logger.Info($"[SBM][HUD][PROFILE] started seconds={seconds} mode=production-calls modMVID={typeof(BuffHudPreviewSystem).Module.ModuleVersionId}");
        return true;
    }

    internal void StopRuntimeProfile(string reason) =>
        HudRuntimeProfile.Stop(reason, line => Mod.Logger.Info("[SBM][HUD][PROFILE] " + line));

    public override void PostUpdateEverything()
    {
        if (HudRuntimeProfile.Expired) StopRuntimeProfile("window-complete");
        if (entryTrace == null || !HasPlayer()) return;
        try
        {
            if (!entryTrace.Sample(Main.LocalPlayer))
                FinishEntryTrace("window-complete", true);
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM][HUD][ENTRY] sampling-failed " + ex);
            FinishEntryTrace("sampling-failed", false);
        }
    }

    private void FinishEntryTrace(string reason, bool finalDump)
    {
        var current = entryTrace;
        if (current == null) return;
        entryTrace = null;
        current.Flush(reason, line => Mod.Logger.Info($"[SBM][HUD][ENTRY] trace={entryTraceSequence} " + line));
        if (finalDump)
        {
            Mod.Logger.Info($"[SBM][HUD][ENTRY] trace={entryTraceSequence} finalDumpSession={dumpSequence + 1}");
            bool ok = Dump(includeAccounting: true, armTooltip: false);
            Mod.Logger.Info($"[SBM][HUD][ENTRY] trace={entryTraceSequence} state={EntryTraceStatus()} finalDumpOk={ok}");
            if (HasPlayer())
                Main.NewText(Language.GetTextValue("Mods.SummonBuffManager.Hud." +
                    (ok ? "DumpComplete" : "DumpFailed")), SummonBuffManager.Accent);
        }
    }

    public override void PostUpdateInput()
    {
        frameProbe?.ProcessManagementInput();
    }

    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (closePending) CloseNow();
        if (frameProbe != null && frameProbe.Finished)
        {
            string reason = frameProbe.TerminationReason;
            bool wasAuto = autoOwned;
            bool wasCompact = frameProbe.IsCompact;
            var scope = frameProbe.IsEquipmentCompact ? NativeHudScope.Equipment : NativeHudScope.Regular;
            if (wasAuto) autoRejected[scope] = reason;
            StopFrameProbe(reason);
            if (wasCompact && !wasAuto && HasPlayer())
                Main.NewText("[SBM] " + Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeRejected", reason), SummonBuffManager.Accent);
        }
        // Observe context/order changes before publishing status, not one UI
        // update after a previously committed frame became ineligible.
        frameProbe?.ReportContext();
        UpdateNativeIntegration();
        if (probe != null)
        {
            probe.Flush();
            if (probe.Finished)
                StopProbe();
        }
        // Native/LMC config changes request one validation after returning to
        // gameplay. Invalid rules are not applied or silently deleted.
        if (ui != null && CanPresent())
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            if (config.RuleReviewPending)
            {
                config.RuleReviewPending = false;
                try
                {
                    var issues = BuffSnapshot.ManualRuleIssues(config);
                    if (issues.Length > 0)
                    {
                        string sample = string.Join(", ", issues, 0, Math.Min(issues.Length, 5));
                        Main.NewText("[SBM] " + Language.GetTextValue("Mods.SummonBuffManager.Hud.EquipmentRuleWarning",
                            issues.Length, sample), new Color(255, 150, 150));
                    }
                }
                catch (Exception ex)
                {
                    Mod.Logger.Warn("[SBM][HUD][RULES] validation unavailable: " + ex.GetType().Name);
                }
            }
        }
        if (ui?.CurrentState == null)
            return;
        if (!ModContent.GetInstance<BuffHudConfig>().Enabled)
        {
            Close();
            return;
        }
        if (!HasPlayer() || Main.inFancyUI || Main.mapFullscreen)
        {
            Close();
            return;
        }
        if (CanPresent())
        {
            try { ui.Update(gameTime); }
            catch (Exception ex) { FailPreview(ex); }
        }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (ui == null)
            return;
        // Capture the installed layer names only when an audit is requested.
        if (auditRequested)
        {
            auditRequested = false;
            layerNames = string.Join(" | ", layers.ConvertAll(layer => layer.Name));
            Mod.Logger.Info("[SBM][HUD][AUDIT] " + layerNames);
        }
        if (!ModContent.GetInstance<BuffHudConfig>().Enabled)
        {
            Close();
            return;
        }
        if (CompactActive)
        {
            if (ui.CurrentState != null) Close();
            return;
        }
        if (closePending || ui.CurrentState == null || !CanPresent())
            return;
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0)
        {
            Close();
            return;
        }
        layers.Insert(index, new LegacyGameInterfaceLayer("SummonBuffManager: HUD Preview", () =>
        {
            if (closePending || !CanPresent() || !ModContent.GetInstance<BuffHudConfig>().Enabled)
                return true;
            try { ui?.Draw(Main.spriteBatch, lastUpdate); }
            catch (Exception ex) { FailPreview(ex); }
            return true;
        }, InterfaceScaleType.UI));
    }

    internal bool Dump() => Dump(includeAccounting: true);

    private bool Dump(bool includeAccounting, bool armTooltip = true)
    {
        if (!HasPlayer())
            return false;
        int session = ++dumpSequence;
        try
        {
            var config = ModContent.GetInstance<BuffHudConfig>();
            bool improveGame = ModLoader.HasMod("ImproveGame");
            bool calamity = ModLoader.HasMod("CalamityMod");
            bool starsAbove = ModLoader.HasMod("StarsAbove");
            Mod.Logger.Info($"[SBM][HUD][BEGIN] session={session} options={config.Options} " +
                $"improveGame={improveGame} calamity={calamity} starsAbove={starsAbove}");
            var groups = BuffSnapshot.Capture(Main.LocalPlayer, config,
                line => Mod.Logger.Info($"[SBM][HUD][CLASSIFY] session={session} " + line));
            // Explicit diagnostic only. Same production reader/formatter as
            // the tooltip; includes the loaded assembly identity.
            var player = Main.LocalPlayer;
            var counts = new SummonRosterCounts.Counts(player);
            Mod.Logger.Info($"[SBM][HUD][ROSTER] session={session} schema=III-B.4c-slots-v1 modMVID={typeof(BuffHudPreviewSystem).Module.ModuleVersionId} capacity={player.maxMinions} used={player.slotsMinions.ToString(System.Globalization.CultureInfo.InvariantCulture)} calamityVersion={(ModLoader.TryGetMod("CalamityMod", out var rosterCalamity) ? rosterCalamity.Version.ToString() : "-")} starsVersion={(ModLoader.TryGetMod("StarsAbove", out var rosterStars) ? rosterStars.Version.ToString() : "-")}");
            int rosterLines = 0;
            foreach (var group in groups)
                foreach (var entry in group.Children)
                {
                    if (entry.Kind != BuffKind.Summon) continue;
                    if (rosterLines >= 256) continue;
                    rosterLines++;
                    var reading = SummonRosterCounts.Read(player, entry.Type, counts);
                    string buff = entry.Type < Terraria.ID.BuffID.Count ? Terraria.ID.BuffID.Search.GetName(entry.Type) : ModContent.GetModBuff(entry.Type)?.FullName;
                    string projectile = reading.Projectile <= 0 ? "unknown" :
                        reading.Projectile < Terraria.ID.ProjectileID.Count ? Terraria.ID.ProjectileID.Search.GetName(reading.Projectile) :
                        ModContent.GetModProjectile(reading.Projectile)?.FullName;
                    Mod.Logger.Info($"[SBM][HUD][ROSTER] session={session} buff={buff} type={entry.Type} projectile={projectile} projectileType={reading.Projectile} source={reading.Source} cache={reading.Cached} live={reading.Live} label={reading.Label} budgetReliable={counts.BudgetReliable} components={SummonRosterCounts.Describe(entry.Type, reading, counts)}");
                }
            var sentries = ModContent.GetInstance<SentryPrioritySystem>();
            var sentryPlan = sentries.Current(player);
            Mod.Logger.Info($"[SBM][HUD][SENTRIES] session={session} slots={sentries.Used}/{player.maxTurrets} types={sentries.Entries.Length} mode={sentryPlan?.Mode} victims={sentryPlan?.Victims}");
            string removal = ModContent.GetInstance<MinionPrioritySystem>().DescribeRemovalPreview(player);
            Mod.Logger.Info($"[SBM][HUD][REMOVAL] session={session} schema=III-B.4c-removal-v1 {removal}");
            if (includeAccounting)
                SummonAccountingDiagnostic.Run(player, config, groups,
                    line => Mod.Logger.Info($"[SBM][HUD][ACCOUNTING] session={session} " + line));
            Mod.Logger.Info($"[SBM][HUD][END] session={session} result=ok groups={groups.Length} rosterLines={rosterLines}");
            if (armTooltip) GroupTooltipTrace.Arm(session, message => Mod.Logger.Info(message));
            return true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Error($"[SBM][HUD][END] session={session} result=failed " + ex);
            return false;
        }
    }

    internal bool Catalog(string owner, int page)
    {
        if (Main.dedServ || Main.gameMenu)
            return false;
        int session = ++dumpSequence;
        try
        {
            // Owner is resolved against registered mod names by the catalog;
            // never log arbitrary chat input as an owner.
            string canonical = string.Equals(owner, "Terraria", StringComparison.OrdinalIgnoreCase) ?
                "Terraria" : null;
            if (canonical == null)
                foreach (var mod in ModLoader.Mods)
                    if (string.Equals(mod.Name, owner, StringComparison.OrdinalIgnoreCase))
                    {
                        canonical = mod.Name;
                        break;
                    }
            Mod.Logger.Info($"[SBM][HUD][BEGIN] session={session} mode=native-catalog");
            bool ok = canonical != null && BuffSnapshot.Catalog(canonical, page,
                line => Mod.Logger.Info($"[SBM][HUD][CATALOG] session={session} " + line));
            Mod.Logger.Info($"[SBM][HUD][END] session={session} result={(ok ? "ok" : "unavailable")}");
            return ok;
        }
        catch (Exception ex)
        {
            Mod.Logger.Error($"[SBM][HUD][END] session={session} result=failed " + ex);
            return false;
        }
    }

    private bool auditRequested;
    internal void Audit()
    {
        auditRequested = true;
        try
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;
            Mod.Logger.Info("[SBM][HUD][AUDIT] schema=III-B.1-r2; modMVID=" + typeof(BuffHudPreviewSystem).Module.ModuleVersionId);
            Mod.Logger.Info("[SBM][HUD][AUDIT] assembly=" + typeof(Main).Assembly.GetName().Version +
                "; MVID=" + typeof(Main).Module.ModuleVersionId);
            foreach (string name in new[] { "DrawBuffIcon", "DrawInterface_Resources_Buffs",
                "DrawInventory", "MouseText_DrawBuffTooltip", "GetBuffTooltip", "TryRemovingBuff" })
                AuditMethods(typeof(Main), name, flags);
            AuditMethods(typeof(BuffLoader), "RightClick", flags);
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM][HUD][AUDIT] signature unavailable: " + ex.GetType().Name);
        }
    }

    private void AuditMethods(Type owner, string name, BindingFlags flags)
    {
        bool found = false;
        foreach (var method in owner.GetMethods(flags))
        {
            if (method.Name != name) continue;
            found = true;
            var bytes = method.GetMethodBody()?.GetILAsByteArray();
            string digest = bytes == null ? "unavailable" :
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes));
            Mod.Logger.Info($"[SBM][HUD][AUDIT] {owner.Name}.{name}: {method}; IL SHA256: {digest}");
        }
        if (!found) Mod.Logger.Info($"[SBM][HUD][AUDIT] {owner.Name}.{name}: missing");
    }

    internal bool StartProbe()
    {
        autoSuppressed = true;
        StopFrameProbe("probe-switch");
        StopProbe();
        if (teardownFailed || ui == null || Main.gameMenu)
            return false;
        try
        {
            probe = new NativeBuffProbe(message => Mod.Logger.Info(message));
            Mod.Logger.Info("[SBM][HUD][PROBE] schema=III-B.1-r2; enabled=" + ModContent.GetInstance<BuffHudConfig>().Enabled);
            return true;
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[SBM][HUD][PROBE] unavailable: " + ex.GetType().Name);
            return false;
        }
    }

    internal void StopProbe()
    {
        if (probe == null)
            return;
        var current = probe;
        probe = null;
        string status = current.Status;
        CleanupPolicy.Attempt(current.Flush, CleanupWarning, "probe flush");
        if (!CleanupPolicy.Attempt(current.Dispose, CleanupWarning, "probe detach"))
            teardownFailed = true;
        Mod.Logger.Info("[SBM][HUD][PROBE] stopped " + status + " detachFailed=" + teardownFailed);
    }

    internal bool StartFrameProbe(bool compactMode = false, bool equipmentMode = false)
    {
        autoSuppressed = true;
        StopFrameProbe("probe-switch");
        StopProbe();
        if (!HasPlayer()) return false;
        if (compactMode) CloseNow();
        return InstallFrameProbe(compactMode, equipmentMode, false);
    }

    private bool InstallFrameProbe(bool compactMode, bool equipmentMode, bool automatic)
    {
        if (teardownFailed)
        {
            lastInstallFailure = "hook-unavailable";
            return false;
        }
        try
        {
            frameProbe = new NativeFrameProbe(message => Mod.Logger.Info(message), compactMode, equipmentMode, automatic);
            autoOwned = automatic;
            Mod.Logger.Info(compactMode ? "[SBM][HUD][COMPACT] schema=III-B.3b scope=" + (equipmentMode ? "equipment" : "regular") + " automatic=" + automatic + " started" :
                "[SBM][HUD][FRAME] schema=III-B.2c-2a scope=" + (equipmentMode ? "equipment" : "regular") + " started");
            return true;
        }
        catch (Exception ex)
        {
            if (ex is IncompleteCleanupException) teardownFailed = true;
            lastInstallFailure = ex is InvalidOperationException &&
                (ex.Message.StartsWith("unreviewed-detour:", StringComparison.Ordinal) ||
                 ex.Message.StartsWith("unreviewed-il:", StringComparison.Ordinal) ||
                 ex.Message.StartsWith("unreviewed-global:", StringComparison.Ordinal))
                ? "unreviewed-hook" : "hook-unavailable";
            Mod.Logger.Warn((compactMode ? "[SBM][HUD][COMPACT]" : "[SBM][HUD][FRAME]") + " unavailable: " + ex);
            return false;
        }
    }

    internal bool CompactActive => frameProbe?.IsCompact == true;

    internal string PublicHudState(string surfaceId)
    {
        var config = ModContent.GetInstance<BuffHudConfig>();
        bool committed = frameProbe?.PublicCommitted == true;
        if (surfaceId == "BuffHud")
            return PublicApiPolicy.HudState(config.Enabled && (config.NativeIntegration || CompactActive),
                committed, config.NativeIntegration && (nativeState != "Stopped" || CompactActive));
        bool status = surfaceId == "StatusPanel";
        return PublicApiPolicy.HudState(config.Enabled && config.NativeIntegration,
            frameProbe?.PublicPanelVisible(status) == true, !committed);
    }
    internal bool RemovalPreviewVisible => !closePending && (ui?.CurrentState != null || CompactActive);
    internal bool EquipmentCompactActive => !autoOwned && frameProbe?.IsEquipmentCompact == true;
    internal bool ManualRegularCompactActive => !autoOwned && CompactActive && !EquipmentCompactActive;

    internal void PauseNativeIntegration()
    {
        autoSuppressed = true;
        StopFrameProbe("manual");
        StopProbe();
        if (HasPlayer() && ModContent.GetInstance<BuffHudConfig>().NativeIntegration)
            PublishNativeStatus("Stopped", NativeHudScope.None, "manual-stop");
    }

    internal void RetryNativeIntegration()
    {
        StopFrameProbe("manual-retry");
        StopProbe();
        CloseNow();
        autoSuppressed = false;
        autoRejected.Clear();
        lastDebugContext = null;
        lastDebugKey = null;
        lastRejectionNotice = null;
    }

    private static NativeHudScope CurrentScope() => NativeCompactPolicy.AutomaticScope(true, true,
        Main.playerInventory, Main.EquipPage,
        Main.ingameOptionsWindow || Main.inFancyUI || Main.mapFullscreen || PlayerInput.UsingGamepad,
        Main.LocalPlayer.chest);

    // An explicit click can release only this view's automatic rejection.
    // Installation still goes through UpdateNativeIntegration and all gates.
    internal NativeHudScope StatusRetryScope
    {
        get
        {
            if (!HasPlayer() || !autoRequested || autoSuppressed || teardownFailed ||
                frameProbe != null || probe != null || ui.CurrentState != null || closePending ||
                !ModContent.GetInstance<BuffHudConfig>().Enabled) return NativeHudScope.None;
            var scope = CurrentScope();
            return autoRejected.ContainsKey(scope) ? scope : NativeHudScope.None;
        }
    }

    internal bool StatusRecovering => autoOwned && frameProbe != null && !frameProbe.Finished &&
        NativeCompactPolicy.RetryCollision(frameProbe.CompactReason, frameProbe.IsEquipmentCompact);

    internal bool StatusGrouped => frameProbe?.PublicCommitted == true;

    internal void RequestScopeCheck(NativeHudScope requested)
    {
        if (requested == NativeHudScope.None || requested != StatusRetryScope) return;
        autoRejected.Remove(requested);
        lastRejectionNotice = null;
        Mod.Logger.Info($"[SBM][HUD][COMPACT] status retry scope={requested} config=unchanged");
    }

    private void UpdateNativeIntegration()
    {
        if (ui == null || !HasPlayer()) return;
        var config = ModContent.GetInstance<BuffHudConfig>();
        if (observedHookAllowlist.HasValue && observedHookAllowlist.Value != config.TrustedHudHookAllowlist)
        {
            if (CompactActive) StopFrameProbe("compatibility-changed");
            foreach (var rejectedScope in new[] { NativeHudScope.Regular, NativeHudScope.Equipment })
                if (autoRejected.TryGetValue(rejectedScope, out string rejectionReason) &&
                    (rejectionReason == "unreviewed-hook" || rejectionReason.StartsWith("unreviewed-buff:", StringComparison.Ordinal)))
                    autoRejected.Remove(rejectedScope);
            lastRejectionNotice = null;
            Mod.Logger.Info($"[SBM][HUD][COMPACT] named-hook-allowlist-changed={config.TrustedHudHookAllowlist}");
        }
        observedHookAllowlist = config.TrustedHudHookAllowlist;
        var layoutSettings = NativeCompactPolicy.NormalizeMode(config.CompatibilityMode);
        if (observedLayoutSettings.HasValue && observedLayoutSettings.Value != layoutSettings)
        {
            if (CompactActive) StopFrameProbe("compatibility-changed");
            foreach (var rejectedScope in new[] { NativeHudScope.Regular, NativeHudScope.Equipment })
                if (autoRejected.TryGetValue(rejectedScope, out string layoutRejection) &&
                    (NativeCompactPolicy.LayoutRejectionCanRetry(layoutRejection) ||
                     layoutRejection == "unreviewed-hook" ||
                     layoutRejection.StartsWith("unreviewed-buff:", StringComparison.Ordinal) ||
                     layoutRejection.StartsWith("unreviewed-il:", StringComparison.Ordinal) ||
                     layoutRejection.StartsWith("unreviewed-detour:", StringComparison.Ordinal)))
                    autoRejected.Remove(rejectedScope);
            lastRejectionNotice = null;
            Mod.Logger.Info($"[SBM][HUD][COMPACT] ownership-mode-changed={layoutSettings}");
        }
        observedLayoutSettings = layoutSettings;
        if (config.NativeIntegration != autoRequested)
        {
            autoRequested = config.NativeIntegration;
            autoSuppressed = false;
            autoRejected.Clear();
            lastDebugContext = null;
            lastDebugKey = null;
            lastRejectionNotice = null;
        }
        if (!autoRequested || !config.Enabled)
        {
            if (autoOwned || (!config.Enabled && CompactActive)) StopFrameProbe("master-disabled");
            autoRejected.Clear();
            if (!config.Enabled) { autoSuppressed = false; lastRejectionNotice = null; }
            if (autoRequested || nativeState != "Stopped" || nativeReason != "not-enabled")
                PublishNativeStatus("Stopped", NativeHudScope.None, autoRequested ? "master-disabled" : "not-enabled");
            return;
        }
        if (probe != null || (frameProbe != null && !autoOwned))
        {
            PublishNativeStatus("Suspended", NativeHudScope.None, "manual-override");
            return;
        }
        if (autoSuppressed)
        {
            PublishNativeStatus("Stopped", NativeHudScope.None, "manual-stop");
            return;
        }
        if (ui.CurrentState != null || closePending)
        {
            if (autoOwned) StopFrameProbe("preview-switch");
            PublishNativeStatus("Suspended", NativeHudScope.None, "preview-open");
            return;
        }
        var scope = CurrentScope();
        if (scope == NativeHudScope.None)
        {
            // No hook churn while a context is temporarily blocked. The
            // installed probe independently checks context before each draw.
            string reason = Main.ingameOptionsWindow || Main.inFancyUI ? "options" :
                Main.mapFullscreen ? "fullscreen-map" : PlayerInput.UsingGamepad ? "gamepad" :
                Main.playerInventory && Main.EquipPage != 2 ? "await-equipment" :
                !NativeCompactPolicy.EquipmentStorageClear(Main.LocalPlayer.chest) ? "custom-storage-open" : "no-input";
            PublishNativeStatus("Suspended", NativeHudScope.None, reason);
            return;
        }
        if (autoOwned && frameProbe.IsEquipmentCompact != (scope == NativeHudScope.Equipment))
            StopFrameProbe("context-switch");
        if (autoRejected.TryGetValue(scope, out string rejection))
        {
            PublishNativeStatus("Rejected", scope, rejection);
            return;
        }
        if (frameProbe == null)
        {
            if (!InstallFrameProbe(true, scope == NativeHudScope.Equipment, true))
            {
                autoRejected[scope] = lastInstallFailure;
                PublishNativeStatus("Rejected", scope, lastInstallFailure);
                return;
            }
        }
        string current = frameProbe.CompactReason;
        PublishNativeStatus(frameProbe.CompactCommitted ? "Active" :
            current == "no-sample" || current == "no-active-buffs" || current == "master-disabled" || current == "context-changed" ? "Suspended" :
            NativeCompactPolicy.RetryCollision(current, scope == NativeHudScope.Equipment) ? "Suspended" : "Armed",
            scope, current);
    }

    internal string NativeStatus() => Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeStatus",
        Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeState" + nativeState), nativeScope, nativeReason);

    private void PublishNativeStatus(string state, NativeHudScope scope, string reason)
    {
        bool changed = state != nativeState || scope != nativeScope || reason != nativeReason;
        string rejectionNotice = state == "Rejected" ? scope + "/" + reason : null;
        bool newRejection = rejectionNotice != null && rejectionNotice != lastRejectionNotice;
        if (newRejection) lastRejectionNotice = rejectionNotice;
        if (state == "Active" || state == "Stopped") lastRejectionNotice = null;
        nativeState = state;
        nativeScope = scope;
        nativeReason = reason;
        if (changed)
        {
            Mod.Logger.Info($"[SBM][HUD][COMPACT] native state={state} scope={scope} reason={reason}");
            if (newRejection && HasPlayer())
                Main.NewText("[SBM] " + Language.GetTextValue("Mods.SummonBuffManager.Hud.NativeRejected", reason), SummonBuffManager.Accent);
        }
        // Debug-only sampling also observes configuration changes when the
        // status stays Active/Rejected. Foreign reflection is limited to a
        // changed local context or one sample per second; log only deltas.
        var config = ModContent.GetInstance<BuffHudConfig>();
        if (!config.DebugMode || !HasPlayer())
        {
            lastDebugKey = null;
            lastDebugContext = null;
            return;
        }
        var key = (state, scope, reason, config.Enabled, config.NativeIntegration,
            config.NativeOrder, config.CompatibilityMode, config.TrustedHudHookAllowlist,
            Main.LocalPlayer.chest, Main.screenWidth, Main.screenHeight);
        long now = Environment.TickCount64;
        if (lastDebugKey.HasValue && lastDebugKey.Value == key && now < nextDebugSample) return;
        lastDebugKey = key;
        nextDebugSample = now + NativeCompactPolicy.PassiveRetryMilliseconds;
        string context = $"state={state} scope={scope} reason={reason} master={config.Enabled} nativeIntegration={config.NativeIntegration} nativeOrder={config.NativeOrder} compatibilityMode={config.CompatibilityMode} namedHookAllowlist={config.TrustedHudHookAllowlist} chest={Main.LocalPlayer.chest} qotHide={ReadQoTHide()} screen={Main.screenWidth}x{Main.screenHeight}";
        if (context != lastDebugContext)
        {
            lastDebugContext = context;
            Mod.Logger.Info("[SBM][HUD][COMPACT] native-context " + context);
        }
    }

    private static string ReadQoTHide()
    {
        try
        {
            if (!ModLoader.TryGetMod("ImproveGame", out var mod)) return "not-loaded";
            var type = mod.Code.GetType("ImproveGame.Common.Configs.UIConfigs");
            var instance = type?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
            var field = type?.GetField("HideNoConsumeBuffs", BindingFlags.Public | BindingFlags.Instance);
            return instance != null && field?.GetValue(instance) is bool hide ? hide.ToString() : "unavailable";
        }
        catch (Exception) { return "unavailable"; }
    }

    internal void StopFrameProbe(string reason = "manual")
    {
        if (frameProbe == null) return;
        var current = frameProbe;
        frameProbe = null;
        autoOwned = false;
        bool compactMode = current.IsCompact;
        CleanupPolicy.Attempt(current.Flush, CleanupWarning, "frame flush");
        if (!CleanupPolicy.Attempt(current.Dispose, CleanupWarning, "frame detach"))
            teardownFailed = true;
        Mod.Logger.Info((compactMode ? "[SBM][HUD][COMPACT] stopped" : "[SBM][HUD][FRAME] stopped") + " reason=" + reason + " detachFailed=" + teardownFailed);
    }

    public override void OnWorldUnload()
    {
        StopFrameProbe("world-unload");
        CleanupPolicy.Attempt(HudTooltipText.ResetFailures, CleanupWarning, "tooltip failures");
        CleanupPolicy.Attempt(StatusBuffRegistry.ClearWorld, CleanupWarning, "status rows");
        StopProbe();
        CleanupPolicy.Attempt(CloseNow, CleanupWarning, "preview close");
        auditRequested = false;
        layerNames = "";
        GroupTooltipTrace.Clear();
        autoRequested = autoOwned = autoSuppressed = false;
        autoRejected.Clear();
        nativeState = "Stopped"; nativeReason = "not-enabled"; nativeScope = NativeHudScope.None;
        lastDebugContext = null;
        lastDebugKey = null;
        lastRejectionNotice = null;
        nextDebugSample = 0;
        observedHookAllowlist = null;
        observedLayoutSettings = null;
        lastInstallFailure = "hook-unavailable";
        CleanupPolicy.Attempt(() => StopRuntimeProfile("world-unload"), CleanupWarning, "runtime profile");
        CleanupPolicy.Attempt(() => FinishEntryTrace("world-unload", false), CleanupWarning, "entry trace");
    }

    public override void Unload()
    {
        CleanupPolicy.Attempt(OnWorldUnload, CleanupWarning, "world teardown");
        ui = null;
        CleanupPolicy.Attempt(BuffSnapshot.ClearContentIndex, CleanupWarning, "content index");
        CleanupPolicy.Attempt(NativeGroupRenderer.ClearPanel, CleanupWarning, "native panel");
        CleanupPolicy.Attempt(GroupIcons.Clear, CleanupWarning, "group icons");
        CleanupPolicy.Attempt(HudTooltipText.Clear, CleanupWarning, "tooltip");
        dumpSequence = 0;
        nextEntryTraceSeconds = entryTraceSequence = 0;
    }
}
