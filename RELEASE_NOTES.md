# Summon & Buff Manager v4.3.0 - Status Buff & HUD Toggle

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

## ✨ What's new

- Added SBM's own Status Buff. It's on by default. Right-click it to switch HUD grouping without opening Mod Configuration or installing LMC.
- You can still use the Status Buff when grouping is off. Hover over it to see whether grouping is on, how many Buff slots are occupied and how many summon slots are in use.
- Your HUD grouping choice saves automatically. Existing grouping, Buff capacity and minion-priority settings work as before. The expanded whitelist only adds more mods SBM can recognize when checking the Buff bar.
- I checked eight more Workshop items, and community players tested them in game too. The HUD whitelist now has 93 entries, up from 85: Fargo's Enemy Modifiers, Fargo's Music Mod, Fargo's Soul Mod Extras, Calamity - Fargo's Souls DLC, the Thorium & More Add-ons translation patch, Spirit Classic, Spirit Reforged and Spirit Music Mod. Fargo's Souls and Thorium were already on the list.
- Improved HUD cleanup and summon-slot checks. If a HUD hook can't be fully removed, SBM won't try to install it again. Invalid slot costs no longer count toward summon capacity, and summon ownership checks only count active Buffs. Rule-cache updates and actual capacity checks now use separate version checks. Minion priorities and Buff grouping are unchanged.

## 🇨🇳 中文更新日志

- 新增 SBM 自己的状态 Buff，默认开启。右键即可开关 HUD 整理，不用打开模组配置，也不需要安装 LMC。
- 关闭 HUD 整理后，状态 Buff 仍可使用。悬停即可查看整理开关、已占用的 Buff 栏位和召唤栏位。
- HUD 整理开关会自动保存。原有分组、容量和召唤物优先级保持不变。这次只扩展了 SBM 检查 Buff 栏兼容情况时使用的白名单。
- 这次新增的八项，我都亲自核对过，也有社区玩家实机测试。HUD 兼容白名单从 85 项增加到 93 项，新增 Fargo's Enemy Modifiers、Fargo's Music Mod、Fargo's Soul Mod Extras、Calamity - Fargo's Souls DLC、瑟银&更多附属汉化补丁(繁体暂时停更)、Spirit Classic、Spirit Reforged 和 Spirit Music Mod。Fargo's Souls 和 Thorium 原本就在名单里。
- 改进 HUD 清理和召唤统计。HUD 钩子未能完整卸载时，SBM 不会再次安装；无效的召唤栏位占用值不会计入容量判断，召唤物归属统计也只看仍在生效的 Buff。规则缓存和实际容量检查现在各自使用独立的版本判断。原有召唤物优先级和 Buff 分组不变。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Experimental exact capacity is on by default. Back up your characters and worlds before lowering the limit. Reload after changing it, then use `/bsmstatus` to compare the active capacity with the server setting. Check that the server and every client show the same value. If your tModLoader build doesn't support exact capacity, SBM reports an error and stops loading. Turning it off lets other mods request a higher limit, though other mods may still remove Buffs. Automatic grouping is on by default. If your old config saved it as off, it stays off; if it didn't save a value, the new default applies. You can choose whether to try Experimental HUD compatibility. Unsupported layouts keep the game's original display. Removal badges are estimates. The Status Buff only toggles your saved HUD setting; the usual compatibility checks still apply. The 93-entry HUD whitelist only covers SBM's own Buff bar. Server permissions and Buff cancellation rules are unchanged.

实验性的强制容量默认开启。调低上限前请先备份角色和世界。修改后重载，再用 `/bsmstatus` 对照服务端设置检查实际容量，并确认服务端和所有客户端显示一致。如果当前 tModLoader 版本不支持强制容量，SBM 会报错并停止加载。关闭强制容量后，其他模组仍可申请更高上限；其他模组也可能自行移除 Buff。旧配置如果明确关闭了自动整理，升级后仍会保持关闭；如果没有保存过这个选项，则采用默认开启的新设置。实验性 HUD 兼容可以自行选择，不支持的布局会保留游戏原来的显示。移除角标只是预测。状态 Buff 只切换已保存的 HUD 设置，仍遵守原有兼容检查。93 项白名单只用于 SBM 自己的 Buff 栏。服务端权限和 Buff 取消规则不变。

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

Install the same version on every client and the server through the Workshop or the released `.tmod`. No other mods are required. / 通过创意工坊或发行版 `.tmod` 安装，所有玩家和服务端都要用相同版本。无需其他前置模组。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)
