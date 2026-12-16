# 开关与拉杆旗标行为实机运行表

适用范围：#147 为玻璃罩开关与拉杆绑定 `flag_changed_on_trigger` 的运行时手工验证。

**本页最初是空白运行表。** 阶段 A（玻璃罩开关第 1–6 项）与阶段 B（拉杆第 7–11、14 项）已做过实机运行：阶段 B 在 2026-12-15 首次运行，2026-12-16 做了两次重跑；第一次的修复没有生效，第二次修复后重跑通过。阶段 C（第 12、13 项，拉杆存档读档）于 2026-12-16 执行并通过；阶段 D（第 3、5、6 项，玻璃罩存档读档及第 5 项读档修复）同日完成，其中的读档修复缺陷修复后重测通过。全部 14 项均已执行。执行者每完成一项，把观察写进该项目的「记录」栏，并在文末判定表登记。

## 运行前提

- 使用当前分支构建并部署的插件、测试 profile 与可进入的场景。每次启动游戏前按交付规则取得明确批准，并记录 session 与构建 hash。
- 场景名在本表写作占位符 `<scene>`。仓库现有页面没有为旗标验证指定场景，因此执行者自行选择一个可编辑、可反复进出的场景，并把实际场景名抄进判定表的证据栏。玻璃罩开关与拉杆都按 `type` 生成，不要求 `<scene>` 与它们各自的源场景相同。
- 关卡编辑加在 `Modding/levels/<ModName>/<scene>.json` 的 `additions` 数组里。每个 `ObjectData` 至少写 `type`、`id`（本表内唯一）、`position`，需要旗标时再写 `properties`。
- 旗标 id 一律写作占位符 `<flag_id>`。每个项目使用一个独立的实际旗标 id，互不复用；同一项目的多个对象则用 `<flag_id_a>`、`<flag_id_b>` 区分。
- **观察旗标的方式**：在 `<scene>` 里另放一个可观察的 addition，把它的 `condition` 写成 `"flag:<flag_id>"`；每次写旗后重新载入场景或读档，确认该对象出现。若关卡里已有监听该旗标的门、陷阱或平台，也可以直接看它的反应。mod 的日志只记录诊断，不记录写旗，因此日志不能单独作为旗标为真的证据。
- 每个项目开始前清空或换用新的存档槽，避免上一项留下的已消费状态和旗标污染下一项；需要跨启动时，把「保存—退出—启动—读档」的每一步都记下来。

## 实现边界（读表前先看）

- 运行时由三个 patch 类组成：`TriggerReceiver_UseFlag_Patch`（玻璃罩 `Use` 前后的状态转移）、`PersistentManager_LoadFlagRepair_Patch`（整个快照恢复完成后修复已使用接收器的旗标）、`Lever_InteractionEnd_Patch`（拉杆交互结束时观察 `Consumed`）。需求文本写作「恰好两个 adapter」，实际比它多一个读档修复钩子；这是有意的实现偏差，不是重复注册。读档修复钩子在 `PersistentManager.LoadSnapShot` 返回后运行：游戏会先恢复场景对象、再调用 `EventManager.SetCurrentPersistentState` 重置并回填所有旗标，挂在接收器自己的恢复方法上写下的值会被这一步覆盖（见阶段 D 记录）。
- 读档修复只属于玻璃罩接收器一族。拉杆在读档时走 `SetCurrentPersistentState` 与瞬时置位方法，不经过 `InteractionEnd`，因此拉杆读档不写任何旗标（对应第 12 项）。
- 程序化翻转不镜像：其他对象直接调用 `Use()` 或改写 `Consumed`，不会被本功能观察，因此不会写旗标。这是被接受的取舍，实机验证也不覆盖它。
- 要写旗标就必须有 `ObjectData.id`。派生身份以 type + id + position 组成，缺 `id` 时当前实现不挂 writer，也不会为该 placement 打印日志；声明了 `flag_changed_on_trigger` 却没写 `id` 的编辑不会报错，只会静默不写旗。

## 回报格式

每个项目按下列四项回报，缺项记为「未记录」：

- **对象**：实际使用的 `type` 与 `id`，以及放置位置；同一项有多个对象时逐个列出。
- **是否写旗**：本次操作后 `<flag_id>` 的读数（true / false），以及读到的时点（交互后立即读、还是重载场景后读）。
- **诊断日志**：该 `id` 的全部日志行；必须显式回答是否出现 `LeverModifier` 或 `GlassSwitchModifier` 的告警行（这两类告警分别表示「加载对象里没有 `Lever`」与「加载对象里没有 `TriggerReceiver`」）。
- **证据**：破碎效果、拉杆位置、可交互性等可观察现象的记录；跨存档时写清保存与读档的顺序。

## 运行项目

### 1. 无 `flag_changed_on_trigger` 的玻璃罩开关

- 对象：`trap-glassSwitchBulb`，一个 addition，`properties` 留空或省略。
- 动作：第一次挥砍打碎玻璃罩，等待原版破坏效果结束；随后再挥砍两次，并让角色离开再回到该房间。
- 判定：第一次挥砍必须产生原版玻璃罩破碎效果并使接收器进入已使用状态；后续挥砍和往返房间都不得再次触发破碎效果或消耗；mod 不得为该 placement 打印任何新的警告或错误行。
- 记录：从 BepInEx 日志抄下该 `id` 相关的所有行（预期为零行）；记录破碎效果出现次数；本项无旗标可读，写明「不适用」。

### 2. 带旗标的玻璃罩开关

- 对象：`trap-glassSwitchBulb`，`properties: ["flag_changed_on_trigger = <flag_id>"]`。
- 动作：挥砍一次打碎玻璃罩。
- 判定：玻璃罩按原版效果破碎；`<flag_id>` 在该次交互后读为 true；本 placement 没有警告或错误行。
- 记录：破碎效果的观察；写旗后按前提中的条件对象读取 `<flag_id>`；抄下该 placement 的日志行（预期为零行）。

### 3. 同一开关的后续状态不得把旗标写回 false

- 对象：沿用第 2 项的 `trap-glassSwitchBulb` 与 `<flag_id>`。
- 动作：在已打碎的状态下再次挥砍；离开并重新载入 `<scene>`；保存后退出再读档；重复上述操作至少一次。
- 判定：`<flag_id>` 始终为 true；任何一次重复交互、场景重载或读档都不得把旗标写成 false，也不得让已打碎的玻璃罩重新出现可破碎状态。
- 记录：每次操作前后的旗标读取；每次保存/读取的存档槽与步骤；日志中该 placement 的行（预期为零行）。

### 4. 玻璃罩开关的空值

- 对象：`trap-glassSwitchBulb`，`properties: ["flag_changed_on_trigger ="]`（等号后没有值）。
- 动作：载入 `<scene>`，确认场景加载完成；随后挥砍一次。
- 判定：场景必须完整加载，同场景其他 placement 全部出现，不得因这一行而中止或跳过场景；该 placement 恰好产生一条 `EmptyValue` 警告，不得产生错误；挥砍不写任何旗标。
- 记录：逐字抄下那条警告行（包括 `properties[索引]` 与文本）；确认该 `id` 的错误行数为 0；列出同场景其他对象均出现；记录挥砍后未观察到旗标变化。

