# Unity 开始菜单进度记录

## 最新反馈 2026-11-18

2026-11-18 用户反馈：网络另一台机器上的 Codex 已跑过 Unity，暂未发现问题；作品集制作端 Codex 也已跑过，暂未发现问题。来源为用户本次转述，本地未重新运行。此反馈作为继续工作的可用基线；未指定 EXE/Web、具体提交、测试路线或作品集软件兼容性，不扩写为所有平台及所有细节最终验收。

本文件较早记录按时间保留，接手先看日期较新的反馈与报告。无新增 Unity 执行单或本地测试。

更新时间：2026-11-03

## 已完成

- 已将项目根目录 `AGENTS.md` 与共享 `ForAgent/Unity/UNITY_AGENTS.md` 的共享路径占位符替换为实际 UNC 路径。
- 确认仓库已有 Unity `.gitignore` 规则。
- 本地提交 `7d8ffdf Before start menu v1` 已推送；通过 `git ls-remote` 确认远端 `main` 指向该提交。
- 在目标 Unity 6000.3.24f1 Editor 中创建了 `01_StartMenu`、`02_Home`、`03_Harbor`、`04_EndCard`，并按该顺序加入 Build Settings；原 `SampleScene` 保持原样且不在 Build Settings 中。
- 创建了菜单 Canvas、背景/压暗/标题、Play / Settings / Quit 按钮、灯笼选择图标和下划线、设置占位面板，以及三个场景占位文字和 Esc 返回菜单组件。
- 菜单贴图与图标导入设置已核对为 Sprite、Bilinear、Mip Maps 关闭、Uncompressed。
- 菜单脚本已由目标 Editor 导入并编译，相关 Console 错误查询为空。

## 当前阻塞与验证状态

- 2026-11-03：用户已通过 Unity Editor 导入 TMP Essentials；确认 Liberation Sans SDF、EmojiOne、Default Style Sheet 及默认 TMP 字体均可加载。
- 已生成可用的动态 Cinzel SDF（`Assets/_Project/Fonts/Cinzel SDF Generated.asset`），图集和材质有效；75 个常用英文字符可用，六个 TMP 标签均已绑定此字体。
- 首次 Play Mode 截图显示背景为黑色。检查发现 `BG` 与 `LeftDark` 的全屏 RectTransform 纵向锚点反转，导致高度为 -1080；已改为标准全屏拉伸锚点并保存。修正后 1920×1080 Game View 与 `MENU_v1_mock.png` 的布局和视觉构图相符。
- Play Mode 的编辑器输入/事件检查通过：Down 选中 Settings、Enter 打开设置面板、Pointer Enter 高亮 Settings、Play 加载 `02_Home`、模拟 Escape 经 `BackToMenu` 返回 `01_StartMenu`；Quit 在 Editor 中安全输出预期日志。未做真实硬件鼠标操作或独立 Player 构建。
- 旧的不完整 `Assets/_Project/Fonts/Cinzel SDF.asset` 仍在本地但无场景引用。MCP 删除操作被交互保护拒绝；需要从 Project 窗口手动删除后再检查差异和暂存。
- Unity Camera Preview MCP 调用因失效实例 ID 失败；通过 Play Mode `ScreenCapture.CaptureScreenshot` 成功完成 Game View 视觉核对。
- 最终提交 `6aa6dc2 Implement start menu v1` 已创建并推送；`git ls-remote origin refs/heads/main` 确认远端 main 为 `6aa6dc2e4aff159eb2f203771bff9f177edc6584`。首次 HTTP/2/TLS 推送断开，改用 HTTP/1.1 后成功。
- 提交未包含本地旧不完整字体 `Assets/_Project/Fonts/Cinzel SDF.asset`，也未包含 TMP 的 `Examples & Extras`；它们仍显示为未跟踪内容，清理/保留前先由项目所有者确认。

## 后续步骤

1. 如要清理本机，先在 Unity Project 窗口删除旧的不完整 `Assets/_Project/Fonts/Cinzel SDF.asset`（确认无场景引用）；保留 `Cinzel SDF Generated.asset` 与已提交 TMP Essentials。
2. 在 Git 状态中确认 `Assets/TextMesh Pro/Examples & Extras` 是否为有意保留的本地资源；这部分未包含在提交内。
3. 开始下一项工作前重新读取 `AGENTS.md`、当前 handoff 和对应实施范围；完整 UI 清单中的对话框仍未完成。

## 2026-11-03 — 下划线与菜单音效后续

- 按用户反馈修正选中下划线：从 TMP 实际渲染字形边界定位，放在字形下方 8 UI 单位；Play Mode 中测得字形下缘到线顶间距为 8。
- 新增 `ProceduralMenuAudio`：运行时合成短悬停提示音和确认音，通过 `MainMenuController` 上单个 2D AudioSource 播放。没有外部声音素材。
- Play Mode 中触发 Settings 的 pointer-enter 与确认回调；两次检查时 AudioSource 均处于播放状态，Settings 面板正常打开。没有真实鼠标与扬声器人工听测，也没有独立 Player 构建。
- 此次只更新 `01_StartMenu`；不改 Demo 范围或清单勾选状态。旧 Cinzel SDF 与 TMP Examples & Extras 仍是本地未跟踪资源。

## 2026-11-03 — Home 占位标签编号修正

- 按用户要求，只将 `02_Home` 场景中 `PlaceholderLabel` 的可见标题从 `02_Home` 改为 `01_Home`；保留第二行 `Esc → menu`，场景文件名仍是 `02_Home`。
- 已保存目标场景并核对 TMP 文本值。此项仅修改占位文字，不涉及场景切换或 Demo 清单状态。
- 编辑时 `01_StartMenu` 在 Unity Editor 中显示未保存状态；为保护其内存改动，未保存或覆盖该场景。详见本地 `Docs/PROJECT_HANDOFF.md`。

## 2026-11-03 — 用户试玩反馈与下一步（Claude 记录）

- 用户已在 Unity 里保存 `01_StartMenu`，删除旧 `Cinzel SDF.asset` 与 TMP `Examples & Extras`。
- **提示音太电子**，与民俗海边主题不符：`ProceduralMenuAudio` 需替换为自然声（海浪 / 海风作为悬停，轻的木头或黄铜碰响、灯笼“叮”作为确认）。
- **菜单背景音乐**还没有：用户之后制作（参考《妖精丘陵》`AUDIO_PIPELINE.md` 做法：loop OGG，Streaming / Vorbis，AudioSource Loop，音量约 0.6）。
- 顺序：**先完善开始菜单**（音效、背景音乐、可选的雾 / 灯笼呼吸光动效），再开始搭 Home / Harbor 场景。

## 2026-11-03 — 菜单音频 v1 素材就绪（Claude 记录）

- Claude 用代码合成（无采样、无第三方版权）：`BGM_Menu_Gwerz_loop`（80 s，D 多利亚 3/4、72 BPM，竖琴琶音 + 低音持续音，第二遍加木笛旋律）、`AMB_Menu_SeaWind_loop`（60 s）、`SFX_Menu_Hover_Wave_01~03`、`SFX_Menu_Confirm_Lantern`、`SFX_Menu_Back_Wood`。用户试听确认。
- 源文件（带 `_v1`）：`TechArtAsset/Audio/Menu/`；生成脚本 `TechArtAsset/Audio/Menu/_src/synth_menu_audio.py`。
- 已拷入 Unity：`Assets/_Project/Audio/Menu/`（去掉 `_v1` 后缀，未提交）。
- 待 Codex 按 `CommandForAgentToInitialRun/2026-11-03_Unity_SceneRename_MenuAudio.md` 接入：替换 `ProceduralMenuAudio`、BGM + 环境声循环与淡入淡出、Esc 返回音。

## 2026-11-03 — 场景重新编号（决定，待 Codex 执行）

- 用户决定：开始菜单单独用 00，游戏章节从 01 起，文件名与画面编号一致：`00_StartMenu`、`01_Home`、`02_Harbor`、`03_EndCard`。
- 共享文档与 Unity 根目录 `AGENTS.md` 已由 Claude 更新；Unity 内的场景重命名、Build Settings、脚本里的场景名、占位标题由 Codex 按 `CommandForAgentToInitialRun/2026-11-03_Unity_SceneRename_MenuAudio.md` Part A 完成。

## 2026-11-03 — Scene renumbering and natural menu audio (Codex)

- Renamed the four Unity scene assets while preserving their `.meta` GUIDs: `00_StartMenu`, `01_Home`, `02_Harbor`, `03_EndCard`. Build Settings lists the four enabled paths in that order. Main Menu Play targets `01_Home`; Home Escape targets `00_StartMenu`. Harbor and EndCard placeholder titles now match their scene numbers; Home remains `01_Home`.
- Replaced runtime synthesized beeps with imported OGG cues. Hover changes rotate among three clips without repeating consecutively; confirm and Settings-close back cues use their assigned clips. The menu SFX uses one 2D AudioSource.
- Added `MenuMusic` with looping BGM and sea/wind ambience on two 2D sources. Both fade in over two seconds. Play waits for the lantern confirm clip, fades music/ambience out over about one second, then loads `01_Home`.
- Import settings checked in Unity: BGM/ambience Streaming, Vorbis quality 70%, stereo, BGM background loading enabled; SFX Decompress On Load, Vorbis 70%, stereo and preloaded. Start Menu has exactly one AudioListener on Main Camera.
- Play Mode: invoked Play and observed active scene become `01_Home` after confirm/fade; queued an Input System Escape event and observed return to `00_StartMenu`. Observed both menu audio sources playing and fade volumes. Clip triggering was exercised programmatically.
- Not verified: listening through speakers/headphones, music loop point after 80 seconds, perceived balance/click-free loop, or standalone Player build. A second event-system warning appeared when both Start Menu and Home were open additively in the Editor; each scene individually has its own expected EventSystem and AudioListener.
- The Start Menu scene has been saved in Unity. The requested user save confirmation was received; audio commit `be85569` and scene renumber commit `1de8084` are pushed to GitHub `main`.


## 2026-11-03 — Remove Home placeholder overlay

- Cleared the `PlaceholderLabel` TMP text in `01_Home` at the user's request, including the `Esc → menu` helper that appeared over the Start Menu when scenes were loaded additively in the Editor. Saved the scene and verified the label text is empty and the scene is not dirty.
- The screenshot's duplicate AudioListener/EventSystem warnings were caused by both scenes being loaded additively; Start Menu and Home each have one listener/EventSystem in their own scene. Commit `7415565` was pushed to GitHub `main`.

## 2026-11-03 — Fade startup follow-up

- Set the serialized MenuMusic source volumes to zero; `MenuMusic` then fades to the specified 0.6 / 0.45 targets. The scene was saved cleanly.
- A fresh Editor probe confirmed both volumes reached their targets, but then reported `isPlaying == false` and zero output samples. The Settings Escape path closed the panel and started the SFX source. BGM/ambience audibility and sustained playback remain unverified; a focused Game view or speaker listening check is still needed. This probe does not establish whether the condition is Editor focus or runtime behavior.
## 2026-11-03 下午 — 悬停跟手、Play 过渡、Home 占位（Claude 直接改，用户已在 Editor 验证前两版）

- 编辑器里 `01_Home` 曾被叠加打开 → Play 时两场景同跑（Home 字压在菜单上、2 AudioListener / 2 EventSystem）。用户已移除；只开当前场景。
- `MenuAudio.cs`：悬停改为两个专用声道轮换；划到新选项时旧浪声约 15 ms 内切掉、新的从头播（跟随玩家速度）；不划时浪声自然放完。确认音改在 DontDestroyOnLoad 的临时物体上播放，切场景不被截断。
- 悬停浪声 v2：起音即最响（13–35 ms 达峰，v1 要 0.1–0.3 s），长约 0.75 s；v1 移到 `deprecated/audio_2026-11-03/`。Unity 内同名替换（GUID 不变）。
- `MenuMusic.cs` + `00_StartMenu`：PLAY 后不再等确认音放完（原约 3 s + 1 s 淡出），改为 0.5 s 淡出后加载 `01_Home`。
- `01_Home.unity`：恢复两行居中占位字 `01_Home` / `Esc → menu`（游戏内点 PLAY 后才出现），相机背景 #1E2633。
- 以上 Unity 改动**未提交**：提交时还原 `LiberationSans SDF - Fallback.asset`（TMP 自动写入），其余 7 个文件提交。

## 2026-11-03 傍晚 — 悬停 v3 与“停留”状态（Claude 直接改，待用户验证）

