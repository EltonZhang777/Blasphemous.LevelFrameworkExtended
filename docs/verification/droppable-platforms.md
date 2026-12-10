# Droppable Platforms 手工验证（#30 / #31）

适用范围：#30 的八个 droppable platform 注册与 #31 的视觉、站立、下穿验收。

## id 记录口径

#87 把 252 个 type id 换成了新命名，本文因此混有两类 id 引用，不要一律改写：

- **关于当前注册表、或供读者定位对象的陈述**按**当前**注册名维护，否则读者会被指向一个不存在的 id。
- **带日志行号、位置或字节哈希的观测记录**记录的是当时那次运行实际打印的字符串，按其记录时点的原名照录，不随注册表改名而改写；否则记录的就不是那次运行了。这类记录前标注「原 id」。

## 结论

2026-12-03 在 `D08Z01S01` 使用八平台夹具完成最终合并二进制的玩家实机复测。玩家确认八个平台的外观、站立、下落/下穿全部正常；`Theborder2` 自动往返移动；`Garden2` 碰撞只覆盖可见行走面；无可见异常或崩溃。启动状态为 `mod_loaded` / `ready`，八个 creator 全部注册并成功加载，日志未发现目标平台异常。启动证据与玩家观察分开记录。本记录对 #31 的结论是 `PASS`；除玩家未提供逐对象截图这一证据粒度限制外，没有已知功能或启动缺口。

## 验证输入

- Worktree：`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4`
- 分支：`issue-19-ticket-31`
- 最终实机验证代码 HEAD：`f9d4e28c07a0143f425e20fd946e34481dd842a8`
- 早前实机验证 HEAD（合并前）：`6c54e2ba1182f0e6e79c7afab6a979ef0d67b167`
- 合并基线代码 HEAD：`61169fd662a2ddc07ac338b41a397347db134be8`（`merge: sync ticket 31 with PR 14 integration base`）
- PR HEAD：本记录更新前为 `f9d4e28c07a0143f425e20fd946e34481dd842a8`；文档补录后的最终精确 40 位 SHA 由 issue/PR 交接记录
- 集成分支基线：`origin/codex/pr-14-new-object-bf-jondo` = `b7d3e3746f11329b03eda184c334e49651980a61`，已包含最新 `origin/dev` = `cbc45d1695c478c70ae815e87359bb40ef96f4dc`
- 最终 Debug 插件：`Modding/plugins/LevelFrameworkExtended.dll`，81920 bytes，SHA-256 `63ACFBA17368A27FC785EA51B3D6B4645E2F81F69D2D528F2F5954D76036B387`
- 早前 Debug 插件：32768 bytes，SHA-256 `CD53E9432282F75DAA968F6279622BB516258635AEE86B941F99278309A21CFC`
- 夹具：`test/all-levelobjects-droppable-platforms/D08Z01S01.json`，Git blob `deb7b466c8a1fbdaede9881cebdce86217fdac0d`；工作树 CRLF 文件 1536 bytes，SHA-256 `FCBA824A582F56AADA79ACF579EDDBD1B8CDDB93D5C737E8EAD5C5125276C40E`
- Profile：`C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`
- Profile 夹具：`Modding/levels/Level Framework Extended/D08Z01S01.json`，LF 文件 1458 bytes，SHA-256 `C13653071D2D7C7874BE862B8A9E6DD02DB770F7B6738882CE5688A6D9C0CFF1`；与仓库夹具的 Git blob 相同，JSON 语义逐项一致，仅工作树换行不同
- 最终 Test session：`007393404e684374a1537a307027e618`
- 早前 Test session：`044398b1407c43b996290fdf0e3f0b84`

夹具不在 CLI 构建包内；CLI 部署包只包含插件、依赖和 D01/D04/D17 的 level edits。`D08Z01S01.json` 是按测试计划单独放入 profile 的测试夹具。测试时使用的项目内副本已移到 `.tmp/droppable-platforms-local-fixture-backup-20261203.json`，仓库只保留根目录的既有夹具；两者的 Git blob 相同。最终复测完成后，profile 已恢复原有 7-door D08 夹具，SHA-256 为 `2CB6C250F68325B32759D425035819D2E6E1B5A84A3176C9D556E5C170AC1CB8`。

