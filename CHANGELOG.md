# 📋 Changelog

## 5.2.2 - Steady Under Pressure

- Grouping on the inventory and equipment pages can recover independently after a temporary drawing conflict. Missing controller navigation points no longer disable equipment grouping.
- If the SBM Status Buff offers a retry, right-click once to retry that page. Your saved preference stays in place. Normal right-click still switches layouts.
- The minion group now respects the full-slot warning setting on hover. A prediction for a single minion no longer makes the whole group flash when slots are free.
- Buff timers and minion and sentry counts now use the same native font.

### 🇨🇳 中文更新日志

- 背包页和装备页分别处理绘制冲突，短暂冲突后可自行恢复。缺少手柄导航点时，装备页也能继续整理。
- SBM 状态 Buff 提示重试时，右键一次即可重试当前页，保留原有设置。平时右键仍可切换布局。
- 仆从合集的悬停提示遵循满栏预警设置。有空位时，单只仆从的移除预测不会让整组合集闪烁。
- 限时 Buff 倒计时、仆从和哨兵数量统一使用原生字体。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.2.1 - Buffs Across Updates

- SBM keeps recognizing supported local copies in the 119-entry HUD whitelist when their versions change. Workshop IDs take precedence over local aliases. Safe mode still respects your choice of layout.
- Equipment and Buff bar compatibility now follows the active drawing methods and layout. An update to Quality of Terraria, High FPS Support or Zenith Armor can keep working without a matching SBM update.
- Fargo's Souls and Thorium Buffs keep their groups when their types and flags match. Summon counts for Calamity and The Stars Above use the loaded projectiles and slot data, including Perdition Beacon and all nine Kifrosse tiers.

### 🇨🇳 中文更新日志

- HUD 白名单保留 119 项。已收录的本地副本更新后仍能识别，工坊 ID 优先于本地别名。安全模式仍保留原有布局。
- 装备页和 Buff 栏会检查当前绘制方法与实际布局。更好的体验、高帧率支持或 Zenith Armor 更新后，只要绘制方式仍然兼容，原有适配就会继续生效。
- 法狗魂灵和瑟银的 Buff 按实际类型和标记归组。灾厄和星海苍穹按当前弹幕与占栏关系计数，保留永劫信标的单座限制和九阶召唤物的识别。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.2.0 - Room for Sentries

- Choose which sentry to replace when placing another one or losing slots. Sentries have their own removal order, priority lists, exclusions and server permission. Newest first is the default.
- The combined icon shows minion slots, or sentry slots when only sentries are active. Hover to see both counts or split the collections to keep both visible. Your previous grouping choice carries over. Sentries need no extra buff slots.
- Check the predicted replacement before placing a sentry. Right-click its entry to dismiss one. The status panel and statistics now include sentry slots and predictions.
- Enlarged the slot counts below collection icons and added an outline. Fixed a flicker that made sentry predictions disappear briefly and shifted the tooltip.
- The Sentries collection uses the Hero of Etheria achievement icon by default. Shorter removal tips keep the prediction and its conditions together.
- Calamity's Perdition Beacon now appears only under sentries in both layouts. Its counter reads 1/0 while active because you can only place one at a time.
- The HUD whitelist now includes The Stars Above - Unofficial CN Ultra. Use /sbmhud trusted 10 to find it on the last page.

### 🇨🇳 中文更新日志

- 放置新哨兵或哨兵栏减少时，可以自己决定先撤下哪一座。哨兵有独立的移除顺序、优先名单、排除名单和服务端权限，默认后放先移。
- 召唤物合集优先显示仆从栏，只有哨兵时显示哨兵栏。悬停可查看两种栏位，拆分后各自常显。旧配置会沿用原来的分组选择，哨兵不额外占用 Buff 栏。
- 放置前可查看预计替换的哨兵，在合集里右键点击可撤下一座。状态面板和统计窗口也增加了哨兵栏位和移除预测。
- 放大合集图标下方的栏位数字并加上描边。修复哨兵移除预测间歇消失、悬浮提示来回跳动的问题。
- 哨兵合集默认使用原版「埃特尼亚的英雄」成就图标。精简仆从移除提示，避免句号单独换行。
- 灾厄的永劫信标在合并和拆分时都只显示在哨兵区。信标同时只能放置一座，已有信标时计数显示为 1/0。
- HUD 白名单新增「星海苍穹个人深度汉化」。输入 /sbmhud trusted 10 即可在第 10 页查看。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.1.0 - A Shared Buff Bar

