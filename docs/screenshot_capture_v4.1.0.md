# Joint III — README & Workshop screenshot capture plan (v4.1.0)

Capture plan, not evidence of completed tests. New files follow DS §2: descriptive snake_case, language suffix _en / _zh, language before any sequence number. Localization cultures remain en-US / zh-Hans. Each repo's final destination is docs/screenshots/; capture raw PNGs outside ModSources under the native source identity first. OTC folder is ProjectileEffectOpacity, GitHub repository OpacityTransparencyController. Preserve historical screenshot names/files; do not overwrite or commit images during the pinned joint run.

Use real native screenshots, no AI-generated UI, no exposure/saturation/sharpness alteration, no stretched pixels. Prefer same 16:9 resolution/UI scale and camera for paired shots; retain original PNG dimensions, crop only if needed for readability at publication, keep raw. EN/ZH must be actual cultures, not duplicate files or manually translated overlays. Use identical equipment, Buffs, camera and comparable UI state for before/after comparisons. Avoid exposing chat/player names, IPs, file paths or private identifiers. Current Icon v2 assets may be captured during Joint III; candidate-visible v4.1.0 text or any asset changed before final publication must be recaptured if used in final public material. No synthetic v4.1.1 label. All screenshots are optional evidence until accepted; do not fake unavailable states.

## 1. Per-mod capture checklist

### MSL — MovementSpeedLimiter (12 PNGs)

| Done | Scene / observable content | English PNG | 简体中文 PNG | Intended use |
| --- | --- | --- | --- | --- |
| [ ] | Native local movement settings; six attributes and precise input; local mode | `screenshot_native_local_en.png` | `screenshot_native_local_zh.png` | README / Workshop |
| [ ] | Server Settings protection, control mode and shared adjustments | `screenshot_native_server_en.png` | `screenshot_native_server_zh.png` | README |
| [ ] | Global synchronization and overall scaling with representative numeric values | `screenshot_global_controls_en.png` | `screenshot_global_controls_zh.png` | README / Workshop |
| [ ] | Live statistics, movement/acceleration and ground metrics | `screenshot_statistics_ground_en.png` | `screenshot_statistics_ground_zh.png` | README / Workshop |
| [ ] | Live jump/wing/flight metrics with representative equipment | `screenshot_statistics_flight_en.png` | `screenshot_statistics_flight_zh.png` | README |
| [ ] | Native Status Buff hover with right-click shortcut and current summary | `screenshot_status_buff_en.png` | `screenshot_status_buff_zh.png` | README / Workshop |

### LMC — LiveModConfig (14 PNGs)

| Done | Scene / observable content | English PNG | 简体中文 PNG | Intended use |
| --- | --- | --- | --- | --- |
| [ ] | Inventory launcher below trash slot, hover or opened non-pausing window | `screenshot_launcher_en.png` | `screenshot_launcher_zh.png` | README / Workshop |
| [ ] | Native local settings and launcher/input/status sections | `screenshot_native_settings_en.png` | `screenshot_native_settings_zh.png` | README |
| [ ] | Live config with themed headers, precise input, +/- slider and supported scalar controls | `screenshot_scalar_editors_en.png` | `screenshot_scalar_editors_zh.png` | README / Workshop |
| [ ] | Filtered list and favorites/search with current matches | `screenshot_search_favorites_en.png` | `screenshot_search_favorites_zh.png` | README / Workshop |
| [ ] | Actual eligible-default restore confirmation, no pending unsafe edit | `screenshot_restore_defaults_en.png` | `screenshot_restore_defaults_zh.png` | README / Workshop |
| [ ] | Relaxed editor warning / risk corner; only verified controlled test, restore safe mode afterwards | `screenshot_safe_mode_warning_en.png` | `screenshot_safe_mode_warning_zh.png` | README |
| [ ] | Provider read-only statistics panel, typed state colors, not editable | `screenshot_read_only_panel_en.png` | `screenshot_read_only_panel_zh.png` | README / Workshop |

### OTC — ProjectileEffectOpacity (16 PNGs)

| Done | Scene / observable content | English PNG | 简体中文 PNG | Intended use |
| --- | --- | --- | --- | --- |
| [ ] | Native opacity controls, global values, 0..200 range | `screenshot_native_settings_en.png` | `screenshot_native_settings_zh.png` | README |
| [ ] | Representative busy late-game summons/effects at normal relative opacity; baseline scene | `screenshot_combat_default_en.png` | `screenshot_combat_default_zh.png` | README / Workshop comparison |
| [ ] | Same scene/equipment/camera with adjusted opacity; keep hostile effects visible | `screenshot_combat_controlled_en.png` | `screenshot_combat_controlled_zh.png` | README / Workshop comparison |
| [ ] | Independent armor/accessory/wings/footwear/weapon/mount appearance control; actual recognized draws | `screenshot_equipment_appearance_en.png` | `screenshot_equipment_appearance_zh.png` | README / Workshop |
| [ ] | Actually invisible local portrait, outline/pulse settings; minimap or overlay | `screenshot_map_invisible_en.png` | `screenshot_map_invisible_zh.png` | README / Workshop |
| [ ] | Visible portrait override, separate outline/color, actual map state | `screenshot_map_visible_en.png` | `screenshot_map_visible_zh.png` | README |
| [ ] | Manual classification and exclusions; loaded definitions only | `screenshot_classification_exclusions_en.png` | `screenshot_classification_exclusions_zh.png` | README |
| [ ] | Standalone opacity statistics, relative/final/absolute availability and requested/effective fields | `screenshot_statistics_en.png` | `screenshot_statistics_zh.png` | README / Workshop |