## 启动证据

最终复测 session `007393404e684374a1537a307027e618`：

- 快照状态：`complete`
- 捕获条件：`process_exited`
- 进程状态：`exited`
- Startup state：`mod_loaded`
- Ready state：`ready`
- BepInEx 日志：549 行，43692 bytes，SHA-256 `7A63828FEB65F2A506140864BA764B68265363A5527F97DC79B47B7D78EC2011`
- Unity 日志：1073 行，60539 bytes，SHA-256 `739C2B563E1F9703AFB73A3A2AD384E2FC16CFDBEB0B0ADCEF71036FC19D07CA`
- BepInEx 第 25 行：`Loading [Level Framework Extended 0.1.0]`
- BepInEx 第 44 行：`Registering mod: Blasphemous.LevelFrameworkExtended (0.1.0)`
- BepInEx 第 144-151 行：八个平台 creator 全部注册
- BepInEx 第 396-404 行：八个平台全部成功加载
- BepInEx 第 457-472 行：`D08Z01S01` 加载并激活；`platform-droppable-Theborder2`（原 id；现为 `platform-droppable-duskMountains-2`）首次加载无持久化数据
- 日志未发现 `StraightMovingPlatform` 异常、`NullReferenceException` 或 `CameraAssistedPan` 异常

早前合并前 smoke 的启动证据保留如下：session `044398b1407c43b996290fdf0e3f0b84`，Startup state `mod_loaded`、Ready state `ready`；BepInEx 日志 381 行、31409 bytes、SHA-256 `9D3B771ABA678A8BC43E843CADA58AB8933D67A6B0B43FECC15BA561C4695AFC`；Unity 日志 959 行、49859 bytes、SHA-256 `45D082D704120B98865985EA2815C67E46577D9C5F95CCF8480632CD3B4359E2`。

## 最终 HEAD 绑定与集成

最终集成分支把 `origin/codex/pr-14-new-object-bf-jondo` 普通合并进 `issue-19-ticket-31`，merge commit 为 `61169fd662a2ddc07ac338b41a397347db134be8`。该目标分支已经包含最新 `origin/dev`，因此合并同时带入 `empty`、`BloodPlatformGraph` 和当前 dev 注册架构。

冲突解决原则：

- `LevelFrameworkExtended.cs` 的 droppable 区域采用 #30 的六个修正注册，并保留集成分支新增的 `platform-blood-graph`（原 id；现为 `platform-mourningHavoc-bloodGraph`）；没有保留目标分支里旧的 `ColliderModifer` 版本，避免同名 creator 重复注册。
- `CameraAssistedPanPatches.cs` 采用集成分支的 `CameraAssistedPan_OnDestroy_Patch`；它用 `LevelObject.IsLoadingSceneObject` 在临时场景对象加载期间跳过 `OnDestroy`。合并前的空字段 prefix 已由该实现取代，没有同时保留两个 Harmony patch。
- 其余 `empty`、`BloodPlatformGraph`、`FaithPlatform` 和测试夹具变化全部按目标分支保留。

合并前实机 HEAD 与集成分支基线的源码绑定：

| 证据项 | 合并前实机 HEAD `6c54e2b` | 集成分支基线 `61169fd` | 结论 |
|---|---|---|---|
| 六个修正注册块（Verdical-Graveryard、Theborder、Theborder2、Garden、Garden2、Garden-1） | 存在 | 存在，逐块文本一致 | 相同 |
| `MovingPlatformModifier.cs` | blob `96eeb25de905d2a6c5e5ad8160a787f2b3f1b3f5` | 同 blob | 相同 |
| 八平台夹具 | 根夹具 blob `deb7b466c8a1fbdaede9881cebdce86217fdac0d` | 同 blob | 相同；profile 为同 blob 的 LF checkout `C1365307...C0CFF1` |
| Debug 碰撞证据日志 | `OnLevelLoaded` 内局部 `#if DEBUG` | 验收后已移除 | 证据已留档；不改变八个平台行为 |
| CameraAssistedPan 防护 | 空字段 prefix | `IsLoadingSceneObject` prefix | 实现不同，防护窗口等价 |

