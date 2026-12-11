# Summon & Buff Manager v4.1.3 - Documentation & Publication Alignment

**Your summons. Your buffs. Your control.**

*Keep what matters, see what matters.*

> v4.1.3 - Documentation & Publication Alignment; package and in-game checks accepted; Workshop v4.1.3 publicly downloadable as confirmed by the maintainer on 2026-12-11. See GitHub Releases for GitHub package availability. / 文档与发行规范统一，编译包及实机专项验收完成；维护者于 2026-12-11 确认工坊 v4.1.3 公开可下载，GitHub 编译包状态见 Releases。
>
> Preceding release: v4.1.2; its Workshop public availability was confirmed by the maintainer. / 上一发行版本为 v4.1.2；维护者已确认该版本工坊公开可用。

## ✨ What's new

- Refine bilingual README, in-game and Workshop descriptions; align feature summaries, usage guidance, compatibility warnings and series links.
- Clarify summon removal predictions, independent HUD grouping, matching loaded capacity and exact-capacity risks; move the v4.1.2 hotfix announcement out of the evergreen Workshop description.
- Add the original collection background to the README and organize shared artwork layers and fixed frame masters without changing image bytes. Preserve curated in-game screenshots.
- Align maintained API and release documentation, preserve historical evidence, and synchronize the shared Development Standard and publication checks.
- Preserve the accepted gameplay behavior, configuration defaults, public APIs, multiplayer scope and Icon v3 artwork.

## 🇨🇳 中文更新日志

- 完善双语 README、游戏内简介及创意工坊描述，统一功能摘要、使用说明、兼容性警告与系列链接。
- 明确召唤物移除预测、独立 HUD 分组、双端加载容量一致性及强制容量风险；将 v4.1.2 临时修复公告移出长期工坊描述。
- 在 README 中引用原始合集背景，规范共享美术图层及固定边框母版的命名与归档，不改变图片字节；保留精选实机截图。
- 统一现行 API 与发行文档，保留历史验收证据，同步共享开发规范及发行检查。
- 保留已验收的游戏行为、配置默认值、公共 API、联机安装范围及 Icon v3 正式美术。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Both-side installation; use matching versions and matching loaded Buff capacity. Capacity changes require a reload. Experimental exact capacity defaults on (risk); back up before lowering capacity. Native mode preserves larger requests. Native HUD integration and experimental HUD compatibility are opt-in; unsupported paths retain native handling. Summon removal forecasts are not guaranteed victims. Server authority and native cancellation rules remain. No additional mod dependencies or universal compatibility guarantee.

双端安装，请保持版本及加载后的 Buff 容量一致。修改容量需重载。实验性强制容量默认开启（风险），降低容量前请备份。原生模式保留较大请求。原生 HUD 集成及实验性 HUD 兼容需主动启用，不支持的路径保留原生处理。召唤物移除预测不保证实际移除对象。保留服务端授权及原生取消规则。无额外模组前置依赖，不保证兼容所有模组。

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases)

After release, update both client and server to matching versions via the existing Workshop subscription or the published `.tmod`. / 正式发行后，通过原有工坊订阅或已发行编译包同步更新客户端与服务端。

## 📋 Validation & release scope / 验收与发行范围

The frozen v4.1.0 Joint III-F core recorded 1013/1013 accepted SBM automated cases at [`71e2dbd`](https://github.com/AnakinHuang/SummonBuffManager/tree/71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db), within the 1,839/1,839 series run; ten native localization paths were EXACT. See the [immutable Core Freeze receipt](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) for the evidence and its limits. These are historical core results, not new v4.1.3 tests.

v4.1.0 Joint III-F 冻结核心在上述提交通过本模组 1013/1013 项自动化用例，系列合计 1,839/1,839，十项原生本地化文件 EXACT。具体证据与边界见不可变核心冻结记录。这些是历史核心验收结果，不是 v4.1.3 新执行的测试。

The v4.1.3 documentation changes retain the previously accepted runtime scope; no new gameplay features are claimed. Shared DS/checker alignment and static document/artwork review are complete. Git tree comparison against the previous release tag confirms unchanged runtime source, native localization and root artwork. All five final release checkers and package inspections passed; the maintainer confirmed Build + Reload, version, descriptions and in-game smoke tests. The independent final binary review matched source resources and the package report. The maintainer confirmed all five v4.1.3 Workshop updates and the collection description update, with v4.1.3 publicly downloadable on 2026-12-11.

v4.1.3 文档变更继承此前已验收的运行时范围，不宣称新增游戏功能。共享 DS/检查器统一及文档、美术静态审查已完成。与上一发行 Tag 的 Git 文件树比较确认运行时源码、原生本地化及根目录美术不变。五模组最终检查器及编译包核验通过；维护者确认 Build + Reload、版本、简介及实机专项测试通过。独立二进制核验与源码资源及采集报告一致。维护者于 2026-12-11 确认五模组 v4.1.3 工坊更新与合集描述更新全部完成，v4.1.3 已公开可下载。

Final package / 最终编译包: `SummonBuffManager.tmod`, 265520 bytes, tML 2026.10.3.1.

SHA256: `f373b671f1c2e9ed055d415cbac39481b962875a7b52dc271d7d770073c2f887`

Accepted build source / 实际受验源码: [`210fbec0`](https://github.com/AnakinHuang/SummonBuffManager/tree/210fbec0730294f3a0bfb99844b0832ae1e8641a). Only publication documentation changed after this build. / 此构建之后仅更新发行文档。

## 🗂️ Previous release / 上一发行版本

[v4.1.2 GitHub release / GitHub 正式版本](https://github.com/AnakinHuang/SummonBuffManager/releases/tag/v4.1.2) / [Archived original release notes / 原始发行说明归档](docs/releases/v4.1.2.md)

The archived notes are preserved byte-for-byte as historical records; their old publication-status wording is not a current availability check. / 归档说明按原始字节保留，历史发行状态措辞不代表当前公开可用性验证。

The v4.1.2 trusted-catalog rich-text hotfix is retained; see [v4.1.1 feature notes / v4.1.1 功能说明](docs/releases/v4.1.1.md). / 保留 v4.1.2 可信目录富文本修复及 v4.1.1 完整功能历史。

## 💬 Feedback & Project Links / 反馈与项目链接

[💻 GitHub / 开源项目主页](https://github.com/AnakinHuang/SummonBuffManager)

[💬 Issues / 问题反馈](https://github.com/AnakinHuang/SummonBuffManager/issues)

[📋 Changelog / 更新日志](https://github.com/AnakinHuang/SummonBuffManager/blob/main/CHANGELOG.md)

[📜 MIT License / 开源协议](https://github.com/AnakinHuang/SummonBuffManager/blob/main/LICENSE) / [Third-party notices / 第三方声明](https://github.com/AnakinHuang/SummonBuffManager/blob/main/THIRD_PARTY_NOTICES.md)

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)
