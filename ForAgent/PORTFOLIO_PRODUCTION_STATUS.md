# 守灯人作品集制作状态

## 2026-12-25 · HAOXI-MRTX 迁移后实测

**结论**　HAOXI-MRTX 已直接在 HAOXI-RTX 上读写作品集。DesignCraft 在共享目录另存临时副本、修改图层名、保存、关闭并重开后，修改仍在，5 页及图像链接正常。未关闭 HAOXI-SURFACEP，也未测试关机后冷启动 Codex。不能把直连成功等同于断机验收。

**实测时间**　2026-12-25 01:10–01:22（HAOXI-MRTX 本机，UTC+08:00）。`Check-PortfolioShare.ps1` 于 01:10:58 通过。`Check-ProjectLinks.ps1` 于 01:19:13 通过，核对了 39 个文件链接、6 个 Wiki 链接与 22 条可读路径。

| 路径 | 结果 |
|---|---|
| `\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design` | PASS，读取交接资料，临时文件新建、改写、读回、删除并确认清除。 |
| `\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design\ForDesignPortfolio` | PASS，同样完成读写清理及上述 DesignCraft 实测。 |
| `\\HAOXI-RTX\UnityProject\TheLanternKeeper2D` | PASS，仅读取版本和交接资料，未尝试写入，未改游戏。 |

**Codex 路径**　当前项目的三项数据库根目录均为 RTX。应用列出的两条项目对话保留相同项目关联，工作目录均为 RTX 作品集目录。本机另查到两个内部审查记录，目录也指向 RTX。未改会话和项目关联。旧版 JSON 项目缓存、最近文件、旧信任记录、两条对话的权限记录及本次会话额外写入根仍有 Surface 的 `Game_York\SharedWorkFolder`。旧快捷方式仍可能依赖 Surface。请从上述 RTX 路径进入。未直接改写权限、信任或会话数据库。Windows 沙箱启动报 `0x800705B7`，使用获准的本机进程完成检查，无法认定错误由旧路径导致。SMB 会话枚举权限不足，依据为实际 UNC 读写。Git 跨机所有者不同，仅对本次命令指定了该设计仓库。

**文件与链接**

- PASS　清单 32 组原件和 Links 副本的 SHA-256 全部匹配。5 个 TTF 可读取，5 份 OFL 齐备。DesignCraft 使用随包 Cinzel、EB Garamond 及本机 Courier New。8 个代码快照均非空。原生和 IDML 压缩包 CRC 及 JSON/XML 解析通过，未发现 Surface 素材路径。
- PASS　PDF 19,792,500 字节，5 页 A3 横版，3 种字体均嵌入。5 个书签和 25 个页内跳转目标正确，1 个相对视频目标存在。逐页渲染检查 PDF 和两种原始源文件的 DesignCraft 预览，未见明显空白、缺图或文字截断。原生文件的 21 项图像记录均正常（20 项使用），25 个页链和视频链接在位。两种源文件在 DesignCraft 各有 128 个文本故事、0 溢出、0 缺字体，预检仅有 7 条印刷 RGB 警告。
- PASS　MP4 与录像原件 SHA-256 一致，141,897,246 字节，184.033 秒，含 AVC 视频和 AAC 音轨。作品集 README 和后续交接内的本地目标可达，主站及 Brotli 试玩入口均返回 HTTP 200。未全片播放、测试阅读器唤起视频或重新试玩。
- **修复**　原 IDML 的嵌入图可显示，但 DesignCraft 导入时丢失 UNC 前导斜杠，20 项外部路径均报 missing。另存 [RTX 链接兼容副本](../ForDesignPortfolio/Source/TheLanternKeeper_Portfolio_2026-11-15_v1/TheLanternKeeper_Portfolio_RTX-linked.idml)，仅调整 20 个 LinkResourceURI 的斜杠。逐项比对其余内容一致，重开 20/20 正常。原 PDF、原生文件和原 IDML 未覆盖。测试副本、临时渲染与本轮 InDesign 缓存已清除。
- **FAIL / 未验证**　InDesign 2024 打开两份 IDML 均为 5 页、128 个故事、20 个嵌入图、0 溢出。兼容副本的 20 条图像路径均存在，但两份均报告 EB Garamond 不可用。两份 IDML 都不含交互超链接，不能替代原生文件或 PDF 的导航，未证实由迁移引起。未验证 InDesign 完全等版或再次导出。继续编辑优先使用原生文件。未做 Surface 关机实测、未改变安全设置、未推送。

