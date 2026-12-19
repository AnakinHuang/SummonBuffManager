<div align="center">

<img src="icon.png" width="80" alt="Summon & Buff Manager icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title/light.svg"><img src="docs/assets/summon_buff_manager/title/light.svg" width="662" alt="Summon &amp; Buff Manager 召唤与Buff管理器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/slogan/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/slogan/light.svg"><img src="docs/assets/summon_buff_manager/slogan/light.svg" alt="Your summons. Your buffs. Your control."></picture>

**你的召唤物，你的 Buff，由你掌控。**  
*Keep what matters, see what matters.*

![Source version](https://img.shields.io/badge/version-v5.0.1-F0A66E) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![Code: MIT](https://img.shields.io/badge/Code-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Summon & Buff Manager artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/SummonBuffManager/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [Screenshots / 游戏截图](#screenshots) / [🧩 Compatibility / 模组兼容](docs/compatibility.md) / [🎨 Artwork / 美术设计](docs/artwork.md)

</div>

<a id="english"></a>

## 🌐 English

### 💡 Why I made this mod

I'd summon one more minion and lose the one I wanted to keep. In a boss fight, I also wanted a quicker way to find a buff among all those icons. SBM lets you set a dismissal order and group the buffs on your screen.

You can change the total number of buff and debuff slots separately. Moving icons into groups won't free up slots or change how long buffs last.

### ✨ Features

- **Buff capacity** - Choose 44-200 slots for buffs and debuffs combined. The server default is 99. Reload after changing it. Experimental exact capacity is on by default and forces the limit you set. Turn it off to let other mods request a higher limit.
- **Minion priority** - Choose what happens when you use a summon staff or lose minion slots. Pick FILO (default), Smart FILO, FIFO or Smart FIFO. Order the Drop first and Drop last lists or exclude minions. The server controls whether local priority rules are allowed.
- **Minion roster** - See how many slots each minion uses, including fractional costs. When you have free slots, individual badges can show which minions might go next. At or above the limit, the badge appears on the group. The preview is an estimate.
- **Buff collections** - Group regular buffs by source or across mods. You can also group summons, armor and accessories, buff stations, companions and debuffs. Give each of three custom groups a name, colored text, an RGB title color, an icon and members.
- **Buff bar** - Automatic grouping starts on for Regular and Equipment pages. Hover over a group to see the timers. Right-click it to search for a buff or cancel one. Choose icons, adjust three opacity settings and select which rule badges appear.
- **HUD compatibility** - Choose Safe, Default or Experimental. SBM checks a maintained list of mods that change the Buff bar and keeps the game's layout when it can't safely use its own. The HUD whitelist now has 93 entries. I checked eight new Workshop items, and community players tested them in game too: Fargo's Enemy Modifiers, Fargo's Music Mod, Fargo's Soul Mod Extras, Calamity - Fargo's Souls DLC, the Thorium & More Add-ons translation patch, Spirit Classic, Spirit Reforged and Spirit Music Mod. Fargo's Souls and Thorium were already on the list. The list only covers SBM's own Buff bar; see the [compatibility guide](docs/compatibility.md) for details. SBM also supports some [Quality of Terraria](https://github.com/487666123/ImproveGame) HUD options.
- **SBM Status Buff** - On by default. Right-click to switch between the native Buff bar and HUD grouping, even without LMC. Hover to see the HUD setting and Buff and summon slots.
- **Stats and integrations** - View 15 stats in a movable window. Right-click supported Status Buffs from other mods to open searchable, read-only panels. LMC can also show SBM's stats; right-click LMC's own Status Buff to open its editor. Install SBM on the server and every client. English and Simplified Chinese are supported. No other mods required.

- **Grouping options** - Group regular buffs by source (default), group only vanilla or only modded buffs, combine them all or show each one individually. Equipment buffs start ungrouped. Combine them or split armor from accessories. Companions start together. You can separate mounts from pets or show each one individually.

### 🎮 Getting started

Open Mod Configuration. SBM has four pages.

| Page | Defaults and usage |
| --- | --- |
| Buff Capacity | 99 total, 44-200 step 1; exact capacity on (risk), reload required |
| Summon Policy (Server) | Priority allowed, server protection on |
| Summon Priority (Local) | Both situations; FILO; empty lists |
| Buff HUD Grouping | Automatic organization on, Default compatibility, HUD whitelist on |

Leave automatic organization on to see groups on your buff bar. Vanilla buffs, buffs grouped by mod and companions start grouped. Cross-mod groups, summons, equipment, buff stations, debuffs and custom collections start off. You can split companions and equipment into smaller groups. The default order and icons follow buff categories. Slot order and classic gems are optional. Group icons, tooltips and individual icons start at 75%, 75% and 100% opacity. Each ranges from 10% to 100% in 1% steps.

Hover over a group to see what's active. Right-click to open or close its management window. Search or scroll, then right-click a removable buff to cancel it. Custom groups override regular grouping and exclusion rules, with group 1 first, then 2, then 3. Only active buffs appear. Choose an icon or keep the default gem. Color tags in names override the title color for that text. Turning a group off preserves its settings.

SBM checks Drop first, then unlisted minions, then Drop last. Exclusions take priority. If a minion appears twice, the first entry wins. Within a group, FILO dismisses newer minions first and FIFO dismisses older ones first. Smart modes compare a limited number of options to free as few extra slots as possible, then remove as few minions as possible. Spawn order breaks ties. Even a minion in Drop last may have to go.

Right-click a supported Status Buff to open the mod's read-only panel. LMC's buff toggles its editor instead. Right-click SBM's own Status Buff to toggle and save the HUD setting. Each mod manages its own Status Buff. Bind SBM's stats shortcuts in Controls or use the commands below.

| Command | Purpose |
| --- | --- |
| `/bsmstatus` | Requested/actual capacity, active count and native array lengths |
| `/sbmhud` | Toggle grouping preview |
| `/sbmhud stats` | Print 15 statistics |
| `/sbmhud trusted [page]` | Browse maintained catalog (12 entries per chat page) |
| `/sbmhud native status` | Inspect actual native integration state |
| `/sbmhud stop` / `/sbmhud native retry` | Pause integration / request retry (automatic organization must be enabled) |

LMC can change supported local and server settings when permitted. Use the original config menu for capacity changes that require a reload and for complex lists.

### 🛠️ Stability & Compatibility

- **Capacity warning** - Back up characters and worlds before lowering the limit or changing how it loads. Exact capacity starts on. If your tModLoader build doesn't support exact capacity, SBM reports an error and stops loading. Reload after changes and check that the active capacity matches on the server and clients. Turn exact capacity off to let other mods request a higher limit. Other mods such as [Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots) can still remove buffs. SBM doesn't resize the game's Buff storage while you play or remove Buffs to force the limit.
- **Which minions can be replaced** - SBM can prioritize only your own standard minions that the game allows it to identify and replace. Linked, stacked, protected, unknown and excluded summons keep their usual behavior. If eligible minions can't free enough slots, SBM skips the partial replacement. Terraria's staff replacement still runs afterward. If installed, [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions) handles staff replacement. SBM checks for slot shortages when your available summon slots drop, when you turn the feature on or when you change its settings. It adds no minion slots and leaves AI and damage alone. Predictions may be missing or differ from the result.
- **HUD modes** - Safe mode never switches to SBM's layout automatically. Default mode can switch only when the HUD whitelist is on and every relevant change SBM detects comes from a listed mod. If it detects an unlisted mod or can't identify the source, it keeps the game's layout. Experimental mode lets you try SBM's layout with other mods manually. SBM checks available space and keeps custom layouts where possible, but some mods draw icons in ways it can't detect. Those icons may still overlap.
- **Buff interactions** - Grouping doesn't change which Buffs are active, how long they last or what they do. You can only interact with icons that are visible and supported, and the game still decides which Buffs can be canceled. Hidden slots, input conflicts and unsupported screens keep their normal behavior. SBM also supports some of [Quality of Terraria](https://github.com/487666123/ImproveGame)'s Hide option and switching between the Regular and Equipment pages. Other layouts may behave differently.
- **Multiplayer** - Install matching versions on clients and server. The server controls priority and both server settings pages. Host protection starts on. If disabled, connected guests can request ordinary changes but can't change protection itself. SBM adds no gameplay protocol or remote admin login for dedicated servers.
- **Reading the stats** - Check the requested and active limits separately. Counts show what the game reports. Removal badges are estimates. Status Panels show read-only data from each mod. Compatibility and performance depend on your setup.

<a id="simplified-chinese"></a>

## 🇨🇳 简体中文

**你的召唤物，你的 Buff，由你掌控。**  
*保留重要的，看清重要的。*

### 💡 开发初衷

新召了一只，偏偏把最想留的那只挤掉了。打 Boss 时想看药水还剩多久，又得在好几排 Buff 里找图标。我做 SBM 是想自己定先换掉哪只召唤物，顺手也把 Buff 栏理一理。

Buff 和 Debuff 的总容量可以单独调。把图标归到一组只会腾出屏幕上的位置，不会空出实际栏位，也不改变 Buff 的持续时间。

### ✨ 主要功能

- **Buff 容量** - Buff 和 Debuff 合计 44-200 格，服务端默认设为 99 格，修改后要重载。实验性的强制容量默认开启，会强制使用你设置的上限。关闭后，其他模组仍可要求更大的容量。
- **召唤物优先级** - 可以选新召唤时、召唤栏减少时、两种情况都用或关闭。支持后召先移（FILO，默认）、智能后召先移、先召先移（FIFO）和智能先召先移。优先移除和最后移除名单都能排序，还能单独排除。服务端决定是否允许使用本地优先级规则。
- **召唤物列表** - 每只占几格都能看到，小数也会显示。有空位时，单只召唤物旁可以显示预测角标。满栏或超出上限时，合集图标上会显示预测。实际被移除的召唤物可能不同。
- **Buff 合集** - 普通 Buff 可以按来源分组，也可以跨模组合并。召唤物、盔甲与饰品、增益站、随从和 Debuff 都可以单独分组。另有三个自定义合集，可以改名称、富文本、RGB 标题颜色、图标和成员。
- **Buff 栏** - 常规页和装备页默认自动整理。悬停查看组内 Buff 的剩余时间，右键打开合集就能搜索或取消单个 Buff。图标样式、三项不透明度和规则角标都能调整。
- **HUD 兼容性** - 可选安全、默认和实验性三种模式。SBM 会检查 HUD 白名单；不适合使用自己的布局时，就保留游戏原来的 Buff 栏。白名单现有 93 项。这次新增的八项我都亲自核对过，也有社区玩家实机测试：Fargo's Enemy Modifiers、Fargo's Music Mod、Fargo's Soul Mod Extras、Calamity - Fargo's Souls DLC、瑟银&更多附属汉化补丁(繁体暂时停更)、Spirit Classic、Spirit Reforged 和 Spirit Music Mod。Fargo's Souls 和 Thorium 原本就在名单里。白名单只用于 SBM 自己的 Buff 栏，不代表名单中模组的所有功能都已适配。具体名单见[兼容说明](docs/compatibility.md)。SBM 也支持 [Quality of Terraria](https://github.com/487666123/ImproveGame) 的部分界面操作。
- **SBM 状态 Buff** - 默认开启，右键在原生 Buff 栏与 HUD 整理模式之间切换，无需 LMC。悬停查看 HUD 开关、Buff 栏位和召唤栏位。
- **统计与联动** - 独立窗口可以移动，提供 15 项统计。右键其他模组支持联动的状态 Buff，可以打开可搜索的只读面板。也能在 LMC 查看 SBM 的统计；右键 LMC 自己的状态 Buff 仍会打开实时配置。联机双方都要装 SBM，支持中英双语，无需其他前置模组。

- **分组方式** - 普通 Buff 默认按来源分组，也可以只分原版、只分模组、全部合并或不分组。装备默认不分组，可以合并，也能把盔甲和饰品分开。随从默认合并，可以让坐骑单独显示，也可以都不分组。

### 🎮 使用方式

打开模组配置，SBM 有四个设置页。

| 页面 | 默认值与用途 |
| --- | --- |
| Buff 栏容量 | 总容量 99，44-200 步长 1；强制容量开启（风险），修改需重载 |
| 召唤物策略（服务端） | 允许优先级，服务端保护开启 |
| 召唤物优先级（本地） | 始终应用；FILO；空名单 |
| Buff HUD 分组 | 自动整理开启、默认兼容模式、HUD 白名单开启 |

开启自动整理后，就能在 Buff 栏看到分组。默认会把原版 Buff、各模组的普通 Buff 和随从分别归组。跨模组合并、召唤物、装备、增益站、Debuff 和自定义合集默认关闭。随从和装备还可以细分。默认按类别排序并显示对应图标，也能换成栏位顺序和经典大宝石。合集图标、悬停提示、单个图标的不透明度依次为 75%、75%、100%，可在 10-100% 之间调整，每次调 1%。

鼠标移到合集上查看当前成员。右键合集开关管理窗口，搜索或滚动找到目标，右键允许取消的 Buff 就能取消。自定义合集优先于普通分组和排除规则，按 1、2、3 的顺序匹配。只显示生效中的 Buff。图标可以自己选，也可以保留默认宝石。名称中单独标色的文字优先使用指定颜色。关闭合集会保留设置。

先看排除名单，再按「优先移除 -> 未列出 -> 最后移除」处理。同一种召唤物出现多次时，以第一次出现的位置为准。同一档里，FILO 先换掉新召的，FIFO 先换掉最早召的。智能模式会比较有限数量的方案，先尽量少浪费栏位，再尽量少移除召唤物。两项都相同时，再看召唤顺序。放进「最后移除」也可能被换掉。

右键支持联动的状态 Buff 可以打开对应模组的只读面板。LMC 的状态 Buff 仍然开关实时配置。右键 SBM 自己的状态 Buff 可以开关 HUD 整理，自动保存。状态 Buff 由各模组自行管理。想看 SBM 自己的统计，可以在控制设置里绑定切换和输出快捷键，也可以用下面的命令。

| 命令 | 用途 |
| --- | --- |
| `/bsmstatus` | 查看设置上限、实际容量、生效数量和游戏分配的数组长度 |
| `/sbmhud` | 切换分组预览 |
| `/sbmhud stats` | 输出 15 项统计 |
| `/sbmhud trusted [page]` | 浏览持续维护的白名单（聊天每页 12 项） |
| `/sbmhud native status` | 查看 SBM 能否接管当前 Buff 栏 |
| `/sbmhud stop` / `/sbmhud native retry` | 暂停集成 / 请求重试（需开启自动整理） |

权限允许时，可用 LMC 修改支持实时调整的本地和服务端设置。容量需要重载，和复杂列表一样，请在原配置页里改。

### 🛠️ 稳定性与兼容性

- **容量风险** - 调低容量或修改加载方式前请先备份角色和世界。强制容量默认开启。如果当前 tModLoader 版本不支持，SBM 会报错并停止加载。修改后请重载，确认服务端和客户端实际容量一致。关闭强制容量后，其他模组仍可要求更大的容量。[Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots) 等模组仍可能自行移除 Buff。SBM 不会在游戏过程中调整游戏分配的 Buff 栏位，也不会为了达到上限而主动删除 Buff。
- **哪些召唤物可以被替换** - 只处理你自己的、能识别且允许替换的普通召唤物。关联、堆叠、受保护、无法识别和已排除的召唤物仍按原规则处理。如果全部符合条件的召唤物都腾不出足够的栏位，SBM 就不会只换掉一部分。之后游戏仍会执行召唤杖的替换规则。装了 [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions) 时由它处理召唤杖替换。可用召唤栏位减少、首次开启功能或修改设置时，SBM 会检查召唤栏是否超出上限。SBM 不增加召唤栏，不改 AI 和伤害。预测可能缺失，也可能与实际结果不同。
- **HUD 模式** - 安全模式不会自动切换到 SBM 的布局。默认模式只有在开启白名单、且 SBM 检测到的相关 HUD 改动都来自名单内的模组时，才会自动切换。检测到名单外或无法确认来源的模组时，会继续使用游戏原来的布局。实验性模式可以手动尝试其他模组。SBM 会尽量避开已占用的位置并保留自定义布局，但有些模组会用 SBM 无法识别的方式绘制图标，因此仍可能出现重叠。
- **Buff 操作** - 分组不会改变 Buff 的生效状态、持续时间和效果。只有当前显示且受支持的图标可以交互，能否取消仍由游戏决定。栏位隐藏、输入冲突或界面不支持时，游戏照常处理。SBM 也支持 [Quality of Terraria](https://github.com/487666123/ImproveGame) 的隐藏选项，以及常规页和装备页切换时的部分恢复处理。其他界面的表现可能不同。
- **联机** - 服务端和所有玩家都要装相同版本。优先级和两个服务端设置页由服务端控制。房主保护默认开启，关闭后其他在线玩家也能申请修改普通设置，但不能改保护开关。SBM 不另加玩法通信协议，也不提供专用服务器的远程管理员登录功能。
- **怎么看统计** - 设置的容量和实际生效的容量分别显示。计数来自游戏，移除角标是预测。状态面板只显示对应模组提供的数据。兼容性和性能取决于实际安装的模组。

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> Screenshots span several versions. Some icons and setting names have changed. New screenshots have only been cropped. / 截图来自不同版本，部分旧图中的图标和设置名称与当前版本有出入。新增截图只做了裁切。

Removal badges show which minions might go next. / 移除角标提示接下来可能被换掉的召唤物。

### Summon roster and removal prediction / 召唤物合集与移除预测

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_summon_prediction_v420_en.png" width="420" alt="Summon roster and removal prediction"> | <img src="docs/screenshots/screenshot_summon_prediction_v420_zh.png" width="420" alt="召唤物合集与移除预测"> |

### Buff group hover / Buff 合集悬停查看

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_hud_regular_en.png" width="420" alt="Buff group hover"> | <img src="docs/screenshots/screenshot_hud_regular_zh.png" width="420" alt="Buff 合集悬停查看"> |

### Group membership and management / 合集成员与搜索管理

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_group_management_en.png" width="420" alt="Group membership and management"> | <img src="docs/screenshots/screenshot_group_management_zh.png" width="420" alt="合集成员与搜索管理"> |

### Cross-mod read-only Status Panel / 跨模组状态面板

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_status_panel_en.png" width="420" alt="Cross-mod read-only Status Panel"> | <img src="docs/screenshots/screenshot_status_panel_zh.png" width="420" alt="跨模组状态面板"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) - Subscribe, then enable the mod in tModLoader. / 订阅后，在 tModLoader 中启用模组。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases) - Download the matching `.tmod` file and put it in your Mods folder. / 下载对应版本的 `.tmod` 文件，放入 Mods 文件夹。
- 🛠️ Source / 源码 - Put the source in `ModSources/SummonBuffManager` and keep `tModLoader.targets`. In tModLoader, choose Workshop -> Develop Mods -> Build + Reload. / 将源码放入 `ModSources/SummonBuffManager`，保留 `tModLoader.targets`，然后在创意工坊的模组开发页面构建并重载。
- Multiplayer / 联机 - Install the same version on the server and every client. / 服务端和所有玩家都要安装相同版本。 Check that the loaded Buff capacity matches, too. / 重载后还要确认实际 Buff 容量一致。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Public API V1](docs/api_public_standard_v1.md) / [Statistics V2](docs/api_statistics_v2.md) / [Status Buff API](docs/status_buff_api.md) / [Statistics / 统计](docs/statistics_api.md) / [Trusted HUD catalog / 可信目录](docs/trusted_hud_catalog.md) / [Development plan / 开发计划](docs/development_plan.md) / [Joint acceptance / 联合验收](docs/joint_validation_contract.md) / [Screenshot index / 截图索引](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five standalone Terraria mods. Pick the ones you want.*<br>
*五个模组都能单独用，挑喜欢的装就好。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

<ul>
  <li>
    <img src="docs/assets/movement_speed_limiter/icon/small.png" width="30" height="30" alt="MovementSpeedLimiter icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title/light.svg">
      <img src="docs/assets/movement_speed_limiter/title/light.svg" width="316" height="30" alt="Movement Speed Limiter 移动速度限制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/MovementSpeedLimiter">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/live_mod_config/icon/small.png" width="30" height="30" alt="LiveModConfig icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title/light.svg">
      <img src="docs/assets/live_mod_config/title/light.svg" width="243" height="30" alt="Live Mod Config 模组实时配置器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/LiveModConfig">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/opacity_transparency_controller/icon/small.png" width="30" height="30" alt="OpacityTransparencyController icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title/light.svg">
      <img src="docs/assets/opacity_transparency_controller/title/light.svg" width="376" height="30" alt="Opacity &amp; Transparency Controller 透明度控制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/OpacityTransparencyController">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/equipment_vanity_switch/icon/small.png" width="30" height="30" alt="EquipmentVanitySwitch icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title/light.svg">
      <img src="docs/assets/equipment_vanity_switch/title/light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/EquipmentVanitySwitch">💻 GitHub</a>
  </li>
</ul>

Integrations are optional. / 联动功能按需使用。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/SummonBuffManager/issues). Thanks to the tModLoader community and the authors of [Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots), [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions), [Enhanced Buff Display](https://steamcommunity.com/sharedfiles/filedetails/?id=2863092349), [Quality of Terraria](https://github.com/487666123/ImproveGame) and other reviewed mods for inspiration and compatibility research. SBM is independently implemented; no third-party mod source or game artwork is bundled. / 感谢 tModLoader 社区及上述模组作者带来的启发与兼容性研究参考。SBM 独立实现，不打包第三方模组源码或游戏美术资源。See [references](docs/references.md) and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) / 详见参考来源及第三方声明。

## 📜 License / 授权说明

**MIT Code + Reserved Artwork + Reserved Branding.**

[MIT License / 源码许可](LICENSE) / [Artwork & Branding Rights / 美术与品牌授权](ARTWORK_LICENSE.md) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md)

Code and technical docs remain open under MIT. Original artwork and official visual identity have separate permissions. Gameplay screenshots, videos, guides and ordinary development forks are welcome; valid prior grants remain intact.

源码和技术文档继续采用 MIT，原创美术和官方视觉标识单独授权。欢迎分享截图、视频、攻略及正常开发 Fork，已有有效授权不变。

---

<div align="center">

**Made for players who want to keep their summons and Buffs under control.**

献给每一位希望自由管理泰拉瑞亚召唤物与 Buff 的玩家。

</div>
