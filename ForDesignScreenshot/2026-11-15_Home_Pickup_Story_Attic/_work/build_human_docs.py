from pathlib import Path
from shutil import copy2
from docx import Document
from docx.shared import Inches

root = Path.cwd()

def style_or_fallback(doc, style):
    try: return doc.styles[style]
    except KeyError: return doc.styles['Block Text']

def add_para_after(doc, anchor_el, text, style='Normal', page_break_before=False):
    p=doc.add_paragraph(style=style_or_fallback(doc,style))
    if text: p.add_run(text)
    if page_break_before: p.paragraph_format.page_break_before=True
    anchor_el.addnext(p._p)
    return p._p

def add_table_after(doc, anchor_el, headers, rows, widths):
    t=doc.add_table(rows=1, cols=len(headers))
    try: t.style='Table Grid'
    except KeyError: pass
    for i,h in enumerate(headers):
        c=t.rows[0].cells[i]; c.text=h
        for run in c.paragraphs[0].runs: run.bold=True
    for row in rows:
        cells=t.add_row().cells
        for i,value in enumerate(row): cells[i].text=value
    for row in t.rows:
        for i,w in enumerate(widths): row.cells[i].width=Inches(w)
    anchor_el.addnext(t._tbl)
    return t

def set_margins(table, top=65, side=85, bottom=65):
    from docx.oxml import OxmlElement
    from docx.oxml.ns import qn
    for row in table.rows:
        for cell in row.cells:
            tcpr=cell._tc.get_or_add_tcPr(); mar=tcpr.first_child_found_in('w:tcMar')
            if mar is None: mar=OxmlElement('w:tcMar'); tcpr.append(mar)
            for edge,value in [('top',top),('start',side),('bottom',bottom),('end',side)]:
                item=mar.find(qn('w:'+edge))
                if item is None: item=OxmlElement('w:'+edge); mar.append(item)
                item.set(qn('w:w'),str(value)); item.set(qn('w:type'),'dxa')

