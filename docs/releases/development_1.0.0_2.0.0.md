# Changelog

## 2.0.0 — Minion priority candidate (pending local validation)

- Owner-scoped FIFO and ordered DropFirst/DropLast/NativeOnly rules.
- Standard staff replacement and pre-projectile capacity reduction, separate switches; server permission and local preferences.
- Native protected/linked/stacked/unknown types remain native; full plan preflight and native Kill.
- HUD ordering specification; grouped HUD itself remains planned for 3.x. No public release.

## 2.0.0 — 召唤物优先级候选（待本地验收）

- 召唤时间 FIFO、优先移除、最后移除及仅原生处理名单。
- 两条独立移除路径，服务端权限与本地设置。
- 保护原生特殊类型，完整计划预检后调用原生 Kill。
- HUD 排序规范已确定，分组功能仍在 3.x 开发计划中。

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

- Public identity: Summon & Buff Manager 召唤与Buff管理器 (SBM); internal name and existing /bsmstatus command unchanged.
- Default-enabled grouped HUD planned; ordinary vanilla and mod buffs group by owner, optional summon/equipment/debuff groups, one shared Companions group with independent pet/light-pet/mount inclusion, optional owner-group inclusion for native banners. Other categories default individual.
- 中文名称采用召唤与Buff管理器；HUD 默认开启，原版及普通 Mod Buff 默认合并；宠物、照明宠物、坐骑独立纳入同一随从合集；旗帜保留原生合集，可选纳入来源分组；其他功能分类默认单独显示。
- No public release; no grouping or summon-order gameplay code in this planning change.
