# Liquid Modifiers 手工验证

适用范围：#59 对 #56 `LiquidModifier` 碰撞尺寸与偏移参数化的实机复验。

## id 记录口径

#87 把 252 个 type id 换成了新命名，两个 liquid creator 也在其中（`Liquid-Mud of TheHolyLand` → `liquid-mud-of-theholyland`，`Liquid-Water of Cistern` → `liquid-water-of-cistern`）；其后的第二轮把前者再改为 `liquid-mud-of-theHolyLand`，#121 又把两个 liquid 并入 `trap` 家族（`liquid-mud-of-theHolyLand` → `trap-mud-holyLine`，`liquid-water-of-cistern` → `trap-water-cistern`）。本文因此混有两类 id 引用，不要一律改写：

- **夹具表与「本轮实机门禁」**描述的读者今天要对照的东西，按**当前**注册名维护。
- **带日志行号、字节数或 SHA-256 的引文**是那次运行实际打印的字符串，按其记录时点的原名照录；这类引文前标注「原 id」。

## 契约

- `LiquidModifier` 由 `internal sealed` 放宽为 `public class`，下游可以引用与继承。
- 尺寸与偏移由构造函数注入；`Apply` 不再读取静态常量，而是把实例字段写入 `BoxCollider2D.size` 与 `BoxCollider2D.offset`。
- `LiquidModifier(Vector2 size)` 等价于偏移为零向量。
- `Apply` 仍设置对象名称、在缺失时补 `BoxCollider2D`，并保持 `isTrigger = false`。
- `#region Liquid` 的两处注册改为 `new LiquidModifier(new Vector2(2f, 0.7f))`：尺寸与改动前的 `private static readonly Vector2 _size = new(2f, 0.7f)` 相同，偏移由改动前的「不写入」变为「显式写入零向量」。

## 验证输入

夹具位于 `test/all-levelobjects-liquid/D08Z01S01.json`，426 bytes，CRLF 换行共 24 处，部署副本 SHA-256 为 `CC9C9D9D4CD5B795A3F9B25A91D12FC531D2139B611D91E00647ABEBFE98B39D`。该字节数与哈希绑定的是 2026-12-07 那次运行的夹具；#121 已把夹具中的 `type` 值改为当前 id，今天复现需要按新文件重算。

夹具在 `D08Z01S01` 中放置两个 liquid addition，两者都落在 `y = 8` 的同一条地面上，便于连续走位比较。下表的 `type` 按当前注册名维护；2026-12-07 那次运行实际加载的是 `liquid-mud-of-theHolyLand` 与 `liquid-water-of-cistern`。

| id | type | position |
| --- | --- | --- |
| `test_levelobject_1` | `trap-mud-holyLine` | `x = -48.0`, `y = 8`, `z = 0` |
| `test_levelobject_2` | `trap-water-cistern` | `x = -56.0`, `y = 8`, `z = 0` |

逐层解析 `D08Z01S01` 的五个 `.unity` 层文件（每个文件有独立的 fileID 空间，且需处理 `m_LocalScale` 含负 x 翻转的 prefab）后确认：`y = 8.000` 处存在连续实心地面，覆盖 `x` 从 `-113` 到 `-5`；其中 `x` 从 `-61` 到 `-17` 一段的上方直到 `y = 26` 没有任何障碍物。因此两个液体都不悬空，玩家可以自由走进走出。

该地面几何来自对导出 Unity 工程的只读解析，不构成游戏内观察。

## 源对象几何

两个 liquid creator 在真实场景中驱动的源对象为：

- `D01Z01S02_LOGIC` 的 `MudAreaEffect (2)`：世界坐标 `(-630.0000, 8.0000)`，`BoxCollider2D` 的 `m_Size` 为 `{x: 12, y: 1}`，`m_Offset` 为 `{x: 0, y: 0}`，`m_IsTrigger` 为 `0`。
- `D01Z05S03_LOGIC` 的 `MudAreaEffect (1)`：`m_Size` 为 `{x: 6, y: 1}`，`m_Offset` 为 `{x: 0, y: 0}`，`m_IsTrigger` 为 `0`。

