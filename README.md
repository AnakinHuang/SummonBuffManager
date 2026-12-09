# Summon & Buff Manager 召唤与Buff管理器

> **v4.1.0 Joint Validation Candidate / 联合验收候选** — current development checkout: `dev/v4.1.0`. Historical prototype and acceptance notes below are retained for provenance, not current release claims. / 以下历史开发记录仅作溯源，正式发行仍待联合验收。
>
> [Joint acceptance checklist](docs/acceptance_checklist_v4.1.0.md) · [Screenshot capture plan](docs/screenshot_capture_v4.1.0.md)

**Your summons. Your buffs. Your control.**

Development milestone **2.0.0** — previous capacity acceptance **20/20 PASS** reported by the user for initial commit `7868d9e`; not a public release. Final four-mod publication target: **v3.0.1 Stable** for tModLoader 1.4.4.

## Capacity prototype / 容量原型

The public abbreviation is SBM; the final internal name is `SummonBuffManager`. The original `/bsmstatus` diagnostic command is retained for compatibility.

- Server-side, reload-required total buff/debuff slots: 44–200, default 99. The public `ExtraPlayerBuffSlots` API requests 55 extra slots at the default. Other larger requests win in native mode.
- Experimental exact mode (on by default in r9; disable to preserve larger native requests) narrowly detours the loader's capacity selection before downstream setup. This does **not** intercept independent per-tick pruning. Test in a backup/disposable world; verify compatibility before using a production save.
- `/bsmstatus` shows requested and effective capacity, active buff count and native array lengths. No world-time capacity writes, custom network packet, arbitrary buff removal or damage/AI changes.
- Both-side mod, no external dependencies. LMC can show reload-required settings as unavailable for live editing; this is intentional.

- 服务端配置，状态栏总容量 44–200，默认 99，修改需要重新加载。原生模式保留其他模组请求的更大容量。
- 实验性强制容量在 r9 默认开启（关闭则保留其他模组请求的更大容量），只在加载阶段覆盖汇总值，不接管其他模组主动删除状态的行为。先用备份角色与测试世界验证。
- `/bsmstatus` 查询请求容量、实际容量、已使用数及原生数组长度；不在游戏运行中修改容量、不额外发送数据包、不删除状态、不修改伤害和 AI。
- 联机双方均需安装；无需额外依赖。LMC 不允许实时编辑需要重载的配置是预期行为。

## Minion priority / 召唤物优先级

The 2.0.0 candidate implements two independent paths: standard staff replacement and capacity reduction before projectile updates. Server-side permission defaults on; per-player local settings default on with strict FILO (latest summon first), ordered DropFirst/DropLast lists, NativeOnly exclusions and optional debug logging. All lists use native ProjectileDefinition keys. First-list entries outrank unlisted entries, then last-list entries; FILO, SmartFILO, FIFO and SmartFIFO apply within the same rank; first occurrence wins and NativeOnly overrides both lists. Last-to-drop is not immunity.

Only local projectile owners perform native Kill; no custom packets or capacity mutation. Standard candidates require positive slots, native sacrificial metadata, known spawn identity and a safe type. Known paired/stacked/linked native minions, protected/untracked/unknown types and explicit exclusions remain native. Mod-specific composite behavior may require NativeOnly. If eligible slots cannot cover the deficit, do not proactively remove a partial plan. Staff replacement always delegates to vanilla afterward; FIFO Minions takes precedence on the staff path. Pre-projectile checks run on capacity decreases, initial enable or configuration revisions; spawn/death alone never triggers a proactive prune, avoiding repeated auto-resummon loops. Native special paths and mods changing slots later can still choose their own victims. Actual 2.0.0 build and multiplayer validation are pending.

2.0.0 候选实现标准召唤杖替换及召唤栏下降两条路径。服务端允许、本地总开关及两条路径默认开启，默认严格 FILO（最后召唤的最先移除），可按 FILO → SM FILO → FIFO → SM FIFO 顺序切换；智能模式仅在同一优先级内尽量避免多释放槽位。优先移除、最后移除、仅原生处理采用原生弹幕定义选择器。仅原生处理优先于两份名单，最后移除不等于免除回收。仅弹幕所有者调用原生 Kill，不修改栏位、Buff、伤害、AI 或直接写 active。特殊、未知、复合及未跟踪召唤物保留原生处理。FIFO Minions 已加载时让其接管法杖替换路径。无法释放足够栏位则不预先执行不完整计划。具体大型模组的特殊机制仍需实机验收。

Run `python docs/test_minion_policy.py` for the pure C# planner tests (requires an installed .NET SDK 8+); see [Phase II validation](docs/validation_minion_priority.md).

## Planned HUD grouping / 计划中的 Buff HUD 分组

Grouping is client-side and defaults on. Ordinary vanilla buffs default to one Terraria group and ordinary mod buffs to their respective mod groups; both can be disabled independently. Recognized summon and equipment/set-bonus buffs have independent cross-mod groups, default off. Pets, light pets and mounts have independent inclusion switches (all default off), but share a single Companions group with a verified native equipment-page icon. Debuffs have one optional group, default off. Banners remain native and individual by default; an optional inclusion switch adds recognized banners to their enabled Terraria/owner group, never a dedicated banner group. Disabled functional categories never fall through to ordinary owner groups. Unknown/special/unsupported effects and exclusions stay individual. Hover, pin, native cancellation and stable exclusions are planned for 3.x, not implemented in 2.0.0.

