# Empty Object Creator 手工验证

适用范围：#43 对 #40 `empty` modification-only object creator 的激活与无 EditorMode 复验。

## 契约

- `type: "empty"` 只用于 modifications。
- `scene` 与 `path` 继续定位 Original Object。
- `BaseModifier` 应用 position、rotation、scale 并激活对象。
- `EmptyModifier` 不修改名称、组件或 properties。
- loader 不加载任何 scene；作为 addition 使用时由 Level Framework 记录错误并跳过。
- 注册沿用 `LevelRegister.RegisterObjectCreator` 的冲突保护，不覆盖已有 creator。

## 验证输入

激活烟测输入位于 `test/empty-object-creator-d01z04s19/D01Z04S19.json`。当前源码 HEAD `ef45749f6ec480337493a4305febee7a559e327d` 中的 Git blob 为 LF，SHA-256 为 `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`，长度为 1293 bytes。Windows 工作树 checkout 可能显示为 CRLF（1357 bytes，SHA-256 `95CFCF571DF35EFC8011C1CDB0821AEC8C2952F9AE552CFF598190F6C93EA048`）；该 checkout 副本不等同于冻结的 Git blob，也不作为本轮部署证据。本轮 artifact 通过 `git cat-file blob HEAD:...` 物化 fixture，部署件与冻结 blob 字节一致。

验证使用两个目标。第一个是 `D01Z04S19_DECO` 的 `MIDDLEGROUND/AfterPlayer/Walls/penitent-station-spritesheet_20`，用于无 EditorMode 轮次证明激活。导出场景静态检查确认：

- 目标 GameObject 的 `m_IsActive` 为 `0`。
- `MIDDLEGROUND`、`AfterPlayer` 和 `Walls` 父链均 active。
- SpriteRenderer 已启用且颜色 alpha 为 `1`。
- 目标只有 Transform 与 SpriteRenderer，没有 MonoBehaviour。
- 父链给出的原始世界坐标约为 `(-150.71875, -101.875, 0)`，靠近场景西门。
- 最终 transform 为 position `(-151, -97, 0)`、rotation `(0, 0, 15)`、scale `(3, 3, 1)`。

第二个是 `MIDDLEGROUND/AfterPlayer/AltarExterior/penitent-station-spritesheet_12`，用于 EditorMode 对照。它的 `m_IsActive` 为 `1`，也在 active 的 `MIDDLEGROUND/AfterPlayer/AltarExterior` 父链下；只有 Transform 与 SpriteRenderer，SpriteRenderer 已启用且颜色 alpha 为 `1`，原始世界坐标约为 `(-139.03125, -98.09375, 0)`。其最终 transform 为 position `(-139, -94, 0)`、rotation `(0, 0, 20)`、scale `(1.5, 1.5, 1)`。

输入还包含一个 fields 未参与定位的 `empty` addition，用于执行预期的安全失败路径。Level Framework 的 additions 只按 `type` 从已加载对象中查找，`scene`、`path` 和 `properties` 不会被 addition 消费；失败来自 `EmptyObjectLoader.Result` 为 `null`，随后由 Framework 记录诊断并跳过，不会实例化 GameObject，因此不存在 Renderer、贴图或可选中对象。以上静态证据不能替代实机证据；EditorMode 对照只证明名称与 transform，激活证据必须来自无 EditorMode 轮次。

## 构建验证

2026-11-30 在 #45 worker worktree `issue-45-fixture-byte-binding` 执行；源码 HEAD 为 `ef45749f6ec480337493a4305febee7a559e327d`，本轮只修改验证文档。

```powershell
dotnet restore Blasphemous.LevelFrameworkExtended.sln
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-restore
dotnet test test/BloodPlatformGraph.Tests/BloodPlatformGraph.Tests.csproj --configuration Release --no-build --no-restore
```

沙箱内的 Release 构建因 `ZipDirectory` 任务返回非零，但诊断仍为 `0 warnings`、`0 errors`；同一命令在沙箱外重跑后通过，结果为 3 projects、`0 errors`、`0 warnings`。xUnit 在沙箱外运行通过，结果为 33 passed、0 failed、0 skipped。`ZipDirectory` 的沙箱失败属于已知文件访问限制，不是代码错误。本轮 remediation 只修改 `docs/verification/empty-object-creator.md`，未修改 empty creator、modifier、loader、注册或 scene lookup 的生产行为。