home_src=root/'TechnicalArt/守灯人_Home美术交接与经验_2026-11-13_v1.docx'
home_out=root/'TechnicalArt/守灯人_Home美术交接与经验_2026-11-15_v3.docx'
copy2(home_src,home_out)
doc=Document(home_out)
paras=list(doc.paragraphs)
paras[0].text='守灯人 Home 美术交接与经验（2026-11-15 v3）'
paras[0].style=style_or_fallback(doc,'Title')
paras[1].text='更新：2026-11-15。读者：Psamead、设计 Agent、Unity Agent。本页汇总当前 Home 设计和任务状态；上一轮 Unity 改动见进度报告。用户最新复核要求 follow-up，任务已准备、等待另一台 Unity Codex 执行。'
anchor=paras[1]._p
anchor=add_para_after(doc,anchor,'当前决定','Heading 1')
anchor=add_para_after(doc,anchor,'用户确认当前铃铛关卡背景正确，本轮保持现有背景与已确认的 EndCard 位置。旧截图只作流程位置参考，不作为换背景依据。')
anchor=add_para_after(doc,anchor,'玩家流程','Heading 2')
t=add_table_after(doc,anchor,['阶段','玩家行为与反馈','通过条件'],[
('拾灯前','靠近原灯位置只见固定 Press T。探索 Broken ladder 区、梯位区或按 E 均不记录、不显示后续提示、不触发铃声。','没有灯时机制不启动。'),
('拾灯与故事 A','按 T 拾灯，播放或跳过 A1–A4；结束后女孩回到门边并恢复操作。','A 结束前不记探索。'),
('先发现断梯','从门边重新走到原灯位探索区，固定位置显示 Broken ladder。','必须是 A 结束后新的有效进入。'),
('再检查梯位','随后新进入梯位探索区，固定位置显示 Press E。','先完成第一探索步骤；E 需重新按下。'),
('首次摇铃','按 E 后完整播放铃声；梯子出现后两条提示渐隐，探索触发区停用，独立梯子区接管传送。','铃声期间文字仍在；旧区与新梯区按序交接。'),
('阁楼与结尾','淡入时女孩已站稳在阁楼地板，不会跌回楼下；到窗边进入 B。','真实地板与挡边碰撞有效。')
],[1.05,3.4,2.0]); set_margins(t); anchor=t._tbl
anchor=add_para_after(doc,anchor,'故事音频目标','Heading 2',True)
t=add_table_after(doc,anchor,['页 / 段落','音乐','环境声'],[
('A1 守灯人','由小渐升至正常叙事音量','不加本轮指定海浪'),
('A2 灯塔与小镇','保持正常音量','维持该页既有声场'),
('A3 灯塔熄灭','比 A2 低一些','有可听见的海浪'),
('A4 女孩举灯','与 A3 相同','海浪停止；A4 结束不能无字幕重现'),
('B 与 EndCard','保持正常音乐直至最终停留结束','加入可独立调节的海风')
],[1.35,2.35,2.75]); set_margins(t); anchor=t._tbl
anchor=add_para_after(doc,anchor,'当前执行状态','Heading 2')
anchor=add_para_after(doc,anchor,'Unity a803050 是上一轮实现基线。用户随后要求进一步复核拾灯门槛、A4 收尾、阁楼表现和音频。新任务尚未在 Unity 运行；扬声器听测、物理键鼠及独立构建仍须分别验收。')
anchor=add_para_after(doc,anchor,'美术资产状态','Heading 2')
anchor=add_para_after(doc,anchor,'楼下背景 Home_Present_v3.png 已由用户确认；灯笼 Lantern_v4.png、完整梯 Ladder_Whole_v5.png 和阁楼 Attic_PerspectiveRef_v3.png 仍需按 Unity 实机比例与场景验证。Ladder_Whole_v5 是当前选用的透明清理版，但最终游戏画面仍待用户接受。资产文件存在不等于已经接入 Unity。')
anchor=add_para_after(doc,anchor,'相关资料','Heading 2')
anchor=add_para_after(doc,anchor,'人读流程与音频：DEMO_IMPLEMENTATION_PLAN.md §4.1–4.3。当前资产与流程说明：TechnicalArt/HOME_ART_KNOWLEDGE_BASE.md。可复用实现经验：TechnicalArt/LESSONS_ART_PIPELINE.md。Unity 实施状态：TechnicalArt/MENU_UNITY_PROGRESS.md。用户原图及录像：ForDesignScreenshot/2026-11-15_Home_Pickup_Story_Attic/README.md。')
anchor=add_para_after(doc,anchor,'最新用户复核：待执行 follow-up','Heading 1',True)
anchor=add_para_after(doc,anchor,'上一轮报告不能代替最新用户验收。未持灯只显示 Press T；持灯且 A 结束后，从门边开始探索原灯位置，再查看梯位。铃声结束且梯子出现后提示才淡出并停用旧探索区。女孩在阁楼淡入首帧应已站稳，不能从阁楼掉回楼下。A4 不得重复重现；音乐、海浪、海风依用户逐页 cue 分别控制。EndCard 的 Back to Menu / Quit 整组移到左侧红框，并确认按钮命中区同行。当前 Home 背景已确认正确，不因历史错版录像而改动。','Body Text')
anchor=add_para_after(doc,anchor,'待执行 Unity 任务：CommandForAgentToInitialRun/2026-11-15_Unity_Home_StoryGate_Attic_Audio_Followup.md。新验收素材目录：ForDesignScreenshot/2026-11-15_Home_StoryGate_Attic_Audio/。','Body Text')
anchor=add_para_after(doc,anchor,'历史记录 2026-11-13（以下内容保留追溯）','Heading 1',True)
anchor=add_para_after(doc,anchor,'以下为 11-13 当时的状态快照。文中“尚未接入”“下次对话”等待办已被 11-15 Unity `a803050` 实施记录取代；当前背景已由用户确认正确。','Body Text')
# The inherited template footer carries the 11-13 snapshot date; update only this new issue.
for section in doc.sections:
    for p in section.footer.paragraphs:
        if '2026-11-13' in p.text:
            for run in p.runs: run.text=run.text.replace('2026-11-13','2026-11-15')