- 悬停浪声 v3：开头加 ~10 ms 的“拍石”冲击，5–6 ms 达峰（v2 为 13–35 ms），总长约 0.7 s。v2 移入 `deprecated/audio_2026-11-03/`。
- 停留状态：鼠标停在同一选项上 **1.0 s** 后，浪声以 1.4–2.2 s 随机间隔轻拍（音量 0.42，划过时 0.6）；移出选项、键盘切换、确认 / 返回时结束。参数在 `MenuAudio` Inspector（Dwell 组）可调。
- 改动文件：`MenuAudio.cs`、`MenuItemHover.cs`（加 PointerExit）、`MainMenuController.cs`（`PointerLeft`、键盘不进停留）。仍未提交（同上，Fallback 字体资源不提交）。

- 2026-11-04：用户试听通过——划过的“哒”声（v3 起音冲击）可以，海浪停留机制保留。待 Codex 按 `CommandForAgentToInitialRun/2026-11-04_Unity_Commit_MenuFeel.md` 提交。
- 2026-11-04：编辑模式下选中图标 / 下划线错位（位置只在运行时计算）→ `MainMenuController` 加 `OnValidate` 编辑器预览，按运行时规则摆放第一项；只移动现有物体，不加组件、不发声。
- 2026-11-04：菜单手感改动已提交并推送：da9a7f37de04af3eb51efd7907b89ac9053fd290。Edit Mode 截图确认 PLAY 金色选中、灯图标与下划线位置；Play Mode Console 为 0 errors，直接验证 SceneLoader 在 00_StartMenu 与 01_Home 间切换。MCP 合成 Button.onClick 未完成淡出协程；实际鼠标点击的 Play→Home 仍以用户此前的 Play Mode 验证为准。

## 2026-11-05 — 菜单动效素材就绪（Claude）

- 贴图 `Assets/_Project/Art/Menu/FX/`（Fog_A / Fog_B / LanternGlow）与脚本 `UVScroll.cs`、`LanternGlowPulse.cs` 已放入项目，未提交、未接入场景。
- 预览 `SharedWorkFolder/TechArtAsset/Menu/FX/MENU_FX_preview_v2.mp4` 经用户确认。接入见 `CommandForAgentToInitialRun/2026-11-05_Unity_MenuFX.md`。
- 2026-11-05：菜单雾气与提灯呼吸光已接入并推送：f71483008d8baace8bb608a676d77f1c55093d0f。1920×1080 Play Mode 检查确认双层 UV 运动、3.2 秒呼吸、UI hover/click 命中，Play 加载 01_Home 并返回 00_StartMenu；TMP 字体资源已还原。MCP 使用过期 Camera ID 的捕获失败在 Console 留下一条工具错误，未发现其他项目错误。
- 2026-11-05：Codex 已接入菜单动效（`f714830`）。用户发现雾层下边有硬边 → Claude 重做 Fog_A / Fog_B（上下边缘 alpha 0），`.meta` Wrap V 改 Clamp；未提交，待用户确认后提交。
- 2026-11-05：Fog A/B 贴图边缘透明度修复并推送：dd02e9be74bc149227bcf100dfe5027107f49ba7。用户确认 00_StartMenu 已保存，Play Mode 中硬边已消失；仅提交两张雾贴图及其导入设置（Wrap U Repeat、Wrap V Clamp）。
- 2026-11-05：提交并推送 Cinemachine 3.1.7 包、相机规范与 URP Main Camera 附加数据：204379b3b1a69577101727045c39e3d8f134c4cf。Unity 中仅 00_StartMenu 打开且场景干净；未创建或配置 Cinemachine 相机。
- 2026-11-06：Maela 导入、刚性 cut-out rig 与 Idle 已提交并推送：1517f472a4c56e07e1b6d0f001a52c52a65b6465（导入前检查点 1e1fd7d）。使用任务允许的 Transform 层级 fallback：Character Rig 关闭，15 个指定关节、17 张 Sprite、每张只跟随所属关节，无网格形变；两个空白左臂层按要求跳过。PPU 200，Bilinear，无 mipmap/压缩，Mosaic；原 PSB 未修改。Maela.prefab 足底为根节点 y=0，01_Home 仅保留 (0,-2) 的正常实例；3 秒 Idle、提灯旋转及随灯 Point Light 2D 已接入。为渲染预览将静态 Main Camera z 从 0 改为 -10，添加规格色 #8FA3BF / 0.8 的全局填充光和 Sprite-Lit 材质；无移动/输入/碰撞/相机跟随代码。1920×1080 Play Mode 观察到循环、身体角度与灯光强度变化，角色约 1.59–1.60 单位，正常/镜像及手臂提灯特写未见明显肩肘膝接缝；放大图中部分轮廓有浅色边缘，留给美术复核，未重绘。截图 4 张：ForDesignScreenshot/2026-11-06_Maela_Idle_{NormalAndMirrored,Normal,Mirrored,ArmLantern_Closeup}.png；截图时临时隐藏旧 PlaceholderLabel，退出后原 UI 保留。Recorder 未安装，按任务跳过可选视频。TMP 自动变化已还原；最终 Console 无 Error，之前有一条 Unity AI Account API 超时 Warning。最终仅 01_Home 打开且 clean，镜像测试对象已移除，Git clean。
- 2026-11-06：追补 Unity Recorder 录像：安装 `com.unity.recorder` 5.1.7（Unity 6000.3 兼容发行版），Play Mode 捕获 Maela Idle 5.3 秒 H.264 MP4，1920×1080、30 fps、159 帧，存于 `ForDesignScreenshot/2026-11-06_Maela_Idle_Recorder.mp4`；ffprobe 已核验格式、分辨率、帧率和时长。此安装请求未包含 commit/push，因此 Packages/manifest.json 与 packages-lock.json 保持本地修改。捕获后已回到干净的 01_Home，临时 Editor helper 已移除。

## 2026-11-07 — Maela art v1.1: defringe and lantern flame (Codex)

- Reimported the updated `Maela.psb`. Unity regenerated the sprite subasset IDs, so the prefab's 17 `SpriteRenderer` references were null; reconnected all 17 by their unchanged layer names without changing bones or pivots. The two intentionally empty left-arm layers remain omitted.
- Play Mode check: only `01_Home` loaded; all 17 sprites rendered, the 3-second Idle advanced, lantern Point Light 2D followed the lantern, and the camera rendered at 1920×1080. Console error count was zero. No obvious joint gaps in the rendered screenshot.
- Screenshot: `ForDesignScreenshot/2026-11-07_Maela_Idle_v1.1.png` (1920×1080).
- Unity commit `a6d55819e1edef04db59eb1e72d228e8fab9a559` pushed to `main`; includes PSB, Unity reimport metadata, and prefab sprite-reference updates. Recorder package edits remain uncommitted and were excluded.

## 2026-11-07 — Maela art v1.2: face and shoulder cleanup (Codex)

- Reimported the updated PSB and reconnected four missing sprite references (`Head`, `Hair_Front`, `Hair_Back`, `Coat_Body`) by unchanged layer names. Kept the existing bones and pivots.
- Play Mode: 17 sprites present; 3-second Idle advanced; only `01_Home` loaded; 1920×1080 camera; Console had zero errors. No changes to scene layout.
- Screenshots: `ForDesignScreenshot/2026-11-07_Maela_v1.2_Overview.png` and `ForDesignScreenshot/2026-11-07_Maela_v1.2_HeadCloseup_4x.png` (both 1920×1080; close-up camera zoom 4×).
- Commit `68dc87d4489a356ae770ea3c73b2a4db7eea1ae8` pushed to Unity `main`; includes PSB, Unity reimport metadata, and the four prefab sprite-reference updates. Recorder package modifications remain uncommitted.

## 2026-11-07 — Maela v1 safe colour-only art update (Codex)

- Imported the replacement v1 PSB. Unity regenerated sprite subasset IDs; reconnected all 17 existing prefab renderers by exact layer name. Preserved the v1 rig, bone transforms, and centered sprite pivots; the two intentionally empty left-arm layers remain omitted.
- Play Mode: only `01_Home` loaded; `Maela_Idle` was active; 17 renderers had valid sprite references. Main Camera output was 1920×1080. Visual check showed no doubled eye or visible shoulder gap; white edge fringe was not visible and the lantern glow was clean.
- Screenshots: `ForDesignScreenshot/2026-11-07_Maela_v1safe_Overview.png` (1920×1080) and `ForDesignScreenshot/2026-11-07_Maela_v1safe_HeadCloseup_4x.png` (4× crop from the overview).
- Unity commit `6ec559bc4dea22263eacdebe72cdf30eb5abb83c` pushed to `main`; includes PSB, Unity reimport metadata, and prefab reference updates. No scene diff was needed. Recorder package changes and `_to_delete/` were excluded.

## 2026-11-07 — Maela Run / JumpUp / Fall / Lantern animations (Codex)

- Pre-animation checkpoint: `f73794fc26b3d1d8c04f402b08f68a333669a6a6` (empty marker; existing unrelated working-tree edits were excluded).
- Built and committed `Maela_Run`, `Maela_JumpUp`, `Maela_Fall`, and `Maela_Lantern`; added Animator states and `Speed`, `Grounded`, `VelY`, `RaiseLantern` parameters. The generated `MaelaAnimBuilder.cs` is included for reproducibility. All clip curve paths resolved against the current Maela prefab hierarchy. Unity completed compilation; Console inspection found one unrelated Unity Account API timeout warning and no animation error.
- Play Mode review in `01_Home`, 1920×1080; scene remained clean. No PlayerController exists under `Assets`, so parameter wiring was skipped as instructed. Run, jump peak, fall, and lantern raised were previewed; four Run phase screenshots were also captured:
  - `ForDesignScreenshot/2026-11-07_Maela_Anim_Run_01.png` through `_04.png`
  - `ForDesignScreenshot/2026-11-07_Maela_Anim_JumpUp_Peak.png`
  - `ForDesignScreenshot/2026-11-07_Maela_Anim_Fall.png`
  - `ForDesignScreenshot/2026-11-07_Maela_Anim_Lantern_Raised.png`
- Visual follow-up: Fall reads nearly upright at game size; the Lantern pose shows a small white gap behind the right shoulder. No clear skirt/thigh gap was seen. Please address those in the animation/art source pass; the generated pose source was not hand-edited. PSB, its metadata, prefab sprite positions, and scene layout were untouched.
- Commit `1a65a73` (`Maela: Run / JumpUp / Fall / Lantern animations`) pushed to Unity `main`.

## 2026-11-07 — Maela v1.3 art + animation round 2 (Codex)

- Pre-import checkpoint `b8d50e1` (`Before Maela v1.3`) pushed before forcing the PSB reimport; the scene was already saved and clean. The v1.3 PSB and generated builder updates were kept for the final commit.
- Reimported `Maela.psb` without changing importer settings. Opened `Assets/_Project/Prefabs/Maela.prefab`: all 17 SpriteRenderers retained valid sprites and their local positions/scales; compared the overall placement with the previous committed overview. No prefab, sprite/child position, or scene edits were made.
- Ran `Tools > Lantern Keeper > Build Maela Animations`. Updated Lantern option A: no arm raise, lantern slightly forward, Light2D peaks at 2.6. `MaelaAnimBuilder.cs` was committed with the controller and clip update.
- Recorded `ForDesignScreenshot/2026-11-07_Maela_Anim_r2.mp4` in `01_Home`: idle, run right, run left, jump, fall/land, lantern. `ffprobe`: H.264 + AAC, 1920×1080, 30 fps, 306 video frames, 10.2 s. Local-to-shared SHA256 verified: `7B0B991A068407E39C8F7627DD5985DBB08959E095F441E6B471D97340C0C95F`.
- Close-up Run Scene capture: `ForDesignScreenshot/2026-11-07_Maela_Anim_r2_Run_SceneView.png` (Run sampled at 0.125 s, 410×487 px). Temporary Editor capture helper was removed. Final Editor state: only `01_Home` loaded, not playing, not compiling, scene clean.
- Unity commit `6620fad` (`Maela v1.3 art + anim round 2`) pushed to `main`; includes the v1.3 PSB, regenerated Animator controller/Lantern clip, and updated builder. Recorder package, TMP fallback, AGENTS, and `_to_delete/` changes remain excluded.
- Tool hiccups resolved during capture: Recorder helper initially used obsolete API members; fixed for the installed package. One SceneView request exceeded the supported PPU and one helper compile attempt failed before the corrected capture. No unresolved animation/importer issue remains; Unity also logged an unrelated Account API timeout warning.

## 2026-11-07 — Home playable placeholder room (Codex)