## 历史结果（不作为本轮通过证据）

2026-11-28 的旧 `D01Z01S01` 场景不适用于验证 activation：

- 目标 `MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_0 (4)` 的 `Active at baseline` 与 `Active now` 均为 `yes`，因此“保持 active”不能证明 BaseModifier 激活了 inactive 对象。
- 实际部署的 `LevelFrameworkExtended.dll` 与当前构建包的 SHA-256 不一致。
- 部署清单未包含旧 fixture，日志中也没有 `empty` 注册记录。

因此旧场景的 smoke 结果不再作为通过证据，也不能用于证明生产实现失败或成功。旧 fixture `test/empty-object-creator-d01z01s01/D01Z01S01.json` 保留为历史输入，不再作为 activation 证据。

2026-11-28 的 v2 artifact 使用 CRLF 部署副本 `95CFCF571DF35EFC8011C1CDB0821AEC8C2952F9AE552CFF598190F6C93EA048`（1357 bytes），与冻结 Git blob `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`（1293 bytes）不一致。因此 session `ad690894497d4bd0b5d45e1a186dc3cd` 与 `94de7f95b84045f19017ab44570a45e2` 的结果只能作为历史记录，不能用于本轮字节绑定验收，也不能用来证明当前 fixture 的通过或失败。旧 v2 artifact 的插件 SHA-256 `AF672E6C4C41AE17DD0FEF00513D189B802B27FDD2DE1390E04AC61BFC5222C2` 同样不是本轮 artifact 的身份。

旧 EditorMode 观察限制仍然有效：session `432a5ab22c7f4e6ea15dfa369b68f775` 的 inactive 目标因 `ORIGINAL_OBJECT_UNADDRESSABLE` 无法选择；这是 EditorMode 的观察限制，不是 `empty` 实现的失败证据。历史 session `b92672d31c5d489a842df168ec5aac34` 与 `bc23178e5fe245f88acdeb3e4c5543b0` 的 safe clean 事实保持有效，各恢复 6 个原始文件。

## 本轮实机门禁

实机测试开始前必须满足以下条件：

