# Properties 契约手工验证

适用范围：#64 `Record in-game verification for the properties contract`。

## id 记录口径

#87 把 252 个 type id 换成了新命名，本夹具用到的六个 creator 里有三个换了名；#121 又把其中的 `platform-droppable-vertical-graveyard` 改为 `platform-droppable-peaks`，其余五个当前名不变。本文因此混有两类 id 引用，不要一律改写：

- **夹具表、判别度论证与「实现说明」**描述读者今天要对照的东西，按**当前**注册名维护。
- **带日志行号、字节数或 SHA-256 的引文**是那次运行实际打印的字符串，按其记录时点的原名照录；这类引文前标注「原 id」。

替换对照（`ladder-jondo`、`ladder-brotherhood`、`spikes-jondo-tiny` 未改名；表中最后一行是判别度论证里的候选，不是夹具条目）：

| 原 id | 当前注册名 |
|---|---|
| `platform-droppable-Verdical-Graveryard` | `platform-droppable-peaks`（#87 曾改为 `platform-droppable-vertical-graveyard`） |
| `platform-solid-brotherhood1` | `platform-solid-brotherhood-1` |
| `platform-solid-brotherhood2` | `platform-droppable-brotherhood-2`（该 id 同时被层级纠正由 `solid` 改为 `droppable`） |
| `platform-solid-SewerpuzzleReward` | `platform-solid-sewerPuzzleReward` |

`PropertiesParser`、`PropertiesBinder` 与 `PropertiesContractDecorator` 都必须触及 `GameObject` 和
`ObjectData`，而 Level Framework 在仓库外以 reference assembly 形态提供 Unity 类型（ADR 0003），
所以在 net8 测试项目里只能验到解析与绑定两层的数据结果。标记是否被兑现、装饰器是否真的排在
modifier 自身逻辑之前、以及畸形属性行能否不再拖垮关卡加载，只能在真实运行时证明一次。本记录
就是那一次。

结论：`PASS`，但三条验收项的证据强度不同，逐条标注如下，不合并成一个笼统的通过：

| #64 验收项 | 证据强度 | 依据 |
|---|---|---|
| 标记 creator 解析 properties 并按配置产出 placement/sizing | **实机观察 + 日志** | 玩家观察；BepInEx 上四条诊断分布；Editor Mode 对象计数独立佐证节数 |
| 畸形属性行记一条 error 且关卡仍加载 | **日志** | BepInEx 第 460 行 error 与第 455 行关卡加载并存 |
| 未标记 creator 行为与变更前一致 | **源码推理**（非对照观察） | 该 modifier 从不读取 `properties`；**没有**跑变更前基线启动 |

## 验证输入

- 工作树：`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-60-properties-contract`
- 分支：`issue-60-properties-contract`
- 最终实机 HEAD：`f4e5c0d429f4c156ebfdd09fcc5dc75f22520371`
- 构建：`Debug`（CLI 默认；未请求 Release）
- 插件：`publish/LevelFrameworkExtended/plugins/LevelFrameworkExtended.dll`，95232 bytes，
  SHA-256 `9E9FBE1F58F140E9F8FCCF7126C7BD9BF2333911FBA699A601D7956FE048B6CF`
- 夹具：`test/properties-contract-d08z01s01/D08Z01S01.json`，Git blob
  `a132df06057d1d9ef69d721e396857796e28bfff`（1958 bytes）；工作树 CRLF 文件 2054 bytes，
  SHA-256 `80AF2387B52DE24DA859F66651301B598F3CBB1AA278DF160E3B8E871A0241AB`
- Profile 夹具：`Modding/levels/Level Framework Extended/D08Z01S01.json`，部署后 2054 bytes，
  SHA-256 `80AF2387B52DE24DA859F66651301B598F3CBB1AA278DF160E3B8E871A0241AB`，与工作树一致
- Profile：`C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`
- Test session：`8e5314bc524949b199d07e615e5f8c5d`