因此，玩家对八个平台外观、站立、下穿和 `Theborder2` 往返移动的观察可以绑定到相同的平台注册、modifier 和夹具；验收完成后移除了仅用于采集碰撞数值的 Debug logger，并删除项目内重复夹具。随后又以最终合并代码 `f9d4e28c07a0143f425e20fd946e34481dd842a8` 构建并部署 DLL `63ACFBA1...36B387`，完成本轮最终实机复测；文档补录只改变验证记录，不改变已复测的插件代码。

## 碰撞记录

玩家实机验证时，Debug 构建在进入 `D08Z01S01` 后记录以下数据。所有对象均为一个启用的 `BoxCollider2D`，`trigger=False`，layer `13`（`OneWayDown`）。

下表「类型 ID」列是**那次运行日志里的 id 原文**，拍摄于 `f9d4e28c`，早于 #87 的改名；它与此处的 size/offset 测量值同属于同一次观测，因此不随注册表改名而改写。当前注册名见下方对照，位置与尺寸两列是实测值，不要改动。

| 对象（日志名） | 类型 ID（原 id，`f9d4e28c` 时点） | 位置 | active/total | size | offset |
|---|---|---|---|---|---|
| `test_levelobject_1` | `platform-droppable-library` | `(-100, 10, 0)` | 1/1 | `(2, 1)` | `(0, -0.3)` |
| `test_levelobject_2` | `platform-droppable-brotherhood` | `(-60, 10, 0)` | 1/1 | `(2, 1)` | `(0, -0.3)` |
| `platform-droppable-Verdical-Graveryard` | 同左 | `(-20, 10, 0)` | 1/1 | `(2, 1)` | `(0, 0.5)` |
| `platform-droppable-Theborder` | 同左 | `(-100, 13, 0)` | 1/1 | `(2, 1)` | `(0, 0.5)` |
| `platform-droppable-Theborder2` | 同左 | `(-59.9, 13, 0)` | 1/1 | `(2, 1)` | `(1, 0.5)` |
| `platform-droppable-Garden` | 同左 | `(-20, 13, 0)` | 1/1 | `(2, 1)` | `(0, 0.5)` |
| `test_levelobject_7` | `platform-droppable-Garden2` | `(-100, 16, 0)` | 1/1 | `(2.9, 0.9)` 日志格式 | `(0, 0)` |
| `platform-droppable-Garden-1` | 同左 | `(-20, 16, 0)` | 1/1 | `(4, 1)` | `(0, 0.5)` |

上表 id 与当前注册名的对照（`platform-droppable-library` 与 `platform-droppable-brotherhood` 未改名）：

| 表中原 id | 当前注册名 |
|---|---|
| `platform-droppable-Verdical-Graveryard` | `platform-droppable-peaks` |
| `platform-droppable-Theborder` | `platform-droppable-duskMountains` |
| `platform-droppable-Theborder2` | `platform-droppable-duskMountains-2` |
| `platform-droppable-Garden` | `platform-droppable-patio` |
| `platform-droppable-Garden2` | `platform-droppable-patio-2` |
| `platform-droppable-Garden-1` | `platform-droppable-patio-1` |

右列已按 #121 更新；#87 时的中间名（`platform-droppable-vertical-graveyard`、`platform-droppable-theBorder`、`platform-droppable-theBorder-2`、`platform-droppable-garden`、`platform-droppable-garden-2`、`platform-droppable-garden-1`）不再列为当前名。

`Garden2` 的日志使用 `Vector2.ToString()`，显示为 `(2.9, 0.9)`；注册代码中的最终值为 `size=(2.9375, 0.9375)`、`offset=(0, 0)`。上表保留日志格式，精确值以代码值和玩家确认的可见行走面为准。

## 玩家观察

最终复测中，玩家以“全部通过”确认以下清单；用户同时明确要求在其批准前不得合并 PR #48。该确认覆盖八个对象的外观、站立、下落/下穿，以及 `Theborder2` 和 `Garden2` 的两个专项检查。