- Added the painted Home background, floor and side-wall colliders, crate, frictionless player physics, PlayerController wiring, Cinemachine follow/confiner, and the specified cool Global Light 2D. Ground top is y=-4.0. No PlayerController source changes; jump velocity is a scene override of 7.6.
- Play Mode: verified walking both directions and jumping onto/off the crate with the configured physics; checked the existing RaiseLantern Animator trigger route. Scene saved clean and Editor returned to Edit Mode.
- Recorded `ForDesignScreenshot/2026-11-07_Home_Playable.mp4` (15 s, H.264 + AAC, 1920×1080, 30 fps). Local/shared SHA256: `8E589F0C4EB00721251E77AA95DDE0A4E7CCC8BDF304C2751D193590C2BE5BB2`.
- Commit `e5edf680` (`Home: playable placeholder room + PlayerController`) pushed to Unity `main`.

## 2026-11-07 — Home camera + Prologue storyboard (Codex)

- Set the `01_Home` Cinemachine orthographic size to **3.8**; kept the existing follow, composer, and Confiner2D setup. Play Mode movement across the room and jumping onto/off the crate were exercised. The specific confiner-edge jitter check was not independently instrumented.
- Added the four-frame placeholder Prologue (`00b_Prologue`) with the specified captions, timing, Ken Burns movement, fades, keyboard/click advance, Esc skip, and transition to `01_Home`. Start Menu Play now enters the Prologue; Build Settings order is `00_StartMenu`, `00b_Prologue`, `01_Home`, `03_EndCard` (Harbor excluded).
- Play Mode: menu → Prologue, caption display and frame advance, Esc → Home were verified. A 40 s H.264 capture was reviewed at 1920×1080, 30 fps and includes the menu, Prologue frames, and playable Home. Shared video: `ForDesignScreenshot/2026-11-07_Prologue_Camera/2026-11-07_Prologue_Flow.mp4`; local/shared SHA256: `CD643D3F31212B1A43A7B4AF553EBE2B8BD6ECF0A6698D96B7AB22122F9CAECC`.
- Commits: `9ece716` (`Home: closer camera`) and `aa2dc4f` (`Prologue storyboard (placeholders) + menu → prologue → home`).

## 2026-11-07 — Home scale correction + Prologue P1 final art (Codex)

- Saved `01_Home`: Maela visual child scale 1.4; Player CapsuleCollider2D 0.63×2.1, offset (0,1.05); jumpVelocity 8 and Rigidbody2D gravityScale 1.7 for the resized crate; lantern outer radius 4.2. Background/ground/wall/confiner scale 0.8 with floor top y=-3.2 and walls at x=±10.08; crate scale 1.4; Cinemachine orthographic size 3.8. Ground check unchanged. Visual height measured about 29% of a 1920×1080 frame.
- Set Prologue P1 to `Assets/_Project/Art/Storyboard/Prologue/SB_P1.png`, matching placeholder importer settings; zoom 1→1.08, pan (0,0)→(-0.15,0.05). P2–P4 remain placeholders.
- Captured/reviewed `ForDesignScreenshot/2026-11-07_Home_Scale_P1/2026-11-07_Home_Scale_P1.mp4`: 42 s, H.264, 1920×1080; shows Start Menu → Prologue storyboard → Home. Shared SHA256: `4B386A0DD3A64B45B20DD313068918F89B6F58753261F04539D2A52220CC917B`.
- Validation limit: Unity loaded the Home scene in Play Mode and framing/ground alignment were inspected. Synthetic keyboard input did not reach the Game View in this desktop session, so controller-driven room traversal, crate jump, E trigger, and confiner-edge jitter were not confirmed; the recording does not demonstrate those interactions.
- Checkpoint `1f45a38` (`Before Home scale fix`) and final commit `cef0bf1f9fff6aa45c87d64058b4e1d3a44a2182` (`Home: Maela ×1.4, room ×0.8; prologue P1 final art`) are on `main`. TMP generated font changes and temporary ProjectSettings change were restored; pre-existing unrelated working-tree edits remain excluded.

## 2026-11-07 — Maela v1.4 legs + Console pass (Codex)

- User confirmed Unity changes were saved; checkpoint `3e026eb` (`Before Maela v1.4`) created before the PSB reimport. Reimported `Assets/_Project/Art/Characters/Maela/Maela.psb` without changing importer settings. Compared prefab and `01_Home` character snapshots before/after: all 17 SpriteRenderers remained valid and the placement snapshot hash stayed `D75FD96481A50798601B7A27A8EC74E5`; no offsets detected.
- Removed the untracked duplicate `Cormorant Garamond Italic SDF.asset` and its `.meta`; Prologue uses the separate Persistent font asset. Forced TMP mesh generation produced 49 visible caption characters.
- Cleared the stale 999+ Console entries. A fresh ~10 s `01_Home` Play Mode run reported 0 logs, 0 warnings, and 0 errors. No `SCALEP1_CRATE_CHECK` or `CRATE_JUMP_RESULT` project-source hits were found.
- Synthetic keyboard input still did not reach Game View, so walking/jump/E could not be exercised. The attempted Animator-preview screen capture stayed static; a Unity render-command retry was rejected by the bridge with `User interactions are not supported for MCP tool calls`. No valid motion video was delivered in this pass; capture remains outstanding.
- No importer setting, sprite child position, repaint, or scene edits were included in this task commit. The pre-existing `01_Home` transform diff and unrelated package/AGENTS/TMP changes remain outside it.

## 2026-11-08 — Maela v1.6 preflight stopped on missing sprite refs (Codex)

- Confirmed Unity target `Application.dataPath=C:/Users/Administrator/Documents/UnityProject/TheLanternKeeper2D/Assets`; active `01_Home` reported clean in the Editor. Checkpoint `d5f4cce` (`Before Maela v1.6`) is local. User asked to preserve the existing `01_Home` edits, so the task's scene-discard step was skipped and that scene remains untouched.
- Saved pre-force snapshot to `TechnicalArt/Maela_v1.6_prefab_snapshot_before.txt` (17 SpriteRenderers with sprite names and world-space bounds centers). It already showed 2 missing sprites: `Hand_L_Sprite` and `Boot_R_Sprite`. Forced PSD reimport with no importer setting edits; result remained 15 valid / 2 missing. Per task stop condition, did not run `Realign Maela Sprites` or edit the prefab. Restored the tracked PSB and removed the incoming realignment JSON; preserved incoming PSB/JSON copies locally at `PrologueCapture/Maela_v1.6_reverted_backup/`. A subsequent tracked-PSB import still reports those same 2 missing references; unresolved and needs review before retrying v1.6.
- Read-only Home geometry while preserving the user's current scene edit: Background center (-1.9156,-0.8494), bounds extents (8.16,3.47), CameraBounds extents (10.08,4.32), walls at x=±10.08, camera orthographic size 3.8. Background no longer matches the bounds polygon and is shorter than the 7.6-unit camera view. No Home repair or runtime navigation was performed. Edit Mode currently shows one enabled Main Camera AudioListener; menu→Prologue→Home Play Mode count/warnings were not tested because the missing-sprite stop condition ended the task.

## 2026-11-08 — Maela v1.6 repaired layer IDs and completed realignment (Codex)

- Follow-up to the earlier preflight entry: the two PSB layer IDs for `Hand_L` and `Boot_R` were corrected in the supplied v1.6 art. Captured the required prefab placement snapshot before reimport; after restoring the PSB importer metadata from Git, forced reimport without changing importer settings. All 17 SpriteRenderers were valid (0 missing).
- Ran `Tools > Lantern Keeper > Realign Maela Sprites` exactly once. Compared all eight configured sprite offsets with before/after world-bound centers; every delta matched the JSON expectation, with maximum discrepancy about 0.000003 px. Saved the post-realignment snapshot at `TechnicalArt/Maela_v1.6_prefab_snapshot_after_realign_2026-11-08.txt`. Visual review against the supplied comparison image showed the expected alignment and no displaced parts.
- `01_Home` background bounds are 20.16×8.64 units, centered at (0,0); CameraBounds and side walls align to those bounds. The Cinemachine Confiner2D references CameraBounds. Orthographic size is 3.8 (7.6-unit view height), which fits within the background. Home remained clean in the Editor.
- Play Mode route check: Start Menu Play loaded `00b_Prologue`; the standard `SceneLoader` then loaded `01_Home`. Each tested scene had exactly one enabled AudioListener on its Main Camera; no duplicate-listener warning appeared. The Prologue was not allowed to finish naturally in this check. No video was requested.
- Unity Console contained stale Unity AI MCP bridge/account warnings plus one rejected SceneView capture request with an unsupported PPU value; no project AudioListener warning was observed. This is not a claim of a globally warning-free Console.
- Editor returned to Edit Mode, not compiling, on `00_StartMenu`; `01_Home` was clean. The v1.6 PSB SHA256 is `6DB0CFB499BFAFFFFA953E5F6B6170B8C49F113D559A655D384C42E238C10256`.

## 2026-11-08 — Maela v1.5 rollback + Home framing restore (Codex)

- Empty pre-change checkpoint `8c0ce2c` (`Before rollback to v1.5`) was created without staging any pre-existing working-tree edits.
- Restored `Maela.prefab` and `Maela.psb.meta` from `d5f4cce`; replaced `Maela.psb` with shared `Maela_v1.5_before_v1.6.psb`; Unity reimported it. Removed `maela_realign.json` and its meta; kept `MaelaSpriteRealign.cs`. All 17 prefab SpriteRenderers are valid. Each prefab sprite rect matches the corresponding imported PSB layer rect:

| Layer / Sprite | Rect (px) |
|---|---:|
| Arm_Lower_R | 33 × 46 |
| Arm_Upper_R | 23 × 70 |
| Boot_L | 36 × 45 |
| Boot_R | 46 × 45 |
| Coat_Body | 138 × 91 |
| Coat_Hem | 116 × 50 |
| Dress | 65 × 35 |
| Hair_Back | 51 × 73 |
| Hair_Front | 51 × 76 |
| Hand_L | 17 × 18 |
| Hand_R | 18 × 11 |
| Head | 101 × 73 |
| Lantern | 39 × 118 |
| Leg_Lower_L | 30 × 37 |
| Leg_Lower_R | 23 × 37 |
| Leg_Upper_L | 20 × 34 |
| Leg_Upper_R | 43 × 34 |

- Rest, Run (0.25 s), JumpUp (0.15 s), and Fall (0.30 s) poses were sampled and visually reviewed; no gaps were visible.
- Restored `Background` to position (-1.9156, -0.8494, 0), scale (0.645, 0.645, 1). Its bounds are 16.254 × 6.966 units, from (-10.0426, -4.3324) to (6.2114, 2.6336). Aligned Ground top, Player bottom, and Crate bottom at y=-3.4294; walls at x=-10.0426 and x=6.2114; CameraBounds and Cinemachine Confiner2D match the background bounds. Cinemachine orthographic size is 3.45 (below the 3.483 maximum).
- Play Mode physics/input check: PlayerController moved to the right boundary and stayed grounded. The crate jump landed with Player bottom y=-1.8844 vs crate top y=-1.8894 (0.005 units). The keyboard Space edge did not register in the MCP-paused frame, so the jump arc was exercised directly with the configured Rigidbody2D velocity; walking used the PlayerController with a virtual D key.
- Invoked the Start Menu Play button; its fade did not advance while Unity's unscaled clock was stationary. Loaded `00b_Prologue` and `01_Home` through the project's `SceneLoader` while in Play Mode. This confirms both scene loads but not the live menu fade/storyboard skip input sequence. Final Editor state: Edit Mode on `01_Home`, scene clean, one enabled AudioListener.
- Console contained prior Unity AI MCP bridge warnings and a rejected capture request; no new project-code error was observed in this pass. Pre-existing AGENTS/TMP font/Recorder package edits were left untouched.
- Final commit `cd0243f` (`Rollback Maela to v1.5 and restore Home framing`) and checkpoint `8c0ce2c` were pushed to Unity `main`; verified `origin/main` at `cd0243f111ae4378cad3f9ffc3a22ccc230f3c2c`.

## 2026-11-08 — Maela v1.6 import trial + Prologue/Home audio v1 (Codex)

