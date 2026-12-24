# 守灯人 · 三台电脑如何继续工作

**2026-12-24 迁移完成。** 设计、美术、交接资料、作品集和发布包共用 HAOXI-RTX 上的同一个工作目录。即使父目录叫 Archive，后续开发也直接写这里。

```text
\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design
```

| 从哪里接手 | 打开位置 | 先读 |
|---|---|---|
| 设计电脑 HAOXI-SURFACEP | 上面的共享路径。旧线程里的 `Game_York\SharedWorkFolder` 仍通往这里 | [Agent 入口](README.md)、[工作准则](../AGENT_PROCESS_GUIDELINES.md)、[设计接续](../HOME_ART_RESUME.md) |
| 作品集电脑 HAOXI-MRTX | `\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design\ForDesignPortfolio`。同时保留上一级设计目录以读取原画 | [作品集目录](../ForDesignPortfolio/README.md)、[下一版交接](PORTFOLIO_NEXT_HANDOFF.md) |
| Unity 电脑 HAOXI-RTX | 本机 `D:\GameDev_Design_Archive\TheLanternKeeper2D_Design` | [任务索引](../CommandForAgentToInitialRun/README.md)、[Unity 进度](../TechnicalArt/MENU_UNITY_PROGRESS.md) |

Unity 工程仍在 `\\HAOXI-RTX\UnityProject\TheLanternKeeper2D`。设计仓库与 Unity 仓库独立提交。旧任务中的 `SharedWorkFolder/...` 表示从新设计根目录开始的相对路径。保留课程资料、历史记录及原有网页地址。迁移没有改变游戏流程或验收状态。

## 从 Obsidian、Unity 回到设计审阅 · 2026-12-25