| 对象 | 外观 | 站立 | 下落/下穿 | 备注 |
|---|---|---|---|---|
| library | 通过 | 通过 | 通过 | 无异常 |
| brotherhood | 通过 | 通过 | 通过 | 无异常 |
| Verdical-Graveryard | 通过 | 通过 | 通过 | 无异常 |
| Theborder | 通过 | 通过 | 通过 | 无异常 |
| Theborder2 | 通过 | 通过 | 通过 | 自动左右往返移动 |
| Garden | 通过 | 通过 | 通过 | 无异常 |
| Garden2 | 通过 | 通过 | 通过 | 碰撞只覆盖可见行走面 |
| Garden-1 | 通过 | 通过 | 通过 | 无异常 |

本轮 session 的玩家原话记录：

- “全部通过，但在我明确批准前暂不合并 PR”

早前 session `044398b1407c43b996290fdf0e3f0b84` 报告过“测试项全部通过。未关闭游戏”，更早轮次还报告过“8个平台的碰撞箱，可下落和其他交互等全部正常。”这些只作为历史背景；最终结论以 session `007393404e684374a1537a307027e618` 的复测为准。

## 日志诊断

- 未出现 `StraightMovingPlatform` 异常、`NullReferenceException` 或 `DROPPABLE_EVIDENCE missing_object`。
- `CameraAssistedPan` 的临时场景卸载异常未再出现。
- 以下日志属于本 profile 的其他 Mod/夹具，不是本次八个平台：
  - `Failed to load level edit file ... Editor Mode\D03Z01S02.json`：Editor Mode 的旧文件解析错误。
  - `There is no creator to handle empty objects`：其他 level edit 的 `empty` addition 没有 creator。
  - Editor Mode 的 `Room import partial` 诊断。

## 实现说明与偏差

- #30 的实现决策要求 `Theborder2` 使用 `NoModifier`；本实现改用 `MovingPlatformModifier`。源平台 `GEO_BlockOWD_Moving4` 的 `StartRunning=0`，原场景由外部 lever 调用 `Use()` 启动。Modifier 只恢复被 `MovingPlatformDestination.Update()` 禁用的目的地节点、设置唯一 ID 并调用一次 `Use()`，不添加 collider；日志确认 collider 数量仍为 1。
- 合并前使用 `CameraAssistedPan_DestroyBeforeStart_Patch`：仅当 `CameraManager`、`ProCamera2D` 或 `CameraPlayerOffset` 为空时跳过 `OnDestroy`，用于临时场景对象在 `Start()` 前被销毁的情况；字段完整的正常对象仍执行原 `OnDestroy`。最终 HEAD 改用集成分支的 `CameraAssistedPan_OnDestroy_Patch`，只在 `LevelObject.IsLoadingSceneObject` 为 true 时跳过 `OnDestroy`；两者都覆盖临时场景卸载窗口，最终实现不再读取三个私有字段。
- `MovingPlatformModifier` 和最终相机 patch 均已随最终合并二进制通过本轮玩家实机复测，且未改变八个 registration 的 collider 数量。

## 证据日志审批记录

- `source`：Issue #31 acceptance “Record each platform's visual result, collider count, and final collider size and offset.”；root 2026-12-02 对八个对象运行时碰撞数量/size/offset 的明确要求。
- `action`：添加 Debug-only `D08Z01S01` droppable platform collider evidence logging。
- `normalized_target`：`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\Blasphemous.LevelFrameworkExtended\LevelFrameworkExtended.cs` 的 `#if DEBUG` 区域。
- `lifetime`：task（仅本次 #30/#31 验收；Release 不包含该日志；证据采集完成后已从最终代码移除）。
- `invalidators`：D08 fixture 变更、验证后 HEAD 变化，或验收不再要求该碰撞数据。

## Spec 偏差审批记录

- `source`：用户 2026-12-02 在本线程明确回复 “A”，批准 #30/#31 的两项受控偏差及提交。
- `action`：接受 `platform-droppable-Theborder2`（原 id；现为 `platform-droppable-duskMountains-2`）使用 `MovingPlatformModifier` 而非父 spec 的 `NoModifier`；接受 `CameraAssistedPan_DestroyBeforeStart_Patch` 的全局空字段 `OnDestroy` 防护。
- `normalized_target`：`C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4` 的 `Blasphemous.LevelFrameworkExtended/LevelFrameworkExtended.cs`、`ObjectModifiers/MovingPlatformModifier.cs`、`Patches/CameraAssistedPanPatches.cs`。
- `lifetime`：task（仅本次 #30/#31 验收；不改写父 issue 文本）。
- `invalidators`：`GEO_BlockOWD_Moving4` 源对象或启动方式变更、`CameraAssistedPan.OnDestroy` 行为变更、父 spec 正式修订，或本分支重新验证。

