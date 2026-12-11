<div align="center">

<img src="icon.png" width="80" alt="Summon & Buff Manager icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title_light.svg"><img src="docs/assets/summon_buff_manager/title_light.svg" width="662" alt="Summon &amp; Buff Manager 召唤与Buff管理器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/slogan_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/slogan_light.svg"><img src="docs/assets/summon_buff_manager/slogan_light.svg" alt="Your summons. Your buffs. Your control."></picture>

**你的召唤物，你的 Buff，由你掌控。**  
*Keep what matters, see what matters.*

![Source version](https://img.shields.io/badge/version-v4.2.0-F0A66E) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Summon & Buff Manager artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/SummonBuffManager/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots)

</div>

<a id="english"></a>

## 🌐 English

### 💡 Why we made this mod

In large Terraria modpacks, losing a carefully chosen summon when capacity drops, reaching the native Buff limit, or searching through a crowded HUD can interrupt the fun. SBM brings these problems together: choose summon priorities, manage capacity and organize native Buff information without replacing the underlying gameplay.

SBM combines summon policy, native Buff organization and optional cross-mod status presentation in one tool; grouping and gameplay capacity are separate choices.

### ✨ Features

- **Buff capacity:** 44-200 total Buff/Debuff slots, default 99, server-side and reload-required. Experimental exact capacity (default on) overrides the native aggregate at load time; turn it off to retain larger native requests.
- **Summon removal priority:** independent standard-staff replacement and capacity-drop handling; FILO (default), SM FILO, FIFO and SM FIFO, ordered Drop first/Drop last lists and excluded summons. Server permission and local preferences are independent.
- **Summon roster and prediction:** native fractional slot usage, verified roster information and potential removal targets, including member badges with spare slots and group badges at full/over capacity. Predictions are not guaranteed victims.
- **Buff collections:** ordinary vanilla/by-mod or cross-mod grouping; optional summon, armor/accessory, buff station, companions and Debuff groups. Three custom collections with editable names, rich text, RGB title colors, chosen Buff icons and members.
- **Native HUD integration:** default-on automatic Regular/Equipment layouts, native-style hover, searchable management, native member cancellation, semantic or classic gem icons, three opacity controls and configurable rule badges.
- **Compatibility:** Safe, Default and Experimental compatibility modes, a maintained trusted HUD Hook catalog and native fallback; optional [Quality of Terraria](https://github.com/487666123/ImproveGame) coexistence and recovery.
- **Statistics and integrations:** 15 read-only statistics, standalone movable window, native provider Status Buff cells and searchable read-only Status Panels; LMC native actions and optional LMC read-only statistics. Both-side, bilingual, no additional dependencies.

- **Flexible grouping:** Ordinary Buffs by source (default), vanilla only, mods only, all together or individual. Equipment groups are off by default, combined or armor/accessories separately; companions together (default), pets together with mounts separate, or individual.

### 🎮 Getting started

Start in Mod Configuration. SBM has four native pages:

| Page | Defaults and usage |
| --- | --- |
| Buff Capacity | 99 total, 44-200 step 1; exact capacity on (risk), reload required |
| Summon Policy (Server) | Priority allowed, server protection on |
| Summon Priority (Local) | Both situations; FILO; empty lists |
| Buff HUD Grouping | Automatic organization on, Default compatibility, trusted catalog on |

To group the actual HUD, enable native integration in addition to grouping. Ordinary Terraria, owning-Mod and companions grouping are on by default; cross-mod ordinary, summons, equipment, buff stations, Debuffs and custom groups are off. Companion splits and armor/accessory splits are optional. Native slot order is off; semantic order is default. Group icon / tooltip / individual icon opacity defaults to 75% / 75% / 100% (10-100%, step 1%). Semantic icons are default; classic large gems are optional.

Hover over a committed group to inspect members, right-click to open/close management, search or scroll, and right-click a removable member to request native cancellation. Custom groups 1 > 2 > 3 override ordinary exclusion/group rules when enabled; only active native Buff slots appear. Select a custom icon or use its default gem. Custom names support native color text; inline colors override the title palette for those spans. Disabled settings remain saved.

Summon removal ranks are Drop first -> unlisted -> Drop last, with the first listed occurrence winning and excluded summons taking precedence. Strict modes use spawn order within a rank; smart modes use bounded best-effort search to minimize excess freed slots, then victim count, then spawn-order ties. Drop last is not immunity.

Right-click a registered panel-mode Status Buff to open its provider's read-only panel; LMC's native-action status instead toggles its live config. SBM does not create or cancel provider status Buffs. For its own independent statistics, bind the toggle/print keys in Controls or use the commands below.

| Command | Purpose |
| --- | --- |
| `/bsmstatus` | Requested/actual capacity, active count and native array lengths |
| `/sbmhud` | Toggle grouping preview |
| `/sbmhud stats` | Print 15 statistics |
| `/sbmhud trusted [page]` | Browse maintained catalog (12 entries per chat page) |
| `/sbmhud native status` | Inspect actual native integration state |
| `/sbmhud stop` / `/sbmhud native retry` | Pause integration / request retry (automatic organization must be enabled) |

LMC can edit eligible local/server scalars under native authorization; reload-required capacity and complex definition lists stay in native settings.

### 🛠️ Stability & Compatibility

- **Use at your own risk - exact capacity:** default on; match client/server capacity, reload, and back up characters/worlds before lowering capacity or changing loader behavior. Unsupported exact loader signatures fail explicitly. Native mode preserves larger requests. Other mods' independent pruning (e.g. [Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots)) is not intercepted. No runtime array resize or SBM capacity-driven Buff deletion.
- **Removal scope:** only supported local-owner standard minions, with native eligibility and known identity. Linked, stacked, protected, unknown or excluded types retain native handling. No partial proactive plan if eligible slots cannot cover the deficit; native staff replacement follows SBM and [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions) owns that staff path when loaded. Capacity-drop handling is triggered by decreases, initial enable or config changes, not every spawn/death. No extra minion slots, AI or damage changes. Prediction can be unavailable or differ from actual native/Mod removal.
- **HUD mode:** Safe retains strict layout checks and never elevates. Default supports reviewed reflow, Mod-owned outer hooks and native pass-through; with catalog enabled, fully catalog-owned observed relevant extensions can elevate to NativeFirst. Mixed or unknown owners do not elevate. Experimental compatibility (NativeFirst) is opt-in and can attempt unreviewed foreign hooks/global draw extensions on the observed path. Custom geometry stays native, known occupied cells are reserved, invisible foreign drawing may overlap; SBM structural/membership/resource/input checks and fallback remain. The catalog is not blanket compatibility certification.
- **Native interaction:** grouping changes presentation, not native Buff flags, duration or effects. Group and status interactions require committed supported cells. Unsafe paths, certain interfaces, input conflicts and hidden cells retain native behavior; native cancellation rules still apply. [Quality of Terraria](https://github.com/487666123/ImproveGame) Hide and Regular/Equipment context changes use scoped recovery; not every third-party UI is supported.
- **Multiplayer:** install on both clients and server. Native server permission governs priority and both server pages; host protection defaults on. When off, active guests may request ordinary changes, not the protection itself. No new SBM gameplay network protocol or remote dedicated-server admin authentication.
- **Evidence:** statistics distinguish requested vs actual capacity, native counters, observations and predictions. Status Panels are provider-owned read-only data, not editable configuration. No guarantee of all-mod compatibility, deterministic victim selection or zero overhead.

<a id="simplified-chinese"></a>

## 🇨🇳 简体中文

**你的召唤物，你的 Buff，由你掌控。**  
*保留重要的，看清重要的。*

### 💡 开发初衷

在泰拉瑞亚大型整合包中，召唤栏下降时失去精心选择的召唤物、遇到原生 Buff 容量限制，或在拥挤的 HUD 中寻找状态，都可能打断游玩体验。SBM 将这些问题整合起来：选择召唤物优先级、管理容量及整理原生 Buff 信息，同时保留底层原生游戏机制。

SBM 将召唤策略、原生 Buff 组织及可选跨模组状态展示整合于同一工具；HUD 分组与游戏机制容量可独立选择。

### ✨ 主要功能

- **Buff 容量：** 44-200 个 Buff/Debuff 总栏位，默认 99，服务端设置，修改需重载。实验性强制容量默认开启，在加载时覆盖原生汇总值；关闭后保留更大的原生请求。
- **召唤物移除优先级：** 四种应用范围控制新召唤物替换和召唤栏减少；FILO（默认）、智能后召先移、FIFO、智能先召先移，支持有序优先移除/最后移除及排除召唤物。服务端许可与本地偏好独立。
- **召唤物列表与预测：** 原生小数栏位用量、经验证的召唤物列表及潜在移除目标；有空位时仍可显示成员预测角标，满栏或超栏时显示合集预测角标。预测不保证实际移除对象。
- **Buff 合集：** 原版及按所属模组或跨模组普通 Buff 合集；可选召唤、盔甲/饰品、增益站、随从及 Debuff 合集。三组自定义合集支持名称、富文本、RGB 标题色、自选 Buff 图标及成员。
- **原生 HUD 集成：** 默认自动整理常规/装备页面、原生风格悬停、可搜索管理、原生成员取消、语义或经典宝石图标、三项不透明度及规则角标。
- **兼容性：** 安全模式、默认模式及实验性兼容，持续维护可信 HUD Hook 白名单及原生回退；支持已审查的 [Quality of Terraria](https://github.com/487666123/ImproveGame) 共存及恢复路径。
- **统计与联动：** 15 项只读统计、独立可移动窗口、原生提供者状态 Buff 格及可搜索只读状态面板；LMC 原生动作及可选 LMC 只读统计。双端安装，中英双语，无额外前置依赖。

- **灵活分组：** 普通 Buff 按来源（默认）、仅原版、仅模组、全部合并或不分组；装备默认不分组，也可合并或盔甲与饰品分开；随从默认合并，也可宠物合并坐骑单独显示，或不分组。

### 🎮 使用方式

进入模组配置。SBM 提供四个原生页面：

| 页面 | 默认值与用途 |
| --- | --- |
| Buff 容量 | 总容量 99，44-200 步长 1；强制容量开启（风险），修改需重载 |
| 召唤物策略（服务端） | 允许优先级，服务端保护开启 |
| 召唤物优先级（本地） | 始终应用；FILO；空名单 |
| Buff HUD 分组 | 自动整理开启、默认兼容模式、可信白名单开启 |

需要在实际 HUD 分组时，除分组总开关外还需开启原生集成。原版、按所属模组及随从合集默认开启；跨模组普通、召唤、装备、增益站、Debuff 和自定义合集默认关闭。随从拆分及盔甲/饰品拆分可选。原生栏位顺序默认关闭，采用语义排序。合集图标 / 悬停提示 / 独立 Buff 图标不透明度默认 75% / 75% / 100%（10-100%，步长 1%）。默认语义图标，可选经典大宝石。

悬停已实际绘制的合集查看成员，右键打开/关闭管理窗口，搜索或滚动；右键可取消成员请求原生取消。启用的自定义合集按 1 > 2 > 3 优先，覆盖普通排除及分组规则，仅显示实际活跃原生 Buff。可选择图标或使用默认宝石。自定义名称支持原生富文本，内联颜色覆盖对应文字的标题色。关闭后保留设置。

移除优先顺序为优先移除 -> 未列出 -> 最后移除，同一类型首次出现优先，排除召唤物优先于名单。严格模式按同级召唤时间排序；智能模式采用有界尽力搜索，先尽量减少多释放栏位，再减少移除数量，最后按召唤顺序破同分。最后移除不等于免除回收。

右键已注册的面板模式状态 Buff 打开所属模组只读面板；LMC 的原生动作状态则切换其实时配置窗口。SBM 不创建或取消提供者状态 Buff。自身独立统计可在控制设置绑定切换/输出快捷键，也可使用以下命令。

| 命令 | 用途 |
| --- | --- |
| `/bsmstatus` | 请求/实际容量、活跃数量及原生数组长度 |
| `/sbmhud` | 切换分组预览 |
| `/sbmhud stats` | 输出 15 项统计 |
| `/sbmhud trusted [page]` | 浏览持续维护的白名单（聊天每页 12 项） |
| `/sbmhud native status` | 查看实际原生集成状态 |
| `/sbmhud stop` / `/sbmhud native retry` | 暂停集成 / 请求重试（需开启自动整理） |

LMC 可在原生授权下编辑符合条件的本地/服务端标量；需要重载的容量及复杂定义列表保留原生编辑。

### 🛠️ 稳定性与兼容性

- **风险自负 - 强制容量：** 默认开启；客户端与服务器容量需一致，修改后重载。降低容量或改变加载行为前备份角色和世界。不支持的精确加载器签名明确报错；原生模式保留较大请求。不接管 [Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots) 等模组的独立删除逻辑。不在运行中调整数组，也不因 SBM 容量功能主动删除 Buff。
- **移除范围：** 仅支持符合原生资格、身份已知的本地所有者标准召唤物；关联、堆叠、受保护、未知及排除类型保留原生处理。合格栏位不足时不主动执行不完整计划；SBM 之后仍执行原生法杖替换，加载 [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions) 时让其接管法杖路径。召唤栏下降处理由容量下降、初次启用或配置变化触发，而非每次生成/死亡。不会增加召唤栏或改变 AI、伤害。预测可能不可用或与实际原生/模组移除不同。
- **HUD 模式：** 安全模式严格验证布局，永不自动提升。默认模式支持经审查的重排、模组归属外层 Hook 及原生透传；启用白名单且实际观察到的相关扩展全部属于白名单时可提升为 NativeFirst，混合或未知归属不提升。实验性兼容（NativeFirst）主动尝试当前 HUD 路径未经预审的第三方 Hook/全局绘制扩展；特殊几何保留原生，避开已知占用格，不可观测的绘制可能重叠。SBM 结构、成员、资源与输入检查及回退仍保留。白名单不是普遍兼容保证。
- **原生交互：** 分组只改变展示，不改变原生 Buff 标记、持续时间或效果。合集和状态交互要求实际提交且受支持的栏位；不安全路径、特定界面、输入冲突及隐藏栏位保留原生行为，取消仍遵循原生规则。[Quality of Terraria](https://github.com/487666123/ImproveGame) 隐藏设置和常规/装备页面切换采用限定恢复路径，不保证所有第三方 UI。
- **联机：** 客户端及服务器均需安装。原生服务端权限控制优先级及两个服务端页面，房主保护默认开启；关闭后活跃访客可请求普通修改，不能修改保护本身。不新增 SBM 游戏机制网络协议或远程专用服务器管理员认证。
- **证据边界：** 统计区分请求/实际容量、原生计数、观察及预测；状态面板为提供者只读数据，不是可编辑配置。不保证兼容所有模组、确定移除目标或零开销。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> These real in-game captures retain the original Icon v2 appearance. Current approved artwork uses Icon v3; historical screenshots are preserved without retouching. / 真实实机截图保留拍摄时的 Icon v2 外观，现行正式美术采用 Icon v3；历史截图保留原样，不进行修饰。

Real captures from the accepted core with selected options enabled. Paired images illustrate the same feature, not necessarily identical settings or scenes; removal badges illustrate a prediction, not proof of actual removal. / 已验收核心在特定选项开启时的真实实机画面；双语组展示同类功能，不一定采用相同设置或场景；移除角标是预测，不是实际移除证据。

### Summon roster and removal prediction / 召唤物合集与移除预测

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_summon_prediction_en.png" width="420" alt="Summon roster and removal prediction"> | <img src="docs/screenshots/screenshot_summon_prediction_zh.png" width="420" alt="召唤物合集与移除预测"> |

### Native regular Buff HUD / 原生常规 Buff 合集 HUD

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_hud_regular_en.png" width="420" alt="Native regular Buff HUD"> | <img src="docs/screenshots/screenshot_hud_regular_zh.png" width="420" alt="原生常规 Buff 合集 HUD"> |

### Group membership and management / 合集成员与管理

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_group_management_en.png" width="420" alt="Group membership and management"> | <img src="docs/screenshots/screenshot_group_management_zh.png" width="420" alt="合集成员与管理"> |

### Cross-mod read-only Status Panel / 跨模组只读状态面板

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_status_panel_en.png" width="420" alt="Cross-mod read-only Status Panel"> | <img src="docs/screenshots/screenshot_status_panel_zh.png" width="420" alt="跨模组只读状态面板"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) - subscribe and enable on both sides / 双端订阅并启用。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases) - install a matching published `.tmod` in the Mods folder / 下载已发行的对应版本并放入 Mods 目录。
- 🛠️ Source / 源码：place `SummonBuffManager` under ModSources, keep native `tModLoader.targets`, then Workshop -> Develop Mods -> Build + Reload. / 将同名源码目录放入 ModSources，保留原生 targets 文件，构建并重载。
- Multiplayer / 联机：install matching versions on both sides and match loaded capacity / 双端安装匹配版本并保持加载容量一致。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Public API V1](docs/api_public_standard_v1.md) / [Statistics V2](docs/api_statistics_v2.md) / [Status Buff API](docs/status_buff_api.md) / [Statistics / 统计](docs/statistics_api.md) / [Trusted HUD catalog / 可信目录](docs/trusted_hud_catalog.md) / [Development plan / 开发计划](docs/development_plan.md) / [Joint acceptance / 联合验收](docs/joint_validation_contract.md) / [Screenshot index / 截图索引](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five independent quality-of-life mods. One consistent experience.*  
*五个独立的体验优化模组，一套统一的游玩体验。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

- <img src="docs/assets/movement_speed_limiter/icon_small.png" width="30" height="30" alt="MovementSpeedLimiter icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title_light.svg"><img src="docs/assets/movement_speed_limiter/title_light.svg" width="316" height="30" alt="Movement Speed Limiter 移动速度限制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter)
- <img src="docs/assets/live_mod_config/icon_small.png" width="30" height="30" alt="LiveModConfig icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title_light.svg"><img src="docs/assets/live_mod_config/title_light.svg" width="243" height="30" alt="Live Mod Config 模组实时配置器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [💻 GitHub](https://github.com/AnakinHuang/LiveModConfig)
- <img src="docs/assets/opacity_transparency_controller/icon_small.png" width="30" height="30" alt="OpacityTransparencyController icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title_light.svg"><img src="docs/assets/opacity_transparency_controller/title_light.svg" width="376" height="30" alt="Opacity &amp; Transparency Controller 透明度控制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController)
- <img src="docs/assets/equipment_vanity_switch/icon_small.png" width="30" height="30" alt="EquipmentVanitySwitch icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title_light.svg"><img src="docs/assets/equipment_vanity_switch/title_light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) / [💻 GitHub](https://github.com/AnakinHuang/EquipmentVanitySwitch)

All five mods are independently usable; integrations are optional. / 五个模组均可独立使用，联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/SummonBuffManager/issues). Thanks to the tModLoader community and the authors of [[Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots)](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots), [[FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions)](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions), [Enhanced Buff Display](https://steamcommunity.com/sharedfiles/filedetails/?id=2863092349), [Quality of Terraria](https://github.com/487666123/ImproveGame) and other reviewed mods for inspiration and compatibility research. SBM is independently implemented; no third-party mod source or game artwork is bundled. / 感谢 tModLoader 社区及上述模组作者带来的启发与兼容性研究参考。SBM 独立实现，不打包第三方模组源码或游戏美术资源。See [references](docs/references.md) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) / 详见参考来源及第三方声明。

## 📜 License / 开源协议

[MIT License](LICENSE) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md).

---

<div align="center">

**Made for players who want to keep their summons and Buffs under control.**

献给每一位希望自由管理泰拉瑞亚召唤物与 Buff 的玩家。

</div>
