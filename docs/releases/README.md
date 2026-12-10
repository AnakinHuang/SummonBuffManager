# Release metadata / 发行文档规范

SBM v4.1.1 is the first public stable release target. The earlier 1.0.0 and 2.0.0 milestones and v4.1.0 candidate are development history, not previous public releases. Do not create a public tag or publish before the coordinated package and publication gates.

| Version | Status | Notes |
| --- | --- | --- |
| 1.0.0 / 2.0.0 | Historical development / 历史开发 | [Original notes](development_1.0.0_2.0.0.md) |
| v4.1.0 | Accepted Joint III-F core / 核心验收基线 | [Core commit](https://github.com/AnakinHuang/SummonBuffManager/tree/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db) |
| v4.1.1 | First public release preparation / 首次公开发行准备 | [Current notes](../../RELEASE_NOTES.md) |

Use `Summon & Buff Manager vX.Y.Z - Update theme` and the shared bilingual publication format. The old developer README remains available [at the accepted core](https://github.com/AnakinHuang/SummonBuffManager/blob/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db/README.md). The original joint test manifest remains immutable and records the historical authored plan, not executed test results; see the separate [Core Freeze acceptance record](https://github.com/AnakinHuang/SummonBuffManager/blob/audit/joint-iii-core-freeze-20261210/docs/core_freeze_v4.1.0_20261210.md).

Publish EVS first after the coordinated gates; obtain its real Workshop ID, update the existing catalog presentation while retaining internal identity, and verify the affected source/catalog/paging and package before SBM publication. Never invent IDs. Then update actual sibling/collection links. Repository metadata is separate from Git commits.

首次发行先完成 EVS，取得真实工坊 ID 后限定更新 SBM 白名单展示并保留内部身份，重新验证受影响范围及编译包后再发行 SBM；实际系列链接及合集随后补齐。历史验收证据不重写。