夹具不在 CLI 构建包内。CLI 部署包包含 6 个文件：插件、`Blasphemous.NewbieEltonLibs.dll`，以及
D01Z04S18 / D04Z03S01 / D17Z01S01 / D17Z01S05 四个既有 level edit。`D08Z01S01.json` 是按测试
计划单独放入 profile 的测试夹具，测试结束后已恢复 profile 原有文件。

## 启动证据

Snapshot session `8e5314bc524949b199d07e615e5f8c5d`：

- 快照状态：`complete`
- 捕获条件：`process_exited`
- 进程状态：`exited`（进程 PID 17448 在玩家上报后自然退出）
- Startup state：`mod_loaded`
- Ready state：`ready`
- BepInEx 日志：768 行，72795 bytes，SHA-256 `357C5CFB01E97730E9DF0EBB0D2A0A96E855D647084A7849E11CC1A578F07596`
- Unity 日志：1675 行，101150 bytes，SHA-256 `01961450D23F6BB14C13F4D703801CF3E9CE9ADED1D0C014A2650BFE4DFD01AA`
- BepInEx 第 25 行：`Loading [Level Framework Extended 0.1.0]`
- BepInEx 第 44 行：`Registering mod: Blasphemous.LevelFrameworkExtended (0.1.0)`
- BepInEx 第 85/124/125/146/153/154 行：夹具所需的六个 creator 全部注册
- BepInEx 第 393-397 行与第 399 行：六个类型原型在启动时全部加载成功（第 398 行是一条与本契约无关的
  `Failed to load missing assembly: Anonymously` 警告）
- BepInEx 第 455 行：`LevelManager:  Load and activate level D08Z01S01`
- BepInEx 第 459 行：`Applying level modifications for D08Z01S01`

六个 creator 的注册行原文（原 id，照录 `f4e5c0d` 那次运行的 BepInEx 日志；当前注册名见「id 记录口径」对照表）：

```text
85:  [Message:Level Framework] Registered custom object creator: spikes-jondo-tiny
124: [Message:Level Framework] Registered custom object creator: ladder-jondo
125: [Message:Level Framework] Registered custom object creator: ladder-brotherhood
146: [Message:Level Framework] Registered custom object creator: platform-droppable-Verdical-Graveryard
153: [Message:Level Framework] Registered custom object creator: platform-solid-brotherhood1
154: [Message:Level Framework] Registered custom object creator: platform-solid-brotherhood2
```

## 夹具与判别度

六个 addition 都在 `D08Z01S01` 的同一横向区域，x 从 −100 到 −20，y 从 10 到 16。

| id | type | 位置 | properties |
|---|---|---|---|
| `contract-ladder-fill` | `ladder-jondo`（标记） | (−100, 13) | `object_method=fill`、`y_boundary=inner`、`y_adjust=top`、`top=16`、`bottom=10` |
| `contract-platform-fill` | `platform-solid-brotherhood-1`（标记） | (−60, 13) | `object_method=fill`、`x_boundary=inner`、`x_adjust=left`、`y_boundary=none`、`left=-63`、`right=-57` |
| `contract-ladder-malformed` | `ladder-brotherhood`（标记） | (−20, 13) | 同上第一组五行，另加一行 `missing the separator` |
| `contract-platform-unknown` | `platform-droppable-brotherhood-2`（标记） | (−60, 10) | 同上第二组六行，另加 `no_such_property = 1` |
| `contract-unmarked-spike` | `spikes-jondo-tiny`（**未标记**） | (−40, 13) | `missing the separator`、`half a pair =` |
| `contract-unmarked-platform` | `platform-droppable-peaks`（**未标记**） | (−40, 16) | 无 |

判别度来自两对对照：

1. `contract-ladder-malformed` 与 `contract-unmarked-spike` 写了**完全相同**的坏行。前者必须报
   error 并继续生效，后者必须完全无动静。同一段文本在两条路径上产生不同结果，才能区分「标记被
   兑现」和「所有 creator 都被顺带改了」。