### 5. 已打碎但旗标为 false 的存档，以及未打碎开关的读档

- 对象：`trap-glassSwitchBulb`，`properties: ["flag_changed_on_trigger = <flag_id>"]`。
- 动作：先打碎开关并保存（此时 `<flag_id>` 为 true）；用运行环境可用的旗标工具把 `<flag_id>` 置回 false 后保存为「已打碎、旗标 false」的存档并读档。另建一个 `<flag_id>` 为 false、开关未打碎的存档，直接读档。
- 判定：读入「已打碎、旗标 false」的存档后，`<flag_id>` 必须被修复为 true，且开关保持已打碎；读入未打碎开关的存档时不得写任何旗标，`<flag_id>` 保持 false，开关保持未打碎。
- 记录：构造两个存档的完整步骤与所用工具；读档前后的旗标读取；读档后的开关外观；两个场景各自的日志行（预期均无错误）。若运行环境无法把已为 true 的旗标置回 false，把本项记为「未执行（无法构造该状态）」，不要用其他状态替代。

### 6. 同一场景内两个玻璃罩开关 placement

- 对象：两个 `trap-glassSwitchBulb` addition，`id` 分别为 `switch-a` 与 `switch-b`，位置不同，`properties` 分别为 `["flag_changed_on_trigger = <flag_id_a>"]` 与 `["flag_changed_on_trigger = <flag_id_b>"]`。
- 动作：只打碎 `switch-a`；确认 `switch-b` 仍可打碎；保存后读档。
- 判定：打碎 `switch-a` 后 `switch-b` 必须仍处于未使用状态并可正常打碎；两个开关的已保存状态必须互不影响——读档后 `switch-a` 保持已打碎、`switch-b` 保持各自存档时的状态；`<flag_id_a>` 与 `<flag_id_b>` 分别只随各自的开关变化。
- 记录：两次打碎的顺序与结果；两个旗标的分别读取；保存/读档步骤与读档后的两个开关状态；两个 `id` 各自的日志行（预期为零行）。

### 7. 单次拉杆（`trap-lever`）的旗标

- 对象：`trap-lever`，`properties: ["flag_changed_on_trigger = <flag_id>"]`。
- 动作：完成一次拉杆交互，等拉杆停在其结束位置；随后再次尝试交互，并离开重进房间。
- 判定：第一次完成的拉动把 `<flag_id>` 写为 true，拉杆停在已消费位置且不能再次拉动；后续任何交互、房间往返或场景重载都不得把 `<flag_id>` 写回 false。
- 记录：拉杆最终位置；拉动后的旗标读取；再次交互的结果；日志中该 placement 的行（预期为零行）；如做了保存/读档，单独记步骤与读档后的旗标。

### 8. 多次激活拉杆（`trap-lever-multiple`）的旗标

- 对象：`trap-lever-multiple`，`properties: ["flag_changed_on_trigger = <flag_id>"]`。
- 动作：完成一次拉下交互；再交互一次让拉杆回到静止位；然后重复这一轮至少两次。
- 判定：每一次「拉下并完成交互」都必须把 `<flag_id>` 写为 true；每一次「复位并完成交互」都必须把 `<flag_id>` 写为 false；两轮之间旗标必须按这个顺序翻转，不得停在中间值或漏写。
- 记录：按时间顺序记录每次拉下前、拉下后、复位前、复位后的旗标读取；拉杆位置变化；日志中该 placement 的行（预期为零行）。

### 9. 电梯拉杆（`trap-lever-top-elevator`）的旗标

- 对象：`trap-lever-top-elevator`，`properties: ["flag_changed_on_trigger = <flag_id>"]`。
- 动作：拉动一次，等电梯运行结束、拉杆回到静止位。
- 判定：拉动时必须把 `<flag_id>` 写为 true；拉杆随电梯回到静止位时不得把 `<flag_id>` 写为 false，旗标必须保持 true。
- 记录：拉动后的旗标读取；电梯结束、拉杆回位后的旗标读取；拉杆最终位置；日志中该 placement 的行（预期为零行）。同一族的 `trap-lever-up` 或 `trap-lever-bottom-elevator` 可替换本项，但要在记录里写明实际 id。

### 10. 不带旗标属性的拉杆

- 对象：`trap-lever-multiple`（或其他拉杆 id），省略 `properties`。
- 动作：完成一次拉下交互；再交互一次让它回到静止位；然后再拉一次。
- 判定：拉杆的拉动、复位和再次拉动必须与该 id 在原版关卡中的行为一致；mod 不得为该 placement 打印新的警告或错误行，也不得写任何旗标。
- 记录：两次拉动的行为描述；日志中该 placement 的行（预期为零行）；写明本项没有配置旗标，因此不做旗标读取。

### 11. 拉杆的空值

- 对象：`trap-lever-multiple`，`properties: ["flag_changed_on_trigger ="]`。
- 动作：载入 `<scene>`，确认场景完整加载；随后拉动一次。
- 判定：场景必须完整加载，同场景其他对象全部出现；该 placement 恰好产生一条 `EmptyValue` 警告，不得产生错误；拉动不写任何旗标。
- 记录：逐字抄下那条警告行；确认该 `id` 的错误行数为 0；列出同场景其他对象均出现；拉动后的旗标读取（预期不变）。

### 12. 读档时拉杆不写旗标

- 对象：`trap-lever-multiple`，`properties: ["flag_changed_on_trigger = <flag_id>"]`；另放一个同 id 的拉杆用于对照也可以，但本项只需一个。
- 动作：拉动一次（旗标为 true），保存；再交互一次让拉杆回到静止位（旗标为 false），再次保存；分别读取这两个存档。
- 判定：读档本身不得写任何旗标；读档后的 `<flag_id>` 必须等于该存档保存时的值，拉杆位置必须按游戏保存的状态恢复，而不是按组件初始化时的默认值重置。判定依据是读档前后旗标值相等且日志没有新诊断；本表不宣称能观察到一次「写入相同值」的写入。
- 记录：两个存档的保存时点与保存时的旗标值；读档后的旗标值；读档后的拉杆位置；读档过程产生的日志行（预期为零行新诊断）。

### 13. 同一场景内两个拉杆 placement

- 对象：两个 `trap-lever-multiple` addition，`id` 分别为 `lever-a` 与 `lever-b`，位置不同，`properties` 分别为 `["flag_changed_on_trigger = <flag_id_a>"]` 与 `["flag_changed_on_trigger = <flag_id_b>"]`。
- 动作：拉动 `lever-a` 一次并等它回到静止位；确认 `lever-b` 未受影响；分别保存并读档。
- 判定：两个拉杆的已消费状态必须独立——`lever-a` 的拉动与回位不得改变 `lever-b` 的位置、可交互性或旗标；读档后两个拉杆各自恢复自己的状态，`<flag_id_a>` 与 `<flag_id_b>` 只随各自的拉杆翻转。
- 记录：两个拉杆的位置与可交互性；两个旗标各自的读取；保存/读档步骤；两个 `id` 各自的日志行（预期为零行）。