### SBM — SummonBuffManager (20 PNGs)

| Done | Scene / observable content | English PNG | 简体中文 PNG | Intended use |
| --- | --- | --- | --- | --- |
| [ ] | Native capacity page, reload-required controls and exact-capacity warning | `screenshot_buff_capacity_en.png` | `screenshot_buff_capacity_zh.png` | README |
| [ ] | Priority modes and DropFirst/DropLast/NativeOnly lists | `screenshot_minion_priority_en.png` | `screenshot_minion_priority_zh.png` | README / Workshop |
| [ ] | Grouped regular HUD with semantic icons, counters and representative active Buffs | `screenshot_hud_regular_en.png` | `screenshot_hud_regular_zh.png` | README / Workshop |
| [ ] | Grouped equipment-page HUD and native pass-through where relevant | `screenshot_hud_equipment_en.png` | `screenshot_hud_equipment_zh.png` | README / Workshop |
| [ ] | Right-click group management, member list, search and cancellation affordance | `screenshot_group_management_en.png` | `screenshot_group_management_zh.png` | README / Workshop |
| [ ] | Actual roster, fractional N/M or verified removal forecast and rule badges | `screenshot_summon_prediction_en.png` | `screenshot_summon_prediction_zh.png` | README / Workshop |
| [ ] | Custom group title, palette and rich text preview; actual members | `screenshot_custom_group_en.png` | `screenshot_custom_group_zh.png` | README |
| [ ] | HUD compatibility mode and live reviewed catalog hover/page; no fabricated entries | `screenshot_compatibility_catalog_en.png` | `screenshot_compatibility_catalog_zh.png` | README |
| [ ] | Standalone summon/Buff statistics with capacity/priority actual values | `screenshot_statistics_en.png` | `screenshot_statistics_zh.png` | README / Workshop |
| [ ] | Right-click external Panel-mode Status Buff via grouped HUD; read-only content | `screenshot_status_panel_en.png` | `screenshot_status_panel_zh.png` | README / Workshop |

### EVS — EquipmentVanitySwitch (18 PNGs)

| Done | Scene / observable content | English PNG | 简体中文 PNG | Intended use |
| --- | --- | --- | --- | --- |
| [ ] | Native local visibility switches and Status Display | `screenshot_native_local_en.png` | `screenshot_native_local_zh.png` | README |
| [ ] | Functional vanity switches, independent armor/accessory settings and protection | `screenshot_native_server_en.png` | `screenshot_native_server_zh.png` | README / Workshop |
| [ ] | Native armor vanity buttons, visible outfit baseline | `screenshot_armor_visibility_on_en.png` | `screenshot_armor_visibility_on_zh.png` | README / Workshop comparison |
| [ ] | Same character/loadout/camera after hiding selected vanity appearances | `screenshot_armor_visibility_off_en.png` | `screenshot_armor_visibility_off_zh.png` | README / Workshop comparison |
| [ ] | Native and supported Mod accessory vanity buttons and slot states | `screenshot_accessory_visibility_en.png` | `screenshot_accessory_visibility_zh.png` | README / Workshop |
| [ ] | Actual second set evaluation and separate set tooltip, source/callback evidence | `screenshot_vanity_set_tooltip_en.png` | `screenshot_vanity_set_tooltip_zh.png` | README / Workshop |
| [ ] | Native/Mod limit precision, wing/shoe permissions; no extra physical slots | `screenshot_accessory_limits_en.png` | `screenshot_accessory_limits_zh.png` | README |
| [ ] | Standalone equipment stats, requested vs completed/observed and distinct external-owner state | `screenshot_statistics_en.png` | `screenshot_statistics_zh.png` | README / Workshop |
| [ ] | Native Status Buff hover and right-click shortcut | `screenshot_status_buff_en.png` | `screenshot_status_buff_zh.png` | README |

## 2. Shared collection capture (optional, outside ModSources)

- [ ] screenshot_collection_status_buffs_en.png / screenshot_collection_status_buffs_zh.png — five mod integration, actual supported status order and SBM group HUD; no fake SBM status Buff if not provided.
- [ ] screenshot_collection_live_config_en.png / screenshot_collection_live_config_zh.png — LMC with five retained mod entries where eligible and a provider read-only panel.
- [ ] screenshot_collection_welcome_en.png / screenshot_collection_welcome_zh.png — genuine v4.1.0 entry messages for validation evidence only; recapture actual v4.1.1 if selected.
- [ ] screenshot_collection_equipment_hud_en.png / screenshot_collection_equipment_hud_zh.png — EVS/SBM coexistence, actual equipment page.

## 3. Curation

Core per-mod plan: 40 paired scenes, 80 PNGs. README can pair cultures and compare controlled scenes; Workshop select the clearest 4–8 images per mod from these same files, prioritizing hero gameplay, distinct features and one useful config/statistics shot. Do not require every screenshot to be uploaded twice. Optional collection 8 files, not a runtime gate. Negative/error/host-guest/diagnostic evidence stays external, named by scenario and culture, not public promotional art. No artwork regeneration here; Icon v2 is the current five-mod candidate. Final approval, actual version text and collection publication assets remain Joint IV.

## 4. Before publishing

- [ ] Review all filenames, duplicate hashes, readable UI, native culture, actual accepted behavior and final asset/version consistency.
- [ ] Keep original captures outside ModSources; copy only curated accepted images to the appropriate repository after joint evidence is finalized.
- [ ] Update README image references/alt text, Workshop gallery order and current final checker screenshot manifests in Joint IV. Historical names are retained until deliberate publication update; no premature change to published pages.