2. `contract-ladder-fill`（7 节，跨度 6.0）与 `contract-ladder-malformed`（3 节，跨度 4.8）用的
   是同一族但节长度不同的 creator。属性被忽略时只会剩 1 节原始 sprite，节数与覆盖范围都会明显
   缩小。

`platform-droppable-peaks` 的 modifier 是 `NoModifier`，源码只设对象名字
（`obj.name = _name;`），不读 `properties`，也不实现 `PropertiesContract`。选它作未标记样本
之前先排除过 `platform-solid-sewerPuzzleReward`：后者注册为 `ColliderModifer`，本身就是标记
creator，用它会让「未标记不受影响」这项验收自相矛盾。

## 玩家观察

玩家在 session `8e5314bc524949b199d07e615e5f8c5d` 进入 `D08Z01S01`，逐项报告。观察由玩家
本人完成，不由日志推断。

| id | 预期 | 观察 | 结论 |
|---|---|---|---|
| `contract-ladder-fill` | 7 节竖梯，覆盖 y 10.4–16.0 | 竖梯，节数符合 | 通过 |
| `contract-platform-fill` | 3 块并排实心平台，x −62/−60/−58（覆盖 −63 到 −57） | 3 块并排 | 通过 |
| `contract-ladder-malformed` | 3 节竖梯，覆盖 y 11.2–16.0 | 连续整条竖梯，位置 y≈11.2–16 | 通过 |
| `contract-platform-unknown` | 3 块并排单向平台，x −61/−59/−57（覆盖 −62 到 −56） | 3 块并排 | 通过 |
| `contract-unmarked-spike` | 1 个尖刺，日志零诊断 | 1 个尖刺，无异常 | 通过 |
| `contract-unmarked-platform` | 1 个掉落平台，无 properties | 正常出现 | 通过 |

玩家同时确认：无崩溃、无卡加载、无贴图错乱。

关于 `contract-ladder-malformed` 的一项记录更正：本轮交接时曾预期它「3 节、能看出空隙」。这个
预期是错的。fill 的节间距恒等于节长度（`FillableObjectModifier.cs:172-174`：
`segmentPos = to - ((i + 0.5) * segSize)`），3 节 × 1.6 = 4.8，首尾相接覆盖 11.2–16.0，必然连续。
玩家观察到的是一条连续长梯，这与实现的正确行为一致。玩家据此确认该项通过，未追加启动。

## 日志诊断

本轮唯一的目标态诊断是两行，均在 `D08Z01S01` 加载时产生：

```text
460: [Error  :Level Framework Extended] contract-ladder-malformed: properties[5]: element 'missing the separator' has no '=' separator
461: [Warning:Level Framework Extended] contract-platform-unknown: Unknown property 'no_such_property'; it was ignored.
```

同样的两行在 Unity 日志第 851-852 行各出现一次（同一场景被二次加载时在第 602-603 行与
1211-1212 行重复），这是场景重载，不是重复报告。

逐 id 的诊断分布，与 `PropertiesContractFixtureTests` 的断言逐项一致：

| id | 诊断 | 严重级 |
|---|---|---|
| `contract-ladder-fill` | 无 | — |
| `contract-platform-fill` | 无 | — |
| `contract-ladder-malformed` | 1 条 `MissingSeparator`，索引 5 | Error |
| `contract-platform-unknown` | 1 条 `UnknownKey`，`no_such_property` | Warning |
| `contract-unmarked-spike` | **无** | — |
| `contract-unmarked-platform` | **无** | — |

`contract-unmarked-spike` 的输入确实包含两条本会产生诊断的文本（无 `=` 与空值；空值现为
Warning）。它没有产生
任何日志，证明标记未被采纳的 creator 完全不进入解析路径。

多节生成在 Editor Mode 的原始对象拾取诊断中得到独立佐证：