- Maela v1.6 path A passed: all 17 imported sprite rects matched expected sizes; prefab had no missing sprite references. Ran the Maela realign action once, visually checked Rest/Run/Jump/Fall/Lantern, and captured `ForDesignScreenshot/2026-11-08_Maela_v1.6_Import/RestPose_Magenta.png` and `Run.png`.
- Maela trial commit `cdc42a1` (`Maela v1.6 import rect fix and realign (path A)`) merged to `main` and pushed; remote ref verified.
- Added Prologue music/sea ambience and Home ambience, crossfaded Prologue audio into Home over 2 s, and added Maela footstep/jump/land/lantern one-shots. All 12 new audio import settings match the requested Streaming/DecompressOnLoad presets at Vorbis q=0.7.
- `01_Home`: Ground y=-3.5225, Crate y=-2.43, Player y=-3.20; saved screenshot `ForDesignScreenshot/2026-11-08_Home_Ground_Line/Home_Rest.png`. Main Camera and Cinemachine settings were preserved.
- Play Mode route Menu → Prologue → Home: one enabled AudioListener in each scene; Prologue music and ambience reached 0.6/0.5 and stopped on Home; Home ambience reached 0.5. Player started grounded; physics drop settled on crate at bottom y=-1.655 vs crate top y=-1.66. Run animation event played through the single Player AudioSource.
- Console review showed existing Unity AI Account/MCP warnings and one MCP camera-preview error; no project audio/listener warning was seen during the route. User should listen for balance and the 96 s loop seam, then record a full run-through with Win+Alt+R.
- Audio commit `fb1958e` (`Prologue/Home audio v1 + Maela SFX; Home ground line`) pushed to `main`; remote ref verified at `fb1958e6010cdfafa988c2a51ba7c2146c826797`.

## 2026-11-08 — Home Ground collision alignment

- In `01_Home`, `Ground` is positioned at `(-1.91, -3.5225, 0)`. `BoxCollider2D` offset remains `(0, 0)`, size `(25.2, 1)`, and Transform scale `(0.645, 0.645, 1)`.
- This gives world collision bounds X `[-10.037, 6.217]`, Y `[-3.845, -3.200]`; the top surface is Y `-3.2`. The shifted horizontal span follows the Home ground/background layout.
- `Crate` collider adjustment: position `(-1.5, -2.43, 0)`, scale `(1.4, 1.4, 1)`, `BoxCollider2D` offset `(0, -0.016816527)`, size `(1.3, 1.0663669)`. Its world bounds are X `[-2.41, -0.59]`, Y `[-3.2, -1.707086]`, so the crate collider bottom meets the Ground top at Y `-3.2`.
- Unity MCP readback confirmed the scene is clean in Edit Mode and both saved collider configurations are present. No Play Mode collision test was run for these adjustments.


## 2026-11-08 — Core_Persistent + additive Home (Codex)

- Added `Core_Persistent` as the owner of Player/Maela, Main Camera/AudioListener, Cinemachine camera and Confiner2D, Global Light 2D, EventSystem, AudioManager, GameState and LevelLoader. `01_Home` now contains only level geometry and its LevelInfo, Spawn_Start and direct-open bootstrap. Ground/Crate collision geometry was preserved.
- Flow is Menu → Prologue → Core → additive Home; Prologue audio playback state transfers to Core audio voices. Escape returns to Menu and unloads both Home and Core. Core is enabled in Build Settings; Harbor remains excluded.
- Editor Play Mode acceptance passed: 6,846 samples with exactly one enabled AudioListener and EventSystem; Home rest/floor, both wall contacts, crate jump/landing, Escape/menu teardown, and direct-open Home bootstrap. Fresh bounded project diagnostics recorded zero warnings/errors. No physical speaker listening or standalone build was performed.
- Commit `76b4163ec849b3867913f95c4391174799f47794` (`Core_Persistent + additive level loading (AudioManager, GameState, LevelLoader)`) pushed; verified remote `main` at the same hash.
- Screenshot: `ForDesignScreenshot/2026-11-08_CoreSplit/Home_Rest_after.png` (1920×1080). Temporary runtime capture settings were restored; Editor returned to Edit Mode.

## 2026-11-08 — Maela v1.6_m, Footstep v4 and Prologue caption (Codex)

- Part 2: Maela v1.6_m import check passed for all 17 expected sprite rectangles; prefab had no missing references. Applied the one supplied realignment (+3.5 px X to `Leg_Upper_L_Sprite`) and requested draw order. Magenta Rest/Run/JumpUp/Fall/Lantern captures and Play Mode state checks showed no visible boot/leg seams; five states and all sprites passed. Screenshots are in `ForDesignScreenshot/2026-11-08_Maela_v1.6m/`. Commit `1d801545a9e331c0680cdbb71e5c81e07d17ee3c` pushed.
- Part 3: Imported the four v4 footstep OGGs with v1 importer settings and changed the Core `MaelaAudio` array to v4. Unity readback matched all four references; v1 source assets remain. Commit `3ae585f30d1f58e20ff6a40369b90c5ee6a54ec6` pushed.
- Part 4: Added per-frame caption anchors/alignment/font scale and word-wrap control. P1 uses anchors `(0.51, 0.36)`–`(0.82, 0.71)`, scale 1.5 and the requested two-line text; P2–P4 retain their original caption content and default bottom-centre layout. Captured/reviewed `ForDesignScreenshot/2026-11-08_Prologue_Caption/P1.png` (1920×1080); exactly two lines appear in the sky and the navigation prompt is unchanged. Commit `d40cce5676e527286dee811960928853efb4b9d4` pushed.
- Final `origin/main` verified at `d40cce5676e527286dee811960928853efb4b9d4`. Complete ordered task commits: `28aae3e` checkpoint, `76b4163` Core/additive levels, `1d80154` Maela v1.6_m, `3ae585f` Footstep v4, `d40cce5` Prologue P1 caption.

## 2026-11-08 — Walk/Run, boot draw order, Prologue P1 caption, Lantern SFX v5 (Codex)

- Part 1 PASS — restored Maela boot sorting (Boot_L 7, Leg_Upper_R 8, Leg_Lower_R 9, Boot_R 10; other listed layers preserved), and reviewed Rest/Run on magenta. Commit `fd2f299c9c59e05052550186c9cba732ae70c69b` pushed to `main`.
- Part 2 PASS — added Walk v2 and Run v4 curves/events and controller transitions; default Run (3.2), Shift Walk (1.8), Walk/Run footstep volumes 0.55/0.7. Play Mode checks covered Walk, Run, switching Run→Walk while moving, and jumping from Run. Eight reviewed magenta frames are in `ForDesignScreenshot/2026-11-08_Maela_WalkRun/`. Commit `f4f60a35552121aef0b780658dde8c3a5a889026` pushed.
- Part 3 PASS — P1 uses `#BFE6E2` with a per-frame TMP underlay (`#0B1A2E`, alpha 0.6, offset (0,-0.5), dilate 0.2, softness 0.6); other frames and shared font material preserved. Reviewed 1920×1080 capture: `ForDesignScreenshot/2026-11-08_Prologue_Caption/P1_moon.png`. Commit `e0b8eecc2407c77a6448fef064a3c5be2cefa704` pushed.
- Part 4 PASS — imported v5 from shared TechArtAsset; local/source SHA256 `74F3E07B702E781D40E9ADAADB0B1DC6F771A4611BBAF9CE85DF51374F024CD0`. Unity readback: DecompressOnLoad, same Vorbis q=0.7 / PreserveSampleRate / preload false as v1; 3.317392 s, stereo, 44.1 kHz. Core_Persistent MaelaAudio now resolves `lanternRaiseClip` to the v5 asset; v1 remains. No physical listening check was performed. The saved Core scene also persists the Part 2 controller migration (`runSpeed=3.2`, `walkSpeed=1.8`) which appeared in the pending scene diff. Commit `8f5869e31f60cbba134ad27633ae0f37bc28d313` pushed; verified remote `main` at the same hash.
- User will record the run-through separately. Pre-existing AGENTS/TMP/font/package edits remain uncommitted and excluded.

## 2026-11-08 — Maela Walk v3 stride match + Prologue P1 contrast (Codex)

- Part 1 PASS — copied Walk v3 keys from shared `poses.py` into `MaelaAnimBuilder.cs`, rebuilt the 1.1 s loop, and moved its second footstep event to 0.55 s. Run/JumpUp/Fall/Lantern clips were unchanged. `walkSpeed` stayed at the starting **0.8 units/s** (Left/Right Shift); Run remains 3.2. Play Mode boot-bottom samples used the live `01_Home` ground top at Y=-3.200 and a ±0.006 contact band: Boot_R t=0.150–0.313 world ΔX=+0.0025 (range 0.0056), Boot_R 0.388–0.513 ΔX=+0.0004 (range 0.0072), Boot_L 0.688–0.888 ΔX=-0.0009 (range 0.0054). Every planted interval stayed below 0.02 units, so 0.8 was retained. Run was measured for information only: Boot_R segments +0.0534 / -0.0250 and Boot_L +0.0277; Run unchanged. Screenshot and measurement note are `ForDesignScreenshot/2026-11-08_Maela_WalkRun/walk_v3_contact.png` and `walk_v3_note.md`. Commit `86c763a76bcdf6d0ca4475292f304c5a8ea2966d` pushed; remote `main` verified.
- Part 2 PASS — P1 caption is `#F0EED1`; the P1-only TMP material instance uses underlay `#0B1A2E` alpha 0.85, offset (0,-0.4), dilate 0.4 and softness 0.45. The 1920×1080 capture `ForDesignScreenshot/2026-11-08_Prologue_Caption/P1_moon_v2.png` was visually reviewed; text separates clearly from the cyan sky, so Face Dilate was not needed. The shared font material was not changed. Screenshot SHA256: `90799ABAEC4956BDC4E883BB4535E6854553D7B99F74058CFE6EFC8FD4E8101B`. Commit `bc5f3dfa5bc1255983cfbd955ff6f098b92ed5ff` pushed; remote `main` verified.
- Part 3 CHECK — searched project C# under `Assets`; no `ContainsSampleSettingsOverride` or `GetOverrideSampleSettings` call sites were found. Current Console query contains no `Unknown platform` entry. No project code change was warranted; the earlier reported spam was not reproduced, so its Inspector/Unity-internal source cannot be confirmed from this run.
- Walk evidence hashes: screenshot `8988B1D199158520FBCAB639EF75EEB3B7162E91D4773E8DCF9CBB346A6ED683`; note `2C6D3ADD99DCEBD2545CB8AB9028E2030E21D2473451877677EB732D040B56B6`.

## 2026-11-08 — Lantern action lock + P1 caption shadow v3 (Codex)

- Part 1 PASS — Maela now uses a dedicated lantern AudioSource with fixed pitch 1.0 and `Play()`. Footstep/jump/land one-shots retain randomized pitch on the original source. E calls `RaiseLantern(true)`, which is accepted only while grounded and blocks repeated E until the configured lantern clip ends (read from `AudioClip.length`: 3.317392 s). During the full lock, horizontal speed and Animator `Speed` are zero; jump and movement input are ignored. `LanternActive` holds the Lantern animation at its final pose until the ring ends, then returns to Idle; the trigger is reset. Play Mode virtual-keyboard check: first E started one ring, E + Right + Space during playback did not retrigger or move, lantern pitch remained 1 while a footstep randomized the normal source to 1.015663, and after the clip the source stopped, Animator returned to Idle, and right movement resumed at 3.2 units/s. Commit `98f2682a` pushed to `main`.
- Part 2 PASS — P1 keeps caption colour `#F0EED1`; underlay is `#0B1A2E`, alpha 0.55, offset `(0,-0.3)`, dilate 0.2, softness 0.65. The 1920×1080 capture `ForDesignScreenshot/2026-11-08_Prologue_Caption/P1_moon_v3.png` was visually reviewed. Runtime P1 material readback showed Face Dilate 0; no shared font material was changed. Screenshot SHA256: `9AAED52A6143DA7EC1244AFA30FE1F3CF971AC123F049AA9DE8BBE2C2F03B7E7`. Commit `0c79f56` pushed to `main`.
- Final Unity Editor state: Edit Mode on clean `00_StartMenu`; temporary Play Mode capture scene/settings were discarded. Existing unrelated AGENTS/TMP/font/package edits remain uncommitted and excluded.
- Additional Animator check — while the ring source was still playing, the Lantern state advanced past normalized time 1.27 (past its 1.1 s pose clip) with `LanternActive=true` and the full lock still active. It remained in Lantern until action completion.
- Capture setup note — the first temporary P1 preview attempt logged one `NullReferenceException` when its non-asset data clone was cleared on Play Mode entry. The successful capture restarted with an asset-backed runtime clone; no project scene was saved. The historical Console entry remains visible.

## 2026-11-11 — Prologue P2–P4 final art (Codex)