### 14. 模式由 id 决定，而不是由源场景决定

- 对象：两个 addition 指向同一个源对象：`trap-lever` 与 `trap-lever-multiple`。两者都加载 `D01Z05S02_LOGIC` 的 `LOGIC/INTERACTABLES/ACT_Lever`（见 `docs/level-object-type-ids.md` 的 lever 表），`id` 分别为 `lever-one` 与 `lever-many`，各自配置 `<flag_id_a>` 与 `<flag_id_b>`。
- 动作：在同一场景中按同样方式拉动两个拉杆：各完成一次交互，再各尝试第二次交互。
- 判定：`trap-lever` 必须只接受一次拉动并停在已消费位置，第二次交互不得再触发；`trap-lever-multiple` 必须能通过第二次交互回到静止位，并接受第三次交互再次拉下。两者来自同一个源对象却表现出不同模式，才能证明模式由注册 id 决定，而不是由源场景序列化的 `Lever.mode` 决定。
- 记录：两个拉杆各自第一次与第二次交互的结果；两个旗标各自的读取；两个 `id` 的日志行（预期为零行）；在判定表里写明两者确实加载了同一个源场景与路径。

## 本表覆盖不到的内容

- 已发布资产不能读出源拉杆的序列化 `mode`。本表只能证明 creator 在放置时写入的 `Lever.mode` 产生了所观察到的行为，不能证明源场景原本序列化的是哪个 mode，也不能证明游戏内部读取该字段的时机。
- 旗标写入只能通过游戏自身的旗标 API 与关卡反应观察，不能通过 mod 自身日志观察。mod 的日志只报告 properties 诊断；日志中没有写旗记录不等于没有写旗，反之亦然。
- 一次启动只覆盖本次进入的场景。跨场景、跨存档槽、死亡重试和游戏自身旗标清理规则不在本表范围内。

## 判定记录表

| 项目 | 判定（通过 / 失败 / 未执行） | 证据 | 构建 hash |
| --- | --- | --- | --- |
| 1 | 通过 | 破碎一次；切房间与回主菜单重进后仍保持已破碎；该 id 无任何日志行；本项未配置旗标 | `EDDCD158` |
| 2 | 通过 | 破碎后 `SW146_GLASS_FLAG` 写为 true（日志 1173–1174 行）；重进场景后该开关上方观察平台出现 | `EDDCD158` |
| 3 | 通过 | 阶段 A：已破碎状态跨切房间与回主菜单重进保持，无写回 false 的行。阶段 D（`C5B59E12`）：读档后仅 `sw146-3` 已碎、`SW146_GLASS3_FLAG` true、平台在；再挥砍无效果，离开重进与再次退出读档后仍保持，整轮无 `SW146_GLASS*` 写旗行（`log-R1A.txt`、`log-R1B.txt`） | `EDDCD158` / `C5B59E12` |
| 4 | 通过 | 每次载入恰好一条 `EmptyValue` 警告，该 id 无错误行，无旗标写入，开关上方无平台（本项未配置旗标） | `EDDCD158` |
| 5 | 通过 | 阶段 A 正常路径已验证（破碎写 true，日志 981–982 行）。阶段 D（`C5B59E12`）：`D5F2` 存档（`sw146-3` 已碎、`SW146_GLASS3_FLAG` false）读档后修复写回 true（`log-Drepair-load.txt` 651 行）、`flag test` 为 true、开关仍已碎；重进后其平台出现。未打碎的开关读档无写旗、保持完好（`log-at-D1.txt` 首载四条 `NO DATA`）。旧钩子的写入被 `EventManager.SetCurrentPersistentState` 覆盖，已由 `b725869` 修复 | `EDDCD158` / `C5B59E12` |
| 6 | 通过 | 阶段 A：两个旗标各自在破碎时写 true（日志 977–978、1450–1451），互不影响。阶段 D（`C5B59E12`）：快照 `D6A` 读档后 `sw146-3` 与 `switch-a` 已碎并有平台，`switch-b`、`sw146-5` 完好且旗标 false；再打碎 `switch-b` 只写 `SW146_GLASS6_B` true 一次（`log-R2.txt` 681–682），重进后其平台出现，其余不变 | `EDDCD158` / `C5B59E12` |
| 7 | 通过 | x=-27 `trap-lever` 拉一次后不能再拉；`SW146_LEVER_ONE` 仅写 true 一次（日志 655–656） | `A41AE518` |
| 8 | 通过 | x=-23 `trap-lever-multiple` 可反复拉；`SW146_LEVER_MANY` 随拉动 TRUE/FALSE 翻转（日志 779、788、797、909、1023） | `A41AE518` |
| 9 | 通过 | x=-19 `trap-lever-top-elevator`（id `lever-elev2`、旗标 `SW146_LEVER_ELEV2`）：首次载入 `NO DATA`（日志 3392）且不再被置为 DOWN；拉一次 `Starting using`（3421）后写 `SW146_LEVER_ELEV2 = true`（3426–3427，仅此一次）；离开重进后保持已拉（3533、3655 的 `SET LEVER DOWN instant` 来自其自身存档 `AlreadyUsed=true`）、不能再拉，上方平台出现；存档记录 `LFE_SWITCH_trap-lever-top-elevator_lever-elev2_-19.000_73.000_0.000` | `E4A11034` |
| 10 | 通过 | x=-15 `trap-lever`（无属性）可拉一次；日志无该 placement 的诊断行，不写旗标（用户回报其余拉杆符合预期） | `A41AE518` |
| 11 | 通过 | x=-11 `trap-lever`（空值）每次载入恰好一条 `EmptyValue` 警告，无旗标写入；拉杆按 one-shot 正常可拉（用户回报其余拉杆符合预期） | `A41AE518` |
| 12 | 通过 | x=-27 `trap-lever-multiple`（id `lever-save`，旗标 `SW146_LEVER_SAVE`）：存档 A（已拉，`AlreadyUsed: true`、旗标 true、平台出现）与存档 B（复位，`false`、旗标 false、杆朝上、无平台）；放回 A 读档恢复 DOWN 且 `flag test` 为 true、无新写旗；放回 B 读档恢复 UP、无平台、`flag test` 为 false | `E4A11034` |
| 13 | 通过 | x=-23 `lever-a`（`SW146_LEVER_13A`）与 x=-19 `lever-b`（`SW146_LEVER_13B`），均 `trap-lever-multiple`：存档 C（只拉 a：`lever-a AlreadyUsed: true`、13A true；`lever-b false`、13B 未写）读档后只 `lever-a` 朝下且其平台出现、`lever-b` 朝上无平台；再拉 `lever-b` 得存档 D（两杆 `true`、13A/13B 均 true），放回 D 读档后两杆朝下、两平台出现 | `E4A11034` |
| 14 | 通过 | x=-6 `trap-lever` 拉一次后不能再次互动（OneActivation 的预期行为），`SW146_LEVER_14A` 仅 true 一次（日志 1371）；x=-3 `trap-lever-multiple` 的 `SW146_LEVER_14B` 随拉动翻转（日志 1255、1481、1599、1608），两者互不影响 | `A41AE518` |