```text
747: ORIGINAL_OBJECT_PROVENANCE_REJECTED logic:## GAMEPLAY LOGIC/LadderTrigger_contract-ladder-malformed#-26076
748: ORIGINAL_OBJECT_PROVENANCE_REJECTED logic:## GAMEPLAY LOGIC/contract-ladder-malformed_Segment_1#-26092
752: ORIGINAL_OBJECT_PROVENANCE_REJECTED logic:## GAMEPLAY LOGIC/contract-ladder-malformed_Segment_2#-26100
749: SELECTION_CANDIDATES_AVAILABLE Original Objects: 3 Original Objects overlap the pointer.
```

`LadderTrigger_contract-ladder-malformed` 是 `LadderModifier.Apply` 给根对象改的名字
（`LadderModifier.cs:43`），`_Segment_1` 与 `_Segment_2` 是 fill 生成的克隆
（`FillableObjectModifier.cs:183`）。三个对象同时与光标重叠，与「3 节首尾相接」一致；若属性被
忽略，这里只会有 1 个对象。

以下日志属于本 profile 的其他 Mod 或既有夹具，不是本契约：

- `Failed to load level edit file ... Editor Mode\D03Z01S02.json`（第 65 行）：Editor Mode 的旧
  文件在测试前就已损坏，与本 mod 无关，也不是 properties 解析路径。
- `Failed to load missing assembly: Rewired_Windows_Lib.resources`：Modding API 的既有警告。
- `Term Map/D23 not found in Maps Localization`：Level Framework 的既有本地化警告。
- `ORIGINAL_OBJECT_PROVENANCE_REJECTED`：Editor Mode 对 mod 生成对象报的拾取诊断，属于该 Mod
  的既有行为，只在本轮被当作对象计数佐证使用。

未出现 `NullReferenceException`、`JsonSerializationException`、`TypeInitializationException`。

本节的诊断表是启动 HEAD `f4e5c0d` 那次运行的历史记录：当时空值（`EmptyValue`）记为 Error，表和引文都按那个状态照录。按 [ADR 0004](../adr/0004-properties-parsing-contract.md) 的修订（2026-12-12），当前严重级是 Warning；这次放宽落在共享的 `PropertiesParser` 上，影响 properties 契约的所有消费者，不只旗标属性。因此本节是历史记录，不是当前契约的快照，页内日志行号、字节数与 SHA-256 也不随本次修订改写。

## 实现说明与偏差

- 装饰器在注册期替换标记 modifier（`Components/LevelObject.cs:34-35`：
  `IModifier registered = modifier is IPropertiesContract consumer ? new PropertiesContractDecorator(consumer) : modifier;`），
  因此 vendored 的 `ObjectCreator` 与 `IModifier` 未被修改，也未新增构造重载。
- 装饰器的 `Apply` 只跑 stage one 并把 `PropertiesParseResult` 交给标记 modifier
  （`PropertiesContractDecorator.cs:24-29`），从不调用标记 modifier 的双参数
  `IModifier.Apply`。切分因此只发生一次。
- 解析与绑定两层只返回数据；严重级到日志级别的映射集中在
  `PropertiesDiagnosticLog.Report`（`PropertiesDiagnosticLog.cs:27-37`）。是否放弃对象由
  modifier 决定，不在解析层。
- 既有 238 个对象注册未改动（这是 `f4e5c0d` 时点的口径；#87 后注册表为 288，#121 后为 286）。

## 构建与离线验证

本轮实机复测使用的命令，取自 worktree
`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-60-properties-contract`：

```powershell
# 实机部署前的构建（CLI run 内部执行的就是这两步）
dotnet build Blasphemous.LevelFrameworkExtended.sln -c Debug --no-incremental

# 仓库外测试副本（仓库目录内直接 dotnet test 会因 testhost.x86 拿不到父进程句柄而中止）
dotnet vstest <复制后的>\BloodPlatformGraph.Tests.dll
```

结果：

