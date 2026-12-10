# Chest Modifier 手工验证

适用范围：#89 把 `interactable-chest-cistern-gold`（原 `Golden-Chest`）的修饰器由 `NoModifier` 换成框架的 `ChestModifier` 之后的实机复验。

## id 记录口径

#87 把这一个 creator 的注册名换成了 `chest-gold-cistern`，随后的 #121 又把它改成 `interactable-chest-cistern-gold`。本文正文只使用当前注册名；例外是照录的运行原文（「夹具」与「启动日志」两节），它们按记录时点原样保留，并在各自段落后注明当前 id。注意这个 creator 的 `id` 字段承载的是**物品 id**，不是对象 id，原因见「契约」。

## 契约

`ChestModifier.Apply` 依次写入四个字段：

- `obj.name = "Chest " + data.id`
- `UniqueId.uniqueId = "CHEST-" + data.id`
- `InteractableInvAdd.item = data.id`
- `InteractableInvAdd.itemType = ItemHelper.GetItemTypeFromId(data.id)`

因此关卡编辑里这个 creator 的 `id` 字段必须是物品 id。`RB19` 由 `ItemHelper.GetItemTypeFromId` 按前缀 `RB` 解析为 `RosaryBead`；其他合法前缀只有 `PR`、`RE`、`HE`、`QI`、`CO`，其余一律抛 `ArgumentException("Invalid item id")`。

改动前的注册是 `new NoModifier("Golden-Chest")`：对象照样生成，`InteractableInvAdd.item` 保持源场景 `D01Z05S06_LOGIC` 中 `ACT_Wooden Chest` 自带的原版物品。这正是 #89 要修的行为——箱子看得见、也能开，但给的是一件与配置无关的原版物品。

creator 自身的 loader 与场景路径没有改动：

```
new SceneLoader("D01Z05S06_LOGIC", "LOGIC/INTERACTABLES/ACT_Wooden Chest")
```

## 验证输入

仓库内没有任何发布的关卡编辑放置这个 creator——`resources/levels/Level Framework Extended/` 的四个文件都不含 `interactable-chest-cistern-gold`。所以夹具由 profile 侧的关卡编辑提供：

`<profile>\Modding\levels\Level Framework Extended\D08Z01S01.json`，550 bytes，SHA-256 `AD9C241D9A5AE1A11DCC6DE3ACD2E8BD4F3FE58F89235CD9243D6FA0994BDF03`。

```json
{
  "additions": [
    { "type": "liquid-mud-of-theholyland", "id": "test_levelobject_1", "position": { "x": -48.0, "y": 8, "z": 0 } },
    { "type": "liquid-water-of-cistern", "id": "test_levelobject_2", "position": { "x": -56.0, "y": 8, "z": 0 } },
    { "type": "chest-gold-cistern", "id": "RB19", "position": { "x": -60.0, "y": 8, "z": 0 } }
  ],
  "modifications": [],
  "deletions": []
}
```

上面这段 JSON 是那次运行所装载夹具的**排版呈现**，不是文件字节本身：profile 上的那份文件是 550 bytes、SHA-256 `AD9C241D9A5AE1A11DCC6DE3ACD2E8BD4F3FE58F89235CD9243D6FA0994BDF03`，本记录的字节数与哈希绑定的是那个文件，不是这段排版文本。其中的 `liquid-mud-of-theholyland` 在 `c9e13675` 时仍是当前注册名，其后的第二轮把它改为 `liquid-mud-of-theHolyLand`，#121 又把它改为 `trap-mud-holyLine`；`liquid-water-of-cistern` 现在是 `trap-water-cistern`，`chest-gold-cistern` 现在是 `interactable-chest-cistern-gold`。今天要复现这次运行，请把三行的 `type` 换成这三个当前 id，并按改动后的文件重算哈希。

三个 addition 都落在 `y = 8` 的同一条地面上。该地面几何已在 [liquid-modifiers.md](liquid-modifiers.md) 中逐层解析确认：`y = 8.000` 处存在连续实心地面，覆盖 `x` 从 `-113` 到 `-5`，其中 `x` 从 `-61` 到 `-17` 一段上方直到 `y = 26` 无障碍物。因此 `x = -60` 的箱体既不悬空也不被遮挡。这段几何来自对导出 Unity 工程的只读解析，不构成游戏内观察。

`y = 8` 而不是仓库夹具里的 `y = 10`：`all-levelobjects-chest-and-collectible` 那份夹具的 `y = 10` 在 `y = 8` 的地面之上两格，只作 xUnit 的属性契约输入，不用于实机摆放。

## 实机门禁

| 项 | 值 |
| --- | --- |
| 提交 | `c9e13675`（代码改动本身在 `58d9699d`） |
| 构建 | Debug，`dotnet build` 0 warning 0 error |
| 产物 | `publish/LevelFrameworkExtended/plugins/LevelFrameworkExtended.dll`，113664 bytes，SHA-256 `210828B7DB880715F98497264C75A2142DD0167108F06306701A79FA24B92A6F` |
| Test session | `6195d731dc1644e2b85806d6e324fb50` |
| 配置 | `ChestModifier`，`id` 为 `RB19` |
| 启动状态 | `mod_loaded` / `ready`，PID 33152 |
| 快照 | BepInEx 48126 bytes，Unity 64969 bytes |

启动日志（`<profile>\BepInEx\LogOutput.log`）在关卡编辑解析阶段的证据：

- L333 `[Message:Level Framework] Registered custom object creator: chest-gold-cistern`
- L445 `[Message:Level Framework] Successfully loaded object of type liquid-mud-of-theholyland`
- L446 `[Message:Level Framework] Successfully loaded object of type liquid-water-of-cistern`
- L447 `[Message:Level Framework] Successfully loaded object of type chest-gold-cistern`

以上日志行按 `c9e13675` 那次运行原样照录；`chest-gold-cistern` 现在的注册名是 `interactable-chest-cistern-gold`，两个 `liquid-*` 现在是 `trap-mud-holyLine` 与 `trap-water-cistern`。

同一次启动共打出 288 条 `Registered custom object creator`，与当时（`c9e13675`）集成后注册表的 288 条一致；#121 之后注册表为 286 条，这两个数字绑定的是那次启动。

## 玩家实机观察

以下由玩家操作，不是本代理的观察。在 `D08Z01S01` 读取存档后走到 `x ≈ -60`、`y ≈ 8`：

| 步骤 | 预期 | 观察结果 |
| --- | --- | --- |
| 进入场景 | 正常加载，无卡死 | 通过 |
| 观察木箱 | 地面上有一个木箱 | 通过 |
| 交互开箱 | 出现交互提示，开箱动画播放 | 通过 |
| 获得物 | **大型红蜡宝珠 / Big Bead of Red Wax**（`RB19`） | 通过 |
| 念珠珠坠列表 | 该珠坠在列表内，可装备 | 通过 |

玩家报告「测试项全部通过无误」。

## 注意事项

- `uniqueId` 是 `CHEST-RB19`。开过一次之后该存档内即被消耗，复测需要换一个 `id`。
- 同一场景里放多个 `id` 相同的箱子会在 `CHEST-<id>` 上撞车：只有一个能开，其余打不开。
- 本票只为这一个 creator 改了修饰器；其余 creator 的 diff 只有名字。
- 测试结束后已执行 `clean`：6 个部署文件全部恢复，profile 的插件与关卡编辑回到测试前状态。上面那份 `D08Z01S01.json` 夹具保留在 profile 中，不属于发布包，`clean` 不会动它。