以上第 1、2、4 行来自第一次实机运行（阶段 A）；第 3、5、6 行以阶段 D（2026-12-16，经 `b725869` 修复后的构建 `C5B59E12`）的结果为准，阶段 A 的首次观察见各节；第 7–11、14 来自阶段 B，第 9 行用阶段 B 第二次重跑（构建 `E4A11034`）的结果；第 12、13 行来自阶段 C（构建 `E4A11034`）。全部 14 项已执行；详细证据见各节的实机记录。

## 实机记录：阶段 A（玻璃罩开关，2026-12-14）

- 构建：`verify/batch-1` 分支 `4d6063bf21f9a05951340d0cc9e6849b47f9adac`，插件 142848 bytes，SHA-256 `EDDCD15805358FB9E090C944FA3F72AF168FA2FC5815C55C6EA6A025B8E777A6E`，部署在开发副本的 `Modding\plugins\LevelFrameworkExtended.dll`（写入时间 2026-12-14 19:07:37）。
- 夹具：`Modding\levels\Level Framework Extended\D08Z01S02.json`，1997 bytes，SHA-256 `F505371EE421834E6B34DBB360FA1A6C887B8319EE0287D96D8E5DFC30CAE644`。十条 additions：六个 `trap-glassSwitchBulb` 位于 `y = 73`、`x = -27 / -23 / -19 / -15 / -11 / -4`，id 依次为 `sw146-1-plain`、`sw146-2-flag`、`sw146-4-empty`、`sw146-5-repair`、`sw146-6-pair-a`、`sw146-6-pair-b`；四个 `platform-solid-brotherhood-1` 位于 `y = 80`，`condition` 分别为 `flag:SW146_GLASS_FLAG`、`flag:SW146_GLASS_REPAIR`、`flag:SW146_GLASS_PAIR_A`、`flag:SW146_GLASS_PAIR_B`。第 1、3 个开关（`x = -27`、`x = -19`）按设计没有对应平台：前者不配置属性，后者是空值。
- 日志：开发副本的 `BepInEx\LogOutput.log`，155091 bytes，末次写入 2026-12-14 19:11:25。
- 行为：六个玻璃罩都可以被挥砍打碎；打碎后无论切换房间还是退回主菜单再进入，都保持已破碎状态，且不会再次触发破碎效果。
- 写旗：`SW146_GLASS_FLAG`、`SW146_GLASS_REPAIR`、`SW146_GLASS_PAIR_A`、`SW146_GLASS_PAIR_B` 各自在对应开关被打碎时写为 true，日志中分别为 1173–1174、981–982、977–978、1450–1451 行的 `[TRACE][EVENTS] Flag <id> has been set to TRUE`。空值开关与无属性开关没有任何旗标写入。
- 诊断：`sw146-4-empty` 在每次载入 D08Z01S02 时恰好产生一条警告（日志 930、1048、1146、1247 行，原文 `sw146-4-empty: properties[0]: 'flag_changed_on_trigger' has an empty value`），没有任何错误行；其余五个开关完全没有该 id 的日志行。
- 平台观察：配置了旗标的四个开关，其上方 `y = 80` 的平台在该开关被打碎并离开、重新进入场景后才出现；同一场景内未被打碎的开关上方不出现平台。第 1、3 个开关上方始终没有平台，符合夹具设计。
- 异常：日志中的 `NullReferenceException` 全部来自原版 `Gameplay.GameControllers.Penitent.Abilities.SoftLanding.AttackDamageableEntities`，没有任何一段堆栈包含 `Level Framework Extended` 的帧。
- 说明：`[TRACE][EVENTS]` 行由该测试安装内的跟踪组件输出，不是 `Level Framework Extended` 自己的诊断；本 mod 的日志仍然只报告 properties 诊断。旗标为真的最终判据是平台上是否出现。
- 已知边界：带条件的 addition 只在关卡载入时判断一次，写旗之后不会补建或重新判断，因此平台要离开重进场景或读档才刷新。该结论也作为 `Known limitation` 写进了 #146 的 spec（见下一节的行号与原因）。

## 实机记录：阶段 B（拉杆，2026-12-15 第一次运行）

- 构建：集成分支 `issue-146-switch-flag-binding` @ `6d0b462e9d60fc5504d76c5eb93fe0ddcbd45719`（反射写 `mode` 的修复）；插件 146944 bytes，SHA-256 `A41AE51853C71184672D15C0A067DE46FA327D4DBB156F3BCD3994BAE52A2306`，写入开发副本 `Modding\plugins\LevelFrameworkExtended.dll` 的时间 2026-12-15 19:21:30。
- 夹具：`Modding\levels\Level Framework Extended\D08Z01S02.json`，2307 bytes，SHA-256 `606E755CFB14BAEB4137A1F41B1B6E8D71E5A3ACCB727B1A3FEE503703DF8D44`。七根拉杆位于 `y = 73`：x=-27 `trap-lever` lever-one `SW146_LEVER_ONE`；x=-23 `trap-lever-multiple` lever-many `SW146_LEVER_MANY`；x=-19 `trap-lever-top-elevator` lever-elev `SW146_LEVER_ELEV`；x=-15 `trap-lever` lever-bare（无属性）；x=-11 `trap-lever` lever-empty（空值）；x=-6 `trap-lever` lever-m1 `SW146_LEVER_14A`；x=-3 `trap-lever-multiple` lever-m2 `SW146_LEVER_14B`。五块观察平台 `platform-solid-brotherhood-1` 位于 `y = 80`，`condition` 分别为 `flag:SW146_LEVER_ONE/_MANY/_ELEV/_14A/_14B`。
- 日志与观察：开发副本 `BepInEx\LogOutput.log`，2026-12-15 19:22–19:46 的会话，1732 行、155577 bytes（该文件随后被其他会话覆盖，以下行号来自当时读取）。用户回报：x=-6 的拉杆拉动一次后不能再互动，其余拉杆符合预期。
- 七根拉杆在每次载入都存在：没有 `FieldAccessException`，`lever-empty` 每次载入恰好一条 `EmptyValue` 警告（如第 601 行），其余拉杆没有新的诊断行。
- 旗标写入：`SW146_LEVER_ONE` 仅 TRUE 一次（655–656）；`SW146_LEVER_MANY` 随拉动 TRUE/FALSE 翻转（779、788、797、909、1023）；`SW146_LEVER_14A` 仅 TRUE 一次（1371）；`SW146_LEVER_14B` 翻转（1255、1481、1599、1608）。`SW146_LEVER_ELEV` 从未出现，空值拉杆没有旗标写入。
- 电梯拉杆：`trap-lever-top-elevator` 没有一次 `Starting using`；每次载入都在 OnLevelLoaded 末尾出现 `trap-lever-top-elevator: SET LEVER DOWN instant`（620、744、887、996、1113、1227、1344、1455、1567、1697）。第一次载入第 611–616 行只有六条 `NO DATA FOR`，没有它。
- 存档（`savegame_0.save`，19:46:56，base64 解码为 JSON）：`sceneElements.d08z01s02` 共 11 条 = 6 条 `LFE_SWITCH_...` 记录（六个非电梯拉杆）+ 5 条原版记录；没有 `lever-elev` 或 `trap-lever-top-elevator` 的记录。读档快照里的旧记录 `340cde3b-...`（debugName `trap-lever(Clone)`，AlreadyUsed=true）是 19:03 第一次失败运行留下的：当时 `mode` 赋值直接抛异常，第一根拉杆未改名、未改身份。
- 诊断（x=-6）：`trap-lever` 是 OneActivation，`Lever.CanBeConsumed()` 在 `Consumed == true` 后返回 false，所以拉一次后不能再拉是预期行为；`SW146_LEVER_14A` 只写 true 一次与 spec 一致（one-shot 不写 false）。
- 诊断（x=-19）：`trap-lever-top-elevator` 源自 `D01Z05S25_LOGIC` 的 `LOGIC/INTERACTABLES/ACT_LeverTop`。该源对象序列化 `IgnorePersistence: 1`，并挂两个 PlayMaker FSM（`Lever availability depending on elevator position`、`Lever autocontrol`）；前一个 FSM 读原房间的电梯旗标（如 `D03Z05S01_ELEVATOR_ON_BOTTOM`）并调用 `SetLeverDownInstantly` / `SetLeverUpInstantly`，在关卡载入后立刻把克隆的拉杆置为 DOWN。`mode == Elevator` 时 `CanBeConsumed()` 返回 `!Consumed`，因此它永远不可拉、不写旗；`IgnorePersistence` 又使它没有自己的存档记录、也不在 `NO DATA FOR` 里出现。同一场景的 `ACT_LeverBottom` 有同样的两个 FSM。
- 修复（commit `fcde150345b63c7a020e77faee3aa7a56794f602`）：`LeverModifier` 设置 mode 之后，反射清掉继承的 `IgnorePersistence`，并销毁克隆中继承的 `PlayMakerFSM` 组件；原版动画、声音和 animator 保留。`trap-lever-top` 的 loader 改为 `D09Z01S02_LOGIC` 的 `ACT_LeverTop`（该实例序列化为 MultipleActivation、无 FSM），文档表与 `LeverVariantTableTests` 同步。该修复在 2026-12-16 的重跑中证明未生效，见下一节。

