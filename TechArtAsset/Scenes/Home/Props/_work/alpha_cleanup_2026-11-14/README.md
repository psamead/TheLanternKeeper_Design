# Ladder Whole v5 透明边清理

源文件：`../../Ladder_Whole_v4.png`（1440×4200）；原 PSD `../Ladder_Whole_v4.psd` 保留。导出候选：`../../Ladder_Whole_v5.png`，与 `candidate_c_export.png` SHA256 均为 `92ff8433c64a13b59bc7a09b55b0badda215044c2257accba31372c3a2cc0499`。

PhotoCraft CLI 0.5.0 顺序：对 v4 取 `select.colorRange`（`color=#fffefa`、`fuzziness=40`、`sampleAllLayers=false`），执行两次 `edit.clear`、`select.deselect`；再执行 `layer.matting.removeWhiteMatte`，导出 PNG。没有重画或改变画布。v4 的 2,493,649 个 alpha=255 像素 RGBA 与 v5 完全一致；alpha 1–31 像素从 2,235,958 降至 10,029，其中仍有少量边缘低透明度像素。`candidate_c_dark_preview.png` / `candidate_c_light_preview.png` 是有背景的检查图，不是游戏透明素材。

候选 A 使用更窄颜色范围与 defringe，残留较多且 503 个不透明像素 RGB 发生变化，已标 REJECTED；B 是未执行去白底色的中间版；C 为导出候选。还需在 Unity 记忆层按实际缩放检查白边、残影和边缘细节，再决定是否采用。
