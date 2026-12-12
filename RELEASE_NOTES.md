# Summon & Buff Manager v4.3.0 - Status Buff & HUD Toggle

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

## ✨ What's new

- Added SBM's own Status Buff, on by default. Right-click to toggle HUD grouping without opening Mod Configuration or installing LMC.
- The Status Buff remains available with grouping off. Hover to see the HUD setting, occupied Buff slots and summon slots.
- HUD grouping changes save automatically. Existing grouping, capacity and priority behavior stays the same; the catalog expansion changes only which reviewed HUD identities can use the existing compatibility rules.
- Expanded the maintained HUD compatibility catalog from 85 to 93 entries after maintainer verification and community playtesting. Added Fargo's Enemy Modifiers, Fargo's Music Mod, Fargo's Soul Mod Extras, Calamity - Fargo's Souls DLC, the Thorium Simplified Chinese patch, Spirit Classic, Spirit Reforged and Spirit Music Mod. Fargo's Souls and Thorium were already listed.
- Hardened HUD cleanup and summon accounting. Incomplete hook cleanup now blocks repeated installation; invalid slot weights and expired Buffs no longer count as reliable evidence. Rule-cache refreshes and actual capacity checks now track their own revisions. Existing minion dismissal rules and grouping behavior are unchanged.

## 🇨🇳 中文更新日志

- 新增 SBM 自己的状态 Buff，默认开启。右键即可开关 HUD 整理，不用打开模组配置，也不需要 LMC。
- 关闭整理后，状态 Buff 仍可使用。悬停查看 HUD 开关、已占用 Buff 栏位和召唤栏位。
- HUD 分组开关会自动保存。原有分组、容量和优先级行为保持不变；本次扩展白名单只增加已审查的 HUD 身份，不改变原有兼容判断规则。
- 经过开发者验证和社区玩家实机测试，HUD 兼容白名单从 85 项扩展到 93 项，新增 Fargo's Enemy Modifiers、Fargo's Music Mod、Fargo's Soul Mod Extras、Calamity - Fargo's Souls DLC、瑟银简体中文汉化补丁、Spirit Classic、Spirit Reforged 和 Spirit Music Mod。Fargo's Souls 和 Thorium 原本就在名单里。
- 加强 HUD 异常清理和召唤统计：Hook 未能完整卸载时，不会继续重复安装；无效栏位权重和已过期 Buff 不再作为可靠依据。规则缓存刷新与实际容量检查也已分开记录。原有召唤物移除规则和分组行为不变。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Experimental exact capacity is on by default. Back up characters and worlds before lowering it. Reload after changes and use `/bsmstatus` in chat to compare your active limit with the server setting. Automatic grouping starts on unless your old config explicitly saved it as off. If that field was missing, the new default applies. Experimental HUD compatibility is optional. Unsupported layouts keep their usual display. Removal badges are estimates. The Status Buff toggles the saved HUD switch only; existing compatibility checks still apply. The 93-entry catalog is specific to SBM's HUD integration, not a blanket guarantee for every feature of each listed mod. Server permissions and buff cancellation rules are unchanged.

实验性的强制容量默认开启。调低前请先备份角色和世界。修改后要重载，在聊天栏输入 `/bsmstatus`，核对当前容量和服务端设置，并确认双方实际容量一致。旧配置明确保存了关闭自动整理时，升级后仍然关闭。没有保存这个字段时，采用默认开启的新设置。实验性 HUD 兼容可以自行选择，不支持的布局会保持原样。移除角标只作预测。状态 Buff 只切换原有 HUD 开关，仍遵守兼容检查。服务端权限和取消 Buff 的规则不变。

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

Install the same version on every client and the server through the Workshop or the released `.tmod`. No other mods are required. / 通过创意工坊或发行版 `.tmod` 安装，所有玩家和服务端都要用相同版本。无需其他前置模组。

[🧩 Compatibility / 模组兼容](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/compatibility.md) / [🎨 Artwork / 美术设计](https://github.com/AnakinHuang/SummonBuffManager/blob/main/docs/artwork.md)
