# SBM Status Buff API / 状态 Buff 接口

Register a status buff on the client game thread with `RegisterStatusBuffV1`. SBM draws the compact icon and handles the window, search, scrolling and tooltips. The provider supplies the texture, localized text and values. It controls the buff's lifetime and can veto cancellation. LMC and the [statistics API](statistics_api.md) are optional.

MSL, OTC and EVS use a right-click to show read-only statistics. LMC registers a native action instead, so right-clicking its buff opens the editor. For V2 panel rows, keep V1 registration and check `GetStatusBuffRowsApiVersionV2` before publishing. See the [release notes](../RELEASE_NOTES.md).

在客户端游戏主线程注册状态 Buff。SBM 负责紧凑图标和窗口里的搜索、滚动与提示。提供 Buff 的模组负责贴图、名称、数值、持续时间和是否允许取消。右键 MSL、OTC 和 EVS 的状态 Buff 可以查看只读统计，右键 LMC 的状态 Buff 则打开实时配置。发布 V2 统计行时仍用 V1 注册，先确认 SBM 支持 V2。

## Calls
| Call | Return / behavior |
| --- | --- |
| `GetStatusBuffApiVersion` | int 1 |
| `RegisterStatusBuffV1`, Mod source, int buffType, optional bool pinToTop = false, optional int? preferredIndex = null, optional bool useStatusPanel = true | bool; actual loaded owner required. True requires non-debuff/non-pet, noTimeDisplay and noSave; same-owner re-registration updates placement. False idempotently opts out, clears status data and restores ordinary Buff handling. Register after content setup, client only. |
| `IsStatusBuffPanelOpenV1`, Mod source, int buffType | bool; same registration, open panel, live active local Buff, enabled master/native integration; safe false outside world/server. |
| `PublishStatusBuffRowsV1`, Mod source, int buffType, string[][] rows | bool; open owned active status only, copy and validate entire snapshot; invalid snapshot clears stale rows and returns false. Empty snapshot allowed. |
| `UnregisterStatusBuffV1`, Mod source, int buffType | bool; clears registration/data and next committed frame closes the panel. |

Use the game/lifecycle thread; all mods share the same process, so ownership validation is attribution and not a security boundary. Do not call from worker threads. No arbitrary delegate, UIElement, texture, mutable game objects, config writes, network payload, reflection invocation or native cancellation request is exposed.

## Rows
The same five columns as the existing SBM/MSL/LMC read-only statistics API: stable ID (ASCII letters/digits/dot/underscore/hyphen, 1-80 chars), localized section (1-80), localized label (1-96), formatted value (0-128), localized tooltip (0-384, max four LF-separated lines). Max 256 rows, unique IDs, no control characters except bounded tooltip LF, text is literal (chat brackets escaped). Keep section rows contiguous; caller may define any sections/order/values. A provider may publish about every 6-12 ticks while open, no work necessary while closed. Data expires after 180 game ticks without a valid publish; close/switch/world unload clears rows, content unload clears registrations. No cached Player or callback references. A maximum of 32 registered status types.

## Example consumer (generic provider)
```csharp
// PostSetupContent, client only; actual ModBuff must be registered and owned.
if (ModLoader.TryGetMod("SummonBuffManager", out var sbm) &&
    sbm.Call("GetStatusBuffApiVersion") is int version && version == 1)
    sbm.Call("RegisterStatusBuffV1", this, ModContent.BuffType<MyStatusBuff>());

// Local player's normal update, throttled while visible/open:
if (ModLoader.TryGetMod("SummonBuffManager", out var sbm) &&
    sbm.Call("IsStatusBuffPanelOpenV1", Mod, ModContent.BuffType<MyStatusBuff>()) is true)
{
    sbm.Call("PublishStatusBuffRowsV1", Mod, ModContent.BuffType<MyStatusBuff>(),
        new string[][] {
            new[] { "Movement.Speed", "Movement", "Movement speed", "125%", "Current movement multiplier" },
            new[] { "Player.Luck", "Player", "Luck", "0.25", "Current player luck" }
        });
}
```
Example values are illustrative, not derived game statistics. The real provider localizes values/sections using its own current statistics API. A provider's Buff sets Main.buffNoSave[Type] = true and Main.buffNoTimeDisplay[Type] = true, and overrides native RightClick(int buffIndex) to return false. Provider supplies the actual active local-player Buff and config toggle; SBM never adds/removes it. A display-only provider should add only when a native slot is free, retain/refresh an existing Buff even at capacity, and allow native overflow to decide eviction. Do not expand capacity, reorder arrays or evict another Buff for a status icon. The provider must inherit native ModBuff.PreDraw/PostDraw: the existing compact admission gate rejects active unreviewed drawing overrides even when passive or disabled by a debug switch. Registration does not bypass the gate. Native ModifyBuffText and guarded RightClick remain available for the provider's standalone fallback.

