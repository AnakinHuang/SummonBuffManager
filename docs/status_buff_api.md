# SBM status Buff panel API — V1 candidate

Optional client-side Mod.Call contract, independent of the statistics API and LMC. SBM owns the native compact cell, committed window shell, search/scroll/close, labels, values, section headers and tooltip rendering. The calling mod owns actual Buff lifetime, title/translation, native texture, native cancellation veto and all values. There is no dependency on MSL or a fixed list of player statistics.

## Calls
| Call | Return / behavior |
| --- | --- |
| `GetStatusBuffApiVersion` | int 1 |
| `RegisterStatusBuffV1`, Mod source, int buffType | bool; loaded owner of registered ModBuff, non-debuff/non-pet, noTimeDisplay and noSave required; idempotent for same source/type. Register after content setup, client only. |
| `IsStatusBuffPanelOpenV1`, Mod source, int buffType | bool; same registration, open panel, live active local Buff, enabled master/native integration; safe false outside world/server. |
| `PublishStatusBuffRowsV1`, Mod source, int buffType, string[][] rows | bool; open owned active status only, copy and validate entire snapshot; invalid snapshot clears stale rows and returns false. Empty snapshot allowed. |
| `UnregisterStatusBuffV1`, Mod source, int buffType | bool; clears registration/data and next committed frame closes the panel. |

Use the game/lifecycle thread; all mods share the same process, so ownership validation is attribution and not a security boundary. Do not call from worker threads. No arbitrary delegate, UIElement, texture, mutable game objects, config writes, network payload, reflection invocation or native cancellation request is exposed.

## Rows
The same five columns as the existing SBM/MSL/LMC read-only statistics API: stable ID (ASCII letters/digits/dot/underscore/hyphen, 1–80 chars), localized section (1–80), localized label (1–96), formatted value (0–128), localized tooltip (0–384, max four LF-separated lines). Max 256 rows, unique IDs, no control characters except bounded tooltip LF, text is literal (chat brackets escaped). Keep section rows contiguous; caller may define any sections/order/values. A provider may publish about every 6–12 ticks while open, no work necessary while closed. Data expires after 180 game ticks without a valid publish; close/switch/world unload clears rows, content unload clears registrations. No cached Player or callback references. A maximum of 32 registered status types.

## Example consumer (MSL future or another mod)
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
Example values are illustrative, not derived game statistics. The real provider localizes values/sections using its own current statistics API. A provider's Buff sets Main.buffNoSave[Type] = true and Main.buffNoTimeDisplay[Type] = true, and overrides native RightClick(int buffIndex) to return false. Provider supplies the actual active local-player Buff and config toggle; SBM never adds/removes it.

## Presentation and acceptance
- A visible registered Buff is its own status cell (not a group and no group counter, classification, badge or cancellation). MSL is pinned first; other registered owners/type/slot follow deterministic order before normal groups, independent of manual/custom/exclusion/native ordering. Real owner SmallModIcon, ModIcon fallback, then native Buff texture.
- Only committed visible native cells are used. Native integration/master disabled, hidden/absent Buff, custom draw veto, unsupported geometry, gamepad/storage/map/input guards remain native/suspended. Never bypass the existing hook or geometry safety. Provider should veto native RightClick independently; standalone MSL behavior is future consumer scope.
- Right click toggles existing management window with provider sections, row search and scrolling, read-only values and tooltips. A closed or disabled provider does not leave stale data or a synthetic Buff. Other groups retain roster and native member cancellation.
- Isolated test provider: register after setup, publish dynamic and multilingual rows (enough for scrolling), use custom/exclusion/native order, observe pin and no group count; right click opens/closes not cancellation, search and scroll, ordinary group unchanged. Toggle provider off, master off, native integration off, unload/world switch and reopen; verify no stale rows. Test no provider and invalid/empty/expired payload; provider never calls native cancellation through SBM. Test real MSL first priority and its exact small icon when MSL consumer is implemented.
- All runtime validation pending actual target build; V1 is a development candidate.
