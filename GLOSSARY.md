# Blasphemous Level Framework Extended

This context describes the additional level objects and editing behavior provided by the mod for Blasphemous 1.

## Level Objects

**Type id**: The string a level edit uses to name an Object Creator. It is the mod's public interface to level editors, and Level Framework resolves it case-sensitively, so two ids that differ only in casing are two different objects.

**Family**: The leading segment of a type id, naming the object's scene role rather than its Unity component. `platform`, `ladder`, `spikes` and `trap` are families; the table in [docs/level-object-type-ids.md](docs/level-object-type-ids.md) is the spelling authority.

**Region token**: The segment of a type id that names where the object belongs, taken from the game's own English map name. `jondo` and `grievanceAscends` are region tokens.

**Ground collectible**: A Level Framework `item-ground` object based on the game's `ACT_Collectible` component, collected by entering interaction range and pressing the usual interaction button. It grants its configured inventory reward once, then remains unavailable for collection.

**Blood-platform graph**：一种 `platform-blood-groupRegister` LevelEdit addition，用节点、可重复的 initial 节点和显式 `-->` 有向边定义一条由普通 `FaithPlatform` 实例组成的路线。节点 transform 是最终绝对值；`ObjectData.id` 只作为诊断 batch 标签。

**Background Textures**：一种 `sprite-rooftops-1` 等 LevelEdit addition，用于把原本属于装饰场景的背景贴图作为可定位对象导入当前场景；它只承载表现层，不添加平台碰撞行为。

**Original Object**: A Level Framework target that already exists in the baseline Unity scene; modifications and deletions locate it by `scene` and `path`.

**Empty modification**: A modification with the exact type id `empty` that preserves the Original Object's name and lets Level Framework's `BaseModifier` apply only the requested transform and active state, without object-specific behavior.

## Moving Platforms

**Moving-platform destination**: The world position a moving platform travels to, supplied per registration rather than fixed by the destination marker of the cloned scene.

**Motion-gated platform**: A moving platform that is permitted to move only while a named flag is true; while the flag is false it holds its current position and resumes from that point.

**Static moving platform**: A moving platform whose movement component is never initialised, so it stays where it is placed. It is a placement device, not a paused platform.

## 抓边与挂点

**抓边**：玩家在悬空下落时抓住平台边缘、挂住并上爬的原生交互；它不是 `climbableWall` 提供的可爬墙能力。

**抓边侧**：平台实例上可独立启用的左侧或右侧抓边，对应原生侧别与允许的玩家朝向，不由检测框或挂点的坐标正负决定。

**抓边检测框**：某个抓边侧的触发检测区域；玩家的抓取探测命中它才进入原生抓取，其顶部边界同时决定原生上爬终点。它不是平台的实心站立碰撞。

**抓边挂点**：玩家抓住某侧后实际挂住的位置，独立于检测框；可显式指定，也可在省略坐标轴时按规则计算。