- Design repo `TheLanternKeeper_Design` was fetched first and was already current. Imported `SB_P2.png`, `SB_P3.png`, and `SB_P4.png` at 2208×1242 as single Sprites (PPU 100, no mipmaps, CompressedHQ, max 4096, Read/Write off); original placeholders remain.
- Updated `SB_Prologue.asset` P2–P4 sprite links and exact requested Ken Burns values. Captions/text unchanged. P2–P4 use `#F0EED1`, `#0B1A2E` underlay with alpha 0.60 on P2 and 0.55 on P3/P4; soft shadow matches P1. P2 lit window/fog mound remain visible at end; P3 Maela's boots remain inside frame; P4 holds both characters.
- Play Mode: direct Prologue scene through Core_Persistent to additive `01_Home`. Captures: `ForDesignScreenshot/2026-11-11_Prologue_FinalArt/P2_end.png`, `P3_end.png`, `P4_end.png` (1920×1080). Final Recorder MP4 is `Prologue_P1-P4_recorder.mp4`; 1920×1080, H.264, 30 fps, AAC 48 kHz stereo, 30.000 s, ending after Home is loaded (verified at 29.5 s). Recorder could not create the file directly on the UNC share, so the clip was captured locally, trimmed to the requested prologue + Home segment, then copied; source and shared SHA256 match: `A76CBEE01492FEB9A1E5089A77FE3A18E7B89420C1F9DBD2443AE68ED67750CD`.
- Commit `0db0d79170b3e1b33b85300be7c736dfbc24fd64` (`Prologue P2–P4 final art`) pushed; remote `main` verified at the same hash. Included the pending `AGENTS.md` sync. `UniversalAdditionalCameraData` had no uncommitted scene diff. Other font/package edits remain excluded. A temporary Recorder settings asset is left untracked under `Assets/_Project/Data/Storyboard/` with a project-relative output root.
- Editor returned to clean Edit Mode on `00_StartMenu`. No standalone build was run; menu input and Home walking remain manual capture steps.

## 2026-11-11 — Prologue P2–P4 caption layout (Codex)

- Kept P1 unchanged. Updated the per-frame screen-normalized caption anchors: P2 `(0.54, 0.32)`–`(0.72, 0.69)`, P3 `(0.56, 0.63)`–`(0.80, 0.85)`, P4 `(0.40, 0.64)`–`(0.65, 0.86)`. Center alignment, word wrapping, 44 px runtime font, and the requested `#0B1A2E` underlay alphas (P2 0.60; P3–P4 0.55) are retained.
- Play Mode measurement at the end of each Ken Burns move used `TMP_Text.textBounds` transformed into normalized 1920×1080 screen coordinates. All four corners passed for each target frame:
  - P2 PASS — box `(0.540, 0.320)`–`(0.720, 0.690)`; text `(0.547, 0.406)`–`(0.713, 0.604)`; 4 lines.
  - P3 PASS — box `(0.560, 0.630)`–`(0.800, 0.850)`; text `(0.568, 0.666)`–`(0.792, 0.814)`; 3 lines.
  - P4 PASS — box `(0.400, 0.640)`–`(0.650, 0.860)`; text `(0.409, 0.676)`–`(0.641, 0.824)`; 3 lines.
- Reviewed the end-of-move captures: P2 sits in the open fog/sky, P3 uses the upper-right sky with lighthouse overlap as accepted, and P4 stays between Grandma and Maela without touching either face.
- Screenshots saved to `ForDesignScreenshot/2026-11-11_Prologue_FinalArt/P2_caption_v2.png`, `P3_caption_v2.png`, and `P4_caption_v2.png` (1920×1080). Local/shared SHA256 hashes matched for all three.
- Editor returned to clean Edit Mode on `00_StartMenu`. Commit `044cc81` (`Prologue per-frame caption layout`) was pushed to Unity `main`.
- Scope note — P1 was left unchanged as instructed. A diagnostic measurement found its existing rendered text bounds `(0.469, 0.461)`–`(0.861, 0.609)` extend beyond the original anchor box `(0.510, 0.360)`–`(0.820, 0.710)`. P2–P4 are the caption-layout targets in this handoff; P1 needs a separate layout decision if the no-overflow rule is intended to include it.

## 2026-11-11 — Prologue caption layout v3 + Home crate v1 (Codex)

- Prologue P2 anchors: `(0.54, 0.48)`–`(0.71, 0.67)`, runtime font size 37.4 px, 4 lines. End-of-Ken-Burns glyph bounds PASS: `(0.550, 0.491)`–`(0.700, 0.659)` inside the target box. P3 anchors: `(0.50, 0.64)`–`(0.72, 0.80)`, font 37.4 px, 3 lines. Bounds PASS: `(0.506, 0.657)`–`(0.714, 0.783)`. P1/P4 unchanged. Reviewed 1920×1080 captures: `ForDesignScreenshot/2026-11-11_Prologue_FinalArt/P2_caption_v3.png` (SHA256 `76ED7E9B3187B75318CBE13EAEFEB71973A37F4E83CB0A80668EECA7D82911F5`) and `P3_caption_v3.png` (SHA256 `894A1FF2B2343E60E85A4466A013C2BC20C1C030B10FFE466D6D4CA53D338773`). Commit `f1864f3d2b73070782fc3638675f3c3864e1c7b8` pushed; remote `main` verified.
- Replaced the Home placeholder with `Crate_v1.png`; local/shared source SHA256 matches `2257E406C7C2BB6A0D5893024F25C8489CE3BB656470FB4AC763FFEA30104321`. Import settings: Sprite Single, Bottom Center pivot, PPU 400, no mipmaps, Bilinear, CompressedHQ, Read/Write off. At Transform scale `(1.4, 1.4, 1)`, the visible 440 px height remains 1.54 world units, matching the 110 px placeholder at PPU 100. Crate bottom is at the Ground top, Y `-3.2`; Transform position is `(-1.5, -3.2, 0)` with scale unchanged. BoxCollider2D size `(1.09, 1.045)`, offset `(0, 0.5225)` covers the visible 436 px body and the top plank while excluding the rope and transparent side margins. No contact shadow was needed.
- Play Mode at 1920×1080: walking to the crate with D reached and was blocked by its side collider. The player-on-top capture used a temporary runtime placement after the MCP-paused Space edge did not register; collider readback showed the Player feet within 0.005 world units of the crate top with horizontal overlap. A Rigidbody2D jump-off physics pass reached the ground to the right of the crate. This verifies contact geometry and the off-jump path; a natural keyboard jump-on was not independently confirmed in this MCP session. Captures: `ForDesignScreenshot/2026-11-11_Home_Crate/crate_v1_idle.png` (1920×1080, SHA256 `77511D1D4F359C329CEE13D227F093803F5FD517D3D2FCC1E4D47FA35327B324`) and `crate_v1_player_on_top.png` (1920×1080, SHA256 `18BA48E5AE03F4EDE1623E17C0B7338B8EA2644FF25B427594EE1D19E89C8553`). Commit `28e326b597d4e0d88af018944c1bb3b9684c9538` (`Home crate v1 art`) pushed; remote `main` verified.
- Editor returned to clean Edit Mode on `00_StartMenu`. Console check: 0 errors; warnings were existing Unity AI MCP/account warnings and a TMP obsolete-property warning in `StoryboardPlayer`. Unrelated font/package changes and the temporary Recorder settings asset remain uncommitted and excluded.
## 2026-11-11 — Lantern pickup → Storyboard A → EndCard B (placeholders, Codex)

- Added placeholder Storyboard A1–A4 and B1–B5 data, the W lantern pickup and hand-lantern reveal, Home-overlay Story A with player lock, the temporary far-right end trigger, and Storyboard B on `03_EndCard` with Back to Menu / Quit buttons. Back to Menu is serialized and resets `HasLantern` and `MemoryLayer`. Normal B completion leaves B5 and its caption visible under the buttons; Esc skips to the buttons over black.
- Completed two consecutive Play Mode routes: Start Menu → Prologue → Home → W pickup → A → temporary end trigger → B → Back to Menu. The second route started from the returned Start Menu. State readback after return: `HasLantern=false`, `MemoryLayer=false`. Verified B5 and the two visible buttons.
- Captures: `ForDesignScreenshot/2026-11-11_Lantern_StoryA_EndCard/{pickup_prompt.png,A1.png,E_hint.png,B1.png,B5_buttons.png}` (1920×1080). Recorder clips were not made. The placeholder PNGs include baked caption text, so the live caption appears twice until final art replaces them.
- Unity commit `75aec3549a749ca7e9058a9523869dc147ee5e6f` (`Lantern pickup + Storyboard A + EndCard B (placeholders)`) pushed to `main`; remote `origin/main` verified at the commit.

## 2026-11-12 — Storyboard A/B interim art and speed correction (Codex)

- Imported the four LanternOrigin_A images and five Ending_B images from the LAN share (source images are 2048×1152). Assigned them to StoryboardData A1–A4 and B1–B5. Replaced A1–A3 caption-baked placeholders with the caption-free shared versions while keeping their existing asset metadata. Real art uses Sprite Single, PPU 100, Bilinear, mipmaps off, CompressedHQ, max 4096, Read/Write off.
- B5 caption box is `(0.30, 0.70)`–`(0.70, 0.88)`, centered. Runtime glyph bounds PASS at `(0.31, 0.77)`–`(0.69, 0.81)`.
- Speed root cause was `ProjectSettings/TimeManager.asset` serialized `m_TimeScale: 20`; reset it to `1`. Play Mode reported `Time.captureFramerate=0`. Existing `GameState`, `AudioManager`, and `LevelLoader` singleton guards plus `LevelBootstrap`'s loaded-Core check prevented duplicate persistent state. From both `00_StartMenu → 00b_Prologue → 01_Home` and direct `01_Home`, counts were exactly one each for GameState, AudioManager, LevelLoader, StoryboardPlayer, PlayerController, Maela Animator, AudioListener, and EventSystem.
- Stopwatch captures at 1920×1080: Story A 6.001–6.003 s/frame against 6.000 configured; Story B 6.001–6.051 s for B1–B4 against 6.000 configured. Grounded Maela movement measured `2.368 / 0.751 = 3.152` world units/s against configured `3.200`. B5 caption bounds passed.
- Screenshots and evidence: `ForDesignScreenshot/2026-11-12_StoryAB_InterimArt/A1_interim.png`–`A4_interim.png`, `B1_interim.png`–`B5_interim.png`, `B5_bounds.txt`, `StoryAB_timing.txt`, `RuntimeDiagnostics.txt`. Unity Recorder clips: `StoryA_interim.mp4` (26.0 s) and `StoryB_interim.mp4` (33.4 s), both H.264 1920×1080 at 30 fps with AAC audio. Captured locally, copied to the share, and SHA256 verified after copy.
- Unity commit `c91cc8ae4bc0be9a7f4c637ce09430d5e85b0731` (`Storyboard A/B interim art`) pushed; `origin/main` verified at the same hash. This commit includes the updated project `AGENTS.md`.
- Final Editor state: Edit Mode with only `00_StartMenu` open; no Play Mode or runtime test objects remain. Pre-existing unrelated TMP/font/package/EndCard edits and the temporary Recorder settings asset were excluded.

## 2026-11-12 — Storyboard A4/B1 final art, size check, and A/B caption boxes (Codex)

- Re-copied `SB_A4.png` and `SB_B1.png` directly from the LAN `TechArtAsset/Storyboard` sources, keeping Unity filenames and existing metadata/GUIDs. Each source image and imported storyboard texture is 2208×1242; all imported textures use Max Size 4096 and NPOT None. This corrects the prior interim entry's 2048×1152 A/B source-size note.

| Texture | Source pixels | Unity imported pixels | Max Size | NPOT |
|---|---:|---:|---:|---|
| P1 | 2208×1242 | 2208×1242 | 4096 | None |
| P2 | 2208×1242 | 2208×1242 | 4096 | None |
| P3 | 2208×1242 | 2208×1242 | 4096 | None |
| P4 | 2208×1242 | 2208×1242 | 4096 | None |
| A1 | 2208×1242 | 2208×1242 | 4096 | None |
| A2 | 2208×1242 | 2208×1242 | 4096 | None |
| A3 | 2208×1242 | 2208×1242 | 4096 | None |
| A4 | 2208×1242 | 2208×1242 | 4096 | None |
| B1 | 2208×1242 | 2208×1242 | 4096 | None |
| B2 | 2208×1242 | 2208×1242 | 4096 | None |
| B3 | 2208×1242 | 2208×1242 | 4096 | None |
| B4 | 2208×1242 | 2208×1242 | 4096 | None |
| B5 | 2208×1242 | 2208×1242 | 4096 | None |

