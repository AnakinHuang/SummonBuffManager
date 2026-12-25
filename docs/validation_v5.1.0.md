# SBM 5.1.0 RC1 联合验收 / Joint acceptance

配合 Project Zenith 1.3.0 RC3、OTC 5.1.0 RC2、EVS 5.0.3。LMC 和 MSL 沿用 5.0.2。以下记录对应 tModLoader 1.4.4 Stable 2026.10.3.1 的隔离测试。工坊发布和图形客户端验收仍待完成。

## 上机顺序 / In-game checks

建议分两轮。先用日常配置检查菜单和 HUD，再用灾厄、Fargo 魂灵、联动 DLC 和瑟银检查战斗。第二轮如从日常配置复制，先在副本中停用下方两项有版本冲突的模组。多人测试时客户端和服务端使用相同版本的 SBM。

| 确认 | 操作 | 预期 |
| --- | --- | --- |
| ☐ | 从世界返回主菜单，打开模组列表，悬停 PZ 并滚动。分别试原生、简洁列表和 ModFolder | 列表可以反复打开，名称显示正常，无崩溃 |
| ☐ | 输入 `/bsmstatus` 和 `/sbmhud trusted 10` | 新配置的上限为 99，原 200 格配置仍为 200。名单最后一页有 HPE 和 PZ |
| ☐ | 关闭、打开背包，切换普通 HUD 和分组布局。用原生设置及 LMC 翻页 | 没有重复图标或遮挡，倒计时连续，悬停与点击位置吻合 |
| ☐ | 在瑟银套装、饰品与召唤物同时存在时，切换装备分开、合并、关闭。试法狗机械骷髅王法杖及史莱姆王勋章 | 套装与饰品遵循分组设置。法杖状态跟随召唤组，勋章跟随饰品组。可取消和不可取消的状态仍按原规则处理 |
| ☐ | PZ 开启跟随 OTC，设套装 0%、翅膀 100%，对照 HPE 开关，之后恢复原值 | 神影和装饰隐藏，剑翼保留。敌方预警、擦弹圈、施工预览仍清晰 |
| ☐ | 戴多个冲刺饰品，试日耀冲撞与星璇穿梭。分别使用瑟银投手、牧师武器 | 只留天顶套轨迹。检查速度、冷却与命中效果。投手进入皇天，牧师进入星云 |
| ☐ | EVS 开启时装饰品及词缀效果，在装备栏和时装栏间移动同一护佑饰品 | 效果生效且无冲突红字。永恒模式按当前进度对齐防御加成 |

## 两个独立的加载冲突 / Separate loading conflicts

均可在没有六个 AQoL 模组的情况下复现。名单只控制 SBM 的 HUD 兼容判断。保留这两项在其他组合中的识别。

| 与 Fargo's Souls 2.0.0.9 同用 | 隔离对照 | 观察 |
| --- | --- | --- |
| Terratweaks 1.6.6.5 | 7 项，含 TepigCore、突变、FargoSeeds、音乐、DAYBREAK 和魂灵 | Terratweaks 加载时找不到 FlamesoftheUniverseBuff、AtrophiedBuff 和 RainLightning |
| TerraPlayerBot 1.0.11 | 6 项，去掉魂灵后其余 5 项可进入选世界 | 复活计时兼容代码报告 `Fargo death respawn-counter authority layout changed` |

日常配置保留两项能通过。合并配置只在测试副本移除这两项后通过。另见突变 AddStat、SeaFood 调用记录及 WeaponOut Lite 重复样式警告，本次均未阻止进入选世界。不能将一次组合测试推及其他版本。

## 自动化记录 / Automated results

[24 项新增与版本](trusted_hud_catalog.md) · [完整 118 项白名单](compatibility.md#hud-whitelist) · [独立探针源码](buff_coverage_probe.cs.txt)

检查了 90 个参测模组的程序集信息，含 SBM 自身。其余 89 个模组的工坊 ID 均在名单内。10 套测试共 1,280 项通过，其中原生 HUD 769 项。下表的数字是各次运行的探针断言数，同类场景会重复检查。破折号表示该次未运行对应探针。

| 测试配置 | 容量 | SBM | 联动 | PZ 菜单 |
| --- | ---: | ---: | ---: | ---: |
| 六模组基础 | 99 | 191 | — | — |
| 灾厄 / 突变 / 魂灵分别加载 | 99 | 211 / 192 / 286 | — | — |
| 瑟银 | 99 | 519 | — | — |
| 灾厄 + 魂灵 | 99 | 306 | — | — |
| 灾厄 + 魂灵 + DLC | 99 | 308 | 238 | 88 |
| 未识别 HUD 来源对照 | 99 | 192 | — | — |
| 日常 78 项副本 | 200 | 268 | — | — |
| 日常 + OTC，回归菜单 | 200 | 268 | — | 88 |
| 日常扩展，模拟客户端 | 200 | 270 | 182 | 88 |
| 双开 + DLC + 瑟银，英文基础设置，模拟客户端 | 99 | 638 | 283 | 88 |
| 同上，中文已保存设置，模拟客户端 | 200 | 638 | 283 | 88 |
| 合并配置排除上述两项，正式包 | 200 | 691 | — | 88 |
| 同上，模拟客户端 | 200 | 693 | 283 | 88 |

正式 SBM 包用于全部 15 组检查。分组探针比较原生 Buff ID 和剩余时间，检查漏项、重复、盔甲与饰品分组，以及已知和未知 HUD 来源。合并场景覆盖 58 个状态，含 38 个由物品和召唤弹幕关联确认的状态。检查普通栏及背包栏的挂接。配置测试分别保留了 PZ 的已保存预设，以及 MSL 实际生效档位与编辑页间的区别。

### Scope and limitations

The isolated server reached world selection for each passing row. A separate simulation used test builds of the client-only OTC and LMC alongside the unmodified SBM candidate. No QA assemblies are part of the release archive. These checks cover catalog identities, status grouping, timer preservation, menu text and HUD attachment. They do not verify screen rendering, actual mouse input or gameplay on a Steam client. HPE, Concise Mod List and ModFolder still need visual checks. With Souls 2.0.0.9, keep Terratweaks 1.6.6.5 and TerraPlayerBot 1.0.11 out of the combined test profile. Both loading failures reproduced independently of AQoL.
