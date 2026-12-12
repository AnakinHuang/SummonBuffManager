# Anakin's QoL Collection - Public API & HUD Integration Standard V1

Use the calls below to query buff capacity, the current minion roster, a cached removal preview or the HUD. V1 calls keep their original names and return types. Use [Statistics V2](api_statistics_v2.md) for typed display states and [Status Buff API](status_buff_api.md) for panel registration.

以下接口可以查询 Buff 容量、当前召唤物列表、已有的移除预测和 HUD 状态。V1 名称和返回类型不变。统计行状态见 V2 文档，注册状态面板请看状态 Buff 接口。

## Common contract

Use game-thread Mod.Call with exact argument count and types, case-sensitive PascalCase identifiers, Get<Domain>ApiVersion returning int 1 and versioned <Action><Resource>V1 operations. Version and surface enumeration work independent of world state. Unknown/malformed scalar calls return null; documented registration/ownership validation may return false. Valid collection queries with no available rows return empty arrays. Machine numbers retain units, types and null unknown values; no localized display string parsing. Return fresh arrays including nested rows. Runtime integer content IDs are load-scoped (do not persist across reloads); consumer resolves native registered IDs again after content setup. No mutable game object is returned. These APIs are read-only, local observation, not remote-player queries, synchronization, authorization to summon, or prediction of foreign hooks. Call only on game thread; no arbitrary callback/background polling. Existing Status Buff provider contract stays separate; LMC's legacy scalar editor is a distinct trusted UI extension, not a data-only API. No operation to open/close/toggle another mod's windows or mutate gameplay/configs in this revision.

## SBM implemented calls

| Call | Return |
| --- | --- |
| GetStatisticsApiVersion | int 1; alias GetBuffStatisticsApiVersion |
| GetStatisticsRowsV1 | string[][], legacy GetBuffStatisticsRowsV1 alias, existing IDs/order unchanged |
| GetSummonApiVersion | int 1 |
| GetBuffCapacityV1 | object[]: int requested, int actual native capacity, int active registered slots, int free slots (clamped nonnegative), bool configured exact capacity mode |
| GetSummonSlotUsageV1 | object[]: double native occupied slots, int native max slots, double free slots (clamped nonnegative), int native minion count |
| GetSummonCountV1, int buffId | object[] row or null for invalid/inactive/nonadmitted Buff |
| GetSummonRosterV1 | object[][] count rows, unique active admitted Buff IDs ascending; empty if unavailable |
| GetRemovalPreviewV1 | object[] preview or null if not already valid/published |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | string[] BuffHud, GroupManagement, StatusPanel, Statistics |
| GetHudStateV1, string surfaceId | string state; unknown ID null |

Statistics rows: exactly five strings, stable unique ID, localized section, localized label, formatted value, localized tooltip. These are display data, not numeric contracts. Existing LMC registration remains unchanged.

Count row: [int buffId, boxed double occupiedSlots or null, boxed int additionalUnits or null, string quality, bool budgetReliable]. Exact = positive known complete attributable occupancy; Partial = positive lower bound, additional unknown; Unknown = no reliable positive occupancy, both numeric fields null. Additional is complete units fitting free slots and verified intrinsic limits without replacement, not entity count. Positive additional requires a reliable budget; active admission requires a positive native buff timer. A verified intrinsic zero remains meaningful even when budgetReliable is false. Budget flag compares the native slot count to a bounded owner-local live scan, not a guarantee about external mods. The roster admits active summon evidence from reviewed links, native summon identities or existing declared links with owned evidence, excluding native pets/light pets/debuffs/mounts and registered status cells. Manual grouping rules do not change admission. Unmapped admitted entries can be Unknown; unidentified effects are not guessed, so the roster is not an exhaustive inventory of every modded summon. One owner scan and claim index per query, bulk preferred over repeated single lookups. Do not poll every draw. A valid query at an intermediate update phase can observe a mismatched budget; call after completed world update for best consistency. No extra cache or callbacks. Per-summon calculation is shared with HUD; raw values are not rounded for API. Unknown/partial formatting remains presentation-only.

Preview: [string mode (FILO, SmartFILO, FIFO, SmartFIFO), bool reference, bool fullCapacity, double deficit, double freedSlots, int victims, int unmapped, object[][] targets]. Target row [int buffId, double freedSlots]; ascending runtime ID, independent nested arrays. Reference = hypothetical release even with free capacity; real verified deficit has precedence. A target does not imply removal of an entire Buff. Unknown victims are counted separately, never guessed. CurrentRemovalPreview is a read only of the existing bounded, fresh cached plan; never forces a new plan, enables badges or modifies actual priority. No world/server, stale/disabled/ineligible/unavailable returns null; a valid unmapped plan may have an empty target list.

## HUD state V1

Known ID returns Unavailable without valid local player context, Disabled if corresponding feature disabled, Hidden if available but not shown, Suspended if presentation is temporarily unavailable/blocked/rejected, Visible only when a successful recent committed presentation and current context agree. This is a local last-observed UI state, not a frame callback or guarantee that a monitor displayed pixels. SBM BuffHud refers to the native compact replacement, not the vanilla bar or manual staging list. GroupManagement and StatusPanel refer to their respective actual committed panels; never inferred only from a registration or configuration. Fresh committed frame within two game update ticks; no additional hook or draw calls. Native internal Armed/Active/Suspended/Rejected/Stopped remain distinct diagnostics. Statistics refers to SBM's independent read-only statistics window, default closed, with the same fresh committed observation and no dependence on the Buff HUD master toggle. Consumers should enumerate IDs, not assume every mod has every surface.

## Current series adoption

All five mods provide common V1 Statistics and HUD queries; enumerate each provider's actual surface IDs. MSL, OTC and EVS expose Statistics; LMC exposes Launcher and ConfigWindow; SBM exposes the surfaces listed above. See each owning repository's API documentation for domain contracts. Existing V1 calls and internal identities remain stable. No cross-window docking or fabricated Status Buff surface.

Since III-B.5b both statistics aliases can return 15 display rows. Use row IDs so your code still works if a provider adds a row. See the [statistics guide](statistics_api.md) for the available priority fields.

## Checking the API in game / 游戏内检查
Explicit /sbmhud api self-check exercises the public dispatcher, alias schema, invalid args, copies, local domain and HUD state. Empty roster or unavailable preview is reported as skipped coverage, not proof of those cases. Call from a live local world; repeat at spare/full capacity with a published plan. /sbmhud stats or unbound PrintBuffStatistics prints localized rows. No automatic diagnostics, game mutation or extra planning. Self-check coverage is scoped to the executed context.

## Statistics V2 / 统计接口 V2
Statistics V2 and Status Rows V2 are additive; see [Statistics V2](api_statistics_v2.md) and [Status Buff API](status_buff_api.md). All original HUD/Summon/Status registration and statistics aliases retain V1. The additive V2 contracts shipped in the v4.1.1 series.

## v4.2.0 settings / 设置

Automatic grouping is on by default. Apply minion priority to new summons, fewer slots, both or neither. Rule badges and predictions have separate display settings. These choices leave server permissions and public Mod.Call signatures unchanged.

默认自动整理 Buff 栏。召唤物优先级可以在新召唤时、召唤栏减少时或两种情况下使用，也可以关闭。规则角标和移除预测分别设置。服务端权限和 Mod.Call 接口不变。