- Debug 构建：`0 Warning(s)`、`0 Error(s)`。
- 测试：`Failed: 0, Passed: 161, Skipped: 0, Total: 161`（这是**启动当时** `f4e5c0d` 的数字）。
- 当前 HEAD `0ecf571` 的同一套命令为 **`Failed: 0, Passed: 169`**；多出的 8 条是本次评审后补的
  包装器回归测试，不改变生产行为。

`dotnet test` 在仓库目录内会以 `Test Run Aborted` 结束，原因是 `testhost.x86` 无法取得父进程句柄
（`System.ComponentModel.Win32Exception (5): Access is denied` @ `ProcessHelper.SetExitCallback`）。
这是本机环境限制，不是代码问题；上述测试数字取自仓库外副本。

## 与当前 HEAD 的关系

本记录记录的实机观察发生在启动 HEAD `f4e5c0d429f4c156ebfdd09fcc5dc75f22520371`。当前分支 HEAD
为 `0ecf571d937bf653eab98ad14a4a1307b30cec30`，中间有两次提交。逐项核对二者在**运行时路径**上
的关系：

| 文件 | `f4e5c0d..0ecf571` | 是否在运行时路径 |
|---|---|---|
| `ObjectModifiers/Properties/PropertiesBinder.cs` | 未改 | 是（两个消费者直接调用） |
| `ObjectModifiers/Properties/PropertiesContractDecorator.cs` | 未改 | 是（注册期装饰器） |
| `ObjectModifiers/Properties/PropertiesDiagnosticLog.cs` | 未改 | 是 |
| `ObjectModifiers/Properties/IPropertiesContract.cs` | 未改 | 是 |
| `Components/LevelObject.cs` | 未改 | 是（注册钩子） |
| `ObjectModifiers/ColliderModifier.cs` | 未改 | 是 |
| `ObjectModifiers/LadderModifier.cs` | 未改 | 是 |
| `ObjectModifiers/Properties/PropertiesParser.cs` | **仅删末尾空行**（文件末字节 `\n` 移除，无代码变化） | 是 |
| `ObjectModifiers/Properties/FillableProperties.cs` | `Parse` 改为委托 `PropertiesBinder` | **否**（生产代码零调用方，见下） |
| `ObjectModifiers/Properties/LadderProperties.cs` | 同上 | **否**（同上） |
| `docs/verification/properties-contract.md` | 记录本身 | 否 |
| `test/**`（3 个文件） | 测试补充 | 否 |

`FillableProperties.Parse` 与 `LadderProperties.Parse` 在 `Blasphemous.LevelFrameworkExtended/`
下检索无任何调用点；运行时的两个消费者走的是 `ColliderModifier.cs:66` 与 `LadderModifier.cs:39`
的 `PropertiesBinder.Bind<T>(parsed)`。因此那次启动所执行的代码路径，在当前 HEAD 上没有被修改过
（`PropertiesParser.cs` 只有末尾换行差异）。

据此，本记录对当前 HEAD 的运行时行为成立；但**这不是一次对 `0ecf571` 的重新实机验证**，本记录不
宣称做过。

这个结论有一个例外，读本节时不能忽略：后来 ADR 0004 的 2026-12-12 修订把空值的 `EmptyValue`
从 Error 改成 Warning，落点正是共享的 `PropertiesParser`。因此本记录中的解析结果、绑定结果和
「关卡仍加载」的观察依然成立，但**任何涉及空值日志级别的行已不再代表当前行为**——当前是
Warning，本记录里记的是 Error（见上一节末尾的说明）。

## 证据限制

- 观察由玩家口述，未提供逐对象截图。节数结论有一半独立佐证来自 Editor Mode 的对象计数日志，
  但每节的具体尺寸与位置没有像素级证据。
- 一次启动只覆盖一个场景。其余三个既有 level edit（D01Z04S18 / D04Z03S01 / D17Z01S01 /
  D17Z01S05）在本次启动中随包部署但未被单独巡视；它们不含 properties 的语法变化，离线语料
  测试也不覆盖它们的运行期行为。