## Presentation and acceptance
- A visible registered Buff is its own status cell (not a group and no group counter, classification, badge or cancellation). Pinned statuses precede all normal entries; nonpinned statuses follow the last real collection, or precede individuals if none. Statuses cannot split collections. In NativeOrder keep all non-status relative order, including existing interleaved individuals. Within each band explicit nonnegative index ascending before null, then Ordinal owner internal name, Buff internal name, native slot for duplicate identity. No reserved slots or exclusive indices, no provider-specific priority. Status mode overrides manual/custom/exclusion classification only while enabled. Real owner SmallModIcon, ModIcon fallback, then native Buff texture.
- Only committed visible native cells are used. Native integration/master disabled, hidden/absent Buff, custom draw veto, unsupported geometry, gamepad/storage/map/input guards remain native/suspended. Never bypass the existing hook or geometry safety. Provider should veto native RightClick independently and retain its own standalone interaction when SBM does not commit a cell. The accepted MSL consumer toggles its independent Statistics window on native RightClick.
- Right click toggles existing management window with provider sections, row search and scrolling, read-only values and tooltips. A closed or disabled provider does not leave stale data or a synthetic Buff. Other groups retain roster and native member cancellation.
- Isolated test provider: register after setup, publish dynamic and multilingual rows (enough for scrolling), use custom/exclusion/native order, observe pin and no group count; right click opens/closes not cancellation, search and scroll, ordinary group unchanged. Toggle provider off, master off, native integration off, unload/world switch and reopen; verify no stale rows. Test no provider and invalid/empty/expired payload; provider never calls native cancellation through SBM. Test explicit pin/after, index ties, stable Buff name, re-registration, false opt-out, no collections and both ordering modes. Actual MSL consumer requests pin/index 2 and uses its exact small icon. Test other providers and index ties as they are adopted.
- Actual MSL V1 consumer accepted in IV-D (32/32) and IV-D-r1-r2 (29/29 combined, 10/10 recovery, 10/10 QoT matrix, Strict HJSON 8/8; recorded tests and supplied integrity evidence). The latter removes a passive MSL PostDraw override that conflicts with the existing admission gate, not the gate itself. This was the historical IV-D acceptance scope, before later provider adoption. No claim of universal compatibility or public release approval at that stage. See final_global_audit.md.

## Optional registration arguments
Three-argument calls remain valid and default to nonpinned status mode. Append a bool pin, then a nonnegative int or explicit null index, then a bool panel switch. Malformed types/arity return false without changing registration. A valid false panel switch overrides valid placement requests, installs no special behavior and does not change the caller's own native Buff code. Re-register true to update ordering or restore the status panel. Example actual MSL placement: `sbm.Call("RegisterStatusBuffV1", this, buffType, true, 2, true)`. Current series preferences are LMC 0 (native action), MSL 2, OTC 3 and EVS 4 (panel mode); index 1 remains a historical SBM preference, not a reserved slot; the registry remains generic and indices are not exclusive/reserved native slots. Ordinary Buffs need no registration.

## Additive native action capability (introduced in Phase V)

Separate presentation ownership from interaction ownership. Legacy GetStatusBuffApiVersion stays 1; legacy RegisterStatusBuffV1 arguments/defaults/false opt-out stay exactly unchanged. Query GetStatusBuffNativeActionApiVersion (int 1); RegisterStatusBuffNativeActionV1, Mod source, int buffType, bool pinToTop, int? preferredIndex (exactly five arguments) returns bool. Same loaded-owner/status flags/bounds/placement checks as panel mode. Same-owner registration can switch modes, clearing open rows on mode change. UnregisterStatusBuffV1 works for either mode. IsStatusBuffPanelOpenV1/PublishStatusBuffRowsV1 return false for native action mode. No special panel, row publication, callback registration, UI reference or command name supplied.

A committed visible compact cell consumes one native right-click edge and reuses the existing post-submission dispatch and slot/context checks. It invokes BuffLoader.RightClick exactly once, then always exits without removing the registered status (regardless of native return value or re-registration inside callback). An ordinary click cannot dispatch a newly registered status. No action on failed preparation or unavailable input. Provider owns native RightClick and should return false and defer opening a complex UI until its ordinary update; fallback to native behavior if the capability is absent. Compact tooltip accurately describes native action rather than panel opening. Panel providers (including MSL) remain unchanged. No special case for LMC; LMC should request pin/index 0 via this capability, not silently fall back to a panel registration when unavailable. In older SBM builds the unregistered Buff follows ordinary grouping rules; one-click pinned access is not guaranteed there.