doc.save(home_out)

plan_src=root/'purposal_story/守灯人_Demo制作方案_v1.6.docx'
plan_out=root/'purposal_story/守灯人_Demo制作方案_v1.8.docx'
copy2(plan_src,plan_out)
doc=Document(plan_out)
for p in doc.paragraphs:
    if p.style.name=='Heading 1' and p.text.startswith('《The Lantern Keeper》Demo 制作方案'):
        p.text='《The Lantern Keeper》Demo 制作方案（v1.8，2026-11-15 Home 流程复核待执行）'; break
scope=next(p for p in doc.paragraphs if p.text.strip()=='1. 范围原则')
anchor=scope._p.getprevious()
anchor=add_para_after(doc,anchor,'当前 Home 流程与音频（2026-11-15）','Heading 2',True)
anchor=add_para_after(doc,anchor,'本次补充记录最新用户流程。当前 Home 背景已由用户确认正确。Unity a803050 是上一轮实现基线；用户最新复核要求进一步修订，follow-up 尚未运行。原 v1.6 后续章节与第 7 节清单是历史快照；待执行项目以本页、CommandForAgentToInitialRun 新任务单和 MENU_UNITY_PROGRESS.md 最新状态为准。','Body Text')
t=add_table_after(doc,anchor,['阶段','玩家行为','设计结果'],[
('拾灯前','原灯位只显示 Press T；其他探索和 E 不记录、不起效。','先让玩家自行找到并拾取灯笼。'),
('拾灯与 A','拾灯后播放/跳过故事 A；A 结束后女孩回到门边。','探索门槛在 A 完成后开启。'),
('探索一','从门边重新靠近原灯位区。','记录第一步，固定位置显示 Broken ladder。'),
('探索二','之后再进入梯位区查看。','记录第二步，固定位置显示 Press E。'),
('首次 E','按 E 后等完整铃声结束。','梯子出现后提示渐隐，两处探索碰撞关闭，梯子传送区接手。'),
('阁楼','自动淡变到已站稳的安全落点；前往窗口触发 B。','阻止从阁楼掉回楼下。')
],[1.0,3.15,2.35]); set_margins(t); anchor=t._tbl
anchor=add_para_after(doc,anchor,'故事版 A/B 的声音目标','Heading 3')
t=add_table_after(doc,anchor,['段落','音乐','环境声'],[
('A1','小声渐升至正常','不加本轮指定海浪'),
('A2','保持正常','保持页面现有声场'),
('A3','较 A2 降低','海浪可听见'),
('A4','与 A3 相同','停止海浪；结尾不可无字幕重现'),
('B 与 EndCard','正常播放至最终停留结束','加入独立可调的海风')
],[1.25,2.3,2.95]); set_margins(t); anchor=t._tbl
anchor=add_para_after(doc,anchor,'进度与文档入口','Heading 3')
anchor=add_para_after(doc,anchor,'表中是最新目标流程，尚待 Unity 工作站 Codex 执行。先读 CommandForAgentToInitialRun/README.md 和最新 follow-up 任务；不要重跑旧任务单。','Body Text')
# The addendum is inserted immediately before the original section 1. The inherited route table is also updated.
flow=next(t for t in doc.tables if t.rows and t.rows[0].cells[0].text.strip()=='段落' and len(t.rows[0].cells)==4)
updates={
'01_Home ② 断梯':('01_Home ② 发现断梯','A 结束回门边后重新到原灯位探索；固定显示远处 Broken ladder','看懂接下来该查看梯位','—'),
'01_Home ③ 灯笼':('01_Home ③ 灯笼与探索','T 拾灯 → 故事版 A → 回门边 → 原灯位探索 → 梯位检查 → 首次 Press E','了解灯笼来历，发现断梯并依序解锁首次摇铃','约 40 秒 + 探索'),
'01_Home ④ 切换':('01_Home ④ 首次摇铃','两处探索完成后新按 E；完整铃声结束、梯子出现后提示渐隐','灯笼照出记忆中的通路','—'),
'01_Home ⑤ 阁楼':('01_Home ⑤ 阁楼','仅在记忆层靠近完整梯区后自动淡变；淡入时已站稳，走到窗边触发结尾','不播放操作攀爬；阁楼不能掉回楼下','约 1 分钟')}
for row in flow.rows[1:]:
    key=row.cells[0].text.strip()
    if key in updates:
        for cell,val in zip(row.cells,updates[key]): cell.text=val
