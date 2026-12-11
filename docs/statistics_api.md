# SBM read-only statistics API (V1)

Optional client-side Mod.Call API. No compile-time LMC/MSL dependency. Call on the game thread; no live Player, projectile, arrays or mutable config references are returned.

- `Call("GetBuffStatisticsApiVersion")` returns integer 1.
- `Call("GetBuffStatisticsRowsV1")` returns a fresh string[][] with the LMC V1 schema: stable row ID, localized section, localized label, formatted value, localized tooltip. Empty array on dedicated server, main menu or absent/inactive local player.
- Original three rows: Buffs.Capacity (active registered native slots / Player.MaxBuffs), Summons.Slots (native player.slotsMinions / player.maxMinions, fractional slots retained), Summons.Count (native player.numMinions). These are native counters, not inferred per-summon caps; no sentry capacity or arbitrary mod-specific resource maximum is promised.
- LMC registration uses GetReadOnlyPanelApiVersion == 1 and RegisterReadOnlyPanel in PostSetupContent, visible from SBM config pages as permissions allow. Registration failure does not disable SBM. Unknown calls return null.

This V1 API is retained in the released series. Consumers must not assume localization, display format or the presence of a specific row in every context. No mutations or cancellation requests are exposed.

Additional V1 rows: Buffs.Requested, Buffs.Actual, Buffs.Mode. Requested and configured mode are configuration values; actual capacity is the loaded native value. Reload-required fields remain excluded from LMC editing. Existing row IDs are unchanged.

The independent status-Buff panel V1 uses the same five-column data shape, but is provider-owned, push-only and rendered through the existing SBM group management shell. See [Status Buff API](status_buff_api.md). Neither contract changes the other's version or returns live game objects.

## III-B.5a aliases
GetStatisticsApiVersion and GetStatisticsRowsV1 are exact aliases of the legacy GetBuffStatisticsApiVersion and GetBuffStatisticsRowsV1. Both return the same provider data and preserve existing IDs/order. No LMC registration change in this stage. See [public API standard](api_public_standard_v1.md) for machine-readable summon and HUD queries. III-B.5b subsequently added the standalone Statistics surface.

## III-B.5b - shared expanded display
15 rows total: the six legacy IDs retain relative order, Buffs.Free inserted in Buffs, Summons.Free/Utilization and six Priority rows appended. Consumers key by ID, never index. Effective authority/staff-hook/FIFO/capacity state, configured mode, existing mapped preview targets (up to two names, ascending ID, not victim order), reference/actual deficit; unknown is localized unavailable. No roster scans or forced prediction. Existing LMC registration uses legacy alias; standalone uses the exact same GetRows(). Local window is closed by default, ToggleBuffStatistics unbound, MSL-style 480x520 max, native scroll, 75% opacity (10-100%, +/-5), lock/reset/drag and local statistics-layout.json. Row tooltips retain complete values. Statistics HUD surface is now advertised; visible means recent committed draw with valid context. No cross-window docking or remote UI control. III-B.5c subsequently added unified print/diagnostics.
Window text fits with an ellipsis and full row tooltip; a too-small viewport suspends and can recover after resize. While the statistics window owns the pointer, SBM's committed group/member cancellation and management wheel/click/tooltip handling yield to it. This is local input isolation, not cross-mod docking or global input interception.

## III-B.5c
PrintBuffStatistics default unbound; /sbmhud stats prints the same 15 rows with [SBM] header, sections and label: value, and logs schema/MVID only on request. /sbmhud api runs a bounded local contract self-check after world update. Both requests coalesce and clear on world unload. Conditional coverage is explicit. No changes to LMC provider registration in III-B.5c.

Current full V1 row count is 15; see [Statistics V2](api_statistics_v2.md) for the additive typed display contract and [release notes](../RELEASE_NOTES.md) for historical acceptance and current package status.
