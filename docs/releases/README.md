# Release metadata / 发行文档规范

Use `Summon & Buff Manager vX.Y.Z - Update theme` and the shared bilingual publication format. The current v4.1.3 notes are in [RELEASE_NOTES.md](../../RELEASE_NOTES.md); the package and in-game checks were accepted on 2026-12-11. See GitHub Releases for current availability. The preceding GitHub package is [v4.1.2](https://github.com/AnakinHuang/SummonBuffManager/releases/tag/v4.1.2). The our team confirmed v4.1.3 publicly downloadable on Workshop and the collection description updated on 2026-12-11. Historical archives retain their original wording and do not establish current availability.

现行 v4.1.3 编译包及实机专项验收于 2026-12-11 完成；上一 GitHub 编译包为 v4.1.2。开发开发团队于 2026-12-11 确认工坊 v4.1.3 公开可下载及合集描述更新完成；GitHub 编译包状态见 Releases。历史归档保留原始口径，不代表当前发行状态。

The v4.1.2 EVS trusted catalog rich-text hotfix is preserved. The v4.1.1 initial Workshop submission and earlier development milestones are separate history.

| Version | Status | Notes |
| --- | --- | --- |
| 1.0.0 / 2.0.0 | Historical development / 历史开发 | [Original notes](development_1.0.0_2.0.0.md) |
| v4.1.0 | Accepted Joint III-F core / 核心验收基线 | [Core commit](https://github.com/AnakinHuang/SummonBuffManager/tree/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db) |
| v4.1.1 | Initial publication / 首次提交 | [Archived notes](v4.1.1.md) |
| v4.1.2 | Rich-text hotfix / 富文本修复 | [Archived notes](v4.1.2.md) |
| v4.1.3 | Package accepted / 编译包验收完成 | [Current notes](../../RELEASE_NOTES.md) |

Use `Summon & Buff Manager vX.Y.Z - Update theme` and the shared bilingual publication format. The old developer README remains available [at the accepted core](https://github.com/AnakinHuang/SummonBuffManager/blob/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db/README.md). The original joint test manifest remains immutable and records the historical authored plan, not executed test results; see the separate [Core Freeze acceptance record](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md).

The our team supplied the real SBM Workshop identity [3854022157](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) and confirmed the v4.1.2 hotfix. Preserve historical acceptance evidence; public visibility is a separate check.

开发团队已确认 v4.1.2 修复及真实工坊 ID，历史验收证据不重写。

## Repository About / 仓库简介

Summon & Buff Manager (SBM) - Buff capacity, summon priority, removal prediction, native Buff collections and status panels. Terraria / tModLoader 1.4.4. Both-side. EN/ZH. No extra mod dependencies.

Website: https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157

Topics: `terraria`, `terraria-mod`, `tmodloader`, `tmodloader-mod`.

Repository About is separate from Git commits. Apply this version-neutral metadata via GitHub About or authenticated GitHub CLI:

```powershell
gh repo edit AnakinHuang/SummonBuffManager --description "Summon & Buff Manager (SBM) - Buff capacity, summon priority, removal prediction, native Buff collections and status panels. Terraria / tModLoader 1.4.4. Both-side. EN/ZH. No extra mod dependencies." --homepage "https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157"
```

## Series presentation / 系列排版

Use the same bilingual heading order and semantic emoji in current publication documents. Workshop sibling rows: Steam Workshop (🎮) first, GitHub (💻) second, collection (🔗) above; canonical MSL, LMC, OTC, SBM, EVS order excluding self. Preserve individual slogans, warnings, credits, native identity, actual versions and historical evidence. Do not change binaries for page formatting.
