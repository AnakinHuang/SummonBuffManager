# Trusted HUD catalog / HUD 兼容白名单

Use `/sbmhud trusted [page]` to browse the current **93-entry** catalog, 12 per page. It includes [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735), [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072), [Thorium](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416) and [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368). The sections below record how the list grew; older counts remain historical. See the [compatibility guide](compatibility.md) and [HUD settings](../README.md) for current details.

Safe never switches to NativeFirst automatically. Default can switch only when the catalog is enabled and every relevant HUD hook it detects belongs to a listed mod. Experimental lets you try NativeFirst with other mods. Even with the catalog on, icons can overlap if another mod draws something SBM cannot detect.

用 `/sbmhud trusted [页码]` 查看当前 **93 项**白名单，每页 12 项。名单包含 [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735)、[Calamity（灾厄）](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)、[Thorium（瑟银）](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416) 和 [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368)。下方保留白名单历次扩展记录，旧数量均对应当时的版本。详见[兼容说明](compatibility.md)及[HUD 设置](../README.md)。安全模式不会自动切换到 NativeFirst。默认模式下，只有启用白名单且检测到的相关 HUD 扩展都在名单里，才可能自动切换。实验模式允许尝试名单外的模组。其他模组自行绘制的内容仍有可能挡住图标。

## First review / 首次核对 (2026-12-07)

The initial review covered three previously checked mods, Lights And Shadows and eight featured items visible on the Steam Workshop home page. The filtered Developer's Choice page was unavailable at the time. A featured listing alone does not establish HUD compatibility.

| Display name | Stable identity | Provenance |
| --- | --- | --- |
| Quality of Terraria | ImproveGame | Previously reviewed loaded assembly |
| High FPS Support | HighFPSSupport | Previously reviewed loaded assembly |
| Zenith Armor | ZenithArmor | Previously reviewed loaded assembly |
| Better Blending | 2816941454 | Steam featured snapshot |
| Better Zoom | 2562953970 | Steam featured snapshot |
| Cheat Sheet | 2563784437 | Steam featured snapshot |
| Fancy Lighting | 2822950837 | Steam featured snapshot |
| HP Awareness | 2564503881 | Steam featured snapshot |
| Liquid Slopes Patch | 3567964103 | Steam featured snapshot; description notes deprecated since Stable 2025.09 |
| Player Swap | 2806899404 | Steam featured snapshot |
| Wikithis | 2832487441 | Steam featured snapshot |
| Lights And Shadows | 2670628346 | Direct Workshop link |

Sources:
- https://steamcommunity.com/app/1281930/workshop/
- https://steamcommunity.com/app/1281930/workshop/?l=english&language=czech
- https://steamcommunity.com/workshop/browse/?appid=1281930&section=readytouseitems&requiredtags%5B%5D=Developer%27s+Choice (unavailable during audit)
- https://steamcommunity.com/sharedfiles/filedetails/?id=2670628346
- Each numeric ID above resolves via https://steamcommunity.com/sharedfiles/filedetails/?id=ID.

Runtime source of truth: NativeCompactPolicy.TrustedCatalog. The same string supplies TooltipArgs and exact catalog lookup. When the complete category inventory is obtained, update the catalog and pure tests/source provenance together. Never automatically trust new remote tags or infer internal names from display names. Local Workshop IDs are resolved from tML's reviewed WorkshopHelper.GetPublishIdLocal metadata API (internal reflection, fail closed); direct reviewed Mod names remain supported. Only audited outer target admission is widened, not arbitrary drawing callbacks. Verify on the target runtime; no blanket compatibility guarantee.

## Local inventory - 2026-12-07

Archive captured 11:05:25 +08:00, SHA256 129eba16f7a67735eebb2e4093ebd38380ffcb59e7b3b1e6197aced2a2ce8c27. Local cache/manifest/on-disk each 73; 65 enabled names; 244 local build records; 82 unique IDs. Exact current authenticated subscriptions are not established. Public Choice scan reported empty-or-dynamic-page, browser captures not provided, API tag count 0; all twenty candidate rows marked public-page-link-unverified. Already-admitted featured items retain prior provenance, not newly certified by this archive. No additional admission from these rows without confirmation or explicit approval. Full personal installed/enable list remains in the user's original ZIP, not committed publicly.

| Workshop ID | Public candidate title |
| --- | --- |
| 2562953970 | Better Zoom |
| 2563784437 | Cheat Sheet |
| 2563815443 | Dialogue Panel Rework |
| 2564503881 | HP Awareness |
| 2566083800 | Chat Source |
| 2615761271 | Example Mod |
| 2790924965 | Structure Helper |
| 2793782057 | Colored Damage Types |
| 2793971101 | Gravitation Don't Flip the Screen |
| 2806899404 | Player Swap |
| 2815010161 | Shared World Map |
| 2816941454 | Better Blending |
| 2817496179 | Atmospheric Torches |
| 2822950837 | Fancy Lighting |
| 2832487441 | Wikithis |
| 2877850919 | Smarter Cursor |
| 3046264015 | UltraSonic |
| 3119712528 | High FPS Support |
| 3148310222 | InfraSonic |
| 3567964103 | Liquid Slopes Patch |

