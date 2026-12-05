# Buff & Summon Manager 状态与召唤管理器

**Your buffs. Your summons. Your control.**

Development milestone **1.0.0** — not a validated release. Final four-mod publication target: **v3.0.1 Stable** for tModLoader 1.4.4.

## Capacity prototype / 容量原型

- Server-side, reload-required total buff/debuff slots: 44–200, default 200. The public `ExtraPlayerBuffSlots` API requests 156 extra slots at the default. Other larger requests win in native mode.
- Experimental exact mode (off by default) narrowly detours the loader's capacity selection before downstream setup. This does **not** intercept independent per-tick pruning. Test in a backup/disposable world; do not enable on a production save before verification.
- `/bsmstatus` shows requested and effective capacity, active buff count and native array lengths. No world-time capacity writes, custom network packet, arbitrary buff removal or damage/AI changes.
- Both-side mod, no external dependencies. LMC can show reload-required settings as unavailable for live editing; this is intentional.

- 服务端配置，状态栏总容量 44–200，默认 200，修改需要重新加载。原生模式保留其他模组请求的更大容量。
- 实验性强制容量默认关闭，只在加载阶段覆盖汇总值，不接管其他模组主动删除状态的行为。先用备份角色与测试世界验证。
- `/bsmstatus` 查询请求容量、实际容量、已使用数及原生数组长度；不在游戏运行中修改容量、不额外发送数据包、不删除状态、不修改伤害和 AI。
- 联机双方均需安装；无需额外依赖。LMC 不允许实时编辑需要重载的配置是预期行为。

## Development / 开发

Place this folder directly under tModLoader `ModSources`. The three existing repos remain frozen at v3.0.0; their new `dev/v3.0.1` branches hold the canonical four-mod standard. The exact shared standard is included and verified against the existing Git repositories. If it needs to be restored, run `python docs/sync_development_standard.py` after fetching that branch in the adjacent MovementSpeedLimiter checkout.

Run `python docs/check_release.py` after the standard sync, then Build + Reload. `--final` intentionally fails until the remaining milestones and publication assets have been implemented and validated. No official icons yet. The package is not compiled in the authoring environment; the exact-mode hook is a source-level candidate only.

[Development plan / 开发计划](docs/development_plan.md) · [Phase 1 validation / 第一阶段验收](docs/validation_capacity.md) · [Reference sources / 参考来源](docs/references.md)