HUD 总开关默认开启，原版普通 Buff 默认归入 Terraria 合集，普通 Mod Buff 默认按所属模组分组，两项均可独立关闭。召唤、装备及套装分别提供跨模组合集，默认关闭。宠物、照明宠物、坐骑各有独立纳入开关（默认关闭），但共用一个随从合集，采用经核验的原生装备分类图标。Debuff 合并默认关闭。旗帜默认保留原生显示，可选纳入已启用的 Terraria 或所属 Mod 合集，不另建旗帜合集。关闭功能分类时不得回落到模组合集。特殊、未知、不兼容及排除项单独显示。以上为 3.x 开发规划，当前 2.0.0 尚未实现。

### HUD ordering / HUD 排序 (planned)

Default semantic layout: debuffs first (one group if enabled, otherwise native relative order), Terraria ordinary group, mod groups sorted by stable internal mod name (ordinal ignore-case with ordinal tie-break), then optional summon, equipment, Companions groups, then remaining individual positive buffs in native relative order. No reserved empty slots. Keep child order native; duration refresh does not trigger reordering. Pin/focus by stable group identity. Optional Native Order uses the earliest occupied native slot of each group as anchor, with stable identity tie-breaks. Do not sort by localized names or remaining duration by default. Rebuild only on membership/config/viewport change.

默认按固定类别顺序：Debuff → Terraria → Mod 合集（按内部名称排序）→ 召唤 → 装备 → 随从 → 其他单独显示项（保持原生相对顺序）。不预留空位；Buff 刷新计时不触发重排，子项保留原生顺序。可选原生顺序模式以每个合集最早的原生槽位作为排序锚点；固定列表及焦点依赖稳定身份而非显示索引。

## Current III-B.4b-2-r6 candidate / 当前候选版本

The historical HUD plan above records the original prototype scope. Current implementation and acceptance gates are governed by the shared [Development Standard](docs/development_standard.md) and [native integration validation](docs/validation_native_integration.md). The optional read-only [Status Buff API](docs/status_buff_api.md) is independent of MSL; future MSL owns its actual status Buff and supplies player statistics. Explicit old numeric modes retain their meaning; missing/reset settings now default to FILO.

以上 HUD 规划是原型阶段记录；当前实现及验收以统一 DS 和原生集成验收文档为准。新增状态 Buff API 不依赖 MSL，也不会创建或取消其他 Mod 的 Buff。未来 MSL 自行提供状态 Buff 及人物参数。已明确保存的旧移除模式保持语义，缺失或恢复默认的配置采用 FILO。

## Internal-name migration / 内部名称迁移

SBM has not been published. Its internal name changed from `BuffSummonManager` to `SummonBuffManager`. Back up old configuration JSONs and copy them under the new name only if no destination exists. Disable the old local package; never enable both identities. Rebuild host and guest with the same new name. LMC favorites using the former identity may need to be recreated. The previous 20/20 capacity acceptance refers to the original baseline; revalidate the renamed build.

SBM 尚未正式发行，内部名称已统一为 `SummonBuffManager`。备份旧配置，仅当对应新配置不存在时复制；禁用旧名称编译包，联机双方使用相同新身份。LMC 旧收藏可能需要重新选择。原有 20/20 验收记录属于旧基线，重命名后需回归。

## Development / 开发

Place this folder directly under tModLoader `ModSources`. The three existing repos remain frozen at v3.0.0; their new `dev/v3.0.1` branches hold the canonical four-mod standard. The exact shared standard is included and verified against the existing Git repositories. If it needs to be restored, run `python docs/sync_development_standard.py` after fetching that branch in the adjacent MovementSpeedLimiter checkout.

For an existing local development branch, use `git switch dev/v3.0.1`, `git branch --set-upstream-to=origin/dev/v3.0.1`, and `git pull --ff-only`. Review any local edits first. Windows checkout or the native serializer may leave CRLF/BOM in existing files; run `python docs/normalize_text.py` to normalize only HJSON and the standard after pulling. The helper refuses to overwrite a semantically different shared standard. Run `python docs/check_release.py`, then Build + Reload and recheck localization.

已有本地分支时，不要重复使用 `git switch --track` 创建分支。先检查本地修改，再切换、设置 upstream 并 fast-forward 拉取。Windows 换行或原生序列化问题可用 `python docs/normalize_text.py` 仅修复格式；不会覆盖不同内容的统一规范。 `--final` intentionally fails until the remaining milestones and publication assets have been implemented and validated. No official icons yet. The initial capacity milestone passed the user's local build and runtime acceptance, including exact mode and multiplayer. Subsequent changes require local regression; the authoring environment does not compile tML.

[Development plan / 开发计划](docs/development_plan.md) · [Phase 1 validation / 第一阶段验收](docs/validation_capacity.md) · [Reference sources / 参考来源](docs/references.md)