两个源对象的碰撞盒偏移本来就是零向量，因此改动后显式写入零向量与改动前完全不写 `offset` 在数值上等价，纵向作用范围不应发生变化。框架的 `BaseModifier` 会先把 `obj.transform.position` 设为 LevelEdit 的 `position`，所以夹具里的 `position` 就是世界坐标。

## 构建验证

`#57` 与 `#58` 的构建与测试证据：

```powershell
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Debug
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release
dotnet test test/BloodPlatformGraph.Tests/BloodPlatformGraph.Tests.csproj --configuration Release
```

Debug 与 Release 均为 `0 Warning(s), 0 Error(s)`。测试在仓库外的隔离副本中运行，结果为 `Failed: 0, Passed: 35`（33 个既有用例 + 2 个新增 `LiquidModifierTests` 用例）。在仓库目录内直接运行 `dotnet test` 会因 `testhost.x86` 无法取得父进程句柄而以 `Test Run Aborted` 中止，这是本机既有环境限制，不是代码失败。

## 本轮实机门禁

- 每一轮启动游戏前均取得用户明确批准，并记录该轮 session。
- 使用显式 artifact，profile 为 `C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`。
- 插件 `plugins/LevelFrameworkExtended.dll` 的 SHA-256 必须与本轮声称的构建一致。
- profile 中 `Modding\levels\Level Framework Extended\D08Z01S01.json` 的 SHA-256 必须为 `CC9C9D9D4CD5B795A3F9B25A91D12FC531D2139B611D91E00647ABEBFE98B39D`。
- 启动后日志包含 `Registered custom object creator: Liquid-Mud of TheHolyLand` 与 `Registered custom object creator: Liquid-Water of Cistern`（2026-12-07 那次运行的日志原文；该 creator 现注册为 `trap-mud-holyLine` 与 `trap-water-cistern`；本行为门禁项，按当前注册名核对时以这两个 id 为准）。

## 本轮实机步骤

### 第一轮：基线构建 + 旧夹具（2026-12-06，不作为纵向对比基准）

2026-12-06 使用基线 artifact `C:\Users\28090\AppData\Local\Temp\issue56-liquid-baseline-20261206-224552\publish\LevelFrameworkExtended`（不含 `#57` 改动）部署 session `8e5dee4f9fc24df4880fcf2a70a6fc7d`，PID `1528`，启动状态 `mod_loaded`。profile 插件 SHA-256 为 `FDC7F0EB953D018F7D5F6E8233C7EB1A38523CD3F7647230429B53B3565320C0`（86528 bytes）。

该轮夹具为改动前的旧布局：两个液体分别在 `y = 10` 与 `y = 13`，同为 `x = -60`，因此都悬空在地面上方。玩家在该轮报告全部观察项通过、无异常，但指出悬空液体难以验证移动效果，要求把两个液体放到同一地面上。用户随后选择跳过基线重跑，直接以改动后构建复验。

因此本轮只作为改动前的行为印象，不作为纵向范围的对比基准；`y = 10` 与 `y = 13` 的悬空布局也不能与最终夹具直接比较。

### 第二轮：改动后构建 + 最终夹具（2026-12-07，本轮通过证据）

2026-12-07 使用改动后 artifact `C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-56-liquid-collider-params\publish\LevelFrameworkExtended` 部署 session `2a72cea5554a4020b8ba8d66a2354433`，PID `36128`，启动状态 `mod_loaded`，Snapshot 状态 `complete`，捕获条件 `process_exited`。

