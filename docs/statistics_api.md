# SBM read-only statistics API (candidate V1)

Optional client-side Mod.Call API. No compile-time LMC/MSL dependency. Call on the game thread; no live Player, projectile, arrays or mutable config references are returned.

- `Call("GetBuffStatisticsApiVersion")` returns integer 1.
- `Call("GetBuffStatisticsRowsV1")` returns a fresh string[][] with the LMC V1 schema: stable row ID, localized section, localized label, formatted value, localized tooltip. Empty array on dedicated server, main menu or absent/inactive local player.
- Current rows: Buffs.Capacity (active registered native slots / Player.MaxBuffs), Summons.Slots (native player.slotsMinions / player.maxMinions, fractional slots retained), Summons.Count (native player.numMinions). These are native counters, not inferred per-summon caps; no sentry capacity or arbitrary mod-specific resource maximum is promised.
- LMC registration uses GetReadOnlyPanelApiVersion == 1 and RegisterReadOnlyPanel in PostSetupContent, visible from SBM config pages as permissions allow. Registration failure does not disable SBM. Unknown calls return null.

This API is an experimental development candidate until runtime acceptance. Consumers must not assume localization, display format or the presence of a specific row in every context. No mutations or cancellation requests are exposed.

Additional V1 rows: Buffs.Requested, Buffs.Actual, Buffs.Mode. Requested and configured mode are configuration values; actual capacity is the loaded native value. Reload-required fields remain excluded from LMC editing. Existing row IDs are unchanged.

The independent status-Buff panel V1 uses the same five-column data shape, but is provider-owned, push-only and rendered through the existing SBM group management shell. See [Status Buff API](status_buff_api.md). Neither contract changes the other's version or returns live game objects.

## III-B.5a aliases
GetStatisticsApiVersion and GetStatisticsRowsV1 are exact aliases of the legacy GetBuffStatisticsApiVersion and GetBuffStatisticsRowsV1. Both return the same provider data and preserve existing IDs/order. No LMC registration change in this stage. See [public API standard](api_public_standard_v1.md) for machine-readable summon and HUD queries. The standalone Statistics surface is not advertised until III-B.5b is implemented.