- The HUD whitelist grows from 94 to 118 entries. The 24 additions include DAYBREAK, Luminance, Fargo's Best of Both Worlds and Hide Projectiles & Effects. Use /sbmhud trusted 10 to see the last page.
- Local copies of reviewed builds can match their Workshop entries even without Workshop metadata. Unknown builds keep the existing fallback.
- Three Thorium armor effects and three accessory effects now follow their equipment groups. Fargo's Prime Staff follows summons, while the Fallen King's medallion follows accessories. Slot costs and right-click rules stay the same.

### 🇨🇳 中文更新日志

- HUD 白名单从 94 项扩至 118 项，新增 DAYBREAK、Luminance、Fargo's Best of Both Worlds、Hide Projectiles & Effects 等 24 项。输入 /sbmhud trusted 10 可查看最后一页。
- 本地副本缺少工坊信息时，SBM 可按已核对的构建识别来源。未识别的版本沿用原有回退规则。
- 瑟银的三种套装状态和三种饰品状态分别归入盔甲组与饰品组。法狗的机械骷髅王召唤状态归入召唤组，史莱姆王勋章效果归入饰品组。召唤栏位消耗和右键取消规则保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.0.2 - Project Zenith on the Buff Bar

- Project Zenith joins the 94-entry HUD whitelist. Run /sbmhud trusted 8 to find it. Both local and Workshop copies are recognized.
- The five Zenith armor indicators now follow armor grouping. Splitting armor from accessories keeps them together. Grouping leaves your set bonuses and right-click rules intact.

### 🇨🇳 中文更新日志

- 天顶计划成为 HUD 白名单第 94 项，本地版和工坊版均可识别。输入 /sbmhud trusted 8 即可查看。
- 天顶套的五个状态图标现在跟随盔甲分组。将盔甲与饰品拆分后，五个图标仍归在一起。分组不改变套装效果和右键取消规则。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md) / [🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726)

## 5.0.1 - Buff Timers and Right-Click Hints

- Hover over a group or open it to see how long each timed buff has left.
- Hover over an individual buff for its remaining time and a right-click hint when you can cancel it. Turn off Show usage hints to hide the hint and keep the timer.

### 🇨🇳 中文更新日志

- 现在把鼠标移到合集上，或右键打开合集，就能看到限时 Buff 还剩多久。
- 悬停在单个 Buff 上也能看到剩余时间。可取消的 Buff 会提示右键取消。关掉「显示使用提示」后，倒计时照常显示。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

## 5.0.0 - Lighter Buff Groups and Smart Removal

- SBM uses less temporary memory when grouping buffs, especially when you have lots of separate icons.
- Smart removal now reuses its workspace while choosing which minions to dismiss. Your priorities and tie-break order stay the same.

### 🇨🇳 中文更新日志

- Buff 分组时会少占用一些临时内存，单独显示的图标越多，改善越明显。
- 需要腾出召唤栏位时，智能移除会减少重复分配。原有优先级和同级召唤物的移除顺序保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

## 4.3.1 - Minion Counts and HUD Tips

- The minion tooltip now explains both numbers. The first shows slots used. The second shows how many more you can summon without replacing any, taking each summon's limit into account.
- Shortened hints for removal previews and rule conflicts. Your minion priorities, Buff groups and slot limits work as before.

### 🇨🇳 中文更新日志

- 召唤计数的提示现在会分开说明两个数字。左边是已占用的召唤栏位，右边是按剩余栏位和自身上限计算、不替换已有召唤物还能召唤的数量。
- 精简了移除预测和规则冲突提示。召唤优先级、Buff 分组和栏位上限保持不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

## 4.3.0 - Status Buff & HUD Toggle

- Added SBM's own Status Buff. It's on by default. Right-click it to switch HUD grouping without opening Mod Configuration or installing LMC.
- You can still use the Status Buff when grouping is off. Hover over it to see whether grouping is on, how many Buff slots are occupied and how many summon slots are in use.
- Your HUD grouping choice saves automatically. Existing grouping, Buff capacity and minion-priority settings work as before. The expanded whitelist only adds more mods SBM can recognize when checking the Buff bar.
- I checked eight more Workshop items, and community players tested them in game too. The HUD whitelist now has 93 entries, up from 85: Fargo's Enemy Modifiers, Fargo's Music Mod, Fargo's Soul Mod Extras, Calamity - Fargo's Souls DLC, the Thorium & More Add-ons translation patch, Spirit Classic, Spirit Reforged and Spirit Music Mod. Fargo's Souls and Thorium were already on the list.
- Improved HUD cleanup and summon-slot checks. If a HUD hook can't be fully removed, SBM won't try to install it again. Invalid slot costs no longer count toward summon capacity, and summon ownership checks only count active Buffs. Rule-cache updates and actual capacity checks now use separate version checks. Minion priorities and Buff grouping are unchanged.