- Added per-frame A/B caption measurement and clean/end screenshot capture to `StoryboardPlayer`. At each frame's end-of-Ken-Burns pose, `TMP_Text.textBounds` corners were measured in normalized 1920×1080 screen coordinates. All nine frames PASS:
  - A1 box `(0.100,0.440)`–`(0.340,0.680)`; text `(0.105,0.486)`–`(0.335,0.634)`; font 44.0 px, 3 lines.
  - A2 box `(0.540,0.650)`–`(0.780,0.760)`; text `(0.545,0.663)`–`(0.775,0.747)`; font 37.4 px (15% reduction), 2 lines.
  - A3 box `(0.450,0.550)`–`(0.640,0.690)`; text `(0.463,0.553)`–`(0.627,0.687)`; font 39.6 px (10% reduction), 3 lines.
  - A4 box `(0.200,0.370)`–`(0.390,0.580)`; text `(0.214,0.376)`–`(0.376,0.574)`; font 44.0 px, 4 lines. The replaced art leaves the caption on the left, clear of Maela and the raised lantern.
  - B1 box `(0.060,0.620)`–`(0.300,0.850)`; text `(0.084,0.686)`–`(0.276,0.784)`; font 44.0 px, 2 lines. The proposed box reads over the dark upper-left beams and stays clear of the window.
  - B2 box `(0.060,0.390)`–`(0.260,0.610)`; text `(0.072,0.401)`–`(0.248,0.599)`; font 44.0 px, 4 lines.
  - B3 box `(0.400,0.460)`–`(0.650,0.600)`; text `(0.409,0.463)`–`(0.641,0.597)`; font 39.6 px (10% reduction), 3 lines.
  - B4 box `(0.730,0.150)`–`(0.930,0.350)`; text `(0.747,0.151)`–`(0.913,0.349)`; font 44.0 px, 4 lines.
  - B5 box `(0.360,0.750)`–`(0.630,0.880)`; text `(0.370,0.766)`–`(0.620,0.864)`; font 44.0 px, 2 lines.
- Captures at `ForDesignScreenshot/2026-11-12_StoryAB_Final/`: `A1_end.png`–`A4_end.png`, `B1_end.png`–`B5_end.png`, matching `_clean.png` captures, and `CaptionBounds_A.txt` / `CaptionBounds_B.txt`. All 18 screenshots are 1920×1080.
- Unity Recorder clips: `StoryA_final.mp4` (H.264/AAC, 1920×1080, 30 fps, 25.700 s) and `StoryB_final.mp4` (H.264/AAC, 1920×1080, 30 fps, 33.767 s). Both clips were recorded locally, copied to the shared folder, and SHA256-verified against their local originals: A `5280EFDB0282E82A2C444ACF33285F92F944F71021E2EF067AB3D86A55D705B2`; B `F1D275750AC3E3E0FC542EF8FCA9CD95A11B27C2605297439F2731BF5C1CB202`.
- Commit `d9ed6803810d45e4316d5d529caef611f5494e92` (`Storyboard A4/B1 final art + size check + A/B caption boxes`) pushed; `origin/main` verified at the same hash. Editor returned to Edit Mode with only `00_StartMenu` open and caption capture disabled.

## 2026-11-12 — Story polish + Press W + prologue music (Codex)

- Fixed the storyboard advance jump: the outgoing frame now retains its current UV pose on key advance/Esc; only naturally completed frames move to the final Ken Burns pose. Incoming frames still begin at their own start pose.
- Updated all P/A/B caption material settings: face dilation `0.17`, `#F0EED1`, underlay `#0B1A2E` at alpha `0.78`, offset `(0.8, -0.8)`, softness `0.18`. Adjusted A2/A4/B1/B4 to the new markup boxes. P1 keeps its box, wraps to three lines, and uses the maximum allowed 15% type reduction.
- End-of-move bounds: PASS on all 13 frames. Evidence: `ForDesignScreenshot/2026-11-12_Story_Polish/CaptionBounds_{P,A,B}.txt` and `P1_end.png`–`B5_end.png`.
- Moved the B5 buttons into the lower band and reduced the backplate to 520×150 at 0.28 alpha; the entire caption remains visible. `B5_buttons.png` is in the evidence folder.
- Pickup hint is now `Press W` in Cormorant Garamond Italic with a rounded outline and 0.25-second fade in/out. The post-A `Press E` hint uses the matching style and has been raised above Maela. Prompt captures are `press_w.png` and `press_e.png`.
- Prologue audio uses the existing loops at BGM `0.6` and sea ambience `0.5` with a 1.5-second fade-in. On arrival at Home, the BGM fades out and Home ambience crossfades in; runtime readback confirmed Home ambience playing at `0.5`. Story A ducks Home ambience; Story B uses the same BGM and fades it in/out at `0.6`.
- Scripted advance probe: A1 at 30% and A2 at 80%; outgoing UV rectangles were unchanged across advance (maximum delta `0.000000` for both). `SkipContinuity.txt` records the values.
- Play route began at `00_StartMenu`, reached Prologue, and loaded Home; Story A and Story B timelines were also played through. Unity Recorder MP4 clips were not produced in this run; only the requested still captures and runtime/audio checks are recorded here.

## 2026-11-12 — LanternSwitch + ladder + attic greybox (Codex)

- Added `LanternSwitch` with the lantern pickup gate and `OnWorldSwitched(bool isMemory)`. The first switch plays the full 3.317-second bell and locks Maela until it finishes; later switches change immediately and play the bell. E presses during a later bell are ignored. The Present light is `#8FA3BF` at `0.8`; Memory is `#F2C48A` at `0.92`, blended over `0.6 s`.
- Added `WorldLayerObject` modes Present / Memory / Both. Layer colliders change immediately while renderers fade over `0.6 s`.
- Built the Home greybox with a broken Present ladder, full Memory ladder, W/Up to climb, S/Down to descend, Space to leave, first-use memory hint, and broken-ladder hint. Switching to Present while climbing safely drops Maela onto the ground; the Both-layer attic remains walkable.
- Added attic floor/walls/sloped roof/window/lighthouse silhouette, attic camera zone and confiner bounds. Moved the end trigger to `EndTrigger_AtticWindow`; runtime route reached `03_EndCard` when entering it.
- Play Mode checks passed for pickup gating, first and repeat switch timing, ignored E during bell, lighting/layer state, both ladder hints, climbing/gravity, safe drop to Present, attic landing/camera framing, and window exit transition. Captures: `ForDesignScreenshot/2026-11-12_LanternSwitch/` (`present_room.png`, `memory_room.png`, `broken_ladder_hint.png`, `climbing.png`, `attic.png`, `window_trigger.png`). SHA256 was compared for every copied image.
- No Recorder movie was produced in this run; still captures and runtime route checks are available.
- Commit `b61eb3f3f666b5a5e7ce85bc4c08250ecdd9322a` (`LanternSwitch + ladder + attic greybox`) pushed; `origin/main` verified at the same hash. Editor returned to Edit Mode with only `00_StartMenu` open.

## 2026-11-13 — Home 用户实机反馈与新 Unity 交接（当时待实施；后续已完成）

用户录屏和 8 张标注图发现镜头构图/露底、提示尺寸和重叠、故事版过渡透出 Home、旧梯子占位、梯子攀爬动作/阁楼落点、EndCard 按钮内部尺寸及 Home/A 中段音乐等问题。用户确定取消操作攀爬：楼下梯位空置并显示 `Broken ladder` 状态字；钟声后显示完整梯，玩家走到梯下后锁输入，淡出并转移至阁楼梯旁，镜头就位后淡入解锁。拾取键改 T（若冲突再选 Z），按用户标注整体缩小提示。底图使用同一张无梯 Home_Present_v3 并使用既有滤镜表现冷暖。故事版透底与提示重叠先调查实际生命周期、Canvas/遮罩和状态逻辑；不把 Singleton 当作未经验证的修复。配乐先检查/接通现有 Ar Mor Du。

执行入口：`CommandForAgentToInitialRun/2026-11-13_Unity_Home_Review_Art_Transition_Audio.md`。配套问题图、录屏及历史构图参考见 `ForDesignScreenshot/2026-11-13_Home_Review/`。本条是设计/待办交接，不代表 Unity 已改动或验证。

## 2026-11-13 — Home review implementation and Play checks (Codex)

- Starting Unity HEAD was `b61eb3f`; pre-existing dirty TMP font assets, Recorder manifest/lock changes, and four unrelated EndCard serialized values were preserved outside this task's Git staging. Source art came from the shared `TechArtAsset` paths named in the task; four Unity PNG imports matched source SHA256 before import. No PSD/PSB source was changed.
- **1/6 camera and edges — PASS for sampled views.** Home now uses `Home_Present_v3` in both world renderers. Its runtime bounds are center `(-1.92,-0.85)` / extents `(8.13,3.48)`; the Cinemachine confiner uses the art bounds, orthographic size `3.45`, 1920×1080 full camera viewport. Spawn and settled right end screenshots show no bare color edge; attic art stays disabled downstairs and the attic uses a separate confiner, orthographic size `3.4`. A maximum jump at both horizontal extremes was not sampled frame by frame.
- **2 prompt / T — PASS.** Pickup uses actual Input System `T` in the recorded route; W/Up remain jump keys only. Shared hint text/box were reduced (font `2.15`, world offset `2.42`) for T, E, and status. Prompt screenshot: `after/broken_ladder_hint.png`.
- **3 Present broken ladder — PASS.** Removed visible broken greybox and climb component. Present shows only `Broken ladder`; Memory shows `Ladder_Whole_v4` at the same location. Source PNG has 2,235,958 low alpha (1–31) pixels; a visible rectangular residue remains around the scaled Memory ladder. The shared source art was not changed; cleanup of its transparency is still needed.
- **4 story compositing — PASS for sampled frames and routes.** Added an opaque black storyboard backdrop and top-layer incoming crossfade, and suppressed world hints/interactions during stories. P, A, and B ran naturally in a full-flow recording; skip paths were exercised in a second route. A screenshot shows no Home prompt bleed: `after/story_a.png`. Frame-by-frame inspection of every transition and Esc key path remains unverified.
- **5 one prompt — PASS.** Pickup trigger and its prompt disable immediately on pickup. During A no world prompt is active; after A only `Press E` is active. One shared hint arbitrates interaction/status ownership.
- **7 attic entry — PASS for route and grounding.** First bell locked movement for its duration and rejected repeated E; Memory ladder base auto-transitioned through a 0.4 s black fade to `(4.2,3.25)` landing, separate camera bounds, then unlocked. Attic floor colliders were moved to Ground layer so Maela reports grounded at `(4.2,2.72)`. The window at `(7.3,3.25)` led to EndCard in both rounds. Transition-time key mashing at individual video frames was not captured; lock ownership and repeat-bell gating were checked.
- **8 EndCard — PASS.** Button container `390×112`, each button `315×51`, labels `24`; old next/skip hint is hidden at B5. Natural B5 and skipped B both show final artwork and buttons: `after/endcard_natural_b5.png`, `after/endcard_skip_b5.png`.
- **Music — playback/file PASS, listening unverified.** Original ArMorDu clip continues P→Home at Home volume `0.26` with Home ambience `0.5`, ducks under A/bell, then hands its sample position to B at volume `0.6`. One music voice was observed in Home/B. Recorder output `after/home_full_flow.mp4`: 159.1666 s, H.264 1920×1080 30 fps, AAC stereo 48 kHz, 124,477,323 bytes; local/shared SHA256 `151FE5C44D3054B9C2322E363B558808D4B8BD6E27C9A102B0EFB8A73F8EEB30`. Five-second audio windows at 10/50/90/130 s had RMS −21.18/−27.49/−23.31/−20.70 dB, so the file is not silent. An actual listening assessment and loop-seam judgment remain open.
- Two menu-origin Play routes completed through B5, including natural playback, story skip, Back to Menu, and reentry. On round two Home there was one GameState, AudioManager, and Player; returned menu had one AudioListener and EventSystem and zero Players. Final Editor state: Edit Mode, one scene `00_StartMenu`. Screenshots and the video are in `ForDesignScreenshot/2026-11-13_Home_Review/after/`.
- Unity commit `3417fc4baac37dac04c099a506181b0372d3f618` (`Home review: art, interaction, attic and audio`) was pushed to `main`; `git ls-remote origin refs/heads/main` returned the same hash. The first push attempt hit a TLS disconnect; retry with HTTP/1.1 succeeded and remote ref was verified. Unrelated pre-existing local changes remain unstaged.
## 2026-11-14 — Home visual refinement (Codex)