Historical Phase V scope: twelve added pure policy cases, target Build + Reload, native HUD regression and LMC/native fallback/legacy MSL acceptance. The subsequent Phase V acceptance is recorded below; Joint II later added V2 rows.

## Phase V native action acceptance (2026-12-08)

V-D and V-D-r1 acceptance complete. 483/483 SBM native HUD policy, regular/equipment native action and MSL legacy panel regression accepted. Runtime 0949a00fbc5c3160ae9ed98be97f3ec132826773 re-frozen; final r1 Strict 8/8 at 05:07:18 +08:00. See LMC final_global_audit.md. Existing V1 panel semantics unchanged; additive native action contract accepted. At that stage, full joint V2 and multi-provider/dedicated-server validation were still pending. No SBM runtime edits in consolidation.

## Native hover ownership - Phase 4-A responsibility correction

The revised rule in Section 6.3 of the shared DS covers native hover text. In particular, registration governs layout/interaction, not authorization to present native Buff text. This scoped amendment supersedes only the former tooltip allowlist/SeriesTooltipContract/empty-hint/generic-body clause as incorporated in the synchronized DS. No public API version/schema change and no consumer migration needed.

- Both Panel and NativeAction registrations use ordinary tML hover content: Lang.GetBuffName, Main.GetBuffTooltip and BuffLoader.ModifyBuffText (including ModBuff and GlobalBuff), once per actual live hover request. No named provider, private capability marker, reflection, extra Mod.Call or separate tooltip registration. Older consumers and arbitrary registered providers use the same path. Preserve the native name, complete description, rich tags and provider-authored hint; do not manufacture a generic summary, duplicate hints, poll rows or trigger discovery. An intentionally empty description is valid.
- SBM owns the presentation shell, measured wrapping, optional source attribution and actual consumer warnings, not provider content. Existing viewport limits still apply; native text passed to the renderer is not guaranteed to fit every viewport. Read-only previews do not add SBM interaction hints; provider-authored text is preserved as supplied. Panel vs NativeAction still determines only actual right-click dispatch. ShowUsageHints controls SBM-authored hints, not native provider descriptions.
- Resolve the actual current registered local slot before and after the native call. Stale or invalid entries do not dispatch. If a native modification throws, retain the original localized native name/description rather than partially modified text or a generic SBM body. This is ordinary presentation error recovery, not a security sandbox. No change to registration ownership, unique-slot/context validation, placement, drawing admission, right-click routing, cancellation veto, row schema, bounds, publication or lifetime.
- Historical target acceptance checklist: arbitrary third-party owned Status Buff with no marker in both modes; static-only native description; ModBuff and GlobalBuff changes to name/description and rich text; intentionally empty description; existing MSL/OTC/LMC/EVS consumers; native fallback; context and right-click regressions. Eight pure composition cases added; actual native callback dispatch and arbitrary provider behavior require tML verification. No release authorization.

## Joint II - V2 rows only
GetStatusBuffRowsApiVersionV2 returns int 2. PublishStatusBuffRowsV2(Mod source, int type, string[][] rows) returns bool. Registration, open query, native hover/action, unregister and V1 payload rules stay unchanged. Six-field payload, shared bounds in DS Section 6.4, max 256 rows; state is explicit, never inferred. One snapshot, invalid publication clears stale rows, 180-tick expiry and open-only cadence unchanged. Compact presentation groups by first section occurrence, no empty header; native 30px geometry retained. New V2 provider must still register via V1. Native Action never publishes. The additive V2 row contract shipped in the v4.1.1 series; consult the current release notes and historical evidence for scoped acceptance.

## v4.3.0: SBM status shortcut / SBM 自身状态 Buff

SBM registers its own native-action Status Buff at preferred index 4, pinned. EVS keeps index 4; the existing owner-name tie-breaker places EVS before SBM. Right-click queues a toggle of the saved local HUD setting. It does not open a panel or bypass compatibility checks. No API version change. The Buff remains available with grouping off, subject to its display setting and native slot availability.

SBM 自身状态 Buff 使用原生右键动作，置顶，index 4。EVS 的 index 4 不变，按原有模组名称排序规则排列在 SBM 前面。右键开关已有本地 HUD 整理设置并保存，不打开面板，不绕过兼容检查，不增加接口版本。关闭整理后仍可显示，受独立显示设置及原生空栏位限制。