- profile 插件 SHA-256：`7014F0234C69E8BCD43FFA3A091CC924F1A151D3774A502B9581522F4EC12250`（87040 bytes）。
- profile fixture SHA-256：`CC9C9D9D4CD5B795A3F9B25A91D12FC531D2139B611D91E00647ABEBFE98B39D`（426 bytes）。
- BepInEx 日志第 16 行报告 `10 plugins to load`；第 22 行 `Loading [Level Framework 0.2.0]`；第 34 行 `Registering mod: Blasphemous.ModdingAPI (3.0.1)`；第 40 行记录 GameLibs `4.0.67`。
- BepInEx 第 280/281 行与 Unity 第 355/356 行各记录一次 `Registered custom object creator: Liquid-Mud of TheHolyLand` 与 `Registered custom object creator: Liquid-Water of Cistern`（原 id，照录 2026-12-07 那次运行的日志原文）。
- BepInEx 第 393/394 行与 Unity 第 643/644 行各记录一次 `Successfully loaded object of type Liquid-Mud of TheHolyLand` 与 `Successfully loaded object of type Liquid-Water of Cistern`（原 id，同上），说明夹具的两个 addition 都被 LevelEdit 装载流程接受。
- BepInEx 第 448 至 474 行与 Unity 第 821 至 901 行确认 `D08Z01S01` 的修改应用、场景加载与 `Loaded level D08Z01S01`。
- 完整 Test log snapshot 状态为 `complete`，捕获条件 `process_exited`，进程状态 `exited`，捕获时间 `2026-12-07T00:29:02+08:00`。BepInEx 快照为 50125 bytes、SHA-256 `00BC08FF00695B111683EFF82933004C9D22EC006812238F0425BD8DBD7C7050`；Unity 快照为 69726 bytes、SHA-256 `705E100653AE4DBE1A4E7ECA245F3E90D69E84961BCAD347BD99A5BC6DF64F5C`。

## 玩家观察

玩家在 `D08Z01S01` 中沿 `y = 8` 的地面依次走进泥浆（`x ≈ -48`）与水体（`x ≈ -56`），并往返一次，报告：

- 两个液体都正常生成，位置符合预期。
- 泥浆进入后出现拖拽效果，走出后恢复正常。
- 水体进入后触发水面效果，离开后正常退出。
- 两处往返没有卡住、报错或崩溃。
- 结论为「全部无误，游戏内无可见异常」。

原始回复：「全部无误，游戏内无可见异常。未关闭游戏」（2026-12-07）。

## 已知边界

- **碰撞尺寸与偏移的具体数值没有在游戏内被直接观测。** 游戏内能观察到的只有接触效果在纵向上的作用范围；`BoxCollider2D` 的 `size = (2, 0.7)` 与 `offset = (0, 0)` 由 `test/BloodPlatformGraph.Tests/LiquidModifierTests.cs` 的自动化断言保障（`Failed: 0, Passed: 35`），本记录不把这两个数值作为游戏内观察结果。
- 本轮没有在同一夹具上重跑基线构建。纵向范围「与改动前一致」依赖三项结构性事实，而不是两次实机对比：改动前后尺寸常量同为 `(2, 0.7)`；改动前后碰撞盒偏移都为零向量（改动前不写入、由源对象 `m_Offset` 提供 `{0, 0}`，改动后显式写入零向量）；`isTrigger` 前后都保持 `false`。
- 夹具的两个液体都落在 `y = 8` 的地面上，不是原始据点的液体摆放；本记录只证明 `LiquidModifier` 在最终夹具上的纵向作用范围正常，不重复验证 `#57` 与 `#58` 已覆盖的其它场景布局。
- 在仓库目录内直接运行 `dotnet test` 会以 `Test Run Aborted` 中止（`testhost.x86` 无法取得父进程句柄），测试结果取自仓库外的隔离副本。
- 该轮 BepInEx 日志中只有 1 处异常记录，且与本票无关：第 65 行报告 `Modding\levels\Editor Mode\D03Z01S02.json` 解析失败（`JsonReaderException: Unexpected end of content while loading JObject`）。该文件属于 Editor Mode 自己的 levels 目录，不是本仓库内容也不是 `Level Framework Extended` 的 levels 目录；它当前为截断的 16 bytes（内容 `{ "additions": []`），SHA-256 `086D6895178040AFAEB4490D3F53D857A3FE59EBAE7117B8053B00F97681DACC`，修改时间 `2026-11-10T20:30:33`，早于本票工作约一个月。本轮未修改该文件。
- 本轮未做 safe clean；profile 仍保留本轮部署的插件与夹具。
