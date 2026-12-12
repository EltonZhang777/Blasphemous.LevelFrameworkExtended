# 开关与拉杆旗标行为实机运行表

适用范围：#147 为玻璃罩开关与拉杆绑定 `flag_changed_on_trigger` 的运行时手工验证。

**本页是空白运行表，不是报告。** 下列十四个项目都尚未执行，仓库中也没有针对本功能的实机运行记录；执行者每完成一项，把观察写进该项目的「记录」栏，并在文末判定表登记。

## 运行前提

- 使用当前分支构建并部署的插件、测试 profile 与可进入的场景。每次启动游戏前按交付规则取得明确批准，并记录 session 与构建 hash。
- 场景名在本表写作占位符 `<scene>`。仓库现有页面没有为旗标验证指定场景，因此执行者自行选择一个可编辑、可反复进出的场景，并把实际场景名抄进判定表的证据栏。玻璃罩开关与拉杆都按 `type` 生成，不要求 `<scene>` 与它们各自的源场景相同。
- 关卡编辑加在 `Modding/levels/<ModName>/<scene>.json` 的 `additions` 数组里。每个 `ObjectData` 至少写 `type`、`id`（本表内唯一）、`position`，需要旗标时再写 `properties`。
- 旗标 id 一律写作占位符 `<flag_id>`。每个项目使用一个独立的实际旗标 id，互不复用；同一项目的多个对象则用 `<flag_id_a>`、`<flag_id_b>` 区分。
- **观察旗标的方式**：在 `<scene>` 里另放一个可观察的 addition，把它的 `condition` 写成 `"flag:<flag_id>"`；每次写旗后重新载入场景或读档，确认该对象出现。若关卡里已有监听该旗标的门、陷阱或平台，也可以直接看它的反应。mod 的日志只记录诊断，不记录写旗，因此日志不能单独作为旗标为真的证据。
- 每个项目开始前清空或换用新的存档槽，避免上一项留下的已消费状态和旗标污染下一项；需要跨启动时，把「保存—退出—启动—读档」的每一步都记下来。

## 实现边界（读表前先看）

- 运行时由三个 patch 类加一个 prefix 组成：`TriggerReceiver_LoadFlagRepair_Patch`（仅在读档时修复接收器）、`TriggerReceiver_Break_Flag_Patch`、`Lever_InteractionEnd_Patch`，另有 `ActionableSwitch_Use_Prefix`。需求文本写作「恰好两个 adapter」，实际比它多一个读档修复钩子和一个 prefix；这是有意的实现偏差，不是重复注册。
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
| 1 |  |  |  |
| 2 |  |  |  |
| 3 |  |  |  |
| 4 |  |  |  |
| 5 |  |  |  |
| 6 |  |  |  |
| 7 |  |  |  |
| 8 |  |  |  |
| 9 |  |  |  |
| 10 |  |  |  |
| 11 |  |  |  |
| 12 |  |  |  |
| 13 |  |  |  |
| 14 |  |  |  |
