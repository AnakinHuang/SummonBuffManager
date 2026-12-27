# Trusted HUD catalog / HUD 兼容白名单

Use `/sbmhud trusted [page]` to browse the current **119-entry HUD whitelist** (12 entries per page). It includes [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735), [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072), [Thorium](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416) and [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368). The sections below record how the list grew; older counts remain historical. See the [compatibility guide](compatibility.md) and [HUD settings](../README.md) for current details.

Safe mode never switches to SBM's layout automatically. Default mode only switches when the whitelist is on and every relevant HUD change SBM detects comes from a listed mod. Experimental mode lets you try SBM's layout with other mods manually. Some mods draw icons in ways SBM can't detect, so overlaps can still happen even with the whitelist on.

用 `/sbmhud trusted [页码]` 查看当前 **119 项 HUD 白名单**，每页 12 项。名单包含 [Fargo's Souls](https://steamcommunity.com/sharedfiles/filedetails/?id=2815540735)、[Calamity（灾厄）](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)、[Thorium（瑟银）](https://steamcommunity.com/sharedfiles/filedetails/?id=2909886416) 和 [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368)。下方保留历次扩展记录，旧数量均对应当时的版本。详见[兼容说明](compatibility.md)及[HUD 设置](../README.md)。安全模式不会自动切换到 SBM 的布局。默认模式只有在开启白名单、且 SBM 检测到的相关 HUD 改动都来自名单内的模组时，才会自动切换。实验性模式可以手动尝试其他模组。部分模组会用 SBM 无法识别的方式绘制图标，因此即使开启白名单，也可能出现重叠。

## After an upstream update / 上游更新后

- Match registered owners by Workshop ID first. A conflicting nonzero ID takes precedence over a local alias. Only copies without an ID can use a case-sensitive internal name. Display names, translated titles and partial matches never identify an owner.
- Validate the loaded assembly, hook kind, target and method when a specific HUD adjustment needs them. The equipment layout still requires the relevant pair of hooks and a valid frame. Keep version, MVID and method hashes in diagnostics. Never use a test build as a runtime requirement.
- 有工坊 ID 就先按 ID 判断。只有缺少 ID 的本地包才使用区分大小写的内部名，显示名和模糊匹配都不算。上游更新后，按实际绘制方法和画面布局检查。保留默认模式、安全模式、手动开关和原版回退。版本号、程序集标识和方法摘要留作排查。
- 名单只影响 HUD。联动 Buff 的分类另查实际来源、类型和原生标记，召唤物计数另查武器、弹幕和占栏。名单不会赋予取消 Buff 的权限。

## v5.2.0 / The Stars Above - Unofficial CN Ultra

The catalog has 119 unique Workshop IDs across 10 chat pages. Run `/sbmhud trusted 10` for the last page. Native settings and Live Mod Config use the same rows and resize the tooltip pages for the available space.

当前共 119 个工坊 ID，聊天列表分 10 页。输入 `/sbmhud trusted 10` 可查看最后一页。原生设置和 LMC 读取同一份名单，按显示空间分页。

[The Stars Above - Unofficial CN Ultra](https://steamcommunity.com/sharedfiles/filedetails/?id=3863511478) v1.0.0 is entry 119. SBM recognizes Workshop ID `3863511478` or the exact internal name `StarsAboveCNUltra`. The Stars Above stays listed separately under `2563862309`. Installing the client translation is optional.

[星海苍穹个人深度汉化](https://steamcommunity.com/sharedfiles/filedetails/?id=3863511478) v1.0.0 为第 119 项。工坊版和本地开发版共用一行，分别按工坊 ID `3863511478` 和内部名 `StarsAboveCNUltra` 识别。星海苍穹本体的工坊 ID 仍为 `2563862309`。汉化补丁为可选的客户端模组。

## v5.1.0 / 扩展兼容

[测试范围、组合限制与上机验收 / Test coverage, limitations and acceptance](validation_v5.1.0.md)

The table records the 24 additions and the builds reviewed. The versions record test coverage. A published ID takes precedence. For local copies with no Workshop ID, SBM recognizes the exact internal names listed in its local catalog. A match permits the existing HUD checks to proceed. It never enables a mod, cancels a buff or authorizes a summon replacement.

下表列出本次新增的 24 项和核对版本。版本列记录测试环境。已有工坊 ID 时优先使用，缺少工坊信息的本地副本按本地名单中的完整内部名匹配。名单只用于 HUD 检查，玩家的启用列表、Buff 取消权限和召唤替换规则保持原样。

| Mod / 模组 | Internal name / 内部名 | Version / 版本 | Workshop ID |
| --- | --- | --- | --- |
| Advanced World Generation | `AdvancedWorldGen` | 3.1.7.10 | [2562968836](https://steamcommunity.com/sharedfiles/filedetails/?id=2562968836) |
| Cheat Extensions for Hero's/Cheat Sheet | `CheatExtensions` | 0.1.7.6 | [2564381975](https://steamcommunity.com/sharedfiles/filedetails/?id=2564381975) |
| Fargo's Best of Both Worlds | `FargoSeeds` | 1.0.2 | [2802867430](https://steamcommunity.com/sharedfiles/filedetails/?id=2802867430) |
| Catalyst Mod | `CatalystMod` | 1.1.8 | [2838015851](https://steamcommunity.com/sharedfiles/filedetails/?id=2838015851) |
| Faster UI | `FasterUI` | 1.0.1 | [2890863160](https://steamcommunity.com/sharedfiles/filedetails/?id=2890863160) |
| Concise Mods List | `ConciseModList` | 1.4.3.3 | [3001692619](https://steamcommunity.com/sharedfiles/filedetails/?id=3001692619) |
| Block's Info Accessories | `BInfoAcc` | 1.2.2.17 | [3026604494](https://steamcommunity.com/sharedfiles/filedetails/?id=3026604494) |
| Lurrae's Core Mod | `TepigCore` | 1.0.2 | [3175563903](https://steamcommunity.com/sharedfiles/filedetails/?id=3175563903) |
| Terratweaks | `Terratweaks` | 1.6.6.5 | [3175569149](https://steamcommunity.com/sharedfiles/filedetails/?id=3175569149) |
| Luminance | `Luminance` | 1.0.14 | [3222493606](https://steamcommunity.com/sharedfiles/filedetails/?id=3222493606) |
| Mod Folder System | `ModFolder` | 0.7.3.2 | [3299699015](https://steamcommunity.com/sharedfiles/filedetails/?id=3299699015) |
| 环境瓶 | `fgpt` | 0.99 | [3349758108](https://steamcommunity.com/sharedfiles/filedetails/?id=3349758108) |
| Auto Reforge Plus | `AutoReforge` | 1.0.9 | [3443694510](https://steamcommunity.com/sharedfiles/filedetails/?id=3443694510) |
| WeaponOut Lite | `WeaponOutLite` | 2.0.2 | [3455924006](https://steamcommunity.com/sharedfiles/filedetails/?id=3455924006) |
| DAYBREAK | `Daybreak` | 2.4.1 | [3478363753](https://steamcommunity.com/sharedfiles/filedetails/?id=3478363753) |
| WeaponOutLite-个人汉化 | `WeaponOutLiteCN` | 1.2.1.1 | [3488801006](https://steamcommunity.com/sharedfiles/filedetails/?id=3488801006) |
| 角色创建预设CharCreationPreset | `CharCreationPreset` | 0.1.1.2 | [3493069544](https://steamcommunity.com/sharedfiles/filedetails/?id=3493069544) |
| ACCBag饰品包 | `AccBag` | 1.161 | [3631557282](https://steamcommunity.com/sharedfiles/filedetails/?id=3631557282) |
| Magic Storage - Mod List Tweaks | `MagicStorageModListTweaks` | 1.0.1 | [3732711988](https://steamcommunity.com/sharedfiles/filedetails/?id=3732711988) |
| Settings Overhaul | `SettingsOverhaul` | 1.1.0 | [3751487992](https://steamcommunity.com/sharedfiles/filedetails/?id=3751487992) |
| Magic Storage Enhanced | `MagicStorageEnhanced` | 1.0.0 | [3767720306](https://steamcommunity.com/sharedfiles/filedetails/?id=3767720306) |
| tOptimization | `tOptimization` | 0.41.1 | [3785078221](https://steamcommunity.com/sharedfiles/filedetails/?id=3785078221) |
| TerraPlayerBot | `TerraPlayerBot` | 1.0.11 | [3817076614](https://steamcommunity.com/sharedfiles/filedetails/?id=3817076614) |
| Hide Projectiles & Effects (Client-Side Lag Reducer) | `BossFocus` | 1.1.2 | [3858586480](https://steamcommunity.com/sharedfiles/filedetails/?id=3858586480) |

| Source / 来源 | Display group / 显示分组 | Buffs / 状态 |
| --- | --- | --- |
| Thorium 1.7.3.0 | Armor / 盔甲 | ValadiumSetBuff, DepthDiverAura, TemplarSetBuff |
| Thorium 1.7.3.0 | Accessories / 饰品 | AquaticAptitude, ProtectiveEnergy, TerrariumDefenderBuff |
| Fargo's Souls 2.0.0.9 | Accessories / 饰品 | KingSlimeMinionBuff |
| Fargo's Souls 2.0.0.9 | Summons / 召唤 | PrimeMinionBuff |

These display rules check native flags and exact types. The Prime Staff's primary projectile has zero template slots. SBM leaves unverified remaining capacity unknown. / 以上分类检查原生标记和完整类型。机械骷髅王主弹幕的模板占栏为 0，无法核实的剩余召唤容量仍显示未知。

## v5.0.2 / Project Zenith 天顶计划 (historical / 历史记录)

[Project Zenith](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) joins the 93 previous entries on page 8 of `/sbmhud trusted 8`. The same row covers Workshop ID `3860534726` and the local mod name `ProjectZenith`. That release contained 94 unique Workshop IDs. A matching display name alone has no effect.

[天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) 是第 94 项。在游戏中输入 `/sbmhud trusted 8` 即可查看。工坊 ID `3860534726` 与内部名 `ProjectZenith` 共用一项。仅显示名称相同的模组不会自动加入。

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
- [Open the current Workshop entries / 查看当前创意工坊条目](compatibility.md#hud-whitelist)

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

I checked eight more Workshop items myself, and community players tested them in game too. They join the 85 entries already on the list, bringing it to 93 unique Workshop IDs. Fargo's Souls and Thorium were already included.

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

Fargo's Souls and Thorium were already on the list. SBM matches entries by Workshop ID, not by display name. The whitelist only covers HUD changes SBM has checked; it doesn't mean every feature of these mods or every AQoL combination is supported.

这次我亲自核对了八个新增 Workshop 条目，也有社区玩家帮忙实机测试。加上原有的 85 项，白名单现在共有 93 个唯一 Workshop ID。Fargo 魂灵和瑟银原本就在名单里。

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

SBM 按 Workshop ID 识别名单项目，不会只凭显示名称判断。白名单只涉及 SBM 已检查过的 HUD 改动，不代表这些模组的所有功能或所有 AQoL 组合都受支持。
