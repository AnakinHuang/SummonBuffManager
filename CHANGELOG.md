# Changelog

## 1.0.0 — Capacity development milestone (user-validated capacity baseline)

- Native total buff/debuff capacity, 44–200; default 200, server-side and reload-required.
- Experimental exact load-time capacity option, disabled by default; fail explicitly on incompatible loader shape.
- Read-only `/bsmstatus` diagnostics; bilingual configuration and series palette.
- Summon ordering and grouped HUD intentionally deferred. Final target: v3.0.1 Stable.

## 1.0.0 — 容量开发里程碑（用户验收 20/20 通过）

- 原生状态栏总容量 44–200，默认 200，服务端配置，修改需重载。
- 实验性强制容量默认关闭；不支持的加载器签名明确报错。
- 双语配置、统一主题及 `/bsmstatus` 只读诊断。
- 召唤物排序和 HUD 分组后续独立开发；最终目标 v3.0.1 Stable。

## Post-acceptance planning / 验收后规划

- Public Chinese caption: Buff 与召唤管理器. Functional cross-mod HUD groups planned with individual switches; ordinary vanilla and ordinary mod grouping default on only after master HUD opt-in.
- 中文名称采用 Buff 与召唤管理器；按功能跨模组分组及独立开关纳入计划。HUD 总开关启用后，原版及普通 Mod Buff 默认合并，其他分类默认单独显示。
- No public release; no new gameplay or HUD code in this planning change.
