# Unity 工作站任务 · 小米 10S 的 Brotli 网页加载对照

2026-12-07 · 已准备交给工作站，等待构建、测试网址及手机反馈。

用户实测小米 10S Chrome 打开《守灯人》会一直停在 Loading，同一手机能加载 Battle Car Arena。11 月 26 日对比两站核心文件约 127 MB 和 67 MB。本轮用同一份《守灯人》内容检验压缩方式对启动的影响。验收目标为手机首次能进入并显示可交互的开始菜单。

1. 读取 Unity 工程 AGENTS.md 和[原发布报告](../ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release/after/Release_Report.md)。在 Unity 仓库 fetch 后，使用远端分支 `codex/web-brotli-test`（已核对发布游戏源 `6adac6ca9d5532c9f646defca38c94255e55070c`）。现用检出有改动时用独立 worktree。沿用 6000.3.24f1、相同场景、资源、模板和 Web Release 设置。
2. 找到发布导出脚本实际设置压缩的位置，防止脚本覆盖界面选择。将该测试构建的 Gzip 改为 Brotli，启用 Decompression Fallback。导出到独立目录，核验实际数据文件的压缩格式和大小，并将相关脚本或设置提交到测试分支。
3. 提供独立 HTTPS 测试地址。正式 Gzip 根网址和旧 Release 是对照及回退入口。GitHub Pages 的一次部署会发布整站，若用同一站的子路径，部署产物须同时包含原版完整文件及独立 brotli-test/ 目录，并核对根路径文件哈希。若无法保证，先使用隔离的预览站点，或回报部署阻碍。保留原 Release 标签和资源。
4. 发布后分别打开两个地址，核验各自下载的 Build 文件及开始菜单。报告两个实测 URL、分支/提交、压缩格式、data/wasm 和核心文件总字节数、首次加载结果。小米可用时，在同机同一网络、相当的冷缓存条件下记录 Chrome 版本、从打开到菜单的耗时和失败时的进度或错误。工作站没有该手机时先返回可访问链接，由用户补测。此次验收范围是 Web 启动。
5. 将回执写到本单末尾，状态分为构建、部署、桌面启动及小米真机结果。若有截图或视频，放 ForDesignScreenshot/2026-12-07_Web_Brotli_Xiaomi10S/。共享包按 DemoBuilds 的归档规则保存，设计仓大文件同步依用户时间安排。

正式对照网址 <https://psamead.github.io/TheLanternKeeper2D/>。测试分支 <https://github.com/psamead/TheLanternKeeper2D/tree/codex/web-brotli-test>。