### 🇨🇳 中文更新日志

- 新增 SBM 自己的状态 Buff，默认开启。右键即可开关 HUD 整理，不用打开模组配置，也不需要安装 LMC。
- 关闭 HUD 整理后，状态 Buff 仍可使用。悬停即可查看整理开关、已占用的 Buff 栏位和召唤栏位。
- HUD 整理开关会自动保存。原有分组、容量和召唤物优先级保持不变。这次只扩展了 SBM 检查 Buff 栏兼容情况时使用的白名单。
- 这次新增的八项，我都亲自核对过，也有社区玩家实机测试。HUD 兼容白名单从 85 项增加到 93 项，新增 Fargo's Enemy Modifiers、Fargo's Music Mod、Fargo's Soul Mod Extras、Calamity - Fargo's Souls DLC、瑟银&更多附属汉化补丁(繁体暂时停更)、Spirit Classic、Spirit Reforged 和 Spirit Music Mod。Fargo's Souls 和 Thorium 原本就在名单里。
- 改进 HUD 清理和召唤统计。HUD 钩子未能完整卸载时，SBM 不会再次安装；无效的召唤栏位占用值不会计入容量判断，召唤物归属统计也只看仍在生效的 Buff。规则缓存和实际容量检查现在各自使用独立的版本判断。原有召唤物优先级和 Buff 分组不变。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

## 4.2.1 - Stable Maintenance Release

- Added Fargo's Souls and Thorium to the HUD compatibility whitelist after local testing and community playtesting. The list now contains 85 mods.
- The group for buffs from placed items now uses Terraria's Benched achievement icon.
- SBM now recognizes EVS's visibility buttons on regular armor slots.

### 🇨🇳 中文更新日志

- 经过本地和社区玩家测试，HUD 兼容白名单新增 Fargo's Souls 和瑟银，现有 85 个模组。
- 放置物 Buff 合集改用原版 Benched 成就图标。
- SBM 现在能识别 EVS 在盔甲栏新增的显示按钮。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

## 4.2.0 - Streamlined Buff and Summon Controls

- SBM now groups buffs on the Regular and Equipment pages by default. Turn off automatic organization to restore the usual layout.
- Choose from five ways to group regular buffs and three each for equipment and companions. You no longer need separate switches to split a group.
- Apply minion priority when you summon, when you lose slots, in both cases or never. All four dismissal rules and your priority lists are still available.
- Choose where rule badges and removal hints appear. Each has four options. The three custom collections and HUD compatibility modes are still available.
- Existing settings carry over where possible. English and Chinese labels and tooltips are clearer. Buff capacity, server permissions and cancellation rules are unchanged.

### 🇨🇳 中文更新日志

- 常规页和装备页默认自动整理 Buff 栏。关闭自动整理即可恢复原来的布局。
- 普通 Buff 有五种分组方式，装备和随从各有三种。想把一组拆开，不用再找单独的开关。
- 优先级可以只在新召唤时用、只在召唤栏减少时用、两种情况都用或关闭。四种移除方式和优先级名单都保留。
- 规则角标和移除提示可以分开设置，各有四种显示范围。三个自定义合集和 HUD 兼容模式仍然可用。
- 升级时会尽量沿用旧设置，中英文名称和提示也更清楚了。Buff 容量、服务端权限和取消 Buff 的规则不变。

## 4.1.3 - Documentation & Publication Alignment

> Package and in-game checks accepted on 2026-12-11. / 编译包及实机专项验收于 2026-12-11 完成。

- Refine bilingual README, in-game and Workshop descriptions; align feature summaries, usage guidance, compatibility warnings and series links.
- Clarify summon removal predictions, independent HUD grouping, matching loaded capacity and exact-capacity risks; move the v4.1.2 hotfix announcement out of the evergreen Workshop description.
- Add the original collection background to the README and organize shared artwork layers and fixed frame masters without changing image bytes. Preserve curated in-game screenshots.
- Align maintained API and release documentation, preserve historical evidence, and synchronize the shared Development Standard and publication checks.
- Preserve the accepted gameplay behavior, configuration defaults, public APIs, multiplayer scope and Icon v3 artwork.

### 🇨🇳 中文更新日志

- 完善双语 README、游戏内简介及创意工坊描述，统一功能摘要、使用说明、兼容性警告与系列链接。
- 明确召唤物移除预测、独立 HUD 分组、双端加载容量一致性及强制容量风险；将 v4.1.2 临时修复公告移出长期工坊描述。
- 在 README 中引用原始合集背景，规范共享美术图层及固定边框母版的命名与归档，不改变图片字节；保留精选实机截图。
- 统一现行 API 与发行文档，保留历史验收证据，同步共享开发规范及发行检查。
- 保留已验收的游戏行为、配置默认值、公共 API、联机安装范围及 Icon v3 正式美术。