在 Obsidian 打开 `NoteBookmark`，从 `Knowledge Base Home → The Lantern Keeper 2D` 进入[项目索引](file://HAOXI-RTX/d/MyObsidian/NoteBookmark/TheLanternKeeper2D/Knowledge%20Base%20Index.md)和[当前交接](file://HAOXI-RTX/d/MyObsidian/NoteBookmark/TheLanternKeeper2D/The%20Lantern%20Keeper%202D%20Current%20Handoff.md)。知识库用于导航和提炼经验。要确认实施结果，回到下面的原始记录。

| 工作环节 | 读取和回写 |
|---|---|
| Surface 设计端 | 先看[设计接续](../HOME_ART_RESUME.md)，再核对[任务回执](../CommandForAgentToInitialRun/README.md)、[实施进度](../TechnicalArt/MENU_UNITY_PROGRESS.md)和[Unity 工程交接](file://HAOXI-RTX/UnityProject/TheLanternKeeper2D/Docs/PROJECT_HANDOFF.md)。用户验收单独记录。 |
| RTX Unity 端 | 从任务索引进入对应任务。完成后将提交号、实测环境、结果、证据路径与未验证项写回原任务和实施进度，同步 `Docs/PROJECT_HANDOFF.md`。 |
| MRTX 作品集端 | 读取设计与实施记录，检查结果写回[作品集制作状态](PORTFOLIO_PRODUCTION_STATUS.md)。 |

三台电脑各自保留 Codex 对话。RTX 写回后无需等 Surface 开机。回到本机原设计线程时，可直接要求“读取最新任务回执、实施进度和作品集状态，汇总上次审阅后的变化”。共享文件不会自动在另一个线程中发消息。

如果旧线程显示 `W:` 或文件链接无法打开，直接复制下列路径到资源管理器。RTX 本机还可从 `D:\MyObsidian\NoteBookmark` 打开库。

```text
\\HAOXI-RTX\d\MyObsidian\NoteBookmark\TheLanternKeeper2D\Knowledge Base Index.md
\\HAOXI-RTX\UnityProject\TheLanternKeeper2D\Docs\PROJECT_HANDOFF.md
\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design\TechnicalArt\MENU_UNITY_PROGRESS.md
```

从任一工作站运行 `ForAgent\Check-ProjectLinks.ps1` 可只读核对上述文件与交叉链接。在 Surface 上通过旧目录运行时还会核对符号链接。写权限、排版软件及 Obsidian 界面需分开验证。

## 继续开发前

1. 先读当前目录的 `AGENTS.md`。旧线程如果显示旧 UNC 地址，直接打开上面的新路径，重新载入项目。跨电脑请直接连 RTX，避免经设计电脑的兼容链接二次转发。
2. 按用途进入设计或作品集目录。先核对最新状态和用户要求，保留已确认的 Home 背景。已交付的任务只用于查证。Brotli 版的手机验收限于小米 10S Chrome 下载与启动。
3. 同一个设计仓库同时只让一台电脑做 Git 写操作。提交前检查别人正在编辑的文件。网络异常先暂停写入，记录机器、路径和错误，勿另建同名空目录或用 GitHub 较早版本覆盖共享文件。
4. 作品集保留 PDF 和相邻的 `Source`。若排版软件提示丢图，先对照版本目录的 `asset_manifest.json` 和 `Links`。新版本另存并更新 [制作状态](PORTFOLIO_PRODUCTION_STATUS.md)。

## 作品集电脑实测 · 2026-12-25

HAOXI-MRTX 已直接在 RTX 的设计根目录和作品集目录完成读写、读回与清理。DesignCraft 用临时副本验证了修改、保存及重开，Unity 目录仅读取。两项共享检查均通过。详见[实测记录与软件限制](PORTFOLIO_PRODUCTION_STATUS.md)（`fc15ee5`）。

旧快捷方式及部分 Codex 权限记录仍有 Surface 路径。继续工作请从上表的 RTX 路径进入。Surface 关机后的冷启动尚未实测。复查时可在 Surface 已关机的情况下重新打开 MRTX 原项目和线程，确认当前目录、运行以下两项检查，并用 DesignCraft 临时副本验证保存和重开。只清除测试副本，保留 v1 原件。若启动报错，记录失败步骤和具体路径。

## 在作品集电脑复查

在该电脑的原线程里运行以下 PowerShell，或让接手的 Agent 读取本页后运行。它检查入口、32 组图像及其哈希、PDF 与视频，并用独立临时文件验证写权限。成功后在制作状态里记录机器、时间与实际结果。要继续排版时再在所用软件中打开源文件，确认链接与字体。

```powershell
$root = '\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design'
& (Join-Path $root 'ForAgent\Check-ProjectLinks.ps1')
& (Join-Path $root 'ForAgent\Check-PortfolioShare.ps1')
```

## 迁移记录与回退

- 从 HAOXI-SURFACEP 复制整个设计目录，含 `.git`、LFS、本地素材及未跟踪文件。切换前两端 5,779 个文件、9,371,395,384 字节逐个 SHA-256 相同，1,024 个子目录一致。随后提交了素材并更新引用。两份构建日志及三份浏览器缓存仅留在共享盘。
- 已更新三台电脑上引用此目录的 Codex 项目路径记录，含本机 5 条设计线程和 MRTX 3 条作品集线程的工作目录。保留线程 ID、对话和工程分工。已从设计电脑验证旧入口与新路径指向同一仓库。侧栏可能暂存旧名称。
- 32 组素材与清单相符。DesignCraft 21 处、IDML 20 处文件引用已改指 RTX，并逐项确认目标存在。PDF 和相对视频目标保留。设计电脑运行检查脚本通过，包含通过共享路径在作品集目录读写和清除临时文件。随后 MRTX 完成了上方所列实测。原 IDML 的外链在 DesignCraft 导入时失效，现已另存 RTX 兼容副本。
- 迁移前设计提交为 `1498a48`，素材归档为 `7e0c0e1`，Unity 地址变更为 `32d0b39`。2026-12-25 已推送并核对设计仓库至 `7cdbbf2`、Unity 仓库至 `32d0b39`。原始素材、旧日志与历史快照可能记录迁移前地址，先用本页定位。
- **2026-12-25 回退原件已移至 HAOXI-RTX**。如需恢复，请打开 `\\HAOXI-RTX\d\GameDev_Design_Archive\_Backups\TheLanternKeeper2D_Design\Original_from_SURFACEP\TLK_rollback_20261224`。2026-12-25 已移除上一级备份区的重复校验副本。保留的原件含 5,779 个文件，迁移时已通过 SHA-256 校验，清理后复核了相对路径和文件大小。该快照与正式项目同盘。
- 已从设计电脑通过 `SharedWorkFolder` 写入临时文件，在正式目录中读回核对后清除。`SharedWorkFolder` 是指向 RTX 的目录符号链接，删除其内部文件会影响共享原件。需要回退时先停止各端编辑，另存 RTX 新增内容和 Git 状态，核对差异后再切换入口。只修复断链时直接重新关联现有共享目录，勿用旧副本覆盖新成果。
- 设计电脑本地的 `%LOCALAPPDATA%\TheLanternKeeper2D_Design\Migration-20261224` 保存迁移前哈希、复制记录、变更前后的项目路径表及 Unity 和知识库相关文档原件。若桌面应用仍显示旧入口，可重新打开项目并核对该表。无需替换会话数据库。