## 2026-12-24 迁移检查

设计电脑已核对 32 组原图与副本，更新 DesignCraft 的 21 处和 IDML 的 20 处引用。v1 PDF 与版面内容保留。MRTX 线程路径已更新，尚未在该机打开软件复核。详见[迁移记录与检查步骤](NETWORK_HANDOFF.md)。

## 最新用户反馈 2026-11-18

2026-11-18 用户反馈：网络另一台机器上的 Codex 已跑过 Unity，暂未发现问题；作品集制作端 Codex 也已跑过，暂未发现问题。来源为用户本次转述，本地未重新运行。此反馈作为继续工作的可用基线；未指定 EXE/Web、具体提交、测试路线或作品集软件兼容性，不扩写为所有平台及所有细节最终验收。

后续接手与资料维护注意事项见 [资料与经验索引](PROJECT_ARCHIVE_AND_LEARNING.md)。下方保留先前制作和验证记录；其中待审阅说明应结合本次反馈阅读，不自动重开旧任务。

当前状态：2026-11-15 v1 已完成并导出，5 页 A3 横版英文作品集；可编辑制作包、逐页预览、原视频副本已回存共享。待用户审阅版式与文案。Unity 后续发布反馈已收到：网页版已通过浏览器路线，Windows EXE 只验证启动；这些发布验证晚于本 PDF 导出，v1 本身不据此声称实机发布验收。没有修改游戏、原始 PSD/PSB 或共享原图。

## 2026-11-15 首轮制作

用户在阅读交接后授权制作，补充要求：短故事简介；角色、环境/故事版、配件与道具的图文介绍；游戏结构图；机制、碰撞触发、角色控制与页面/章节跳转代码；沿用游戏品牌气质、字体与颜色。

### 页面

1. 故事与概览：正式标题图、无字宣传主视觉、短故事、核心机制、原录屏入口。
2. 角色与道具：Maela 游戏侧面底稿与侧背造型、Soazig 概念、铜灯、完整梯、箱子；左右持灯迭代与拆层适配说明。
3. 环境与故事版：Home/Attic 原画，P2/A1/B2/B4 叙事选图与取舍说明。
4. 游戏结构：Menu → P → Home/A → B/EndCard；六步触发路线、场景承接、点击/跳过逻辑及 RequestAdvance 源码、制作链路。
5. 机制与代码：同轮现在/记忆运行图；角色移动、状态门槛、梯下淡变/阁楼窗口与菜单返回；PlayerController、GameState、EndCardController 短源码。

### 工具与路径

- 排版：DesignCraft headless 引擎，通过命令 API 直接控制；文档尺寸 1190.55 × 841.89 pt，5 个单页。
- 辅助：本机 bundled Python（运行时 bundle 26.1112.11011），Pillow 盘点/预览，PDFium 渲染最终 PDF，pypdf 核对页面、字体和链接。没有调用 Photoshop/InDesign，不声称生成 INDD。
- 正式 PDF：`ForDesignPortfolio/TheLanternKeeper_Portfolio_2026-11-15_v1.pdf`，19,792,500 bytes（约 18.88 MiB）。
- 原生：`ForDesignPortfolio/Source/TheLanternKeeper_Portfolio_2026-11-15_v1/TheLanternKeeper_Portfolio.designcraft`。
- IDML：同目录 `TheLanternKeeper_Portfolio.idml`，可供 InDesign 后续编辑；已在 DesignCraft 重新打开检查，未在 Adobe InDesign 实测。
- 所用图像副本、游戏 OFL 字体/许可、8 份只读源码快照、原视频副本、图片来源/哈希清单、文本提取和验证 JSON 均在该 Source 版本目录。
- 预览：`ForDesignPortfolio/Previews/TheLanternKeeper_Portfolio_2026-11-15_v1/page-01.png` 至 `page-05.png`，另有 overview.jpg。
- 迁移后的共享根目录（2026-12-24）：`\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design`。