- Started from Unity HEAD `3417fc4`. Pre-existing EndCard serialized values, TMP font assets, and Packages manifest/lock were preserved outside task staging. All source art came from the LAN share. SHA256: Present v1 `D61D03E269FCB404C75448E378444079A966336C5A6E78471E3389D35BC7D047`; Present v3 `53417491023EB9427C7CC73511220AE2E6F5760031325DB6F2C9F43E6561E4CD`; ladder v4 `ADB2CAAEBA60C1342BB6982BB703B21B08DC5CA04833AAF03203110A7FB1D15F`; v5 source and Unity copy `92FF8433C64A13B59BC7A09B55B0BADDA215044C2257ACCBA31372C3A2CC0499`. No PSD/PSB source changed.
- **Pickup prompt PASS.** First trigger entry anchors `Press T` to the ground lantern at world `(-3.00,-0.65)`, 2.15 units above its `(-3.00,-2.80)` transform. It stays there while Maela moves within and outside range. T outside range left `HasLantern=false`; T after returning picked up, hid the prompt, and started Story A. Existing rounded prompt style remains. Evidence: `after/pickup_near.png`, `pickup_within_range_moved.png`, `pickup_after_exit.png`.
- **A1–A4 PASS.** Disabled only `StoryboardA_Canvas/InputHintOutline` in Core. The Next/Skip text and captions remain; P and B use separate canvas instances. The four Play Mode images `after/A1_end.png`–`A4_end.png` show no border. Caption bounds are in `after/CaptionBounds_A.txt`.
- **World art PASS for sampled framing.** Present uses 2520×1080 `Home_Present_v1` with its baked dark ladder. Memory uses 2520×1080 ladder-free `Home_Present_v3` plus independent `Ladder_Whole_v5` and the existing warm filter. Both backgrounds keep center `(-1.92,-0.85)` and world extents `(8.13,3.48)`; the ladder is centered `(2.80,-0.45)` with extents `(0.99,2.90)`. Settled Play Mode Present/Memory/ladder alpha values were `1/0/0` and `0/1/1`. No double ladder, gap or bare edge was visible in `after/present_v1.png` and `memory_ladder_v5.png`. Source v4 PNG and PSD remain untouched.
- **v5 candidate used pending user art approval.** Shared dark/light previews and the 1920×1080 Memory capture show intact rails, holes and rungs without the prior pale rectangle or obvious fringe at the tested scale. Cleanup still reports 10,029 low-alpha pixels; other zooms and displays were not exhaustively inspected. Import: Sprite Single, PPU 100, transparent alpha, Bilinear, no mipmaps, uncompressed, max 8192; existing object scale and position remain.
- **EndCard PASS for tested controls.** B5 and `Six days until Anaon night. To be continued…` remain. Menu: transparent 600×175 root centered at screen `(470,660)`, invisible 500×68 click areas, Cinzel 42, Start Menu colors, lantern icon, underline and end dot. It clears caption and Maela. Natural B reached B5; Esc skipped B to B5. DownArrow selected Quit, UI raycasts hit intended rectangles, pointer enter changed selection, pointer click and Enter returned to Start Menu, and Home reentry reset lantern/memory state. Evidence: `after/endcard_back_selected.png`, `endcard_quit_selected.png`, `endcard_skip_b5.png`, `B5_end.png`, `CaptionBounds_B.txt`. Quit still invokes `Application.Quit`; standalone quit was not run.
- All delivered PNGs were verified at 1920×1080 under `ForDesignScreenshot/2026-11-13_Home_Visual_Notes/after/`. No new video was needed for these static visual checks; the existing 11-13 full-flow recording predates this refinement. Unity's direct `CaptureScreenshot` failed on the UNC path, so in-memory PNGs were written directly to the share. Final Editor: Edit Mode, only clean `00_StartMenu` open, no runtime Player or GameState. No standalone build or physical listening check.

- Unity commit `a84fa6814ddd7f52693b1c6322c65fc88fcfd35f` (`Refine Home world art, pickup hint, and EndCard menu`) was pushed to `main`; `git ls-remote origin refs/heads/main` matched exactly. The four unrelated EndCard scene changes and pre-existing TMP/Packages edits remain unstaged.
- Scope of route verification: Home and EndCard were loaded through SceneLoader during Play Mode; this run did not traverse the attic end trigger in one continuous gameplay route. The previous 11-13 full-flow recording covers the earlier art state only.

## 2026-11-15 — First bell exploration and EndCard position (Codex)

