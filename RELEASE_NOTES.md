# Summon & Buff Manager v5.1.0 - A Shared Buff Bar

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

## ✨ What's new

- The HUD whitelist grows from 94 to 118 entries. The 24 additions include DAYBREAK, Luminance, Fargo's Best of Both Worlds and Hide Projectiles & Effects. Use /sbmhud trusted 10 to see the last page.
- Local copies of reviewed builds can match their Workshop entries even without Workshop metadata. Unknown builds keep the existing fallback.
- Three Thorium armor effects and three accessory effects now follow their equipment groups. Fargo's Prime Staff follows summons, while the Fallen King's medallion follows accessories. Slot costs and right-click rules stay the same.

## 🇨🇳 中文更新日志

- HUD 白名单从 94 项扩至 118 项，新增 DAYBREAK、Luminance、Fargo's Best of Both Worlds、Hide Projectiles & Effects 等 24 项。输入 /sbmhud trusted 10 可查看最后一页。
- 本地副本缺少工坊信息时，SBM 可按已核对的构建识别来源。未识别的版本沿用原有回退规则。
- 瑟银的三种套装状态和三种饰品状态分别归入盔甲组与饰品组。法狗的机械骷髅王召唤状态归入召唤组，史莱姆王勋章效果归入饰品组。召唤栏位消耗和右键取消规则保持不变。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Experimental exact capacity is on by default. Back up your characters and worlds before lowering the limit. Reload after changing it, then use `/bsmstatus` to compare the active capacity with the server setting. Check that the server and every client show the same value. If your tModLoader build doesn't support exact capacity, SBM reports an error and stops loading. Turning it off lets other mods request a higher limit, though other mods may still remove Buffs. Automatic grouping is on by default. If your old config saved it as off, it stays off; if it didn't save a value, the new default applies. You can choose whether to try Experimental HUD compatibility. Unsupported layouts keep the game's original display. Removal badges are estimates. The Status Buff only toggles your saved HUD setting; the usual compatibility checks still apply. The 118-entry HUD whitelist only covers SBM's own Buff bar. Server permissions and Buff cancellation rules are unchanged.

实验性的强制容量默认开启。调低上限前请先备份角色和世界。修改后重载，再用 `/bsmstatus` 对照服务端设置检查实际容量，并确认服务端和所有客户端显示一致。如果当前 tModLoader 版本不支持强制容量，SBM 会报错并停止加载。关闭强制容量后，其他模组仍可申请更高上限；其他模组也可能自行移除 Buff。旧配置如果明确关闭了自动整理，升级后仍会保持关闭；如果没有保存过这个选项，则采用默认开启的新设置。实验性 HUD 兼容可以自行选择，不支持的布局会保留游戏原来的显示。移除角标只是预测。状态 Buff 只切换已保存的 HUD 设置，仍遵守原有兼容检查。118 项白名单只用于 SBM 自己的 Buff 栏。服务端权限和 Buff 取消规则不变。

[📸 In-game screenshots / 实机截图](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/screenshots/README.md)

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

Install the same version on every client and the server through the Workshop or the released `.tmod`. No other mods are required. / 通过创意工坊或发行版 `.tmod` 安装，所有玩家和服务端都要用相同版本。无需其他前置模组。

[🎮 Project Zenith / 天顶计划](https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726) / [🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)