## Catalog approval - 2026-12-07
I manually checked the Steam Developer's Choice page and the export, and explicitly approved all 82 deduplicated Workshop items following extended play testing. Supersedes the prior no-expansion decision. The source archive hash and original evidence statuses above remain historical; only 20 items are Choice candidates, the remainder are our team-approved, not claimed to be official Developer's Choice. The authoritative 82 ID lines and three original internal-name aliases are in NativeCompactPolicy.TrustedCatalog. Only exact loaded assembly-owned audited outer hooks may be admitted; no broader callback or transaction bypass. No private account information or raw inventory archive committed.
The expanded catalog is read through /sbmhud trusted [page] (12 entries per page, dynamic count and page bounds). Native and LMC tooltips point to that command rather than embedding an 82-line tooltip that cannot fit the viewport.

## HUD Ownership V2 candidate - 2026-12-08

Existing 82 Workshop IDs and reviewed aliases remain unchanged. Catalog elevation is based on actual hook assembly ownership and verified local metadata: an outer scope receives Experimental layout treatment only when all observed foreign outer hooks have catalog ownership (not merely when a catalog mod is loaded). Explicit Experimental admits additional verified Mod-owned outer hooks on the existing target only. Identified custom ModBuff drawing overrides use original native pass-through when Experimental or the actual provider is catalog-verified; those slots are excluded from grouping, and their observed geometry is reserved, not replayed. Uncertain custom hitboxes suspend SBM interaction; unreviewed GlobalBuff/inner detours and invalid callback or command membership still fail closed. No new catalog entries and no blanket claim that foreign draws are compatible. Pending target acceptance.

## Series equipment outer coexistence - 2026-12-08

The r2 actual installed EVS armor inventory manipulator is reviewed separately from the 82 Workshop IDs (EVS is currently a local development package with ID 0). With trusted catalog enabled, admit only loaded EVS-owned ArmorVanityHooks.EditInventory on the actual equipment outer IL method, not arbitrary EVS hooks, detours, Regular, inner Buff drawing, or unknown callbacks. Preserve incoming structural validation, transaction, native cancellation and independent mixed-owner elevation rules. Log trusted-series-outer and actual binary identity; catalog off restores the selected mode's normal admission rules. No general whitelist expansion.

R3 acceptance: actual 21:35:52.867 client log records trusted-series-outer, followed by active Equipment compact; the joint check passed. EVS is not yet a Workshop catalog row, but is trusted through this explicitly reviewed series-owned outer path. Add real publication ID when available; do not use synthetic IDs or grant a general exemption.

## A.1 compatibility consolidation - v4.1.1 candidate

82 existing Workshop IDs remain; add the unpublished sibling EVS as the 83rd catalog row with actual internal name EquipmentVanitySwitch (no invented Workshop ID). The same catalog supplies native/LMC hover and chat. Actual loaded assembly ownership remains required at admission call sites. Existing scoped EVS outer adapter remains. Safe mode no longer elevates its effective mode; existing catalog-owned outer compatibility and per-Buff native pass-through remain available when enabled. Default inherits former Experimental execution. Only an all-catalog observed foreign outer path selects NativeFirst automatically; mixed/unknown owners do not elevate. A.1 NativeFirst deliberately executes Default policy until A.2 introduces new behavior. No change to global/inner gates, native callback execution, layout transaction or right-click routing in A.1. This scoped agreement supersedes prior mode naming/default/elevation documentation; shared DS remains pinned until coordinated consolidation.

## A.2 native-first scope

NativeFirst is a compatibility attempt, not authorization of another Mod's native extensions. The catalog elevation test now includes actual hooks on the four already-inspected entry points plus GlobalBuff draw overrides, not just outer hooks. This extends A.1's all-catalog rule to the newly supported paths: a catalog GlobalBuff alone can elevate Default; a mixed or unresolved owner cannot inherit elevation. Safe never elevates. Explicit NativeFirst does not require catalog membership or foreign hook identity. Existing exact adapters and old Default admission remain for non-elevated scopes. The native base method fingerprints and exact IL call-site checks remain SBM's own v4.x attachment contract. No new global drawing hook and no claim of capturing arbitrary foreign SpriteBatch commands.

## Visual Review B - maintenance semantics

The catalog is a maintained compatibility directory, not a risk classification or blanket certification. Normal SBM row, green #7DDC9B label and first-line ［Continuously updated］ / ［持续更新］ heading; preserve existing editor and 1-4 hover/12 chat paging, default-on and actual mode-elevation rules. The mixed-risk mode selection remains separately warned. The unpublished EVS entry uses the real internal identity; after final joint approval, publish EVS first, replace the placeholder presentation with its verified Workshop ID while retaining stable internal identity matching, then recheck catalog/paging and publish SBM. No invented ID or early release.