mechanisms=next(t for t in doc.tables if t.rows and t.rows[0].cells[0].text.strip()=='机制')
for row in mechanisms.rows[1:]:
    name=row.cells[0].text.strip()
    if name=='拾起灯笼': row.cells[1].text='靠近地上灯笼时显示固定 Press T；按 T 后拾取并持灯。必须完成故事 A 后才开始记录两步探索。'
    elif name=='灯笼切换': row.cells[1].text='首次 E 需满足持灯、A 结束、原灯位探索和梯位查看的顺序门槛。铃声播放期间保留 Broken ladder / Press E；铃声结束、梯子出现后提示渐隐并关闭探索区，再由梯子触发传送。之后 E 按既定规则切换。'
    elif name=='互动': row.cells[1].text='地上灯笼用 T 拾起；首次灯笼使用用 E。Press E 仅在按序探索解锁后显示。'
# Refresh the inherited v1.6 progress checklist to match the 11-15 Unity report.
checklist_updates={
'☑ 11-15 第二轮拾灯/故事/阁楼':'◐ 上一轮 `a803050` 有 Editor 路线与边界报告；最新用户复核后要求再验证拾灯门槛、A4、音频、阁楼落点和防坠。Follow-up 任务已准备，待 Unity 工作站执行。',
'☐ 色块搭 Home':'☑ Home 场景与可玩流程已接入；当前两轮机制和验收状态见本页与 MENU_UNITY_PROGRESS.md。',
'☐ LanternSwitch':'☑ LanternSwitch + 冷暖光照 + WorldLayerObject（首次探索门槛及两区交接见 2026-11-15 进度报告）。',
'☐ 对话、拾灯笼':'◐ 对话待做；☑ T 拾灯、Story A 及 A 后探索门槛已接入。',
'◐ StoryboardPlayer':'◐ StoryboardPlayer：P/A/B + EndCard 路线已接入；A4 收尾与逐页音频完成 Editor 检查，扬声器听感未验收。',
'☐ 试玩 2–3 人':'— 试玩 2–3 人并修改（11-12 用户决定：不做）。',
'☑ 声音 v1':'☑ 声音：P/Home/角色声效；A/B 逐页音乐及独立海浪/海风已在 Unity 接入，扬声器听感待确认。',
'◐ Home 楼下现在层底图':'◐ Home_Present_v3 已由用户确认；Attic_PerspectiveRef_v3 与 Ladder_Whole_v5 已接入并做路线检查，其余分层物件待做。',
'☐ 道具：灯笼':'☑ 灯笼 Lantern_v4 拾取/手持已接入；飞蛾可选。',
'☐ 故事版 P ×4':'☑ P/A/B 故事版与 EndCard 路线已接入；页面内容/播放情况以 Unity 最新报告为准。'
}
for p in doc.paragraphs:
    for prefix,replacement in checklist_updates.items():
        if p.text.startswith(prefix):
            p.text=replacement
            break
doc.save(plan_out)
print('created',home_out)
print('created',plan_out)