- **未标记 creator 的「行为与变更前一致」是推理而非对照实验**（#64 AC3）。未标记样本
  `spikes-jondo-tiny` 的 modifier 是 vendored `SpikeModifier`，源码中从不读取
  `ObjectData.properties`，因此「零诊断、正常出现」就是变更前的行为。本记录没有为此跑一次变更前
  的基线启动，也不宣称做过。
- 本记录记录的实机观察绑定启动 HEAD `f4e5c0d429f4c156ebfdd09fcc5dc75f22520371`。当前 HEAD
  `0ecf571d937bf653eab98ad14a4a1307b30cec30` 与该启动在运行时路径上的对应关系见上一节
  「与当前 HEAD 的关系」：八个运行时文件未改，两个 `Parse` 包装器的修改落在生产代码零调用方的
  路径上，`PropertiesParser.cs` 仅少一个末尾换行。因此本记录不冒充对 `0ecf571` 的新一轮实机
  验证，但也未被那次修改证伪。
- 已部署插件 SHA-256 `9E9FBE1F58F140E9F8FCCF7126C7BD9BF2333911FBA699A601D7956FE048B6CF`
  （95232 bytes）由部署 session 的 manifest 记录，与该次 `publish` 目录产物一致。**本地重建无法
  复现该字节**：在同一 worktree 于 `f4e5c0d` 与 `0ecf571` 分别执行 `dotnet build
  Blasphemous.LevelFrameworkExtended.sln -c Debug --no-incremental`，多次构建稳定产出
  `E3CE4DBD…1CF5`（当前 HEAD `0ecf571`）或 `BF6A4DF1…1912`（`f4e5c0d` 独立 worktree），均不等于部署值，
  且同一目录内多次构建彼此一致。这说明该项目的 Debug 构建在本机不可字节复现（单次构建内确定性，
  跨构建环境不确定），因此本记录**不主张**部署 DLL 与任一 HEAD 的重建字节相等；可主张的是部署
  manifest 记录的字节。

## 审批记录

本次验证包含**一次**真实游戏启动，其启动批准在会话线程中获得，逐项记录如下。

### 启动批准

- `source`：用户在本会话中明确回复「批准启动」，回应的是协调者在启动前提交的 #64 验证方案与
  启动请求（方案含夹具设计、六个对象、观察项、Computer Use 适用性评估与方式选择）。
- `action`：构建 Debug 插件、部署到 profile `渎神_mod测试_开发中mod`、并向该 profile 的
  `Blasphemous.exe` 启动一次游戏进行实机观察。
- `normalized_target`：`C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`，
  Test session `8e5314bc524949b199d07e615e5f8c5d`，进程 PID 17448。
- `lifetime`：单次启动。该批准不覆盖第二次启动；若需重测必须重新取得批准。
- `invalidators`：夹具变更、验证后 HEAD 的生产源码变化、或 profile 被重建。
- 观察方式：玩家亲自验证（player-performed in-game verification），由用户在启动前明确选定；
  未使用 Computer Use。

### Spec 偏差审批记录

- `source`：本会话中协调者就 #62 的枚举校验向用户说明「会让 `object_method = 42` 的行为与今天
  不同」，并询问是否超出 #60 范围；用户未提出反对并批准继续。
- `action`：接受 `PropertiesBinder` 对「成功绑定但成员未声明」的枚举值拒绝并产出
  `FieldBindFailed`，而 `#60`/`#62` 原文只要求「未知枚举值」不抛出、不要求拒绝已绑定的数值文本。
- `normalized_target`：`Blasphemous.LevelFrameworkExtended/ObjectModifiers/Properties/PropertiesBinder.cs`
  的 `FindUndefinedEnum` 与调用点；对应测试 `NumericEnumTextIsRejectedAsAnUndeclaredMember`。
- `lifetime`：随本票落地，直到被 ADR 或后续票据修改。
- `invalidators`：引入 `[Flags]` 枚举、或后续票据要求接受未声明的数值枚举文本。
