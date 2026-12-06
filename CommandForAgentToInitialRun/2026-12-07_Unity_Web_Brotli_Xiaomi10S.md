# Unity 工作站任务 · 小米 10S 的 Brotli 网页加载对照

**项目与执行者**　TheLanternKeeper2D · 网络 Unity 工作站 Codex。负责人负责小米真机复核。
**状态**　Brotli 构建与 HTTPS 部署完成。桌面菜单实测通过，负责人已确认小米 10S Chrome 可下载并运行。
**用途与目标**　发布独立的 Brotli 对照网址，交负责人测试能否在小米 10S Chrome 首次进入可交互的开始菜单。
**依据与输入**　沿用 11-15 发布报告对应的 Unity 游戏源、已有场景与资源。本轮接续已发布的 Web 版，11-15 执行单列作历史。
**共享根目录**　`\\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder`。从 Unity 工程根目录的 AGENTS.md、共享 CommandForAgentToInitialRun/README.md 和共享 TechnicalArt/MENU_UNITY_PROGRESS.md 最新条目核对现场后，执行下列步骤。
**改动范围与现场保护**　Web 测试分支的发布设置、必要的构建或部署脚本及独立测试产物。保留工作站未提交修改、正式 Gzip 网站和原 Release。输出放共享 `DemoBuilds/2026-12-07_Web_Brotli_Xiaomi10S/`。

## 执行步骤与验收

用户实测小米 10S Chrome 打开《守灯人》会一直停在 Loading，同一手机能加载 Battle Car Arena。11 月 26 日对比两站核心文件约 127 MB 和 67 MB。本轮用同一份《守灯人》内容检验压缩方式对启动的影响。验收目标为手机首次能进入并显示可交互的开始菜单。

1. 读取 Unity 工程 AGENTS.md 和[原发布报告](../ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release/after/Release_Report.md)。在 Unity 仓库 fetch 后，使用远端分支 `codex/web-brotli-test`（已核对发布游戏源 `6adac6ca9d5532c9f646defca38c94255e55070c`）。现用检出有改动时用独立 worktree。沿用 6000.3.24f1、相同场景、资源、模板和 Web Release 设置。
2. 找到发布导出脚本实际设置压缩的位置，防止脚本覆盖界面选择。将该测试构建的 Gzip 改为 Brotli，启用 Decompression Fallback。导出到独立目录，核验实际数据文件的压缩格式和大小，并将相关脚本或设置提交并推送到测试分支。
3. 提供独立 HTTPS 测试地址。正式 Gzip 根网址和旧 Release 是对照及回退入口。GitHub Pages 的一次部署会发布整站，若用同一站的子路径，部署产物须同时包含原版完整文件及独立 brotli-test/ 目录，并核对根路径文件哈希。若无法保证，先使用隔离的预览站点，或回报部署阻碍。保留原 Release 标签和资源。
4. 发布后分别打开两个地址，核验各自下载的 Build 文件及开始菜单。报告两个实测 URL、分支/提交、压缩格式、data/wasm 和核心文件总字节数、首次加载结果。小米可用时，在同机同一网络、相当的冷缓存条件下记录 Chrome 版本、从打开到菜单的耗时和失败时的进度或错误。工作站没有该手机时先返回可访问链接，由用户补测。此次验收范围是 Web 启动。
5. 将回执写到本单末尾，状态分为构建、部署、桌面启动及小米真机结果。若有截图或视频，放 ForDesignScreenshot/2026-12-07_Web_Brotli_Xiaomi10S/。共享包按 DemoBuilds 的归档规则保存，设计仓大文件同步依用户时间安排。

正式对照网址 <https://psamead.github.io/TheLanternKeeper2D/>。测试分支 <https://github.com/psamead/TheLanternKeeper2D/tree/codex/web-brotli-test>。

## 工作站回执（执行后填写）

在本节记录 Unity 提交、BuildReport 结果、两版下载量与 HTTPS 链接、桌面实测、手机实测或待测、证据完整路径及阻碍。同步更新共享 `TechnicalArt/MENU_UNITY_PROGRESS.md` 和 Unity 工程 `Docs/PROJECT_HANDOFF.md`。向负责人返回可直接点击的正式对照与测试网址；小米结果以负责人实测补记。


## 2026-12-07 — 小米 10S 网页冷启动压缩对照

正式 [Gzip 对照版](https://psamead.github.io/TheLanternKeeper2D/) 和独立 [Brotli 测试版](https://psamead.github.io/TheLanternKeeper2D/brotli-test/) 均已发布并在桌面 Chrome 冷启动。点击 Play 后均进入序章。真机由负责人补测。

| 项目 | 工作站回执 |
|---|---|
| 构建 | Unity 6000.3.24f1，WebGL IL2CPP Release，原五个场景，Brotli + Decompression Fallback。测试分支 codex/web-brotli-test，构建提交 8e9274486772ee6aafd95600bfe7ae011863b6a4。 |
| 部署 | 同站根路径保留完整 Gzip 文件，brotli-test/ 为测试子目录。发布前后逐文件 SHA256 校验通过，旧版标签和 Release 资源已核对。[Actions 部署](https://github.com/psamead/TheLanternKeeper2D/actions/runs/47682408103)。 |
| 桌面启动 | Chrome 158.0.8127.108，独立全新浏览器配置。Gzip 38.5 秒，Brotli 41.2 秒到首次采样可见菜单。首次 Gzip 因 Web.data.unityweb 的 SSL 传输错误停在 Loading，240 秒超时；表中列出重新冷启动后的结果。 |
| 小米 10S | 工作站未接入该手机。负责人请用同机、同网、相当的冷缓存分别打开两个链接，记录 Chrome 版本、到菜单耗时及点击 Play 的结果；如失败请记录停滞进度或错误。 |

| 核心文件字节数 | Gzip | Brotli |
|---|---:|---:|
| data | 113,314,885 | 102,144,727 |
| wasm | 13,810,956 | 9,777,223 |
| Build 核心文件合计 | 127,266,631 | 112,119,584 |

完整构建报告、ZIP、下载量和哈希清单见 \\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\DemoBuilds\2026-12-07_Web_Brotli_Xiaomi10S 。截图和桌面启动 JSON 见 \\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\ForDesignScreenshot\2026-12-07_Web_Brotli_Xiaomi10S 。

## 负责人实测 2026-12-07

负责人在小米 10S 的 Chrome 上打开 Brotli 测试版，确认下载成功并能运行。记录范围为该设备的下载与启动，启动耗时、触屏操作和完整流程未记录。

[手机 Brotli 测试版](https://psamead.github.io/TheLanternKeeper2D/brotli-test/) · [原 Gzip 版](https://psamead.github.io/TheLanternKeeper2D/)。工作站表格保留测试当时的记录。

Unity 仓库 README 与项目交接文档已推送，提交 41e8394。[GitHub 交接记录](https://github.com/psamead/TheLanternKeeper2D/blob/41e83940adbc6910ac22f6e993813077dd92e30b/Docs/PROJECT_HANDOFF.md#2026-12-07--xiaomi-10s-web-startup-trial)。