## v4.1.1 first publication - EVS identity

I published EVS on [Steam Workshop 3854015368](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368). Replace only its existing catalog row with the published ID and retained exact internal alias `EquipmentVanitySwitch` (same `ID|Alias` syntax as existing reviewed entries). Total remains 83 rows, now 83 unique Workshop IDs. All ownership, admission, geometry, fallback and paging logic stays unchanged. Actual affected package and in-game catalog verification remain separate.

## v4.1.2 rich-text hotfix

After SBM first publication, I noticed a plain white EVS catalog name. The presentation-only known-alias table lacked the newly published EVS ID. Register `3854015368 -> EquipmentVanitySwitch` in TooltipCatalogPager so the local zero-ID build can use its installed native DisplayName, including original color tags. Actual ID matching, ambiguous/conflicting ID rejection, width fallback and all admission logic are unchanged. The same alias has been added to the optional LMC consumer before its v4.1.1 update. The our team confirmed the SBM fix and supplied [Workshop 3854022157](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157).

## v4.2.1 - Souls and Thorium / 魂灵与瑟银

Added Fargo's Souls Mod and Thorium Mod after local testing and community playtesting. The catalog now contains 85 unique Workshop IDs. Both EVS armor inventory hooks are recognized on the equipment page.

Fargo's Souls 和瑟银通过本地测试和玩家公测后加入白名单，共 85 个模组。装备页同时识别 EVS 的原盔甲栏和时装栏绘制入口。

## v4.3.0 - E.4-r1 catalog expansion / 白名单扩展

After maintainer verification and community playtesting, eight Workshop entries were added to the existing 85-entry catalog. The ten confirmed entries cover Fargo's Souls Mod and Thorium Mod (already listed), plus the eight additions below. The catalog now contains 93 unique Workshop IDs.

| Added entry | Workshop ID |
| --- | ---: |
| [Fargo's Enemy Modifiers](https://steamcommunity.com/sharedfiles/filedetails/?id=2567580488) | 2567580488 |
| [Fargo's Music Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2782337219) | 2782337219 |
| [Fargo's Soul Mod Extras](https://steamcommunity.com/sharedfiles/filedetails/?id=2906451681) | 2906451681 |
| [Spirit Classic](https://steamcommunity.com/sharedfiles/filedetails/?id=2982372319) | 2982372319 |
| [Calamity - Fargo's Souls DLC](https://steamcommunity.com/sharedfiles/filedetails/?id=3044249615) | 3044249615 |
| [瑟银&更多附属汉化补丁(繁体暂时停更)](https://steamcommunity.com/sharedfiles/filedetails/?id=3055383223) | 3055383223 |
| [Spirit Music Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=3449149200) | 3449149200 |
| [Spirit Reforged](https://steamcommunity.com/sharedfiles/filedetails/?id=3449158983) | 3449158983 |

Fargo's Souls and Thorium were already in the 85-entry catalog. No display-name-only entries were added. The list remains an exact Workshop-ID catalog used by SBM's existing reviewed HUD admission paths; it does not certify every feature of these mods or every AQoL combination.

经过开发者本人验证和社区玩家实机体验，在原有 85 项白名单中新增以上八个 Workshop 条目。此次确认的十项包括原本就在名单里的 Fargo's Souls Mod 和 Thorium Mod，以及下方新增的八项。白名单现有 93 个唯一 Workshop ID。

| 新增条目 | Workshop ID |
| --- | ---: |
| [Fargo's Enemy Modifiers](https://steamcommunity.com/sharedfiles/filedetails/?id=2567580488) | 2567580488 |
| [Fargo's Music Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=2782337219) | 2782337219 |
| [Fargo's Soul Mod Extras](https://steamcommunity.com/sharedfiles/filedetails/?id=2906451681) | 2906451681 |
| [Spirit Classic](https://steamcommunity.com/sharedfiles/filedetails/?id=2982372319) | 2982372319 |
| [Calamity - Fargo's Souls DLC](https://steamcommunity.com/sharedfiles/filedetails/?id=3044249615) | 3044249615 |
| [瑟银&更多附属汉化补丁(繁体暂时停更)](https://steamcommunity.com/sharedfiles/filedetails/?id=3055383223) | 3055383223 |
| [Spirit Music Mod](https://steamcommunity.com/sharedfiles/filedetails/?id=3449149200) | 3449149200 |
| [Spirit Reforged](https://steamcommunity.com/sharedfiles/filedetails/?id=3449158983) | 3449158983 |

Fargo's Souls 和 Thorium 原本就在 85 项名单里。本轮没有增加仅凭显示名称匹配的条目。白名单仍然只通过精确 Workshop ID 用于 SBM 已审查的 HUD 入口，不代表这些模组的所有功能或所有 AQoL 搭配都已获保证。
