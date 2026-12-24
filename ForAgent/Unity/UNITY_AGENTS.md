<!-- 2026-11-15 文档迁移：当前原件在 ForAgent/Unity/UNITY_AGENTS.md；除可点击相对链接外，文内文件路径相对共享根目录。 -->

<!-- 草稿（2026-11-02）：复制到 Unity 项目根目录并改名为 AGENTS.md，供 Codex 每次对话自动读取。保持简短；细节放在下列文档里，需要时再读。 -->

# AGENTS.md — The Lantern Keeper（Unity Demo）

跨机交接见设计目录的 `ForAgent/NETWORK_HANDOFF.md`。查阅 [Obsidian 项目索引](file://HAOXI-RTX/d/MyObsidian/NoteBookmark/TheLanternKeeper2D/Knowledge%20Base%20Index.md) 后，以共享任务回执和 `TechnicalArt/MENU_UNITY_PROGRESS.md` 为实施依据，供 Surface 的设计线程接续。

## 先读（按需，不要一次全读）
1. `SharedWorkFolder/ForAgent/Design/handoff.md` — 项目速览、代码结构、约定
2. `SharedWorkFolder/ForAgent/Design/DEMO_IMPLEMENTATION_PLAN.md` — 范围、机制、台词、实施清单（§7 打勾）
3. `SharedWorkFolder/TechnicalArt/HANDPAINTED_SPEC.md` — 分辨率、尺度、场景层级（§5）、导入设置（§6）、灰盒色块（§7）
4. 改设定前：`SharedWorkFolder/ForAgent/Design/DESIGN_CHANGES.md`

> Unity 项目：`TheLanternKeeper2D`（Unity 6000.3.24f1，已连 GitHub；输入用新 Input System）。设计根目录（2026-12-24） `\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design`。RTX 本机可使用 `D:\GameDev_Design_Archive\TheLanternKeeper2D_Design`。历史任务中的 SharedWorkFolder 表示此根目录，详见 ForAgent/NETWORK_HANDOFF.md。
>
>
> **当前 Unity 交接（2026-12-07）**：先读共享 `CommandForAgentToInitialRun/README.md` 与 `TechnicalArt/MENU_UNITY_PROGRESS.md`。11-15 阁楼、B5 与 EndCard 小修已发布（游戏提交 `6adac6ca`）。12-07 Brotli 网页对照已部署，两版均通过桌面 Chrome 启动，负责人已在小米 10S Chrome 验证下载与启动。当前 Home 背景按用户确认版本保留。报告按设备与测试范围记录证据。

## 固定规格

- **2026-11-15 发布规格**：阁楼靴底基线提高至绿线，联动实体地板、落点与窗触发器。B5 在当前画面直接显示选项。EndCard 的 Back to Menu 和 Quit 均返回 00_StartMenu，开始菜单自己的 Quit 保留。Windows EXE 已验证启动，游戏内路线待验收。原 Gzip 网页已通过 Chrome 路线验证。
- Unity 6.3 LTS，URP 2D，Windows x64 优先交付；随后尝试 Web 构建与 GitHub Pages。游戏内文字只用英文。
- 1920×1080，PPU 100，正交相机 Size 5.4；**不用** Pixel Perfect Camera。
- 相机跟随用 **Cinemachine 3.1.7**（已安装）：Main Camera 挂 `CinemachineBrain`；每个场景一个 `CinemachineCamera`（Lens 正交 5.4）+ `CinemachinePositionComposer` + `CinemachineConfiner2D`。不要自己写跟随脚本。
- 碰撞用 Tilemap：`Collision_Both / _Present / _Memory`（Grid Cell Size 1）；画面用分层美术（L0–L4）。
- 两层世界：`LanternSwitch` 发事件 `OnWorldSwitched(bool isMemory)`；物体挂 `WorldLayerObject`（Present / Memory / Both）；冷暖改 Global Light 2D（现在 #8FA3BF 0.8，记忆 #FFD9A0 1.0）。
- 角色：2D Animation + PSD Importer（`.psb` 骨骼，PPU 200）；剪纸式 Transform 骨骼，动作由 `Assets/_Project/Editor/MaelaAnimBuilder.cs` 生成（数据源 `SharedWorkFolder/TechArtAsset/Characters/Maela/_work/anim_v2/poses.py`），不要手改 .anim。
- **场景结构（11-08）**：`Core_Persistent` 常驻（Maela、Main Camera = 唯一 AudioListener、Cinemachine + Confiner2D、Global Light 2D、EventSystem、`GameState` / `AudioManager` / `LevelLoader` 单例）；关卡（`01_Home` …）叠加加载，只放关卡内容 + `LevelInfo` + `SpawnPoint` + `LevelBootstrap`。菜单、序章、EndCard 是普通场景。不要再用 DontDestroyOnLoad 带音频。
- **Maela PSB 导入规则**：图层 ID / 名字 / 画布尺寸不能变；外框变大时按 Claude 准备的 patched meta（A 路）导入，跑 Tools ▸ Lantern Keeper ▸ **Check Maela Sprite Rects** 必须 PASS，再跑一次 **Realign Maela Sprites**；前后顺序只改 prefab 的 sortingOrder。
- 操作：A/D 或方向键移动（默认跑），Shift 慢走，Space/W/Up 跳，T 拾灯，E 举灯/切换世界（规则见 DEMO_IMPLEMENTATION_PLAN 灯笼切换），Esc 回菜单。当前 Home 镜头参考值为 3.45、阁楼 3.4（2026-11-13 场景记录）；改动前先检查当前场景实际值。
- Home 首次探索（2026-11-15 用户确认）：未持灯时只显示 Press T；拾灯并完整结束/跳过故事 A 后，才可记录第一探索区并按序解锁固定 Broken ladder、第二探索区与固定 Press E。首次有效 E 后保留两条提示直到铃声完整结束，再渐隐并关闭旧探索区，由独立完整梯传送区接手。具体实现与回归依据见 `TechnicalArt/MENU_UNITY_PROGRESS.md` 的 11-15 条目；此处是设计摘要。

## 范围
- 只做 Demo（2026-11-07 缩小）：00_StartMenu → 序章（故事版 P）→ 01_Home（含故事版 A）→ 03_EndCard（故事版 B），4–6 分钟。`02_Harbor` 留给完整版，不进 Build Settings。
- 不做：灯油、检查点、敌人、潮汐、多结局、存档。新增内容先对照 DEMO_IMPLEMENTATION_PLAN §2。

## 工作规则

- **录屏要求更新（2026-11-15）**：用户已有完整录像并确认整体正常，不强制另录一条重复整段流程。只验证本轮改动，按需保存相关截图/短片；Windows EXE 与 Web/Pages 新产物仍实际运行，不能由旧视频推断构建通过。总入口 `SharedWorkFolder/ForAgent/README.md`；作品集制作是另一台设计电脑的职责。

- **运行包与文档检查另行存放（2026-11-15）**：Windows/Web 构建先在工程 Assets 外 `Builds/`，最终完整包与 ZIP 放共享 `DemoBuilds/2026-11-15_FinalDemo/`，不放截图目录，不提交二进制到设计或 Unity 源码主分支。Word 排版 PDF/PNG 放根目录 `.story_document_qa/`。新任务的构建交付路径优先于旧的“所有导出”截图规则。
- **设计文件一律从局域网共享文件夹读取 / 拷贝（11-12 用户要求）**：`\\HAOXI-RTX\d\GameDev_Design_Archive\TheLanternKeeper2D_Design`。任务里写的 `SharedWorkFolder/...`、`TechArtAsset/...` 都指这里，它永远是最新的（比 GitHub 新）。**不要**从 GitHub 克隆、pull、fetch 或下载 raw 文件来取设计内容——GitHub 设计仓库只是给学生看的发布版，常常落后。共享文件夹连不上时停下来汇报，不要改用 GitHub。（Unity 项目自己的 Git / GitHub 照常用。）
- **录屏 / 截图文件的存放位置（11-11 用户要求，必须遵守）**：一律放 `SharedWorkFolder/ForDesignScreenshot/YYYY-MM-DD_主题/`（中间文件放同目录下 `_work/` 子文件夹）。**不要**存到 Videos、Desktop、Downloads、Temp 或其他任何地方——用户找不到。
  - 写共享文件夹失败时（例如 Unity Recorder 不能直接写 UNC 网络路径），改存 Unity 工程根目录的 `TheLanternKeeper2D/_CodexCaptures/YYYY-MM-DD_主题/`（在 `Assets/` 外面；`_CodexCaptures/` 要写进 Unity 的 `.gitignore`，不进 Git），然后自己复制到上面的共享位置。
  - 汇报时写出文件的完整最终路径；如果有文件留在 `_CodexCaptures/`，也要说明。
- **做完任务必须关掉多余场景（11-11 用户要求）**：测试时用 additive 打开 / 加载的场景，结束前全部 Unload / Remove，Hierarchy 里只留一个场景（默认 `00_StartMenu`），并确认没有残留的 DontDestroyOnLoad 测试对象。多个场景同时开着会让编辑器和 Play Mode 慢一倍（用户实测，11-11 那次 Codex 留下了很多场景）。汇报里写一句"Editor 已回到只开 00_StartMenu"。
- 一次只做实施清单里的一项；在 Play Mode 验证后才在 §7 打勾，并 git commit 一次。
- **设计文档回写（2026-11-15）**：完成 Unity 任务后，更新共享 `TechnicalArt/MENU_UNITY_PROGRESS.md`、Unity 工程 `Docs/PROJECT_HANDOFF.md` 与适用的进度 / 实施文档；区分已验证结果、失败和未验证项。若任务单是后续修订，注明被替代的旧行为及仍保留的旧结果，不把“准备任务”写成完成。
- 文本放 ScriptableObject，不写死在脚本里。
- **设计文档回写（2026-11-15）**：完成 Unity 任务后，更新共享 `TechnicalArt/MENU_UNITY_PROGRESS.md`、Unity 工程 `Docs/PROJECT_HANDOFF.md` 与适用的进度 / 实施文档；区分已验证结果、失败和未验证项。若任务单是后续修订，注明被替代的旧行为及仍保留的旧结果，不把“准备任务”写成完成。
- 美术资产只从 `SharedWorkFolder/TechArtAsset/` 拷入 `Assets/Art/`，不改源文件；美术源文件（.psd/.psb）不进 Git。
- 不读、不搜索：`Library/`、`Temp/`、`Logs/`、`obj/`、`Builds/`、`*.meta`；`.unity` / `.prefab` 文件只在必要时读相关片段。
- 报错时只看 Console 里相关的几行。

