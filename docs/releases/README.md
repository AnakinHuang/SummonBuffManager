# Release metadata / 发行文档规范

SBM v4.1.1 is the first public stable release (maintainer confirmed). v4.1.2 fixes EVS trusted catalog rich-text presentation without changing gameplay. The earlier 1.0.0 and 2.0.0 milestones and v4.1.0 candidate remain development history.

| Version | Status | Notes |
| --- | --- | --- |
| 1.0.0 / 2.0.0 | Historical development / 历史开发 | [Original notes](development_1.0.0_2.0.0.md) |
| v4.1.0 | Accepted Joint III-F core / 核心验收基线 | [Core commit](https://github.com/AnakinHuang/SummonBuffManager/tree/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db) |
| v4.1.1 | First public release / 首次公开发行 | [Archived notes](v4.1.1.md) |
| v4.1.2 | Rich-text hotfix / 富文本修复 | [Current notes](../../RELEASE_NOTES.md) |

Use `Summon & Buff Manager vX.Y.Z - Update theme` and the shared bilingual publication format. The old developer README remains available [at the accepted core](https://github.com/AnakinHuang/SummonBuffManager/blob/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db/README.md). The original joint test manifest remains immutable and records the historical authored plan, not executed test results; see the separate [Core Freeze acceptance record](https://github.com/AnakinHuang/SummonBuffManager/blob/audit/joint-iii-core-freeze-20261210/docs/core_freeze_v4.1.0_20261210.md).

EVS and SBM first publications are complete. The maintainer confirmed the v4.1.2 hotfix and supplied [SBM Workshop 3854022157](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157). Repository metadata is separate from Git commits.

EVS 与 SBM 均已首发，维护者已确认 v4.1.2 修复并提供 SBM 正式工坊 ID 3854022157。历史验收证据不重写。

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