## 4.1.2 - Trusted Catalog Rich Text Hotfix

- Fixed EVS trusted HUD catalog name rendering for local builds without Workshop metadata. Use the installed mod's native rich-text display name in SBM hover and chat; keep identity matching, pagination, and plain fallback unchanged.
- Icon v3 unchanged.

### 中文更新日志

- 修复本地构建缺少工坊元数据时 EVS 可信 HUD 目录名称显示为白色的问题。SBM 悬停目录和聊天命令复用已加载模组的原生富文本名称；保留身份匹配、分页及纯文本回退。
- Icon v3 保持不变。

## 4.1.1 - Series Consolidation (first public release)

- First public release: configurable 44-200 total Buff/Debuff capacity, default 99, native and exact load-time modes.
- Independent summon staff/capacity-drop policies, four removal modes, ordered rules, native exclusions and read-only roster/removal forecasts.
- Native Regular/Equipment HUD grouping, semantic/classic gem icons, three custom groups, management/search/native cancellation and three opacity controls.
- Safe, Default and Experimental compatibility, maintained catalog, observed ownership, scoped native pass-through and recovery.
- 15 read-only statistics, independent window, provider status registration with panel/native-action modes, optional LMC integration and additive V2 API.
- Native bilingual configuration, Icon v3, precise inputs, server protection and curated publication gallery.

### 🇨🇳 中文更新日志

- 首次公开发行：44-200 个 Buff/Debuff 总栏位，默认 99，原生及加载阶段强制模式。
- 独立法杖替换/召唤栏下降策略、四种移除模式、有序规则、原生排除、只读召唤物列表与预测。
- 原生常规/装备 HUD 合集、语义/经典宝石图标、三组自定义合集、管理/搜索/原生取消及三项不透明度。
- 安全、默认及实验性兼容、持续维护目录、实际归属观察、限定原生透传与恢复。
- 15 项只读统计、独立窗口、提供者状态注册及面板/原生动作模式、可选 LMC 联动及增量 V2 协议。
- 原生双语配置、Icon v3、精确输入、服务端保护及精选发行截图。

## Historical development / 历史开发记录

# Changelog

## 2.0.0 - Minion priority candidate (pending local validation)

- Owner-scoped FIFO and ordered DropFirst/DropLast/NativeOnly rules.
- Standard staff replacement and pre-projectile capacity reduction, separate switches; server permission and local preferences.
- Native protected/linked/stacked/unknown types remain native; full plan preflight and native Kill.
- HUD ordering specification; grouped HUD itself remains planned for 3.x. No public release.

## 2.0.0 - 召唤物优先级候选（待本地验收）

- 召唤时间 FIFO、优先移除、最后移除及仅原生处理名单。
- 两条独立移除路径，服务端权限与本地设置。
- 保护原生特殊类型，完整计划预检后调用原生 Kill。
- HUD 排序规范已确定，分组功能仍在 3.x 开发计划中。

## 1.0.0 - Capacity development milestone (user-validated capacity baseline)

- Native total buff/debuff capacity, 44-200; default 200, server-side and reload-required.
- Experimental exact load-time capacity option, disabled by default; fail explicitly on incompatible loader shape.
- Read-only `/bsmstatus` diagnostics; bilingual configuration and series palette.
- Summon ordering and grouped HUD intentionally deferred. Final target: v3.0.1 Stable.

## 1.0.0 - 容量开发里程碑（用户验收 20/20 通过）

- 原生状态栏总容量 44-200，默认 200，服务端配置，修改需重载。
- 实验性强制容量默认关闭；不支持的加载器签名明确报错。
- 双语配置、统一主题及 `/bsmstatus` 只读诊断。
- 召唤物排序和 HUD 分组后续独立开发；最终目标 v3.0.1 Stable。

## Post-acceptance planning / 验收后规划

- Public identity: Summon & Buff Manager 召唤与Buff管理器 (SBM); internal name and existing /bsmstatus command unchanged.
- Default-enabled grouped HUD planned; ordinary vanilla and mod buffs group by owner, optional summon/equipment/debuff groups, one shared Companions group with independent pet/light-pet/mount inclusion, optional owner-group inclusion for native banners. Other categories default individual.
- 中文名称采用召唤与Buff管理器；HUD 默认开启，原版及普通 Mod Buff 默认合并；宠物、照明宠物、坐骑独立纳入同一随从合集；旗帜保留原生合集，可选纳入来源分组；其他功能分类默认单独显示。
- No public release; no grouping or summon-order gameplay code in this planning change.