### 图片与录像来源

- 全部图像读共享原件、复制到制作包 Links；详细源路径、尺寸与 SHA256 见 `asset_manifest.json`。
- 机制对照采用 `ForDesignScreenshot/2026-11-15_Home_FirstBell_Exploration/after/05_route_both_fixed_hints.png` 与 `06_route_memory_ladder.png`；同轮、近似相同镜头，未使用 11-13 错版背景。
- 结构页 Home/EndCard 来自 `2026-11-15_Home_Pickup_Story_Attic/after/03_fixed_hints.png` 与 `05_endcard_dwell.png`；菜单明确标记为设计 mockup。
- 录像：用户原片 `user_recording_0546_14_full_demo.mp4`，141,897,246 bytes，约 184 秒。仅复制到 Media，未取帧，因此没有新截图时间码或裁切记录；不要求重录。
- 宣传图、源角色/环境、故事版插图与运行图分别标明；没有手工合成人物冒充实机，没有把 B5 码头称为可玩地图。

### 字体、链接与导出验证

- Cinzel Regular、EB Garamond Regular 从本制作包 Document Fonts 读取，OFL 许可随包。代码用本机 Courier New，PDF 已嵌入；不复制 Windows 字体文件，跨非 Windows 编辑需本机具备该字体或另行替换。
- 色彩延续 #1E2633 / #4A5A6E / #E8B45A / #F2EBDD，现有标题图保留白鼬尾纹与装饰系统。
- 所用 20 个图像链接状态正常；截图约 255 PPI，封面约 230 PPI。采用屏幕阅读用途，不宣称所有素材 300 PPI 印刷级。
- 修复 3 处技术说明溢出，最终原生与 IDML 重开均为 0 overset、0 缺字体；IDML 128 个可编辑文本 story，5 页。
- PDF 实际核验 5 个 A3 横版独立页、三种字体全部嵌入、25 个内部章节链接、5 个书签及 1 个相对视频链接。视频目标确实存在；浏览器 PDF 阅读器可能限制本地视频链接，Source README 提供直接打开说明。
- 最终 PDF 已用 PDFium 逐页渲染，5 页均逐页目视核对：未见缺字、比例失真、文字裁断、空白页或覆盖。导出无 warnings。详细结果见 `export_validation.json`。

### 事实边界与后续

- 不填未确认的学生姓名、课程、个人职责；未把项目协作链路写成学生独立完成声明。结构页注明 AI 辅助概念、选图/Photoshop 清理、拆层与 Unity 接入。
- 截至 PDF 导出时，没有编造用户研究、玩家测试、学校评分、上线 URL 或二维码；之后发布的网页地址另记于本节下方。
- 截至 PDF 导出时，Unity 进度尚未附新构建验收；源代码存在不等同 EXE/Web 实跑完成。v1 不宣称新发布完成，后续验收单独记录于下方。
- 下一步是用户审阅首版；有真实院校规范、署名/职责信息、后续验证截图或公开试玩地址后，另存 v2 更新，不覆盖 v1。

## 2026-11-15 Unity 发布反馈（作品集导出之后）

- Unity `main` 已推送至 `a469e412e5867ac488aac5558f17682c4c582ffd`；本次游戏构建源为 `6adac6ca9d5532c9f646defca38c94255e55070c`。
- 已发布并实际浏览器验证的网页 Demo：<https://psamead.github.io/TheLanternKeeper2D/>。报告称自然菜单至 B5、阁楼操作、EndCard 两种返回、重开和刷新路线通过。
- Windows x64 完整包已交付，EXE 启动成功；Windows 游戏内路线、EndCard 和视觉仍因窗口捕获失败而未验证。
- 详细证据：`ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release/after/Release_Report.md`。用户的最终视觉/音频验收仍待完成。
- 首版 PDF 不回改历史文本或页面；后续 v2 可在用户审阅且确认署名、学校规范后，纳入网页地址和这轮新实机截图。