## 实机记录：阶段 B 第一次重跑（修复后，2026-12-16）

- 构建：合并树 = `tmp-verify-p1-fix` @ `a4ea3c6` + `bbc6253` 的拉杆修复（`6d0b462` + `fcde150`）；插件 151040 bytes，SHA-256 `8860FFF96FB2411EC143C30A7D1C6FB1B0D98E69FA2C4D20A71C204FDCBD8FE7`（写入 2026-12-15 20:59:49）。合并树 Release 构建 0 warnings / 0 errors，375 tests passed，id-audit 312 ids / 0 violations；反编译确认含 `LeverAutomation` 与 `trap-lever-top` 的 `D09Z01S02_LOGIC` 注册。
- 夹具：`D08Z01S02.json`，3115 bytes，SHA-256 `135777A2A56092890C374EEF1F9C23586A45F47343D656095B4B0DA5F8D55FED`：2026-12-15 夹具 + 在 x=0 新增 `trap-lever-top`（id `lever-top`，旗标 `SW146_LEVER_TOP`）及其 y=80 观察平台。
- 备份：`C:\Users\28090\AppData\Local\Temp\lfe-phaseb-rerun-backup-20261215-2102\`（旧 dll 150016 B `9600888A…`、旧夹具 2307 B `606E755C…`）。
- 日志：开发副本 `BepInEx\LogOutput.log`，2026-12-15 21:02 至 2026-12-16 14:52 的会话，1047 行、90498 bytes。用户回报：x=-19 的拉杆看上去已被拉下、无法再拉；用控制台把 `SW146_LEVER_ELEV` 设为 true 后 x=-19 上方的平台出现；其他均无误。
- 八根拉杆全部生成（490/492 行 `Successfully loaded object of type trap-lever-top-elevator` / `trap-lever-top`）；存档 `d08z01s02` 有 8 条 placement 自己的 `LFE_SWITCH_*` 记录（即有 8 个 placement），说明 `IgnorePersistence` 的清理生效。`lever-empty` 每次载入仍恰好一条 `EmptyValue` 警告（604、757、886、1000），整次会话没有 `Level Framework Extended` 的异常行。
- x=0 `trap-lever-top`（新源，MultipleActivation）：**通过**。第一次拉（810 行）→ `SW146_LEVER_TOP` TRUE（816）；离开重进（885 行载入）恢复为已拉（895 行 `SET LEVER DOWN instant`）；第二次拉（927）→ FALSE（932）；再重进（999）恢复为朝上（1009 行 `SET LEVER UP instant`）。存档里该 placement 的 `AlreadyUsed: false` 与旗标一致。
- x=-19 `trap-lever-top-elevator`：**仍失败**。第一次载入（603–613 行）时 619 行 `NO DATA FOR trap-lever-top-elevator`，随后 625 行仍有 `trap-lever-top-elevator: SET LEVER DOWN instant`；整次会话没有一次 `Starting using: trap-lever-top-elevator`。`SW146_LEVER_ELEV` 的 TRUE 来自控制台（683–685 行 `flag set SW146_LEVER_ELEV`），不是拉杆写入；用户用控制台把该旗标设为 true 后 x=-19 上方的平台出现（平台条件本身正常）。
- 第一次修复未生效的根因：`LeverAutomation` 按 `"HutongGames.PlayMaker.PlayMakerFSM"` 匹配组件，但发行版 `PlayMaker.dll` 的组件类型是**全局命名空间**的 `PlayMakerFSM`（`ilspycmd -t HutongGames.PlayMaker.PlayMakerFSM` 报找不到类型，`-t PlayMakerFSM` 可反编译；类声明 `public class PlayMakerFSM : MonoBehaviour`）。所以 `RemoveInheritedAutomation` 移除 0 个组件，两个 FSM 仍在克隆上：收到 `ON LEVEL READY`（`EventManager.cs:190` 的 `PlayMakerFSM.BroadcastEvent`）后读原房间电梯旗标并调用 `SetLeverDownInstantly`。`IgnorePersistence` 的清理是生效的，所以克隆现在带着自己的记录 `LFE_SWITCH_trap-lever-top-elevator_lever-elev_-19.000_73.000_0.000`，本次存档里该记录 `AlreadyUsed: true`（14:52:19 自动保存）。
- 第二次修复（commit `9f57d3eecb9a53cb29a60829c9d8e579e14d6ad8`）：`PlayMakerFsmTypeName = "PlayMakerFSM"`，测试与文档同步。修复后重新 Release 构建（0/0，375 tests passed，id-audit 312/0），dll 151040 bytes，SHA-256 `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`（随后已部署并重跑，见下一节）。
- 为避开第一次重跑留下的 `AlreadyUsed=true` 记录和控制台置为 true 的 `SW146_LEVER_ELEV`，下一次重跑夹具使用新的 placement 身份与旗标：x=-19 `trap-lever-top-elevator`，id `lever-elev2`，旗标 `SW146_LEVER_ELEV2`，观察平台条件 `flag:SW146_LEVER_ELEV2`（夹具 `phase-b-levers-rerun2.json`，在 `%TEMP%\fr-146\deploy\`，已部署，见下一节）。

## 实机记录：阶段 B 第二次重跑（通过，2026-12-16）

- 构建：合并树 = `tmp-verify-p1-fix` @ `a4ea3c6` + 拉杆修复（`6d0b462`、`fcde150`、`9f57d3e`）；插件 151040 bytes，SHA-256 `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`，写入开发副本 `Modding\plugins\LevelFrameworkExtended.dll` 的时间 2026-12-16 15:15:59。合并树 Release 构建 0 warnings / 0 errors，375 tests passed，id-audit 312 ids / 12 families / 0 violations；反编译确认 `LeverAutomation.PlayMakerFsmTypeName = "PlayMakerFSM"`。
- 夹具：`D08Z01S02.json`，3118 bytes，SHA-256 `663285B52A2296229B5AEEB9355BE316427C4542F18565891CF070F4777482A2`：上一轮夹具的 x=-19 placement 改为 id `lever-elev2`、旗标 `SW146_LEVER_ELEV2`，观察平台条件改为 `flag:SW146_LEVER_ELEV2`；其余七根拉杆（x=-27、-23、-15、-11、-6、-3 与 x=0 的 `lever-top`）不变。观察平台 `obs-lever-*` 仍在 y=80。
- 备份：`C:\Users\28090\AppData\Local\Temp\lfe-phaseb-rerun2-backup-20261216-1623\`（旧 dll 142848 B `7A40A7280E4769EDADDA3D3BD99373FD0EDD1FE2DD7B11A2507B1EA15E202343`，由其他会话在 14:55 放入；旧夹具 3115 B `135777A2…`）。
- 日志：开发副本 `BepInEx\LogOutput.log`，2026-12-16 15:16 至 16:52 的会话，3679 行、246626 bytes。用户回报：全部通过（x=-19 拉杆首次进入朝上、可拉一次并写旗，离开重进后保持已拉、上方平台出现；其余无误）。
- x=-19 电梯拉杆（**通过**）：首次载入（3376–3400）时 3392 行 `NO DATA FOR trap-lever-top-elevator`，此后没有该拉杆的 `SET LEVER DOWN instant`；3421 行 `Starting using: trap-lever-top-elevator` → 3424 行 `Finished using` → 3426 行 `Create flag SW146_LEVER_ELEV2`、3427 行 `Flag SW146_LEVER_ELEV2 has been set to TRUE`。离开重进（3518 载入、3541 完成）时 3533 行 `SET LEVER DOWN instant`，来自它自己的存档记录 `AlreadyUsed=true`（正常恢复）；再重进（3639–3663）3655 行同样恢复为已拉。整个会话 `SW146_LEVER_ELEV2` 只出现 3426–3427 两行，即只写 TRUE 一次（Elevator one-shot 不写 false）。存档 `savegame_0.save`（475684 B，16:51:14 自动保存）：`sceneElements.d08z01s02` 13 条 = 8 条 `LFE_SWITCH_*` + 5 条原版，其中 `LFE_SWITCH_trap-lever-top-elevator_lever-elev2_-19.000_73.000_0.000` 的 `AlreadyUsed: true`，`flags` 的 `SW146_LEVER_ELEV2: true`；用户确认 x=-19 上方平台出现。
- 回归：x=0 `trap-lever-top` 本轮又拉两次：3443 行 `Starting using: trap-lever-top` → 3449 行 `SW146_LEVER_TOP` TRUE；重进（3518）3528 行 `SET LEVER DOWN instant` 恢复已拉；3558 行再拉 → 3563 行 FALSE；再重进（3639）3650 行 `SET LEVER UP instant` 恢复朝上；存档该记录 `AlreadyUsed: false` 与旗标一致。其余七根拉杆本轮没有新交互（沿用上一轮存档状态），用户回报无误。`lever-empty` 每次载入一条 `EmptyValue` 警告（3377、3519、3640）；没有 `Level Framework Extended` 的异常行（日志中其它夹具的 D03Z 文件读取失败与 `verify-*` 警告/错误不涉及本表 placement）。
- 判定：第 9 项**通过**。第 12、13 项（存档读档）仍未执行。


## 实机记录：阶段 C（拉杆存档读档，2026-12-16）

- Build/fixture: same plugin as the phase-B rerun that passed (merged tree `tmp-verify-p1-fix` @ `a4ea3c6` + lever fixes `9f57d3e`); 151040 bytes, SHA-256 `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`. Re-deployed after user approval; backup `C:\Users\28090\AppData\Local\Temp\lfe-phasec-backup-20261216-1734\` (old dll 144384 B `401B266D…`, old fixture 3118 B `663285B5…`). Fixture `D08Z01S02.json` 1215 bytes, SHA-256 `8920786D13421CECA1F55B21C21B30EEE6FDFD3A88AE75E5E6C0008D7E3C5C95`. Levers `trap-lever-multiple` y=73: x=-27 `lever-save` -> `SW146_LEVER_SAVE`; x=-23 `lever-a` -> `SW146_LEVER_13A`; x=-19 `lever-b` -> `SW146_LEVER_13B`. Platforms `platform-solid-brotherhood-1` y=80: `obs-lever-save`, `obs-lever-13a`, `obs-lever-13b` with `condition` `flag:<matching flag>`.
- Snapshots in `%TEMP%\fr-146\phase-c\`: `original\` (before test), `A\`, `B\`, `C\`, `D\` (each with `savegame_0.save`, `savegame_0_modded.save`, `savegame_0.save_backup`); log copies `log-at-A.txt`..`log-at-D.txt`, `log-A-load.txt`, `log-C-load.txt`, `log-D-load.txt`. `savegame_0.save` SHA-256: original `47865C3201C72CE40FBF70D791FE8D0691852921BE4A465F79E52A03309FD823` (475440 B); A `A97C2D95E12BDA441E85E5C9D1FEA24B6146E7C6859C60B7C3F0BDD900E2D356` (474200 B); B `A6548306A8DB7B49CA831CF14D28F9874ED68731BAC5A11BF32580A35BFC7B6A` (474228 B); C `FA8E069B9BC4AB52E0AD3404371162CF64830406BC43A3EFD27FD7B29664E6CD` (473296 B); D `8E3C17A458EF5DD9BC38BAB1E48B2EE92880A68F105C4C746729E5C612D14E25` (474352 B).
- Item 12, first pull (log-at-A): 10658 `Starting using: trap-lever-multiple` -> 10664 `Flag SW146_LEVER_SAVE has been set to TRUE` -> 10677-10682 `OnBeforeLevelLoad D08Z01S02` / `Persistence SAVE: D08Z01S02`. Snapshot A: `lever-save` `AlreadyUsed: true`, flag `SW146_LEVER_SAVE: true`, `lever-a`/`lever-b` false. User saw the platform appear and the lever down after leaving and re-entering.
- Item 12, read-back A (log-A-load): 650-652 `SET LEVER ... instant` = UP / UP / DOWN (only `lever-save` restored down); 679-682 console `flag test sw146_lever_save` printed true. No `Starting using` line and no flag write line in that session; user confirmed the platform appeared and the lever was down. Leaving to the menu saved at 701-706 (save 473260 B, `lever-save AlreadyUsed: true`, flag true).
- Item 12, second pull (log-at-B): 12333 `Starting using: trap-lever-multiple` -> 12344 `Flag SW146_LEVER_SAVE has been set to FALSE` -> 12356-12361 SAVE S02; after re-entering at 12427 lines 12419-12421 are all UP. Snapshot B: `lever-save` `false`, flag false.
- Item 12, read-back B (later session): 858-860 all three UP; 884-887 console `flag test sw146_lever_save` printed false; user confirmed no platform. No new flag write line.
- Item 13: from the B-read state (all three up, flags false) only `lever-a` was pulled. Log-at-C 891 `Starting using` -> 896-897 `Create flag SW146_LEVER_13A` / `Flag SW146_LEVER_13A has been set to TRUE` (no 13B write) -> 906-911 SAVE S02 -> 969-971 re-entering S02 restores UP / DOWN / UP (only `lever-a` down). Snapshot C: `lever-a` true, `lever-b` false, `lever-save` false; `13A` true, `13B` absent.
- Item 13, read-back C (log-C-load): 3574-3576 UP / DOWN / UP (only `lever-a` down); user saw `lever-a` down with its platform and `lever-b` up without one. Then `lever-b` was pulled: 3600 `Starting using` -> 3605-3606 `Create flag SW146_LEVER_13B` / `Flag SW146_LEVER_13B has been set to TRUE` (no new 13A write) -> 3616-3621 SAVE S02 -> 3680-3682 re-entering S02 DOWN / DOWN / UP; both platforms present. Snapshot D: `lever-a` true, `lever-b` true, `lever-save` false; `13A` true, `13B` true.
- Item 13, read-back D (log-D-load, new session 722 lines, 60764 B): 648-650 DOWN / DOWN / UP (`lever-a` and `lever-b` down, `lever-save` up) -> 671-679 console `flag test SW146_LEVER_13A` and `13B` both true -> 693-698 SAVE S02 -> 700 main menu. No `Starting using` line, no flag write line; user confirmed both levers down, both platforms present, `lever-save` up with no platform.
- Cleanup: original save restored to the save directory (three hashes match the pre-test snapshot), dev-copy plugin and fixture restored to the pre-deploy backup (dll 144384 B `401B266D…`, fixture 3118 B `663285B5…`). `[TRACE]` lines come from the test installation's tracking component, not from this mod. Verdict: items 12 and 13 **pass**.

## 实机记录：阶段 D（玻璃罩存档读档与读档修复，2026-12-16）

- Build and fixture. Phase D started on the same merged plugin as the passing phase-B rerun (merged tree `tmp-verify-p1-fix` @ `a4ea3c6` + lever fixes; 151040 bytes, SHA-256 `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`), re-deployed on 2026-12-16 18:38 after approval; the pre-deploy backup is `C:\Users\28090\AppData\Local\Temp\lfe-phased-backup-20261216-1835\` (old dll 144384 B `401B266D…`, old fixture 3118 B `663285B5…`). Fixture `D08Z01S02.json`: 1606 bytes, SHA-256 `485BB7BED7411DC09CA1D464FB1173B59B752E3B5643A9453E917AD5C5C0FDBF` (source `%TEMP%\fr-146\deploy\phase-d-glass.json`). Four `trap-glassSwitchBulb` at `y = 73`: x=-27 `sw146-3` -> `SW146_GLASS3_FLAG`; x=-23 `sw146-5` -> `SW146_GLASS5_FLAG`; x=-19 `switch-a` -> `SW146_GLASS6_A`; x=-15 `switch-b` -> `SW146_GLASS6_B`. Four `platform-solid-brotherhood-1` at `y = 80`: `obs-glass3`, `obs-glass5`, `obs-switch-a`, `obs-switch-b` with `condition` `flag:<matching flag>`. None of the four flags existed in the save before the test (initial false) and the four placement identities were new.

- Snapshots and log copies are under `%TEMP%\fr-146\phase-d\`. `savegame_0.save` SHA-256 (each snapshot directory also holds `savegame_0_modded.save` and `savegame_0.save_backup`): D1 `01F65D5284D5B4B068BFFC1FA066CC5F9952DE5E4F29EC18074913B48CC46EE8` (474508 B), D6A `AD7C6562CA1C4033C477F4154FDA9C0D3FF68916301642028E964A982BDBA3B4` (474568 B), DBEFORE `4F081BAC9FB5EAC397B8AB84F4DC956091D4217C04AE54FB1BC690A91DF0A5B8` (474692 B), D5F `97EBD8DCE19B4C659F91980E167ADB844F411C4F9BAE4D9DB77D4E297684EA7D` (474760 B), D5F2 `06B9A3427D9094CEB3763865A3F3393C488F084B5410E73CB1757D32D5CE69FA` (474812 B), DREPAIR `4B7EC094342BFE43213CA3848254ECB7C30AADAA23BAAD8A8A8C8B4CCCF4B8D9` (473964 B), R2 `8F628A0037717C77DFAD1D9172A4AB1B9866F2D0EEAEC273073A874FEA393420` (473636 B).

- Observations on the original build `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`:
  - First load (before any break): `log-at-D1.txt` 9094–9097 four `LoadSnapShot -- NO DATA FOR trap-glassSwitchBulb`; the four flags stayed false (none was written on that load). Breaking `sw146-3` gave 9121–9122 `Create flag SW146_GLASS3_FLAG` / `Flag SW146_GLASS3_FLAG has been set to TRUE.`, then 9133–9138 `OnBeforeLevelLoad D08Z01S02` / `Persistence SAVE: D08Z01S02`. Snapshot D1: only `sw146-3` `used: true`, the other three `used: false`; only `SW146_GLASS3_FLAG: true`. The user saw its platform after leaving and re-entering.
  - `log-at-D6A.txt`: breaking `switch-a` gave 11012–11013 `Create flag SW146_GLASS6_A` / set to TRUE, 11043–11048 and 11136–11141 saves. Snapshot D6A: `sw146-3` and `switch-a` `used: true`, `switch-b` and `sw146-5` `used: false`; `SW146_GLASS3_FLAG` and `SW146_GLASS6_A` true, the other two flags absent (false). The user saw the `switch-a` platform after re-entering.
  - `log-at-DBEFORE.txt`: breaking `switch-b` gave 11758–11759 `Create flag SW146_GLASS6_B` / set to TRUE; breaking `sw146-5` gave 12518–12519 `Create flag SW146_GLASS5_FLAG` / set to TRUE; saves at 12532–12537 and 12630–12635. Snapshot DBEFORE: all four receivers `used: true`, all four flags true. Leaving and re-entering did not reset a flag.
  - The first attempt to clear a flag (`log-at-D5F.txt`, 19749 lines) typed `flag set/clear sw166_glass3_flag` (19702, 19719). That touched an unrelated flag (`SW166_GLASS3_FLAG`), so D5F was discarded: all four fixture flags were still true.
  - `log-at-D5F2.txt` (26210 lines): 21727–21730 `flag test sw146_glass3_flag` true; 23518–23522 `flag clear sw146_glass3_flag` → `Flag SW146_GLASS3_FLAG has been set to FALSE.`; console 26090 `load d08z01s02`; 26137 `Applying level modifications for D08Z01S02`; 26146 `OnLevelLoaded D08Z01S02`; 26147 `Flag SW146_GLASS3_FLAG has been set to TRUE.` (the old repair postfix ran); 26148–26149 REVEAL flag toggles; 26176–26188 `Persistent: SAVEGAME` → `OnBeforeLevelLoad D08Z01S02` → `Persistence SAVE: D08Z01S02`; 26190 main menu. The saved flag was still false (snapshot D5F2: all four receivers `used: true`, `SW146_GLASS3_FLAG: false`) and the user saw the x=-27 platform gone: the repaired value had been overwritten during the same load.
  - Root cause (decompiled game): `PersistentManager.LoadSnapShot` (`%TEMP%\fr-146\game-decompiled\Framework.Managers\PersistentManager.cs` 730–809) first restores the scene objects (line 770 `SetCurrentPersistentState`), then loops `persistenceSystems` (line 786) and calls `EventManager.SetCurrentPersistentState` (`Framework.Managers\EventManager.cs` 437+). That method sets every flag to false and re-applies the snapshot's saved flags, wiping the write made from the receiver's restore method.

- Fix `b72586981e656bb09df4ea323febe500a1e917f3` (pushed `76f0374..b725869`): `TriggerReceiver_LoadFlagRepair_Patch` is removed. `PersistentManager_LoadFlagRepair_Patch` is a postfix on `PersistentManager.LoadSnapShot`: after a snapshot with a non-empty scene name has been restored it scans active `TriggerReceiver`s carrying a `SwitchFlagWriter`, reads the receiver's restored private `alreadyUsed` field and calls `RepairAfterLoad`. The empty scene name of the save-slot pre-step is skipped; `ResetCurrent` uses the same method. New test `SwitchFlagRepairTests`. Debug build 0 warnings / 0 errors, 245 tests passed, id-audit 296 ids / 13 families / 0. Merged rebuild Release: 0/0, 376 tests passed, id-audit 312 ids / 12 families / 0, dll 151552 bytes SHA-256 `C5B59E12BEFB549F055F3F4CAC0399A30CA15EF2C0E9EB764FB56F759D1430EB` (built 21:19:12). Re-deployed after approval; backup `C:\Users\28090\AppData\Local\Temp\lfe-phased2-backup-20261216-2124\` (old dll `E4A11034D82D374D5AFBBAE2CF33EA873B99A039C1B33442582EB8781695B704`, 151040 B; fixture unchanged).

- Repair read-back (`log-Drepair-load.txt`, 804 lines, 69010 B): 499 `LOADGAME` → 555–584 `D08Z01S01` → 626 console `load d08z01s02` → 638 preload S02 → 647 `PERSITENT EVENT: OnLevelLoaded D08Z01S02` → 651 `Flag SW146_GLASS3_FLAG has been set to TRUE.` → 669–672 `flag test SW146_GLASS3_FLAG` prints `true`. The x=-27 platform was expected to appear on the next entry (conditions are evaluated at preload): the user left (681–686 save), returned (737–756 loaded) and reported the platform appeared; 775–780 save, 782 main menu. Snapshot DREPAIR: all four receivers `used: true`, all four glass flags true (the other three were already true in D5F2).

- R1-A (`log-R1A.txt`, 804 lines, 69086 B): restored D1 → 498 `LOADGAME` → 554–580 `D08Z01S01` → 625 console `load d08z01s02` → 637–652 `D08Z01S02` loaded → 669–672 `flag test SW146_GLASS3_FLAG` true → the user struck the already broken cover again (no effect) → 695–700 save → 720 `D08Z03S03` → 751–765 re-entered `D08Z01S02` → 788–793 save → main menu. No `SW146_GLASS*` write line in the whole session (the untouched open covers did not get a repair either). Save after the run: 473708 B; only `sw146-3` `used: true`; only `SW146_GLASS3_FLAG` true.
- R1-B (`log-R1B.txt`, 2556 lines, 172013 B): 520 `LOADGAME` → 2490 `D08Z01S02` loaded → 2507–2510 `flag test sw146_glass3_flag` true → 2527–2532 save → main menu; no flag write line. Save 474560 B, same state. The R1-B log has no `D08Z03S03` load: the leave-and-return step was recorded in R1-A and again in R2.

- R2 (`log-R2.txt`, 819 lines, 70185 B): restored D6A → 491 `LOADGAME` → 625 console `load d08z01s02` → 637–652 `D08Z01S02` loaded → 681–682 `Create flag SW146_GLASS6_B` / `Flag SW146_GLASS6_B has been set to TRUE.` (the only `SW146` write in the session, from `switch-b` breaking) → 692–697 save → 717 `D08Z03S03` → 748–762 re-entered `D08Z01S02` → 790–795 save → main menu. Snapshot R2: `sw146-3`, `switch-a`, `switch-b` `used: true`, `sw146-5` `used: false`; `SW146_GLASS3_FLAG`, `SW146_GLASS6_A`, `SW146_GLASS6_B` true, `SW146_GLASS5_FLAG` absent (false). The user reported that the read-back matched D6A, breaking `switch-b` was accepted, and after leaving and re-entering the `switch-b` platform appeared while `switch-a` and `sw146-3` stayed broken and `sw146-5` stayed intact.

- Cleanup: the original save was put back (three files match the pre-test snapshot: `savegame_0.save` 475440 B `47865C3201C72CE40FBF70D791FE8D0691852921BE4A465F79E52A03309FD823`, `savegame_0_modded.save` 9149 B `7F856DEE…`, `savegame_0.save_backup` 475252 B `18EF8791…`); the dev copy was restored to `lfe-phased-backup-20261216-1835` (dll 144384 B `401B266D…`, fixture 3118 B `663285B5…`). Verdict: items 3, 5 and 6 **pass**.

## 条件求值时机（框架既有行为）

`level` 的 additions 只在关卡预载时按条件过滤一次：`Blasphemous.Framework.Levels/LevelFramework.cs` 的 `OnLevelPreloaded`（第 80–93 行）调用 `AddObjects`，后者在第 136 行用 `CheckCondition` 过滤；`CheckCondition`（第 196–210 行）就在这一刻读取 `Core.Events.GetFlag`。

因此，旗标如果在本次载入之后才被写成 true，当时被过滤掉的 addition 不会被补建，已经建出的对象也不会重新判断条件。要看到 `condition: flag:` 的平台随开关出现，必须离开并重进场景或读档。这是框架的既有设计，不是本 spec 的缺陷；「写旗立刻改变场景」需要另一个能力，不在本表范围内。
