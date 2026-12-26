# Summon & Buff Manager v5.2.0 - Room for Sentries

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

## ✨ What's new

- Choose which sentry to replace when placing another one or losing slots. Sentries have their own removal order, priority lists, exclusions and server permission. Newest first is the default.
- The combined icon shows minion slots, or sentry slots when only sentries are active. Hover to see both counts or split the collections to keep both visible. Your previous grouping choice carries over. Sentries need no extra buff slots.
- Check the predicted replacement before placing a sentry. Right-click its entry to dismiss one. The status panel and statistics now include sentry slots and predictions.
- Enlarged the slot counts below collection icons and added an outline. Fixed a flicker that made sentry predictions disappear briefly and shifted the tooltip.
- The Sentries collection uses the Hero of Etheria achievement icon by default. Shorter removal tips keep the prediction and its conditions together.
- Calamity's Perdition Beacon now appears only under sentries in both layouts. Its counter reads 1/0 while active because you can only place one at a time.
- The HUD whitelist now includes The Stars Above - Unofficial CN Ultra. Use /sbmhud trusted 10 to find it on the last page.

## 🇨🇳 中文更新日志

- 放置新哨兵或哨兵栏减少时，可以自己决定先撤下哪一座。哨兵有独立的移除顺序、优先名单、排除名单和服务端权限，默认后放先移。
- 召唤物合集优先显示仆从栏，只有哨兵时显示哨兵栏。悬停可查看两种栏位，拆分后各自常显。旧配置会沿用原来的分组选择，哨兵不额外占用 Buff 栏。
- 放置前可查看预计替换的哨兵，在合集里右键点击可撤下一座。状态面板和统计窗口也增加了哨兵栏位和移除预测。
- 放大合集图标下方的栏位数字并加上描边。修复哨兵移除预测间歇消失、悬浮提示来回跳动的问题。
- 哨兵合集默认使用原版「埃特尼亚的英雄」成就图标。精简仆从移除提示，避免句号单独换行。
- 灾厄的永劫信标在合并和拆分时都只显示在哨兵区。信标同时只能放置一座，已有信标时计数显示为 1/0。
- HUD 白名单新增「星海苍穹个人深度汉化」。输入 /sbmhud trusted 10 即可在第 10 页查看。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Experimental exact capacity is on by default. Back up your characters and worlds before lowering the limit. Reload after changing it, then use `/bsmstatus` to compare the active capacity with the server setting. Check that the server and every client show the same value. If your tModLoader build doesn't support exact capacity, SBM reports an error and stops loading. Turning it off lets other mods request a higher limit, though other mods may still remove Buffs. Automatic grouping is on by default. If your old config saved it as off, it stays off; if it didn't save a value, the new default applies. You can choose whether to try Experimental HUD compatibility. Unsupported layouts keep the game's original display. Removal badges are estimates. The Status Buff only toggles your saved HUD setting; the usual compatibility checks still apply. The 119-entry HUD whitelist only covers SBM's own Buff bar. Server permissions and Buff cancellation rules are unchanged.

实验性的强制容量默认开启。调低上限前请先备份角色和世界。修改后重载，再用 `/bsmstatus` 对照服务端设置检查实际容量，并确认服务端和所有客户端显示一致。如果当前 tModLoader 版本不支持强制容量，SBM 会报错并停止加载。关闭强制容量后，其他模组仍可申请更高上限；其他模组也可能自行移除 Buff。旧配置如果明确关闭了自动整理，升级后仍会保持关闭；如果没有保存过这个选项，则采用默认开启的新设置。实验性 HUD 兼容可以自行选择，不支持的布局会保留游戏原来的显示。移除角标只是预测。状态 Buff 只切换已保存的 HUD 设置，仍遵守原有兼容检查。119 项白名单只用于 SBM 自己的 Buff 栏。服务端权限和 Buff 取消规则不变。

[📸 In-game screenshots / 实机截图](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/screenshots/README.md)

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

Install the same version on every client and the server through the Workshop or the released `.tmod`. No other mods are required. / 通过创意工坊或发行版 `.tmod` 安装，所有玩家和服务端都要用相同版本。无需其他前置模组。

[🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) / [🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)