## 构建与审查后修复

2026-12-02 在 `issue-19-ticket-31` 上执行：

```powershell
dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj --configuration Debug --nologo -p:SolutionDir='C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\'
dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj --configuration Release --nologo -p:SolutionDir='C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\'
```

结果均为 `0 errors`；仅有 6 个 `NU1900` 网络源不可达警告。实机验证后的审查修复只把 `OnLevelLoaded` 整体放入 `#if DEBUG`，移除 Release 空 override。修复前运行时 DLL `CD53E943...` 与修复后 Debug DLL `15D4F2B1...` 的 `LevelFrameworkExtended` 类型 IL 经 `ilspycmd -il` 比较完全一致；Release DLL 不再包含 `OnLevelLoaded` 或 `DROPPABLE_EVIDENCE`。

2026-12-03 在合并基线 `61169fd662a2ddc07ac338b41a397347db134be8` 及其 reviewer cleanup 提交上执行：

```powershell
dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj --configuration Debug --nologo -p:SolutionDir='C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\'
dotnet build Blasphemous.LevelFrameworkExtended\Blasphemous.LevelFrameworkExtended.csproj --configuration Release --nologo -p:SolutionDir='C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\'
dotnet test test\BloodPlatformGraph.Tests\BloodPlatformGraph.Tests.csproj --configuration Debug --nologo -p:SolutionDir='C:\Users\28090\Documents\GitHub\Blasphemous.LevelFrameworkExtended\.wt\issue-19-worker-4\'
```

- Debug 构建：`0 errors`，6 个 `NU1900` 网络源不可达警告。
- Release 构建：`0 errors`，6 个 `NU1900` 警告。
- 测试：沙箱内 VSTest 在 90 秒内无法连接 testhost；测试仅解析内存图数据，不访问外部服务或用户数据。按仓库规范在普通非管理员 PowerShell（沙箱外）重跑，`BloodPlatformGraph.Tests` 33 项全部通过，0 failed、0 skipped。
- 审查清理：删除任务期 Debug evidence logger（避免正常 D08 Debug 运行产生 8 条假 `missing_object` 错误），并删除项目内重复夹具；平台注册、`MovingPlatformModifier` 和根夹具未改变。

2026-12-03 在最终实机代码 HEAD `f9d4e28c07a0143f425e20fd946e34481dd842a8` 上复跑：

- Debug 构建：`0 errors`，6 个 `NU1900` 网络源不可达警告；DLL 81920 bytes，SHA-256 `63ACFBA17368A27FC785EA51B3D6B4645E2F81F69D2D528F2F5954D76036B387`，与最终部署并实机通过的 DLL 相同。
- Release 构建：`0 errors`，6 个 `NU1900` 网络源不可达警告；DLL 79872 bytes，SHA-256 `500770A7343250A6E9D0621D6D3DC7C803D0755200D01E94AEF00C5B939BD289`。
- 沙箱内 VSTest 仍在 90 秒后因无法连接 testhost 中止；按仓库规范在普通非管理员 PowerShell（沙箱外）重跑后，`BloodPlatformGraph.Tests` 33 passed、0 failed、0 skipped，用时 29 ms。

## 证据限制

- 玩家观察是整体确认，未提供逐对象的单独文字描述或截图；本记录如实把该整体确认映射到八行，不把启动日志当作视觉或下穿证据。
- 碰撞数值来自 Debug 日志和注册代码；`Theborder2` 的往返移动和 `Garden2` 的可见表面边界由玩家观察确认，不能由日志单独证明。
- 最终 smoke 使用代码 HEAD `f9d4e28c07a0143f425e20fd946e34481dd842a8` 构建的 DLL `63ACFBA17368A27FC785EA51B3D6B4645E2F81F69D2D528F2F5954D76036B387`。之后只补录本文档；若文档提交后的最终 HEAD 构建产生不同 DLL 哈希，应以 issue/PR 记录的最新构建证据为准并重新核对。
