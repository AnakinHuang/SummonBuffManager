# Summon & Buff Manager v5.2.2 - Steady Under Pressure

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

## ✨ What's new

- Grouping on the inventory and equipment pages can recover independently after a temporary drawing conflict. Missing controller navigation points no longer disable equipment grouping.
- If the SBM Status Buff offers a retry, right-click once to retry that page. Your saved preference stays in place. Normal right-click still switches layouts.
- The minion group now respects the full-slot warning setting on hover. A prediction for a single minion no longer makes the whole group flash when slots are free.
- Buff timers and minion and sentry counts now use the same native font.

## 🇨🇳 中文更新日志

- 背包页和装备页分别处理绘制冲突，短暂冲突后可自行恢复。缺少手柄导航点时，装备页也能继续整理。
- SBM 状态 Buff 提示重试时，右键一次即可重试当前页，保留原有设置。平时右键仍可切换布局。
- 仆从合集的悬停提示遵循满栏预警设置。有空位时，单只仆从的移除预测不会让整组合集闪烁。
- 限时 Buff 倒计时、仆从和哨兵数量统一使用原生字体。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Experimental exact capacity is on by default. Back up your characters and worlds before lowering the limit. Reload after changing it, then use `/bsmstatus` to compare the active capacity with the server setting. Check that the server and every client show the same value. If your tModLoader build doesn't support exact capacity, SBM reports an error and stops loading. Turning it off lets other mods request a higher limit, though other mods may still remove Buffs. Automatic grouping is on by default. If your old config saved it as off, it stays off; if it didn't save a value, the new default applies. You can choose whether to try Experimental HUD compatibility. Unsupported layouts keep the game's original display. Removal badges are estimates. Right-click the Status Buff to retry a blocked page when prompted. Otherwise it toggles the saved HUD setting. The usual compatibility checks still apply. The 119-entry HUD whitelist only covers SBM's own Buff bar. Server permissions and Buff cancellation rules are unchanged.

实验性的强制容量默认开启。调低上限前请先备份角色和世界。修改后重载，再用 `/bsmstatus` 对照服务端设置检查实际容量，并确认服务端和所有客户端显示一致。如果当前 tModLoader 版本不支持强制容量，SBM 会报错并停止加载。关闭强制容量后，其他模组仍可申请更高上限；其他模组也可能自行移除 Buff。旧配置如果明确关闭了自动整理，升级后仍会保持关闭；如果没有保存过这个选项，则采用默认开启的新设置。实验性 HUD 兼容可以自行选择，不支持的布局会保留游戏原来的显示。移除角标只是预测。提示重试时，右键状态 Buff 只重试当前页。其余时间切换已保存的 HUD 设置，仍遵守原有兼容检查。119 项白名单只用于 SBM 自己的 Buff 栏。服务端权限和 Buff 取消规则不变。

[📸 In-game screenshots / 实机截图](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/screenshots/README.md)

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

Install the same version on every client and the server through the Workshop or the released `.tmod`. No other mods are required. / 通过创意工坊或发行版 `.tmod` 安装，所有玩家和服务端都要用相同版本。无需其他前置模组。

[🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) / [🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)

**v5.2.2 / SummonBuffManager.tmod / SHA-256**

    26a4d45082eaecced5ae588bf890c1781bace1e79470509b7f6538642bed24a3