- 使用显式 artifact `C:\Users\28090\.codex\visualizations\2026\11\28\01a220c2-9981-7222-bafc-17f6ea2610de\issue-45-artifact-r1\package`，manifest SHA-256 为 `175F17875835154E6D1D060D30F1658ED72B9A65A1579F3173A76DF2EF8AE362`，source HEAD 为 `ef45749f6ec480337493a4305febee7a559e327d`，共 7 个文件。
- artifact 中 `levels/Level Framework Extended/D01Z04S19.json` 必须是冻结 LF fixture，SHA-256 `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`，1293 bytes；部署后 profile 中该文件 hash 必须一致。
- 插件 `plugins/LevelFrameworkExtended.dll` 的 SHA-256 为 `C4254642615552362E98AC2DDE1753C24579E958412A821F1E8FBFC45DD9BC34`，40960 bytes。
- 启动后日志包含 `Registered custom object creator: empty`。
- 每一轮启动游戏前均取得用户明确批准，并记录该轮 session。
- 无 EditorMode 轮次同时确认 `Modding\plugins\EditorMode.dll` 与 `Modding\levels\Editor Mode\` 物理缺失，且 BepInEx 插件列表不含 Editor Mode。

## 本轮实机步骤

### 第一轮：EditorMode active 对照（2026-11-30，已完成）

2026-11-30 使用显式 artifact `C:\Users\28090\.codex\visualizations\2026\11\28\01a220c2-9981-7222-bafc-17f6ea2610de\issue-45-artifact-r1\package`，session `e6f37e105e344ebc8175bc9cb90af328`，启动状态 `mod_loaded`，PID `22088`。profile 为 `C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`，Level Framework 为 `0.2.0`，ModdingAPI 为 `3.0.1`；artifact 共 7 个文件（1 个插件、1 个 .NET 依赖、5 个场景 JSON，其中包含 focused fixture）。两轮启动前均取得用户明确批准。部署 7 个文件；profile 插件 SHA-256 为 `C4254642615552362E98AC2DDE1753C24579E958412A821F1E8FBFC45DD9BC34`（40960 bytes），fixture 为 `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`（1293 bytes）。BepInEx 第 84 行与 Unity 第 156 行记录 `Registered custom object creator: empty`；BepInEx 第 193 行与 Unity 第 443 行各记录一次 `[Error  :Level Framework] Failed to load object of type empty`，对应 fixture 中唯一的 `empty` addition。日志包含 `Editor Mode 0.1.0`，符合第一轮观察方式。

玩家在 `D01Z04S19_DECO` 的 EditorMode inspector 中选择 active 对照对象 `decoration:MIDDLEGROUND/AfterPlayer/AltarExterior/penitent-station-spritesheet_12`，报告并截图确认：

- `Active at baseline` 与 `Active now` 均为 `yes`。
- position 为 `(-139, -94, 0)`，rotation Z 为 `20.0000019`，scale 为 `(1.5, 1.5, 1)`。
- GameObject 名称未改变，仍可通过原 scene/path 定位。
- 房间内未见 `empty-safe-failure`，EditorMode 点选也没有选中该对象。
- 无可见崩溃。

完整 Test log snapshot 状态为 `complete`，捕获条件为 `process_exited`，进程状态为 `exited`。BepInEx 快照为 30,274 bytes、SHA-256 `4430E40955EE651010A56565A92400084CDEBE1709BB4616285C4716D691D86D`；Unity 快照为 48,394 bytes、SHA-256 `EF3F284FDD1F9531F007A2366643BA140374F04E1745CDCBE2541ED427162544`。session `e6f37e105e344ebc8175bc9cb90af328` 随后 safe clean，恢复 7 个文件。

### 第二轮：无 EditorMode（2026-11-30，已完成）

2026-11-30 使用同一 artifact 部署 session `7060442dce2b48839c079eede6fed779`，启动状态 `mod_loaded`，PID `11644`。测试前将 `Modding\plugins\EditorMode.dll` 与 `Modding\levels\Editor Mode\` 非破坏性移动到 `.issue45-editor-mode-backup-20261130-2018`，确认原路径物理缺失；备份插件 SHA-256 为 `3A69717FAD9E83714419E5BBC4F767699F931A63C15B3688BB39B23A949B97DD`。部署仍为 7 个文件，profile 插件与 fixture hash 仍为 `C4254642615552362E98AC2DDE1753C24579E958412A821F1E8FBFC45DD9BC34` 与 `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`。

完整 Test log snapshot 状态为 `complete`，捕获条件为 `process_exited`，进程状态为 `exited`。BepInEx 快照为 29,406 bytes、SHA-256 `E5B73F85795346315AF27E47CB206EBACB1EF104DD3D26916448D47B2B9C2178`；Unity 快照为 51,410 bytes、SHA-256 `5531BF4765E0683BD21B0AD714D001A42A226F154DCFCD0820AD40214428E916`。快照确认：

- BepInEx 第 16 行报告 `9 plugins to load`，第 17-25 行列出的插件中没有 Editor Mode；物理路径缺失与插件列表缺失同时成立。
- BepInEx 第 74 行与 Unity 第 146 行记录 `Registered custom object creator: empty`。
- BepInEx 第 172 行与 Unity 第 419 行各记录一次 `[Error  :Level Framework] Failed to load object of type empty`，对应 fixture 中唯一的 `empty` addition。
- BepInEx 第 273/289/363/378 行与 Unity 第 719/779/981/1037 行确认 `D01Z04S19` 的修改应用和场景加载。
- 日志没有 `empty-safe-failure`、uncaught exception、NullReferenceException 或 crash 记录。

玩家在该 session 中进入 `D01Z04S19`，位于 `(-151.236, -97.265)`，报告 `spritesheet_20` 与 `spritesheet_12` 均可见、transform 正确一致、无可见异常。inactive 柱子碎片在西门附近出现，active 对照保持正常，没有可见安全失败对象或崩溃。测试结束后 EditorMode 已移回原位置，插件 SHA-256 仍为 `3A69717FAD9E83714419E5BBC4F767699F931A63C15B3688BB39B23A949B97DD`；session `7060442dce2b48839c079eede6fed779` 完成 safe clean，恢复 7 个文件。

### 历史 v2 结果（2026-11-28，不作为本轮证据）

以下两轮使用 CRLF 部署副本 `95CF...`，与冻结 LF blob `058156...` 不一致，仅保留为历史记录。

#### 历史第一轮：EditorMode active 对照（2026-11-28）

2026-11-28 使用 v2 显式 artifact `C:\Users\28090\AppData\Local\Temp\issue43-empty-activation-artifact-v2\package`，部署 session 为 `ad690894497d4bd0b5d45e1a186dc3cd`。artifact manifest 记录的源 HEAD 为 `c0296916e411751cb5f3945ff877e5fa503e8636`，profile 为 `C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`，Level Framework 为 `0.2.0`，ModdingAPI 为 `3.0.1`。Profile 中的插件与 fixture 在部署后仍分别为 SHA-256 `AF672E6C4C41AE17DD0FEF00513D189B802B27FDD2DE1390E04AC61BFC5222C2` 与 `95CFCF571DF35EFC8011C1CDB0821AEC8C2952F9AE552CFF598190F6C93EA048`，与构建包一致。部署清单包含 7 个文件，其中 `.NET` 依赖 1 个、现有场景 JSON 5 个（含本票 fixture `D01Z04S19.json`）、插件 1 个。

玩家在 `D01Z04S19_DECO` 的 EditorMode inspector 中选择 active 对照对象 `decoration:MIDDLEGROUND/AfterPlayer/AltarExterior/penitent-station-spritesheet_12`，报告并截图确认：

- `Active at baseline` 与 `Active now` 均为 `yes`；这一轮不证明激活。
- position 为 `(-139, -94, 0)`，rotation Z 为 `20.0000019`，scale 为 `(1.5, 1.5, 1)`。
- GameObject 名称未改变，仍可通过原 scene/path 定位。
- 用户确认无可见崩溃。

artifact manifest 的 `source_head` 为 `c0296916e411751cb5f3945ff877e5fa503e8636`，但 fixture 在生成 artifact 时仍未跟踪；因此该字段只绑定插件源码，不能单独代表 fixture 的源码身份。fixture 的内容身份由 SHA-256 `95CFCF571DF35EFC8011C1CDB0821AEC8C2952F9AE552CFF598190F6C93EA048` 绑定，最终提交后仍需核对提交后的文件 hash。

对应的完整 Test log snapshot 已捕获，状态为 `complete`，捕获条件为 `process_exited`，进程状态为 `exited`。BepInEx 快照为 32,487 bytes、SHA-256 `FE8AA9EFA300CD60B8B4E9C4E957844FEB59BFE7287850DFFF8FA344099E414E`；Unity 快照为 50,874 bytes、SHA-256 `E8FBC904E6B7DF35C0C46F7DF37B862187115CAC81607033BD210605F32784A0`。快照确认：

- BepInEx 第 84 行与 Unity 第 159 行均记录 `Registered custom object creator: empty`。
- BepInEx 第 192 行与 Unity 第 442 行各记录一次 `[Error  :Level Framework] Failed to load object of type empty`；fixture 只有一个 `empty` addition，该诊断对应预期的安全失败路径。
- 日志包含当前运行加载的 `Editor Mode 0.1.0`，符合第一轮的观察方式。
- 日志没有 `empty` 相关的 crash 或未捕获异常。

玩家在本轮明确确认 active 对照可选中、transform 符合预期且无可见崩溃。对于 `empty-safe-failure`，玩家确认场景中没有异常贴图，EditorMode 点选也没有选中该对象；这与 loader 不实例化 GameObject 的预期一致，因此本轮安全失败可见性已确认。

先前 v1 尝试还记录了 inactive activation 目标无法被 EditorMode 选择的原因。Session `432a5ab22c7f4e6ea15dfa369b68f775` 的 BepInEx 快照在第 671 行报告：

```text
[Warning:Editor Mode] [Warning] ORIGINAL_OBJECT_UNADDRESSABLE decoration:MIDDLEGROUND/AfterPlayer/Walls/penitent-station-spritesheet_20#135034: The inactive baseline object has no imported or pending operation targeting it.
```

该信息证明的是 EditorMode 的观察限制，不是 `empty` 实现的失败证据。

#### 历史第二轮：无 EditorMode（2026-11-28）

2026-11-28 使用同一 v2 artifact 和同一 fixture 部署 session `94de7f95b84045f19017ab44570a45e2`。测试前将 `Modding\plugins\EditorMode.dll` 与 `Modding\levels\Editor Mode\` 非破坏性移动到 profile 下的 `.issue43-editor-mode-backup-20261128-1815`，确认原路径物理缺失；备份插件 SHA-256 为 `3A69717FAD9E83714419E5BBC4F767699F931A63C15B3688BB39B23A949B97DD`，已有 `Modding\disabled\EditorMode.dll` 未改动。第二轮配置启动状态为 `mod_loaded`，部署清单仍包含 7 个文件；profile 中插件与 fixture hash 仍为 `AF672E6C4C41AE17DD0FEF00513D189B802B27FDD2DE1390E04AC61BFC5222C2` 与 `95CFCF571DF35EFC8011C1CDB0821AEC8C2952F9AE552CFF598190F6C93EA048`。

完整 Test log snapshot 状态为 `complete`，捕获条件为 `process_exited`，进程状态为 `exited`。BepInEx 快照为 27,403 bytes、SHA-256 `C61EF1BB71B24FBF291ECF169780B0766F6C17D23EF9966BE30199EA6FB4BFEC`；Unity 快照为 48,490 bytes、SHA-256 `5A3D3B8DC072ECB4D24DF391DC1002E9555EB0B6DAE5A117183900DBA8AE2664`。快照确认：

- BepInEx 第 16 行报告 `9 plugins to load`，第 17-25 行列出的插件中没有 Editor Mode；物理路径缺失与插件列表缺失同时成立。
- BepInEx 第 74 行与 Unity 第 149 行记录 `Registered custom object creator: empty`。
- BepInEx 第 172 行与 Unity 第 422 行各记录一次 `[Error  :Level Framework] Failed to load object of type empty`，对应 fixture 中唯一的 `empty` addition。
- BepInEx 第 324 行与第 338 行、Unity 第 887 行与第 938 行确认 `D01Z04S19` 的修改应用和场景加载。
- 日志没有 `empty-safe-failure`、uncaught exception、NullReferenceException 或 crash 记录。

玩家在该 session 中进入 `D01Z04S19` 并报告“均可见无误”：inactive 柱子碎片在西门附近出现，active 对照与 transform 符合预期，没有可见安全失败对象或异常。快照还记录了场景位置 `(-143.803, -101.995)`，与玩家截图一致。

测试结束后，EditorMode 备份已移回 `Modding` 原位置，插件 SHA-256 仍为 `3A69717FAD9E83714419E5BBC4F767699F931A63C15B3688BB39B23A949B97DD`。session `94de7f95b84045f19017ab44570a45e2` 与 `ad690894497d4bd0b5d45e1a186dc3cd` 均完成 safe clean，各恢复 7 个文件；更早的 `432a5ab22c7f4e6ea15dfa369b68f775` 恢复 6 个文件，并按默认策略保留 1 个新建的 `levels/Level Framework Extended/D01Z04S19.json`，未做删除。

## 已知边界

- 无自动化 Unity 测试项目；本票不新增 Unity 测试 harness。
- `empty` 不支持 additions；additions 只按 `type` 收集，`scene`、`path` 和 `properties` 不参与该失败路径。
- EditorMode 不能选中 inactive baseline 且没有自身导入/待处理操作的对象；因此 inactive 目标的激活证明只在无 EditorMode 轮次采集。
- Windows 工作树 checkout 的 fixture 可能为 CRLF（1357 bytes），不能与冻结 LF Git blob（1293 bytes）混用；任何部署与证据必须绑定 SHA-256 `058156969B7BAB98FBF2F61E450F0E01AB1510B5D929A3AB26CB99A8A41AEA56`。
- 2026-11-30 的两轮均未创建可见或可选的 `empty-safe-failure` 对象。
- `.issue45-editor-mode-backup-20261130-2018` 在恢复后为空；`Modding\disabled\EditorMode.dll` 未改动。历史 session `432a5ab22c7f4e6ea15dfa369b68f775` 的 safe clean 默认保留了 profile 中的测试 fixture；如需清除，需在明确批准后再移动或删除。