- **Implemented.** Session progress is `Unexplored -> Discovered -> Inspected -> Used`, owned by GameState and reset by menu/new Play session; no disk save. First entry near the original ground lantern shows persistent remote `Broken ladder`; only a later fresh ladder entry adds fixed `Press E`. Multiple Player colliders and a visit before step one cannot auto-complete the next stage. Non-Player entries, story playback, disabled player and control locks do not advance. The first accepted E requires lantern ownership, Story A completion, both exploration steps and the existing control conditions before any audio, animation or layer side effect. Held E is not buffered. Later switches retain existing behavior.
- **Zones / anchors.** `LanternDiscoveryZone` is independent of pickup: center `(-3,-2.9)`, size `(1.2,1.3)`, bounds x `[-3.6,-2.4]`, y `[-3.55,-2.25]`. Ladder inspection center `(2.8,-2.9)`, size `(1.6,1.3)`, bounds x `[2,3.6]`, y `[-3.55,-2.25]`. Both are `isTrigger`. Dedicated Transform anchors hold Press E at `(-3,-0.65,0)` and Broken ladder at `(2.8,-0.65,0)` with the current 2.15 font size/style and SO text. They are independent, do not time out or follow Maela, hide during story/control locks, and restore from progress after A. If both steps precede pickup, Press T is spaced 0.45 units below E so the prompts do not overlap. No colored debug boxes are rendered.
- **EndCard implemented and verified.** Entire `EndCardButtons` group moved from anchored `(470,120)` to `(670,-43)`; its reference-resolution root screen center is `(670,497)` from the bottom left. Visible content including icon is approximately centered at `(570,585)` from the top left, close to target `(566,583)`. Back text glyphs span x444.00-754.21, bottom-origin y501.68-558.29; Quit x444.00-546.94, y431.48-488.10. All text, icon, underline, end dot and invisible button bounds move together. B5 art, caption, fonts, sizes, colors and callback behavior remain. Current backgrounds/texture references, lantern v4 and ladder v5 were not changed.
- **Edge checks PASS.** `after/edge_cases_checks.txt` records actual Input System keys plus physics placements: initial hidden hints/E rejection, ladder-first rejection, multiple child colliders with one remaining inside, fresh reentry, exploration before pickup, no-lantern denial, fixed anchors, A skip recovery, held E across A, first bell lock, duplicate request rejection, later switching, menu reset, natural A retaining only step one, and exploration after pickup. `after/additional_edge_checks.txt` additionally verifies one Player collider spanning both zones cannot skip two steps; locked entry and unlock while remaining inside cannot progress; both hints hide under lock; held E through actual second-zone entry does not execute after unlock.
- **Continuous route / controls PASS.** `after/continuous_route_checks.txt`: normal menu -> natural Prologue -> Home -> actual movement/T -> natural A -> ordered exploration -> actual new E -> exactly one Memory switch -> automatic attic fade -> attic window -> natural B5. No player teleport or forced progression booleans in this recorded route. Natural and skipped B5 positions match. UI raycasts, actual mouse hover, Quit click (Editor only), Back click, keyboard selection and Enter passed at moved coordinates. Standalone Quit was not tested.
- **New delivered evidence.** Eleven PNGs, all verified 1920x1080, and `FirstBell_ContinuousRoute.mp4` are in `\\haoxi-surfacep\Administrator\Documents\MyFlie\AsArtPortfolioTeaching\Game_York\SharedWorkFolder\ForDesignScreenshot\2026-11-15_Home_FirstBell_Exploration\after\`. Video: 121.400 s, H.264 1920x1080 at 30 fps / 3642 frames, AAC stereo 48 kHz, 113460809 bytes. Full FFmpeg decode succeeded; audio mean -23.0 dB, peak -5.4 dB confirms non-silent audio. Local fallback/shared SHA256 matched `45DBEDF20B1EB4FA90506DCC8D918CCFF590F3A78D55169AE79AC4AEA98BB613`. Recorder used the permitted project `_CodexCaptures/2026-11-15_Home_FirstBell_Exploration/` fallback based on the known UNC finalization failure; after verified copying, the local task video was removed. No captures from this run remain locally. This is a new 11-15 recording, not the historical 11-13 video.
- **Corrections / evidence limits.** Initial visual inspection caught cloned TMP transforms returning to origin; dedicated anchor parents fixed it and checks were repeated. The first route reached EndCard but its test driver continued waiting for the destroyed Player's position and timed out; the driver was corrected and the final complete route passed. The Console retains that resolved test-driver timeout, with no new project compile/runtime error observed in the successful rerun. Temporary driver source is archived as `after/_work/FirstBellValidation.cs` and removed from Assets. Input was injected through Unity Input System, not physical hardware. No standalone build or speaker listening assessment was performed. Final layout, audio mix and existing ladder v5 art acceptance await user viewing/listening.
- **Records / publication / cleanup.** Local `Docs/2026-11-15_FirstBell_Exploration.md` and `Docs/PROJECT_HANDOFF.md` updated; shared DEMO_IMPLEMENTATION_PLAN section 7 checked after Play Mode verification. Unity commit `c7ba7f23627ce072206ac7e68b019f42a85228fa` (`Gate first bell behind ordered exploration and move EndCard options`) pushed to `main`; `git ls-remote origin refs/heads/main` matched exactly. The four pre-existing EndCard hunks and TMP/Packages changes remain unstaged. Final Editor: Edit Mode, one clean 00_StartMenu, zero Player/GameState runtime or test objects. Editor 已回到只开 00_StartMenu.
- **Design follow-up 2026-11-15 — implemented in the following section.** The user clarified that exploration must wait until lantern pickup and Story A completion; after A, Maela returns beside the door, then the player re-enters the lantern zone and inspects the ladder zone in order. The two fixed hints remain through the complete first bell and fade only after the ladder appears; their triggers are then retired and the ladder transition zone takes over. The attic reveals with Maela already standing on solid floor and prevents falling downstairs. A1–A4 and B/EndCard have page-specific music and wave/wind cues. The current Home background is approved and was preserved. See the completed implementation and test report immediately below; this paragraph is the original pre-implementation handoff snapshot.
- Task: `CommandForAgentToInitialRun/2026-11-15_Unity_PickupGate_StoryAudio_Attic.md`. Unity commit `a803050` and its Editor validation supersede this waiting status. Speaker listening, physical keyboard/mouse and standalone build remain unverified.


## 2026-11-15 第二轮 — PickupGate / StoryAudio / Attic 已实施及实测

任务：`CommandForAgentToInitialRun/2026-11-15_Unity_PickupGate_StoryAudio_Attic.md`，基线 Unity `c7ba7f2`。本轮取代旧规则中的拾灯前探索与 E 接受立即隐藏提示。当前 Home 背景、EndCard 位置和手绘源图保持。

- 状态层及真实入口同时要求 HasLantern + StoryACompleted；拾灯前实际多次走过两区、按 E 均保持未探索。A 内不预存；自然、Esc、单页快进统一在门边站稳返回，阶段仍为零。多 Player 碰撞体、乱序、按住 E 跨解锁、同帧只进一阶段、回菜单新局重置均通过。
- A4 原因确认：旧 fadeBackAtEnd 先重新揭开 A Canvas，回调才关闭。现在黑幕下清除全部 A 图层/提示并摆放玩家，再揭开 Home；没有删 A4 正常页。检查录像连续 92 帧（末尾 A4 约 2 秒 + Home 前 1 秒），未见无字幕 A4 再出现、旧提示或多余层。调试去字幕捕获已关闭。
- `ReturnAfterStoryA=(-4.7,-3.2,0)`，在原灯位探索 x[-3.6,-2.4] 外。碰撞体脚底按实际 Ground 支撑求解，清零速度/跳跃缓冲，黑幕内同步物理及 Cinemachine。首个 Home 可见样本根节点 (-4.7000,-3.1958)，Grounded=True，控制仍锁定；持灯与朝向保留。
- 首铃完整播放期间两条固定字持续；铃声结束切 Memory，再 .5 秒渐隐。两个旧探索 Collider/组件退出并清占用/订阅。梯子 renderer 全显且 tutorialExited 后才启独立梯区；占区等待、多碰撞体不需退出重入，最多传送一次。后续 E 不复活教学。
- 原阁楼地板 x[2.2,3.4] 存在空洞，已改为连续支撑 x[1.8,10.2]、表面 y=2.725；左右墙/屋顶均为 Ground，两层共用。落点锚点 (4.7,2.725)，首个阁楼可见样本根节点 (4.7000,2.7288)，Grounded=True，控制锁定。逐帧揭幕无可见下坠；真实持续跑、跳、贴左梯口和右边界、切层均未掉回楼下。独立边界测试临时禁用窗口根物件；正常录像窗口始终有效并进入 B。阁楼构图单向锁定。
- 故意把运行时落点移至无支撑处：实际 transition 保持 alpha=1 + ControlsLocked=True，玩家留楼下，并明确报错；未按超时揭幕。该测试运行态已丢弃。
- A/B 逐页配置已写入 StoryboardData.audioCue；取消整段 A duck 和 B5 Stop。ArMorDu 同声源/采样位置连续承接，无新 BGM。共享 `TechArtAsset/Audio/Storyboard/` 已归档独立 wave-only / wind-only 源程序、WAV、OGG、参数 README；风分轨没有 wave/foam helper。原 Home ambience 含远处混合元素，不把它称作纯风。

| 段落 | 音乐 | 环境 | 淡变/停止 | 实测 |
|---|---:|---|---|---|
| A1 | .25→.60 | Home interior .18 | 1 s | 页状态/增益通过 |
| A2 | .60 | Home interior .18 | 1 s | 通过 |
| A3 | .38 | 独立 Waves v1 .55 | 1 s | 通过 |
| A4/跳过目标 | .38 | 无故事浪 | 1 s 后 wave source Stop | 观测 isPlaying=False |
| Home | .26 | Interior .50 | 1 s 恢复 | 通过；首次铃声沿用既有 duck |
| B1–B4 | .60 | 独立 Wind v1 .40 | 1 s | 各页观测通过 |
| B5 自然/跳过 | .60 | Wind .40 | 保持至退出场景 | 两路径均通过，单 music voice |

证据：`ForDesignScreenshot/2026-11-15_Home_Pickup_Story_Attic/after/`。
- `PickupStory_ContinuousRoute.mp4`：自然 Menu/P → 拾灯前 Home → T/A → 门边 → 两步探索 → 完整铃声/渐字 → 阁楼运动/切层 → 窗口 → 自然 B5 停留。Time.timeScale=1，无加速、剪切或改速；133.666633 秒 / 4010 帧，1920×1080 H.264 30 fps，AAC 双声道 48 kHz，121478915 bytes。完整解码成功，音频 mean -21.9 dB、peak -5.2 dB。
- SHA256 本地/共享一致：`064DCF205B7D4BEBBA9A16B47463FA4EA77000D0FF2E73ED4D8C509E50BADA7F`。本地 fallback 视频已删除；本任务 `_CodexCaptures` 无剩余捕获文件。
- `FRAME_REVIEW.md`、`edge_cases_checks.txt`、`continuous_route_checks.txt`、`_work/frame_audit.csv`（1801 连续帧）、`_work/audio_cue_observations.txt`、逐帧 PNG/索引及临时测试源码已归档。独立最终 PNG 均 1920×1080。Assets 测试驱动已移除。
- 成功跑测无新产品编译错误/非预期运行错误。Console 留有一次已修正测试夹具异常（切层重新启用了测试禁用的窗 Collider）与一次故意触发的无支撑落点错误；不宣称 Console 历史记录为空。
- 限制：注入 Unity Input System 事件，不是物理键鼠或独立构建验证。未实际监听扬声器，非静音/音量正确不能称混音音质通过；用户仍需听音和最终位置/美术确认。
- Unity 本地详细记录：`Docs/2026-11-15_Pickup_Story_Attic.md`，同步 PROJECT_HANDOFF / MENU_UNITY_HANDOFF。只定向提交本任务，保留无关 TMP/字体、EndCard 场景、Packages 改动。

Final Editor verification: Edit Mode, not compiling, exactly one clean `00_StartMenu`, zero runtime Player/GameState objects, temporary test scripts absent. Editor 已回到只开 00_StartMenu。

Publication verified: Unity commit `a8030500baab20c7870cfe0dd79d87d28847df65` pushed to `origin/main`; local HEAD equals remote refs/heads/main. Only the 31 task files were committed; the seven pre-existing TMP/font/EndCard/Packages files remain local. Editor 已回到只开 00_StartMenu。

## 2026-11-15 用户复核后续任务（待 Unity 工作站执行）

用户检查 `a803050` 后补充了新的目标门槛和现场表现，不能将上一轮 PASS 视为本轮完成。新任务单：`CommandForAgentToInitialRun/2026-11-15_Unity_Home_StoryGate_Attic_Audio_Followup.md`。用户会在另一台机器手动让 Codex 读取；本地未连接远端 Codex，也未在 Unity 中运行这些新修订。

本轮关键验收：未持灯只显示 Press T；持灯并完成 A 后由门边重新走完原灯位和梯位两个有序碰撞才依次显示固定 Broken ladder / Press E；铃声结束后旧提示与探索碰撞淡出/关闭，再由独立梯区触发传送；A4 不重复露出；角色回门边及阁楼落点正确；阁楼实体边界阻止跌回楼下；A1–A4、B/EndCard 音乐与海浪/海风按用户 cue 生效；EndCard 选项组位置与命中范围确认。

**背景限制**：用户明确说目前铃铛关卡 Home 背景是正确的；较早错误版本只存在于旧录像/截图，不要据此换图或改背景。新任务开始后必须使用当前 Unity 场景/资产验证。

**录像归档**：`ForDesignScreenshot/2026-11-15_Home_FullDemo_Recordings/README.md` 索引一段 184.033 秒历史全流程录像；它不是本轮验收。新证据应该是真实 Play Mode 录制并放到新任务指定目录。该原片约 142 MB，没有 Git LFS 配置/客户端，本次只在工作区归档，不推送此大文件；索引文档可纳入本次文档发布。


## 2026-11-15 最新用户录屏反馈与小修发布任务 已准备

用户认可昨晚录屏版本整体效果，并提出三项小修：阁楼人物脚底行走基线提高至绿线；故事 B5 结束时直接在当前画面显示选项，不再淡黑再重新显示 B5；EndCard 的 Quit 同样返回开始菜单。之后由 Unity 工作站导出完整 Windows x64 可运行包，定向提交并 push Unity 仓库，再尝试 Web 构建及 GitHub Pages 网页试玩。

当前执行入口为 `CommandForAgentToInitialRun/2026-11-15_Unity_AtticBaseline_EndCard_Windows_Web.md`。本地已准备任务与三张用户图，未在 Unity 实施、未导出 EXE、未部署网页。`a803050` 是已知上一轮游戏实现基线；`122e013` 仅更新 Unity 文档链接。用户认可录像整体效果，不等同于此前全部边界、扬声器或独立构建已通过。此前 follow-up 未有新执行报告，其门槛、A4、音频与安全条目并入新单的回归核对，已符合的项目保留。当前 Home 背景继续沿用用户确认版本。

当前任务单：`CommandForAgentToInitialRun/2026-11-15_Unity_AtticBaseline_EndCard_Windows_Web.md`。三张用户图已按原字节归档到 `ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release`（含 README/hash）；`after/` 预留新验收。Word 排版 QA 放 `.story_document_qa/`；运行包另放 `DemoBuilds/`。本地只整理设计/任务/文档，不声称已向工作站发送聊天消息或已启动执行。

| 项目 | 当前状态 |
|---|---|
| 昨晚录像整体效果 | 用户表示基本满意，仍有三项小修 |
| 新任务与参考图 | 已准备 |
| Unity 小修与回归 | 待工作站执行 |
| Windows x64 包与 EXE 实跑 | 未导出、未验证 |
| Unity 新提交与 push | 待工作站执行 |
| Web 构建与 Pages 真实 URL | 未构建、未部署、未验证 |
| 本轮新成品用户验收 | 尚未进行 |


## 2026-11-15 用户澄清录屏与作品集交接 已准备

用户明确表示自己完整录像里的现有流程正常，因此最新任务不再要求 Unity Codex 重录整条带声流程。旧 follow-up 是历史单，不独立重跑；三项小修用对应截图/必要短片验证，Windows 与网页构建仍分别实跑。原录像可供设计与作品集取材，不能说明后来构建通过。

新增 ForAgent/README.md 和 ForAgent/PORTFOLIO_PRODUCTION_HANDOFF.md，供另一台设计电脑通过共享读取并制作 4–5 页 PDF，回存 ForDesignPortfolio；仅资料已准备，作品集未开始制作，Unity 新实施/EXE/Web 状态未改变。

当前设计与 Agent 原件已集中到 ForAgent/Design 和 ForAgent/Unity；Unity 工程 AGENTS.md 已与新规则原件同步。此变动仅文档，不属于 Unity 游戏实现。

## 2026-11-15 Unity implementation and release delivery

Supersedes the prepared-only status above. Implementation **6adac6ca9d5532c9f646defca38c94255e55070c** and Pages workflow **1fb2df14a6c4ca316690375fc2449725c2c978f0** are pushed. Final documentation-only changes do not alter either built game.

- Attic floor/safe landing Y **3.295**, +.57; window trigger center **3.82**. Same camera/pose measurement: grounded root 3.29999, visible boot line **84.985%** from viewport top. Downstairs/background/camera preserved.
- B5 retains current artwork/caption/camera pose and directly enables options. Natural/advance/Skip and input-release guard passed. Both EndCard Back to Menu and Quit reset and return to Start Menu; all four Editor mouse/keyboard cases passed.
- Editor full route and gates, bell/hints, attic support/walk/run/jump/layers/boundaries and reset passed. B5 continuous short clip: `after/B5_ContinuousFinish.mp4`, 16.3333 seconds. Subjective listening and owner approval remain pending.
- Complete Windows x64 non Development build and ZIP delivered with BuildReport, 0 errors, CRC/hash verification. Actual EXE startup succeeded; native screenshot capture timed out, so Windows gameplay, EndCard returns, reset and visuals remain unverified. No Editor result substitutes for this check.
- Web build succeeded, 0 errors. Local HTTP route passed. Pages deployed and **actual HTTPS natural menu-to-B5, both return choices, replay reset, advance/Skip, attic controls and refresh passed** in Chrome. Browser audio context activated; physical listening/hardware acceptance is separate.

Play: https://psamead.github.io/TheLanternKeeper2D/
Deployment: https://github.com/psamead/TheLanternKeeper2D/actions/runs/43675728069

Full packages, ZIPs, BuildReports and hash manifests: `DemoBuilds/2026-11-15_FinalDemo/`. Windows ZIP 153,525,239 bytes / SHA256 `6cff576047ffed445aa1b3daf304c69c11e5c7ba2fb82681f1f10d20e57441d2`; Web ZIP 126,633,577 bytes / SHA256 `d38f1053f570755b394e0fe3311c9afffdd0adf6f5b1df12e1c33fb2e4d48206`. Web uses gzip fallback and no threads; release/Pages artifact avoids storing the >100 MiB data file in main.

Detailed report: `ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release/after/Release_Report.md`, with screenshots/video and `_work` logs/hash manifests. Local `Docs/PROJECT_HANDOFF.md`, README, release record, shared task status and knowledge-base handoff updated. Unrelated AGENTS/TMP/fonts/EndCard scene/package changes remain unstaged. Final source/remote hash evidence: `after/_work/final_git_verification.txt`.

Editor verified Edit Mode, one clean StartMenu, zero runtime Player/GameState. Browser/server stopped. Editor 已回到只开 00_StartMenu。All 58 capture files are hash-verified on the share; duplicate local files remain in `C:\Users\Administrator\Documents\UnityProject\TheLanternKeeper2D\_CodexCaptures\2026-11-15_AtticBaseline_EndCard_Release\` because automatic approval review blocked deletion.

## 2026-11-15 本地复核发布回报

设计端复核 Unity 仓库 GitHub `main`：远端已推进至 `a469e412e5867ac488aac5558f17682c4c582ffd`，与 Unity 工作站归档的 `final_git_verification.txt` 一致；该提交只追加 README/Docs 发布记录，游戏构建来源仍为 `6adac6ca9d5532c9f646defca38c94255e55070c`。因此 Unity 已完成 Git push。

作品集工作站已将 5 页 A3 横版 PDF、DesignCraft 原生文件、IDML、源素材包和页面预览写回共享目录。Unity HTTPS 网页路线及两个 EndCard 返回已通过浏览器报告；Windows EXE 只确认启动，游戏内路线因窗口捕获超时未能验证。两边的详细反馈分别见 `ForDesignScreenshot/2026-11-15_AtticBaseline_EndCard_Release/after/Release_Report.md` 与 `ForAgent/PORTFOLIO_PRODUCTION_STATUS.md`。用户实机验收仍待完成。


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

## 2026-12-07 负责人小米 10S 真机复核

负责人在小米 10S 的 Chrome 上打开 Brotli 测试版，确认下载成功并能运行。记录范围为该设备的下载与启动，启动耗时、触屏操作和完整流程未记录。

[手机 Brotli 测试版](https://psamead.github.io/TheLanternKeeper2D/brotli-test/) · [原 Gzip 版](https://psamead.github.io/TheLanternKeeper2D/) · [任务回执](../CommandForAgentToInitialRun/2026-12-07_Unity_Web_Brotli_Xiaomi10S.md)

Unity 仓库 README 与项目交接文档已推送，提交 41e8394。[GitHub 交接记录](https://github.com/psamead/TheLanternKeeper2D/blob/41e83940adbc6910ac22f6e993813077dd92e30b/Docs/PROJECT_HANDOFF.md#2026-12-07--xiaomi-10s-web-startup-trial)。
