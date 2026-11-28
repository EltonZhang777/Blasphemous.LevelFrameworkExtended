# Empty Object Creator 手工验证

适用范围：#40 `empty` modification-only object creator。

## 契约

- `type: "empty"` 只用于 modifications。
- `scene` 与 `path` 继续定位 Original Object。
- `BaseModifier` 应用 position、rotation、scale 并激活对象。
- `EmptyModifier` 不修改名称、组件或 properties。
- loader 不加载任何 scene；作为 addition 使用时由 Level Framework 记录错误并跳过。
- 注册沿用 `LevelRegister.RegisterObjectCreator` 的冲突保护，不覆盖已有 creator。

烟测输入位于 `test/empty-object-creator-d01z01s01/D01Z01S01.json`。目标为
`D01Z01S01_DECO` 的 `MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_0 (4)`。
导出场景 Transform 父链给出的原始世界坐标为 `(-698.03125, 10.46875, 0)`。
第一处修改将其移到 `(-696, 12, 0)`，第二处最终 transform 为 position
`(-697, 13, 0)`、rotation `(0, 0, 20)`、scale `(1.5, 1.5, 1)`。

## 构建验证

2026-11-28 在 worker worktree（基线 `bd9621d`）执行：

```powershell
dotnet restore Blasphemous.LevelFrameworkExtended.sln
dotnet build Blasphemous.LevelFrameworkExtended.sln --configuration Release --no-restore
dotnet test test/BloodPlatformGraph.Tests/BloodPlatformGraph.Tests.csproj --configuration Release --no-build --no-restore
```

结果：全解决方案 Release 构建为 3 projects、0 errors、0 warnings；现有 33 项 xUnit 测试全部通过。

## 真实游戏烟测

### 第一轮：EditorMode 检查

2026-11-28 使用真实 profile
`C:\Users\28090\Desktop\Games\Games\versions_of_blasphemous_1\渎神_mod测试_开发中mod`。
运行时版本为 Level Framework `0.2.0`、ModdingAPI `3.0.1`、EditorMode `0.1.0`、
Level Framework Extended `0.1.0`。

部署 session 为 `bc23178e5fe245f88acdeb3e4c5543b0`，部署 6 个包文件：`data` 下
1 个依赖 DLL，`levels/Level Framework Extended` 下 4 个现有场景 JSON，
`plugins` 下 `LevelFrameworkExtended.dll`。测试用的 `D01Z01S01.json` SHA-256 为
`BCA6A26C4099084DC226C28CA2301C7A7095B71A7462CFE4F1ED1CFF22A7ADDF`。

玩家在 EditorMode inspector 中选择
`decoration:MIDDLEGROUND/AfterPlayer/Floor/forest-spritesheet_0 (4)`，观察到：

- 原始对象仍可定位，名称未改变。
- position 为 `(-697, 13, 0)`，rotation 的 Z 为 `20.0000019`，scale 为 `(1.5, 1.5, 1)`。
- `Active at baseline` 与 `Active now` 均为 `yes`。
- 场景中没有生成 `empty-safe-failure` 对象，房间正常加载。
- 无可见的对象专属组件或 property 行为，无可见异常。

启动状态为 `mod_loaded`，日志确认 `empty` 注册成功。完整会话快照状态为 `complete`；
快照中的 BepInEx 日志包含预期诊断：

```text
[Error  :Level Framework] Failed to load object of type empty
```

日志还包含与本票无关的 EditorMode 既有诊断（`D03Z01S02.json` 内容不完整）以及
若干缺失 platform creator 的错误；没有出现 `empty` 相关的 crash 或未捕获异常。

### 第二轮：无 EditorMode

2026-11-28 使用同一真实 profile，临时移出 `Modding/plugins/EditorMode.dll` 与
`Modding/levels/Editor Mode/`，部署 session 为
`b92672d31c5d489a842df168ec5aac34`。启动状态为 `mod_loaded`；BepInEx 共加载 9 个插件，
其中没有 Editor Mode。

玩家进入 `D01Z01S01` 后报告目标状态与第一轮相同，场景正常加载，未报告新的可见异常。
第一轮已记录的预期状态为 position `(-697, 13, 0)`、rotation Z `20.0000019`、scale
`(1.5, 1.5, 1)`、active 为 yes，且场景中没有生成 `empty-safe-failure` 对象。

完整会话快照状态为 `complete`，捕获条件为 `process_exited`：

- BepInEx：27,253 bytes，SHA-256
  `7f6a0226e67d5e6cdc38e4c3009e79dcf88c588e4bc77e23ded73378cef02be0`
- Unity：47,710 bytes，SHA-256
  `a138ea1ac8de7911237111dd478962ee61109f9b1ac1a9620c5b476fb0f28524`

快照确认 `empty` 注册成功，并再次出现一次预期诊断
`[Error  :Level Framework] Failed to load object of type empty`，对应测试输入中的
addition；未出现 `empty` 相关的 crash 或未捕获异常。日志中的 8 条缺少 platform creator
错误与第一轮相同，属于既有 profile 内容，与本票无关。

测试结束后，两个部署 session（`b92672d31c5d489a842df168ec5aac34`、
`bc23178e5fe245f88acdeb3e4c5543b0`）均完成 safe clean，各恢复 6 个原始文件。
EditorMode 插件与 5 个关卡文件已移回原位，插件 SHA-256 为
`3A69717FAD9E83714419E5BBC4F767699F931A63C15B3688BB39B23A949B97DD`。
临时烟测 JSON 已移到用户临时归档目录，SHA-256 仍为
`BCA6A26C4099084DC226C28CA2301C7A7095B71A7462CFE4F1ED1CFF22A7ADDF`。

## 已知边界

- 无自动化测试项目；本票不新增 Unity 测试 harness。
- `empty` 不支持 additions。
