# Ledge-grab 夹具实机人工运行表

适用范围：#227 为可配置抓边（ledge grab）准备的 LevelEdit 夹具，在用户批准的真实游戏中逐项观察。自动测试只读取并解析这些文件，再调用生产配置与决定逻辑；它们不启动游戏，也不证明原生抓边、吸附、悬挂、探测或攀爬在实机中工作。

**#227 交付时本页是尚未执行的空白运行表，全部项目均未确认、未执行、未判定。** 项目中的坐标、平台类型和属性来自受版本控制的夹具；场景、可达立足点、具体操作与全部观察阈值只是待用户确认的候选，不是已经约定的实机步骤。执行前由用户逐项确认或改写候选；执行者只把真实看到的现象、录屏和原始日志写入记录，不以本页、静态公式或离线 `Planned` 结果代替。探索项没有“必须成功”的通过门槛。其后发生并经用户明确报告的实机观察单独追加如下，不把未观察的项目补成通过。

**实机记录（2026-12-27）。** 上述空白状态是 #227 的初始记录。随后获当次批准进行的 Real-profile 测试（session `0b1c95f27ccc4dc4a871a0d2bed14b72`，构建来源 `277789b`）在 P03 中先报告看不到候选平台；修正加载中断并重新获准部署后，用户报告“三个平台可见，但是其抓边判定框全部在中间”，并附 [现场截图](C:/Users/28090/Pictures/Screenshots/Screenshot%20(114).png)（深蓝为实心平台，浅蓝为抓边检测框）。因此该轮只确认了用户报告的平台可见性，**P03 的侧边抓取几何未通过**；居中的原因是侧根没有定位到实心碰撞顶角，自动挂点又被误当成平台根最终坐标。相应修正与离线回归见 ADR 0011。

**P03 修复复测（2026-12-27，第二轮）。** 用户在读取“未看到候选平台”的修复授权后，获当次批准以 `8c6d175` 重建部署并启动；Real-profile session `4a5615c9912a48098d3a207c46d89f8f` 使用已核实的 P03 fixture，实际加载插件 SHA-256 `BDB472932E02C9B07203CDDB7CB56DABA641CF59152221D9AE3237D58392CAF6`，用户退出后 helper 已保存完整日志快照（BepInEx `103517` 字节、Unity `124816` 字节）。用户亲报：自左向右三个实例分别为物理右端有抓边判定、物理左端有、两端都有；碰撞判定顶点对准抓边判定上边沿中点，其他无可见异常；并进一步确认“行为正常”包含对这三个实例按上述侧别实际完成正常抓边、悬挂和向上攀爬。据此 **P03 的默认 left/right/both 布局、可见侧别及用户实际执行的抓取、悬挂、上攀记为玩家报告通过**，补上了首轮未通过的几何项。证据边界：[复测截图](C:/Users/28090/Pictures/Screenshots/Screenshot%20(118).png)单帧可辨认的两组浅蓝抓边框位于像素 x≈815–912 与 1199–1296，对应前两个实例的右端与左端；第三个 both 实例的两侧行为来自用户的直接报告，并非由该帧独立推出，也没有逐动作连续录屏。日志只用于核对版本、夹具与本次运行范围，不冒充玩法证明。其后 P04 首轮实机记录为未通过，见下；其余 20 项仍为未执行/未确认，不因 P03 通过关闭 #228 或 #220。

**P04 首轮实机记录（2026-12-28，几何未通过）及夹具修正。** 用户当次批准后以 Real-profile session `a6a12329d9fe493f93b984735de6ee86` 启动，构建来源 `e2a79d6`，部署插件 SHA-256 `DDD88AAC61DBBD2F5A96EDBB65D0C37EB9EC3B10AFF1C6893BB6B437EF494A58`；当时部署的旧 P04 夹具 SHA-256 为 `937A871F6504BE61D1F5F8D9B64575CBB0B43A7535AF94B3C8417BD0A7EFD819`。用户退出后 helper 已将该会话完整日志快照保存到其 `snapshots` 目录（BepInEx `96198` 字节、Unity `113699` 字节）。用户报告两个平台的抓边判定框大小和位置大幅失调，并附[现场截图](C:/Users/28090/Pictures/Screenshots/Screenshot%20(120).png)：屏幕左侧平台的 4×2 抓边框远在平台上方，屏幕右侧平台的 2×4 抓边框向下过大且宽度覆盖整个平台。该轮 **P04 几何未通过**；日志只核对启动、部署版本和日志范围，不当作玩法或安装几何证据。

离线复核没有发现运行时代码偏离当时 ADR 0011 及已接受工单契约的原始 Unity 局部 `offset` 语义：旧正例让选择 `right`（物理左端）的宽盒用 `+0.5` 向平台内、`+1.5` 向上抬，让选择 `left`（物理右端）的高盒用 `-1` 向平台内。截图中的 4×2 悬空与 2×4 内移覆盖正是这些任意极端值的直接几何结果，并不意味着存在一个未应用的左右镜像规则。修正只针对测试夹具及其期望：改为向平台外、从顶面向下垂挂的自定义几何，保留同类型两实例、相反选择器、独立 size/offset、显式与自动锚点等 P04 覆盖目标；生产安装代码、测试公式和已接受的 `offset` 契约不变。修正后夹具 SHA-256 为 `05698497B543F4297BA38EFF5D706174D0A2924764B98A7B92E9EC6FD9C1851C`，须在新的当次启动批准下重新部署、实机复测；**旧值失败记录保留，修正后的 P04 在玩家复测前不算通过**。

**P04 修正后复测（2026-12-28，玩家报告通过）。** 再次取得当次启动批准后，以修正提交 `8944325` 重建 Debug 插件并部署新的插件与夹具。Real-profile session `b235692a308f4232a1045b435b9f8ea9`，PID `4444`，启动于 12:07:20；helper manifest 记录部署插件 SHA-256 `F42F34CB541396CF68266A251BF5B2DA651FB088745325B334CB1F9801F03BDC`（216064 字节），数据依赖未改。退出后复核实际 profile 的 `Modding\levels\Level Framework Extended\D08Z01S01.json` 与仓库修正夹具一致，均为 SHA-256 `05698497B543F4297BA38EFF5D706174D0A2924764B98A7B92E9EC6FD9C1851C`（951 字节）；旧 `937a` 值只留作失败历史。用户退出后进程已结束，helper `snapshot` 状态 `complete`，保存完整日志 BepInEx `93107` 字节、SHA-256 `FC7DF3DE320D9A085735A9016C5BF4F4E061E40F85A7E96C5C80D394D150DEDC`，Unity `109984` 字节、SHA-256 `E3387144720B93FB204E52177CC2277E14119205A22111687BB666F19458162F`。

用户确认“两个平台按预期表现”，附[修正后复测截图](C:/Users/28090/Pictures/Screenshots/Screenshot%20(121).png)（SHA-256 `a76ce100a0c68746414e2b7b046180149853dc008f4fa331c8aa25ccfe1e459a`，1920×1080、156282 字节），并在本次四项检查及旧失败几何的语境下要求结合日志判断、继续。该证据与此前向用户列出的四项对应如下：

- 截图可见两个悬空平台均在原位置；屏幕左侧 `lg-swapped-right-wide` 的 4×2 浅蓝框横跨物理左外缘、顶边与平台顶面齐平并向下垂挂，屏幕右侧 `lg-swapped-left-tall` 的 2×4 浅蓝框横跨物理右外缘、同样自顶面向下；首轮悬在上方及向平台内移覆盖的几何未复现。这是单帧可独立核对的最终几何与可见性，不能单凭该帧推出侧别触发或动作结果。
- 对原始站立/平台表现、预期一侧可抓取/悬挂/攀爬而相反侧不触发、以及两实例互不串用，玩家以“两个平台按预期表现”作肯定报告；该报告是在上述检查项发出之后给出，故按玩家报告记实机通过。没有逐动作连续录屏，也不把报告扩写成玩家识别了某个内部对象名或精确挂点读数。
- 完整日志核对本次加载范围：插件注册成功，`D08Z01S01` 完成加载；插件自身唯一 `Level Framework Extended` 级日志是启动前已存在的 `Editor Mode\D03Z01S02.json` malformed JSON，与本夹具无关。未见 `MethodAccessException`、抓边配置拒绝、安装异常或相关堆栈；Custom Backgrounds、Stats 等其他模组的既有错误/探针输出不归到本插件。日志没有抓边成功计数，也没有独立玩法证明，判断为“与玩家报告不矛盾”而非由日志推出抓取动作。

据此 **P04 修正后夹具的最终几何、预期启用侧与不启用侧、抓取/悬挂/上攀及两实例独立行为记为玩家报告通过**。P04 首轮失败原样保留；通过不等于其他项目或根 #220 已通过。

**P05 首轮实机记录（2026-12-28，包装与锚点读数符合配置，但普通抓边/上攀体验未通过）及夹具修正。** 用户当次批准后，以构建来源 `af60ff6` 重建并启动 Real-profile session `d1ecac9160904e0db0053017c850fb71`，PID `28292`，启动于 13:11:48。helper manifest 记录实际部署插件 SHA-256 `7FC8C45D01A0D7802759D4FB065F6D02840DAF6B6A9CFDD0E9A3E5962D0C5751`（216064 字节），数据依赖 SHA-256 `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761` 未改；实际 profile 中旧 P05 夹具为 571 字节、SHA-256 `761DDF5CF787E68A716DDD98B4645D0881FF92B7FD9A0D64CE1DC9E38AA273E8`。用户退出后 helper `snapshot` 状态 `complete`，保存完整日志 BepInEx `118224` 字节、SHA-256 `1F9F4C0E6878CF5077A2AD24732BBFA22E037063EA0F7481DC1772BA320A8024`，Unity `134803` 字节、SHA-256 `8E23D06B5A7DA429F833CBECDB12C5991578678308A04B3E2E7785B478125C9A`。日志核对加载范围：`D08Z01S01` 完成加载，插件自身唯一带级名错误仍是启动前即存在的无关 `Editor Mode\D03Z01S02.json` malformed JSON；未见 `MethodAccessException` 或抓边配置拒绝/安装异常。日志只核对版本和范围，不是玩法证明。

用户亲报：画面中左侧抓边检测框约为 1×4、右侧约为 2×1，看起来像左右尺寸/偏移互换；实际触边后，画面左侧（原生 `Right`，物理左端）角色被送到平台下方约 `(-106.25, 5.138)`，画面右侧（原生 `Left`，物理右端）角色被送到平台上方约 `(-95.688, 20.5)`，认为不是正常抓边表现。附[首轮现场截图](C:/Users/28090/Pictures/Screenshots/Screenshot%20(122).png)（SHA-256 `47C03F73B2226710F2799464322A5E9B3265FFEF1C12D1E8A95CD409367A344F`，1920×1080、159209 字节）。**按普通可抓、可挂、可回顶的正例意图，本轮 P05 未通过；旧值及失败记录保留。**

诊断：这不是安装器左右弄反、坐标轴漏用或生产代码偏离已接受契约。原生选择器按角色朝向命名：`left` 对应原生 `Left`＝物理**右**端，`right` 对应原生 `Right`＝物理**左**端。由 `platform-solid-santos` 的可配置实心碰撞得顶面 `y=0.5125`、半宽 3；平台世界坐标 `(-100,13,0)`，故原生 `Left` 侧根世界 `(-97,13.5125)`、原生 `Right` 侧根世界 `(-103,13.5125)`。旧夹具与实测读数逐项对应如下（坐标为世界坐标，用户读数为近似值）：

- 旧 `left`（物理右端）写 `size=(2,1), offset=(1,-0.5)`。原生 Unity 检测框中心为侧根加原始局部偏移，得到中心 `(-96,13.0125)`、范围 `x∈[-97,-95], y∈[12.5125,13.5125]`，即画面右侧宽 2 高 1。它保留 `anchor_x` 自动：`offset_x+0.15625×size_x=1+0.3125=1.3125`（相对侧根），世界 x `-97+1.3125=-95.6875`；`anchor_y=7.5` 是最终平台根局部坐标，世界 y `13+7.5=20.5`。故抓取落点 `(-95.6875,20.5)`，与亲报 `(-95.688,20.5)` 一致。
- 旧 `right`（物理左端）写 `size=(1,4), offset=(0,-2)`。框中心 `(-103,11.5125)`、范围 `x∈[-103.5,-102.5], y∈[9.5125,13.5125]`，即画面左侧宽 1 高 4。`anchor_y` 自动为 `offset_y-1.59375×size_y=-2-6.375=-8.375`（相对侧根），世界 y `13.5125-8.375=5.1375`；显式 `anchor_x=-6.25` 是最终平台根局部 x，世界 x `-100-6.25=-106.25`。故抓取落点 `(-106.25,5.1375)`，与亲报 `(-106.25,5.138)` 一致。

两处异常传送是原生状态机忠实采用上述极端锚点的结果，并非本模组另加传送。原生 `grabCliffLede` 把 `RootTargetPosition` 设为 `CliffLede.RootTarget.transform.position`，`HangOnCliffLedeBehaviour` 进入/初始阶段把角色放到该值；原生 `ClimbCliffLedeBehaviour` 进入时以动画 `RootMotionDrive` 的 x 与 `GrabCliffLede.CliffColliderBoundaries.max.y-1/32` 的 y 设置角色位置。旧左设置从挂点 `x=-95.6875` 上攀后 x 约 `-96.375`（根运动向内约 `0.6875`），旧右设置从 `x=-106.25` 上攀后 x 约 `-105.5625`（向内约 `0.6875`）；两者攀爬 y 约 `13.5125-0.03125=13.48125`，与用户粗略所报约 `13.4` 一致。实心平台只延伸于 `x∈[-103,-97]`，故一个落点在右缘外、另一个在左缘外很远，不能正常站回平台。旧值都是有限合法输入，显式轴与自动轴其实各按声明精确生效；问题在于这组“普通正例”把显式挂点及随大尺寸下移的自动挂点放得过于极端，且此前把画面左/右与原生侧名并列表述易生歧义。**结论是正例夹具设计失当，不是生产运行时 bug；不改运行时去强行把任意显式锚点拉回平台，否则会违反显式最终局部坐标及根规格已接受的原生顶部耦合。**

修正仅涉及该测试夹具及其离线期望，不改生产代码、公式或其他夹具。保留 P05“both、同侧混合一个显式轴与一个自动轴、两侧几何不同、独立安装”的目标，换成温和且仍可区分的值：`left`（物理右端）`size=(2,1), offset=(-0.25,-0.5)`，仅显式最终 `anchor_y=-1`，自动 x 相对侧根 `-0.25+0.15625×2=0.0625`；`right`（物理左端）`size=(1,1.2), offset=(0,-0.6)`，仅显式最终 `anchor_x=-3.25`，自动 y 相对侧根 `-0.6-1.59375×1.2=-2.5125`。修正后仓库工作树夹具 578 字节、SHA-256 `5261906C6DEEEF9397A45AADB86B694786321A8F8B8A5C1A1157DD7E0D9F125B`，离线期望已同步，**须重新构建/部署并在新的当次批准下实机复测**。以下只是由同一原生语义推得的待核实候选，不是已观察结果：`left` 检测框范围 `x∈[-98.25,-96.25], y∈[12.5125,13.5125]`，候选最终挂点 `(-96.9375,12.0)`，原生上攀候选 x 约 `-97.625`（在平台右缘内约 `0.625`）；`right` 检测框范围 `x∈[-103.5,-102.5], y∈[12.3125,13.5125]`，候选最终挂点 `(-103.25,11.0)`，原生上攀候选 x 约 `-102.5625`（在平台左缘内约 `0.4375`）；两者上攀 y 候选约 `13.48125`。是否正常抓取、悬挂、上攀并站稳仍只由重新实机观察判定，修正版在玩家复测前不算通过。

**P05 修正版复测（2026-12-28，玩家报告通过）。** 用户在当次批准请求下明确回复“批准启动”后，以修正提交 `f5a790d1f85283b9a21e28de84697cc3843647f2` 重新构建 Debug、部署并启动。Real-profile session `9b0cbafe776f474f9abb377f7d64dbf0`，PID `28132`，启动于 `2026-12-28T13:52:33.2956898+08:00`；helper 记录 `mod_loaded` / `ready`。实际部署插件 SHA-256 `ef773d55a2dbdf6748b1156fbc1117ad56041df1a446835573d6a63d7d13735b`（216064 字节），与本次构建产物、部署清单及退出后的实际文件一致；数据依赖仍为 SHA-256 `79f362ea4dd2402c99f06401cf80c800985e90e5eba46f22bb709f27ae7c2761`（65536 字节）。实际 profile 中目标 `Modding\levels\Level Framework Extended\D08Z01S01.json` 为修正版 578 字节、SHA-256 `5261906C6DEEEF9397A45AADB86B694786321A8F8B8A5C1A1157DD7E0D9F125B`；旧 P05 夹具备份于 `.tmp\real-profile-228\D08Z01S01.p05-old-761d.json`，不覆盖失败历史。

用户退出后确认没有运行中的游戏进程；helper `snapshot` 状态 `complete`、进程状态 `exited`，快照捕获于 13:57:37。完整日志 BepInEx `114074` 字节、SHA-256 `9A0180A62D1F0F08C49A4C30114A6F5E7151AF254173FBE14F8C9E5A4FEBFFB7`；Unity `129674` 字节、SHA-256 `3E62DFFDE9A053A51948E1BC11FD35D2B12AD5BC0C8A8F1E33D8D46C912FA36B`。完整日志中插件成功注册/加载，`D08Z01S01` 被加载并激活；带插件级名的 Error 只有启动前已存在的无关 `Editor Mode\D03Z01S02.json` malformed JSON。未见 `MethodAccessException`、抓边配置拒绝、安装异常或相关堆栈。日志只核对本次版本、实际夹具与运行范围，不是玩法证明。

启动前已向用户列出四项观察：原平台正常可站且无新异常；画面左侧（原生 `Right`、物理左端）约 1×1.2 的框跨左外缘、顶面齐平，挂点候选 `(-103.25, 11.0)`、上攀候选约 `(-102.5625, 13.48125)`，应回到左缘内平台顶面站稳；画面右侧（原生 `Left`、物理右端）约 2×1 的框跨右外缘、顶面齐平，挂点候选 `(-96.9375, 12.0)`、上攀候选约 `(-97.625, 13.48125)`，应回到右缘内平台顶面站稳；两侧各自采用自己的 size/offset/anchor，无串用、瞬移停在虚空或无法抓取。上述坐标当时明确标为待实测候选，并要求玩家以实际画面和读数为准。

玩家随后亲报：“**全部行为按你所述的预期，全部预期坐标准确。**”这是紧接上述四项列表之后的直接实机确认，无本轮新截图；它确认了原平台正常、修正版左右检测框约 1×1.2／2×1 的最终布局、两侧各自声明几何与混合显式/自动锚点的挂点及上攀位置，以及两侧独立、正常抓取/悬挂/上攀并站回顶面，没有旧轮停在虚空的表现。记录的是玩家确认的行为与读数，不额外声称为独立像素测量或逐动作连续录屏。据此 **P05 修正版记为玩家报告通过；P05 首轮失败继续保留为历史，其他项目未被此报告覆盖。**

**P01 未配置对照实机记录（2026-12-28，玩家报告通过）。** 用户在当次启动前列出 P01 目标与预期并文字回复“批准启动 P01”；启动前已确认无运行中的游戏进程，并把 profile 中上一轮 P05 通过夹具备份为 `.tmp\real-profile-228\D08Z01S01.p05-passed-5261.json`（578 字节，SHA-256 `5261906C6DEEEF9397A45AADB86B694786321A8F8B8A5C1A1157DD7E0D9F125B`）。随后部署 `positive-unconfigured-control` 夹具到 profile 的 `Modding\levels\Level Framework Extended\D08Z01S01.json`；部署时与玩家退出后复核均为 325 字节、SHA-256 `3E7A4167CBF9B94A32299F1CAB39590F28238756C524F6E699007BC1129F8D7D`。Real-profile session `461f1a7571024e1bb398789bb3b8dcc5`，PID `31904`，启动于 `2026-12-28T14:29:20.883094+08:00`，helper 记录 `mod_loaded` / `ready`；实际部署插件 SHA-256 `d9bdda354f0955304629c921a13b7ca1dbe7366425ab3e87ee2439cb102402ef`（216064 字节），数据依赖 SHA-256 `79f362ea4dd2402c99f06401cf80c800985e90e5eba46f22bb709f27ae7c2761`（65536 字节）未改。

玩家在同一 session 退出后亲报：“**全部测试项无误。继续**”。该报告覆盖启动前列出的 P01 预期：原 `platform-solid-brotherhood-1` 平台按原版与原 `x_boundary=outer` 属性出现、可站立/使用且原属性未被剥离；左右外缘均未出现抓边、悬挂或上攀；玩家未报告新的可见异常。本轮没有截图或连续录屏，记录的是玩家本人直接操作与观察结论；启动日志只核对版本、夹具、session 和运行范围，不替代玩法证据。

用户退出后确认游戏进程已结束，helper `snapshot` 状态 `complete`、进程状态 `exited`，捕获于 `2026-12-28T14:42:22+08:00`。完整日志 BepInEx `113304` 字节、SHA-256 `5BD75570AE67D2866CD35FCBB448CE2589DBBCD2D99FD15FDBF2441D7769F0E9`；Unity `131335` 字节、SHA-256 `8A4B51244BD358E13D20A56A2155BF04E51D4529AE1687F65AE885588CB73F63`。日志中 `D08Z01S01` 加载并激活；未见 `MethodAccessException`、`Scene.get_handle`、donor invalid handle、`lg-unconfigured-control` 抓边计划/拒绝或 Level Framework Extended 安装异常。Level Framework Extended 自身既有错误仍是无关的 `Editor Mode\D03Z01S02.json` malformed JSON。完整快照还保留来自其他测试 mod 的 Custom Backgrounds 启动 logo 负向探测错误：`InvalidAnimationImportInfo`（`probe-animated-invalid-duration`：`SecondsPerFrame must be positive and finite`）与 `UnstableNativeStructure`（`probe-fit-screen`：原生 Landing 缺少唯一 MainMenu/PressAKey/TextPress/Version/Copyright 对象，无法安全定制）；这些行属于 `Blasphemous.CustomBackgrounds.TestMod` / Custom Backgrounds，不是 LFE 抓边行为证据，日志未删改。据此 **P01 未配置对照记为玩家报告通过；该通过不覆盖 P02 或其他未执行项，“继续”也不是下一次启动批准。**

**P02 不受支持类型对照实机记录（2026-12-28，玩家报告通过；实际观察轮为玩家手动重启）。** 用户在当次启动前列出 P02 目标与预期并文字回复“批准启动 P02”。启动前确认无运行中的游戏进程，profile 中上一轮 P01 通过夹具备份为 `.tmp\real-profile-228\D08Z01S01.p01-passed-3e7a.json`（325 字节，SHA-256 `3E7A4167CBF9B94A32299F1CAB39590F28238756C524F6E699007BC1129F8D7D`）；随后部署 `positive-out-of-support` 夹具到 profile 的 `Modding\levels\Level Framework Extended\D08Z01S01.json`，部署时为 252 字节、SHA-256 `407E2FA8B8DD95C7FC2E4B4C20A23902F72C2F6CEE9B263CDDED634E6F7D34FE`。helper 首次部署/启动 Real-profile session `d13f503762f24e6fba486dbb76c931be`，PID `32468`，进程启动于 `2026-12-28T15:51:59+08:00`；helper 记录 deployment `deployed`、launch `launched`、`mod_loaded` / `ready`，部署插件 SHA-256 `D5337FCFCB10C1315242D2D2E4CA25B6BDC639A099AD94443D452A005F4FD7DA`（216064 字节），数据依赖 SHA-256 `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`（65536 字节）未改。helper 启动器随后以 exit 0 结束，游戏进程分离；之后只读复核发现 PID `32468` 已退出，按进程名统计 Blasphemous 数量为 0。

玩家随后亲报：“我自己重开了测试进程。platform-droppable-peaks全部行为与改动前的基线一致正常。继续任务”；在 session 关联追问中又明确“刚才是手动直接启动测试profile 的exe的”。因此 P02 的实际玩法观察来自玩家手动直接重启同一测试 profile exe 后的进程，不是 helper `d13f503762f24e6fba486dbb76c931be` 的 PID `32468`。手动重启观察轮没有新的 helper session ID、helper 启动元数据或 helper 日志快照，存档槽/起点也无 helper 记录；`d13f...` 的 manifest 与首次启动输出只证明 helper 部署和启动 ready，且 PID `32468` 在玩家手动重开前已退出。为避免把手动重启后可能覆盖或追加的日志错配到首次 helper 轮次，未对 `d13f...` 执行 snapshot。玩家手动进程退出后只读复核：无 Blasphemous 进程，profile 活动夹具仍为 252 字节、SHA-256 `407E2FA8B8DD95C7FC2E4B4C20A23902F72C2F6CEE9B263CDDED634E6F7D34FE`，`d13f...` manifest 存在，工作树 HEAD `81db1b89eaae09948421ada5bb2ad9f7d7a33093` 干净。

在启动前列出的 P02 预期语境下，玩家报告覆盖：`platform-droppable-peaks` 保持原版单向平台外观与站立、下落/下穿等基线功能，左右两侧没有新增吸附、悬挂或上攀，也没有报告新异常。该夹具没有追加 ledge-grab 键，仍是“未向不受支持对象写选择器”的对照，不是 R 系列“请求抓边后被拒绝”测试；离线 `OutOfSupport` / 原 `NoModifier` 路径意图不变。本轮无截图、连续录屏或观察轮 helper 日志，玩法结论以玩家本人直接观察为准；首次 helper 启动日志不替代手动观察轮日志，也不把日志无错误当作玩法通过。据此 **P02 不受支持类型对照记为玩家报告通过；#228/#220 仍保持 OPEN，“继续”只授权归档本轮证据，不构成 P06 或后续项目的启动批准。**

**P06 只显式 anchor_x 的 Real-profile 实机记录（2026-12-28，玩家报告通过）。** 启动前按当次列出的 P06 修正版测试项与预期取得玩家明确批准；启动前确认无运行中的游戏进程，profile 中为 P02 手动观察轮留下的夹具（252 字节，SHA-256 `407E2FA8B8DD95C7FC2E4B4C20A23902F72C2F6CEE9B263CDDED634E6F7D34FE`），已备份至 `.tmp\real-profile-228\D08Z01S01.p02-manual-pass-407e.json` 并校验备份 hash。随后把 `positive-anchor-x-only` 夹具部署到 profile 的 `Modding\levels\Level Framework Extended\D08Z01S01.json`；部署时与玩家退出后复核均为 409 字节、SHA-256 `AC8959CFFB938E7370A374CC75DA81CB3DD5AFE11FCF84A8A4032537F4ABDC3F`，构建来源为集成分支 HEAD `94bfd6b1b5606c82393b148a54841334af767a85`。helper `run` 以 Debug 重建、部署并启动 Real-profile session `3fb04a190217492099140fe56103fde9`，PID `4248`；manifest 记录进程启动于 `2026-12-28T18:23:49.416519+08:00`，部署状态 `deployed`，随后记录 `mod_loaded` / `ready`（`2026-12-28T18:24:02.175584+08:00`）。manifest 与实际文件复核一致：`Modding\plugins\LevelFrameworkExtended.dll` 为 216064 字节、SHA-256 `C466C469FD7F697E095C3C0F6230BA481124E11BF6A66080308AB39F7DFDE820`，与本次 publish 插件一致；`Modding\data\Blasphemous.NewbieEltonLibs.dll` 为 65536 字节、SHA-256 `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`，与本次 publish 依赖及此前运行相同。启动后只读检查时 PID `4248` 存在且响应正常，未执行游戏输入或代替玩家观察。

玩家随后亲报：“**全部按预期，坐标精准符合预期，无可见异常。**”该报告紧接启动前列出的三项观察请求：两侧分别实际抓取、稳定悬挂并正常上攀；挂点符合该轮候选且右侧（原生 `Left`／物理右端，显式最终 x `1.375`）约 `(-98.625, 11.16875)`、左侧（原生 `Right`／物理左端，显式最终 x `-1.625`）约 `(-101.625, 11.16875)`，包括物理左端余量较小的上攀后也能站稳；无串侧、悬空、跌落、卡住或其他可见异常。据此记为该玩家报告的 P06 实机通过，覆盖两个显式 anchor_x 各自生效、自动 y 随侧根定位、分侧抓取/悬挂/上攀表现及该轮列出的候选坐标。本轮无新附截图或连续录屏，结论以玩家本人直接观察为准，不扩写为独立像素测量或逐动作录像；日志只用于核对版本、夹具与实际加载范围。

玩家退出后确认按名统计 Blasphemous 进程为 0，helper `snapshot` 状态 `complete`、进程状态 `exited`、捕获于 `2026-12-28T18:28:01.993349+08:00`，未请求停止进程。完整快照 BepInEx `382574` 字节（1832 行），SHA-256 `436D6D279FD6EF181E95E84086B8FCCE37DDD3D0833DD162E43EFE06BA2FCC5E`；Unity `491084` 字节（5385 行），SHA-256 `9FB230E9D8F182ECCF61FAED4D3109647874AC81E73C8DE1F6E6016F7DAFE9E2`。两份日志均显示 `D08Z01S01` 完成加载并进入游戏；BepInEx 快照第 31 行加载 `Level Framework Extended 0.2.0`，第 1702、1723 行载入并激活 `D08Z01S01`，第 1733、1745、1750 行记录 `OnLevelLoaded`、`Loaded level D08Z01S01` 与 `StatsHost event=LevelLoaded ... new="D08Z01S01"`，其后有玩家操作与正常退出清理记录。日志中没有 `lg-anchor-x-only` 的逐对象安装清单，不能据其推断每个计划的运行细节；全快照亦未见 `MethodAccessException`、`Scene.get_handle`、donor invalid handle、该 id 的抓边拒绝/安装异常或 `lg-swapped-*` 之类拒绝行。唯二的 `Error` 仍为无关既有项：Level Framework Extended 启动时读取损坏的 `Editor Mode\D03Z01S02.json`（`Unexpected end of content while loading JObject`，与抓边无关），以及其它测试 mod `Custom Backgrounds` 的启动 logo 负向探针 `InvalidAnimationImportInfo`；另有其它 mod 的输入、调试显示及 Editor Mode 原始目录提示等非抓边噪音，均未删改，不作为玩法或本项安装证明。据此 **P06 显式 anchor_x 修正版记为玩家报告通过；该通过不覆盖 P07–P13、R01–R08 或 E01，“继续任务”只授权归档本轮证据及准备后续项目，不构成后续启动批准。#228 与 #220 保持 OPEN。**

**P07 只显式 anchor_y 的 Real-profile 实机记录（2026-12-28，玩家报告通过）。** 启动前按当次列出的 P07 测试项与预期取得玩家文字批准“批准”；启动前确认无运行中的游戏进程，profile 中上一轮 P06 通过夹具备份至 `.tmp\real-profile-228\D08Z01S01.p06-passed-ac89.json`（409 字节，SHA-256 `AC8959CFFB938E7370A374CC75DA81CB3DD5AFE11FCF84A8A4032537F4ABDC3F`）。随后部署最终修正的 `positive-anchor-y-only` 夹具到 profile 的 `Modding\levels\Level Framework Extended\D08Z01S01.json`，部署时与玩家退出后复核均为 582 字节、SHA-256 `2E959C174B0A3F1C37B2C58965467C2D22D93325EDFFB49A11319A530603036B`；构建来源为集成分支 HEAD `fc25604d90d2b3679371cc1aab07cabecc71e0dd`（工作树干净）。helper `run` 以 Debug 重建、部署并启动 Real-profile session `787742d69ca2416ca4bdda029abb406c`，PID `33764`，进程启动于 `2026-12-28T20:09:45.257713+08:00`；helper 记录 deployment `deployed`、launch `launched`、`mod_loaded` / `ready`（后者 recorded `2026-12-28T20:09:55.875219+08:00`，仅启动证据）。实际部署插件 `Modding\plugins\LevelFrameworkExtended.dll` 为 216064 字节、SHA-256 `443FDE30961A09A2880E014468B1AB2EC1AD13AF3A19CB50A3E8376FDB819059`，与本次 publish 产物及部署清单一致；数据依赖 `Modding\data\Blasphemous.NewbieEltonLibs.dll` 为 65536 字节、SHA-256 `79F362EA4DD2402C99F06401CF80C800985E90E5EBA46F22BB709F27AE7C2761`，与本次 publish 产物一致。启动后只读核对时进程存在且响应正常；未执行游戏输入或代替玩家观察。

玩家随后亲报：“**全部按预期，坐标精准符合预期，无可见异常。结合log判断并继续任务。**”该报告紧接启动前给出的 P07 最终夹具观测项与待核实候选坐标，未另附截图。按玩家直接报告，最终夹具在实机中达成：`left`／原生 `Left`／物理右端实际可抓，显式最终 `anchor_y=-1.25` 对应世界 y `11.75`，自动 x `+0.359375` 相对该侧根得到挂点约 `(-98.640625, 11.75)`，原生上攀候选约 `(-99.328125, 13.23125)` 位于顶面内右余量约 `0.328125`；`right`／原生 `Right`／物理左端实际可抓，显式最终 `anchor_y=-2.25` 对应世界 y `10.75`，自动 x `-0.625` 相对该侧根得到挂点约 `(-101.625, 10.75)`，原生上攀候选约 `(-100.9375, 13.23125)` 位于顶面内左余量约 `0.0625`（窄余量仍站稳，落点与按同一外推量对应的 P06 物理左端候选同坐标）。两侧各自实际抓取、稳定悬挂、按声明 y 与各自自动 x 定位，并能正常上攀回到平台顶面站稳；未出现串侧、悬空、跌落、卡住或其他可见异常。这确认的是玩家报告的行为与读数，不扩写为独立像素测量或逐动作录屏；检测框的离线候选不等于本轮新增的独立几何测量。

玩家退出后按名统计 Blasphemous 进程为 0；helper `snapshot` 返回状态 `complete`、进程状态 `exited`，捕获于 `2026-12-28T20:15:11.055822+08:00`，未请求停止进程。完整快照 BepInEx `117377` 字节（859 行），SHA-256 `51CF582F9DF4A31803D00339D4154268EF04F83DD796BDEA29AC8793CFC7EF1E`；Unity `135142` 字节（1409 行），SHA-256 `803EC9507BAB670CC55F57996903E9CEDBA4600946416C0DA18EF11FA5661661`。日志核对本次版本与范围：插件注册并加载，BepInEx 快照第 701 行 `Applying level modifications for D08Z01S01`、第 720 行 `Loaded level D08Z01S01`、第 725 行 `StatsHost event=LevelLoaded ... new="D08Z01S01"`，有玩家操作时段，随后第 840 行回到 `MainMenu`，第 859 行 `All mods disposed!`；没有观察到进程异常中止迹象。关键范围内未见本项异常；两份日志中带 `[Error` 的记录均只有以下三类，且均与本项无关：Level Framework Extended 启动时读取既有的损坏文件 `Editor Mode\D03Z01S02.json`（`Unexpected end of content while loading JObject`），以及 Custom Backgrounds 启动 logo 的负向探针 `probe-animated-invalid-duration`（`InvalidAnimationImportInfo`）与 `probe-animated-incomplete`（`PreparationFailed`）。另有 Editor Mode 原始目录/导入提示及 Stats、Debug、输入显示等其他 mod 的噪音，均未删改，也不归到 LFE 抓边行为。全快照未见 `MethodAccessException`、`Scene.get_handle`、donor invalid handle、本项抓边拒绝或安装异常；日志没有 `lg-anchor-y-only` 的逐对象安装清单或抓取成功计数，只佐证版本、夹具范围、场景加载及与报告不矛盾，不能替代玩家实机证据。

据此 **修正后的 P07 显式 anchor_y、自动 x 随各自 size_x/offset_x、分侧抓取/悬挂/上攀及物理左端窄余量站稳记为玩家报告通过**。离线阶段未启动的旧值与中间提案仍仅作修正历史，不计为实机结果；本轮通过不覆盖 P08–P13、R01–R08 或 E01。“结合log判断并继续任务”只授权归档本轮证据及准备后续项目，不构成后续启动批准；**#228 与 #220 保持 OPEN。**

## 运行前提

- 夹具只属于测试项目：[夹具根目录](../../test/ledge-grab-fixtures/)。每个场景夹具是一个完整的候选 LevelEdit 文档，内部含合法的 `additions`、`modifications`、`deletions` 结构；需要观察的目标在 `additions`。自动测试已证明发布、`publish` 与 zip 包装不包含这些夹具，且仓库没有为测试启用永久部署 opt-in。人工执行时只把双方确认过的测试夹具交给获批的测试 profile，不把夹具或测试输出复制进发布包，不修改任何真实 profile。
- 先取得当次启动、测试 profile 与场景的明确批准，记录构建来源、插件 hash、session 与使用的夹具 hash。本工单没有改生产代码；运行所需插件、原始资源与测试世界由协调者/用户另行提供并确认。
- 候选受控场景为 `D08Z01S01`（取自夹具文件名，也是下列参考坐标的候选场景坐标系）。**场景是否可加载、所用受控场景是否为 `D08Z01S01`、每件目标能否实际到达或观察，均待用户确认。** 若用户指定别的场景或需要把夹具改名，先记录新文件与原夹具的映射并请协调者评审，不能把改过的文件当作同一夹具的实测结果。不要把这里写的 `position` 当作已证实的可达点；必要时由用户在受控测试世界安排立足点、镜头或传送方式并注明。
- 每次启动后从全新、隔离的测试存档槽开始一个项目，记作 **S0**。S0 指已获准的测试 profile、冷启动、选择新的/已知干净的测试槽、进入该受控场景并由用户确认的可站立起点；不写真实存档。每项默认从 S0 重新载入，不沿用上一项的角色、抓边状态或场景内残留。若用户要求同一启动内连续观察，逐项注明实际起点与已存在的残影。

### 候选操作词汇与待确认边界

以下只是执行前要由用户确认、必要时改写的操作候选。键鼠/手柄键位、角色能否从哪条路线到达、是否需要调试定位、要尝试几次、按多久、在哪个距离算作边界，这里都没有被用户确认，也没有预设数值。

- **站立与可用（S）**：在获批的可达路线上到达目标平台顶面，先站立，不改抓边设置；再按用户确认的原版移动/跳跃/下落方式检查原平台基本功能。能够站立、移动或正常使用原始功能不等同于任一抓边侧可用。对单向平台，原版的站立/下穿行为也需如实记录，不能把原版可下穿误记为失效。
- **逐侧触边（A-left / A-right）**：只针对一个平台对象的一个*平台根节点本地 x 轴侧*。先回稳到平台顶面，面向该侧，持续朝该侧走出边缘；随后重新回稳，从该侧外侧、按用户确认的原版接近方式再试一次。每次只试一侧，观察是否出现原版抓边与悬挂；未出现时记录实际结果是坠落、落地还是其他，不把“没抓边”直接写成“无残留”。本地左右在带旋转或缩放项里不等于屏幕左右，这些项的朝向解释也待用户确认。
- **探测边界（D-side）**：只用于 size/offset 项。用户先确认可重复的站位方法、接近方向、步长或档位、每档重复次数、安全复位及比较基准；再从远离侧逐渐接近，再从平台附近逐渐远离，记录首次/最后一次可触发的位置。**没有一个距离阈值在此被预先指定或视为通过线。**
- **挂起与爬上顶（C-side）**：只对已在画面中看到抓边/悬挂的侧尝试。抓边成立后按用户确认的操作让角色完成原版攀上平台顶部的动作，必要时逐帧录屏；比较角色最终脚底/站位与原先抓边碰撞盒顶面的相对高度，并记录是否站稳。比较基准、像素/坐标读数方法与允许误差由用户在观察前确认；未抓上就记录“未进入可观察的悬挂/攀爬状态”，不能从配置值推算成已爬上。移动、旋转、非等比缩放项不要求做 C 的保证性比较。

## 证据边界与统一回传格式

- **启动证据**：某次获批启动的 BepInEx/插件日志，从启动前到场景加载完成及观察结束；按对象 id 筛出全部行，同时保留上下文与完整原始日志。版本 hash、实际夹具、场景和 S0 也属于启动元数据。它至多证明哪些诊断被打印/未打印，**不证明抓边已安装、原生行为可用或某侧没有残留**；没有错误行也可能是安装失败没有日志，必须结合玩家观察。日志出现离线矩阵未预期的错误时逐字回报，不能删行或记为通过。
- **玩家观察证据**：每对象、每侧分别标注 S、A、D、C 是否实际执行，附连续录屏（或足以看出起始站立、触边瞬间、吸附/悬挂、最终落点的截图序列）与时间点。可见的“无残留”指该侧没有出现抓边、悬挂或攀爬行为；玩家肉眼不能证明内部对象/组件一定不存在，内部无调用由离线测试的替身记录另行证明，二者不可互相冒充。
- **统一回传**：项目编号与夹具相对路径；目标 id/type；实际场景、启动 session、存档槽、起点/可达点；候选动作最终被用户改成什么；每目标每侧的可见结果；完整日志文件名及 id 筛出原文；录屏/截图编号；任何异常或无法执行项写“未执行/无法观察”及原因。判定表只登记真实执行状态，不预填“通过”。

## 运行项目

以下 22 项的初始状态均为**未执行**。目前 P01、P02、P03、修正后的 P04、修正后的 P05、修正后的 P06 与修正后的 P07 已取得玩家的实机通过报告，共 **7/22 项通过**；P04、P05 的各自首轮失败保留为历史，P07 未启动的旧提案只作离线修正历史，均不计入通过。其余 **15 项仍为未执行/待确认**：P08–P13 共 6 项正例/对照，R01–R08 共 8 项拒绝，以及 E01 探索性观察 1 项（探索项不设保证性通过门槛，不能计入保证性实机通过）。这些项目的目标、起始、动作和预期须先由用户确认场景与可达性、实际操作与阈值；未取得新的当次启动批准前不启动游戏。P01、P07 的当次玩家通过与日志快照、P02 的玩家手动重启观察及无 helper 快照边界见开头记录；“继续”只授权完成本轮证据归档及后续准备，不构成后续项目的启动批准。

### 1. P01 未配置的支持平台对照（`positive-unconfigured-control`）

- 夹具：[positive-unconfigured-control](../../test/ledge-grab-fixtures/positive-unconfigured-control/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-unconfigured-control`，夹具候选位置 `(-100, 13, 0)`；仅有原平台属性 `x_boundary = outer`，没有 ledge-grab 选择器或调优键。
- 起始：候选场景 `D08Z01S01` 的 S0；实际场景、可达顶面与站位待确认。
- 动作（待确认）：先做 S；再分别做 A-left、A-right，各侧只在对应边操作并回稳后重试；不修改夹具或追加属性。
- 预期可见结果（待实机核实）：这是未配置对照，不是抓边正例。平台按原版及原平台属性出现、可站立/使用，原属性不被剥离；左、右两侧均不应出现抓边、悬挂或攀爬。离线配置结果为 `Disabled`、无计划、无抓边调优诊断；预期该 id 没有抓边警告/错误，不能据此声称已安装任何东西。
- 回传证据：S 与两侧 A 的分侧录屏/截图和实际行为；启动日志中该 id 的全部行（离线预期 0 行；若原平台自己打印普通行也原文回报并分清来源）；与同场景未经夹具基线外观/站立的对照说明（若用户提供了基线）。

### 2. P02 注册但不在支持名单的未修改平台对照（`positive-out-of-support`）

- 夹具：[positive-out-of-support](../../test/ledge-grab-fixtures/positive-out-of-support/D08Z01S01.json)。
- 目标：`platform-droppable-peaks`，id `lg-out-of-support`，夹具候选位置 `(-100, 13, 0)`；没有属性。它是真实已注册类型，但不在抓边 allowlist 中，仍由原 `NoModifier` 路径处理。
- 起始：候选场景 `D08Z01S01` 的 S0；实际场景、可达点与该平台原始单向行为待确认。
- 动作（待确认）：先做 S，并按用户确认的方法验证其原有平台功能；再从左右两侧各做一次 A-left、A-right，观察是否出现任何抓边。
- 预期可见结果（待实机核实）：该对象保持注册时的原始外观、站立/下落/下穿（以实际原版表现为准），不因本功能获得抓边；左右均不应吸附或悬挂。这是“未向不受支持对象写选择器”的对照，**不是**“向不受支持类型请求抓边后被拒绝”的测试；夹具不得改成给该类型附加 ledge-grab 键。离线结果为 `OutOfSupport`，未包装、未进入抓边决定，也无针对该 id 的新诊断。
- 回传证据：原版功能与左右两次触边各自的录屏/截图；该 id 全部日志（离线预期 0 条新增抓边诊断）；若可见原版行为与通常认识不同，只报告实际所见，不把它算作抓边效果。

### 3. P03 默认几何与自动锚点的 left / right / both（`positive-left-right-both-defaults`）

- 夹具：[positive-left-right-both-defaults](../../test/ledge-grab-fixtures/positive-left-right-both-defaults/D08Z01S01.json)。
- 目标：同一类型 `platform-solid-santos` 的三个独立实例：`lg-default-left` `(-100, 13, 0)` 仅 `ledge_grab = left`；`lg-default-right` `(-90, 13, 0)` 仅 `ledge_grab = right`；`lg-default-both` `(-80, 13, 0)` 仅 `ledge_grab = both`。三者都不写 size/offset/anchor。
- 起始：候选场景 `D08Z01S01` 的 S0；三个候选位置的彼此间隔、可达性与是否同屏待确认。
- 动作（待确认）：每个实例分开回稳后先做 S，再做 A-left 与 A-right；对 `lg-default-both` 两侧都要试并可做 C-left/C-right。每侧操作不要与另一侧的触发混淆，必要时逐实例单独执行/截图。
- 预期可见结果（待实机核实）：`lg-default-left` 仅本地左侧出现抓边/悬挂，右侧不抓；`lg-default-right` 仅右侧，左侧不抓；`lg-default-both` 两侧均能分别抓边，彼此独立。离线均为 `Planned`，采用默认 size `(1,1)`、offset `(0,-0.5)` 与自动锚点（附录 A）；默认值是目标配置，不是已经看到的挂点或攀爬高度。
- 回传证据：每个 id 分左右 A（及已挂上时的 C）的录屏/截图，记录实际吸附侧、悬挂相对位置和是否站回顶面；三个 id 各自启动日志（离线预期无抓边拒绝行；若出现安装失败等 Error 原文回报，不能记为实机成功）。

### 4. P04 同类型多实例交换左右并各自调几何（`positive-swapped-sides`）

- 夹具：[positive-swapped-sides](../../test/ledge-grab-fixtures/positive-swapped-sides/D08Z01S01.json)。
- 目标：同一类型 `platform-droppable-brotherhood` 两个实例。`lg-swapped-right-wide` `(-100, 13, 0)`：选择 `right`（物理左端），只显式写右侧 `size_x=4, size_y=2, offset_x=-0.5, offset_y=-1, anchor_x=-3.5`，其 `anchor_y` 自动；`lg-swapped-left-tall` `(-90, 13, 0)`：选择 `left`（物理右端），只写左侧 `size_x=2, size_y=4, offset_x=0.5, offset_y=-2`，两个锚点均自动。首轮使用的旧值及失败现场见开头 P04 实机记录，不将旧值结果混作修正后结果。
- 起始：候选场景 `D08Z01S01` 的 S0；需确认两个平台上的可达站立面与单向平台原版站/落功能。
- 动作（待确认）：分别对两实例先做 S，然后每实例都做 A-left、A-right，不能因选择器写着常见的 right/left 而省掉另一侧。看到悬挂时只对预期启用侧做 C-side，并记录侧、相对挂点及最终顶部。
- 预期可见结果（待实机核实）：虽为同一 type id 且紧邻配置，`lg-swapped-right-wide` 只在 `right` 对应的物理左端抓边、另一侧不抓；其 4×2 抓边框应横跨平台左外缘、顶边从实心顶面向下，不再悬在平台上方。`lg-swapped-left-tall` 只在 `left` 对应的物理右端抓边、另一侧不抓；其 2×4 抓边框应横跨平台右外缘并自顶面向下垂挂，不再全部内移覆盖平台宽度。两个平台定位在屏幕左右，但选择器按原生角色朝向命名，物理侧别按各实例自己的 `right`/`left` 核对，不能按类型串到另一个实例；实际悬挂位置、能否抓上及完成 C 仍要实机观察，不保证“宽版/高版”的全部行为必然通过。
- 回传证据：两 id × 两侧的独立结果和视频；对启用的右/左各报告探测范围、挂起位置、顶部到达相对原平台的可见表现；两 id 全部日志（离线均 `Planned`，无抓边拒绝行；运行安装错误则另报）。开头记录的旧值失败截图不计入修正后夹具的实测证据。

### 5. P05 both 下左右分别混合显式与自动锚点（`positive-per-side-mixed-anchors`）

- 夹具：[positive-per-side-mixed-anchors](../../test/ledge-grab-fixtures/positive-per-side-mixed-anchors/D08Z01S01.json)。
- 目标：`platform-solid-santos`，id `lg-per-side-mixed-anchors`，候选位置 `(-100, 13, 0)`，`ledge_grab = both`。修正后的正例：左侧只调 `size_x=2, offset_x=-0.25, anchor_y=-1`；右侧只调 `size_y=1.2, offset_y=-0.6, anchor_x=-3.25`。首轮旧值及失败记录见开头，不将旧值结果混作修正后结果。
- 起始：候选场景 `D08Z01S01` 的 S0；顶面可达性与异常挂点/高度目标是否适合受控观察待确认。
- 动作（待确认）：先做 S；左右分别做 A-side，左或右抓上后分别做 C-left/C-right；为了分辨每一侧，各侧单独回稳重试并录屏，不用默认镜像动作替代。
- 预期可见结果（待实机核实）：两侧都应作为独立计划尝试安装，但几何不相同。左侧（原生 `Left`，物理右端）计划 size `(2,1)`、offset `(-0.25,-0.5)`、显式固定最终平台局部 `anchor_y=-1` 而 `anchor_x` 自动；右侧（原生 `Right`，物理左端）计划 size `(1,1.2)`、offset `(0,-0.6)`、显式固定最终平台局部 `anchor_x=-3.25` 而 `anchor_y` 自动。目标是实际看到两侧检测框分别位于并跨过物理右、左外缘且顶面齐平，各自能正常抓取/悬挂，并由原生上攀回到平台顶面站稳；观察左/右的探测区、挂点位置和 C 的顶部落点各自跟随其声明，而不是共用或互换一组几何。开头所列候选世界挂点与上攀落点只供核对，仍须以本次实机为准；若修正版仍失败，如实记录，不静默改值或算作通过。
- 回传证据：两侧各自 A/C 视频及实际挂点、顶面位置；该 id 全部启动日志（离线 `Planned`、无抓边拒绝行；若有运行安装 Error 原文回报）；报告是否任一侧完全未安装，以及预期固定轴/自动轴各自观察到了什么。

### 6. P06 只显式 anchor_x，其余自动混合（`positive-anchor-x-only`）

- 夹具：[positive-anchor-x-only](../../test/ledge-grab-fixtures/positive-anchor-x-only/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-anchor-x-only`，候选位置 `(-100, 13, 0)`，`both`；仅另写显式 `left_anchor_x=1.375` 与 `right_anchor_x=-1.625`，size/offset/anchor_y 均默认。启动前离线修正的旧值与几何原因见下一条。
- **启动前离线修正（2026-12-28，尚未实机）。** 初版值 `left_anchor_x=-1.25`、`right_anchor_x=2.5` 是侧根映射完全落实前留下的跨侧坐标。`left` 选择器对应原生 `Left`／物理右端，`right` 选择器对应原生 `Right`／物理左端；`platform-solid-brotherhood-1` 的注册碰撞盒为 `size=(2,1.125)`、`offset=(0,-0.3)`，顶角局部约 `(±1,0.2625)`。旧显式最终 x 会把物理右端触发后的挂点送到世界 x≈`-101.25`（越过物理左端），把物理左端触发后的挂点送到世界 x≈`-97.5`（越过物理右端）；自动 y `-2.09375` 相对侧根，世界 y≈`11.16875`。按 P05 已观测到的约 `0.6875` 向内上攀根运动外推，上攀点会继续落到顶面范围外，和 P05 首轮的夹具坐标失当同类；这不是生产代码 bug，也不 clamp 显式锚点。修正为靠近正确外缘、非默认且非镜像的 playable 显式 x：`left=1.375`（世界 x≈`-98.625`，右外缘外约 `0.375`）、`right=-1.625`（世界 x≈`-101.625`，左外缘外约 `0.625`）；自动 y 与默认 size/offset 不变。旧值 `-1.25`/`2.5` 保留为本段历史，未用于实机启动；离线外推不是玩家证据，修正版仍待当次启动批准与 Real-profile 观察。
- 起始：候选场景 `D08Z01S01` 的 S0；可达点及显式正/负 x 挂点的可观察位置待确认。
- 动作（待确认）：先 S，再左右分别 A，挂上后分别 C；可对同一侧重复一次确认挂点稳定，不把一次软件截图当作阈值。
- 预期可见结果（待实机核实）：两侧各以自己的显式 x 与自动 y 计划：左侧（原生 `Left`、物理右端）显式最终 x `1.375`、右侧（原生 `Right`、物理左端）显式最终 x `-1.625`，两者的自动 y 计划值均为相对各自侧根的 `-2.09375`（附录 A；最终 y 还取决于侧根顶角高度），默认 size/offset 不变。目标是看到两个 x 使用各自声明值（不是默认自动 x，也不是旧版跨侧 `-1.25`/`2.5`），y 仍按自动规则随侧根定位；挂点应在对应外缘附近，抓取、悬挂、上攀后能回到顶面。实际手/身体可见点、根运动与能否站稳仍待玩家实机确认；若仍异常，保留证据再诊断，不把离线外推当实机通过。
- 回传证据：每侧 A/C 截图与挂点、吸附和最终站稳情况；日志（离线 `Planned`、无抓边拒绝行；运行安装问题另报）。

### 7. P07 只显式 anchor_y，并让自动 x 跟各自尺寸改变（`positive-anchor-y-only`）

- 夹具：[positive-anchor-y-only](../../test/ledge-grab-fixtures/positive-anchor-y-only/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-anchor-y-only`，候选位置 `(-100, 13, 0)`，`both`；启动前修正后的左侧 `size_x=1.5, offset_x=0.125, anchor_y=-1.25`；右侧 `size_x=2, offset_x=-0.3125, anchor_y=-2.25`；两侧均未写 anchor_x，size_y/offset_y 默认。旧值与几何原因见下一条。
- **启动前离线修正（2026-12-28，尚未实机）。** 初版左侧 `size_x=2, offset_x=0.5, anchor_y=1.25`；右侧 `size_x=4, offset_x=-0.5, anchor_y=-3`。该项只显式 y，故初版自动 x 分别为相对侧根 `+0.8125`、`-1.125`。`platform-solid-brotherhood-1` 的注册碰撞盒 `size=(2,1.125)`、`offset=(0,-0.3)`，候选根 `(-100,13)` 处实心顶面世界 y=`13.2625`、水平范围 `[-101,-99]`；原生 `Left`（左选择器、物理右端）侧根 `(-99,13.2625)`，原生 `Right`（右选择器、物理左端）侧根 `(-101,13.2625)`。初版左挂点世界 `(-98.1875,14.25)` 比实心顶面还高约 `0.9875`，右挂点世界 `(-102.125,10.0)` 在顶面下 `3.2625`。按 P05 修正版与 P06 经玩家确认的约 `0.6875` 向内上攀根运动外推，左上攀到世界 x≈`-98.875`，越过物理右缘 `-99` 约 `0.125`；右上攀到 x≈`-101.4375`，越过物理左缘 `-101` 约 `0.4375`。两侧都会在顶面外结束，左显式 y 还高于平台顶；这和 P05、P06 首版夹具同类，是测试几何设计失当而非生产代码 bug，不 clamp 显式锚点。修正保留 `both`、只显式 y、自动 x 及默认 size_y/offset_y；水平尺寸/偏移改为非默认、非镜像且仍明显不同的值。离线自审时右侧曾拟为 `size_x=3, offset_x=-0.0625`，其探测框与左侧框在 x 约 `[-99.625,-99.5625]` 重叠约 `0.0625`；原生 `GrabCliffLede.OnTriggerStay2D` 会对碰到的任一符合层与状态条件的抓边 trigger 直接取该 component，并不按接近侧挑选最近者，因此不能假定重叠只落在实心内部就无影响。最终右框改为 `size_x=2, offset_x=-0.3125`，使两 trigger 完全不相交。最终自动 x 计划相对侧根为左 `+0.359375`、右 `-0.625`，世界挂点候选左 `(-98.640625,11.75)`、右 `(-101.625,10.75)`；左显式 y 仍高于默认自动挂点约 `0.58125`，右仍低于默认约 `0.41875`，且两者均非默认值。旧值与未启动的中间提案保留为修正历史，从未用于实机启动；以下候选坐标是离线外推，不是玩家证据，最终修正版仍待当次启动批准与 Real-profile 观察。
- 起始：候选场景 `D08Z01S01` 的 S0；顶面可达、两个不同的显式 y 位置是否可观察待确认。
- 动作（待确认）：先 S；两侧分别 A；挂上时分别 C，并观察探测区左右范围是否随各侧 size_x/offset_x 不同；每侧走两步时保持同站位方法。
- 预期可见结果（待实机核实）：两侧 y 固定为声明的最终平台根局部值 `-1.25` 与 `-2.25`，即世界 y `11.75` 与 `10.75`；x 不由镜像默认值代替，而是分别得到相对各自侧根的自动计划值 `+0.359375` 与 `-0.625`，加侧根世界 x 后挂点候选为 `(-98.640625,11.75)` 与 `(-101.625,10.75)`（附录 A），两挂点分别位于物理右、左外缘外约 `0.359375`、`0.625`。左探测框世界范围候选 x `[-99.625,-98.125]`、右 `[-102.3125,-100.3125]`，两侧 y 均为 `[12.2625,13.2625]`；即左 `1.5×1` 框自实心右缘 `-99` 向外到 `-98.125`（外伸约 `0.875`，内侧与实心区重叠约 `0.625`），右 `2×1` 框自实心左缘 `-101` 向外到 `-102.3125`（外伸约 `1.3125`，内侧与实心区重叠约 `0.6875`），顶边与实心顶面齐平并向下垂挂，尺寸、水平偏移和显式挂深仍明显不同；两框之间留有约 `0.6875` 间隔（左框最小 x `-99.625` 与右框最大 x `-100.3125`），触发区完全不相交。P07 的 trigger 仅横向尺寸/偏移不同，`size_y/offset_y` 与两框顶边仍为默认，故原生上攀 y 仍耦合到 trigger 顶面、候选同为 `13.23125`，不随显式 anchor_y 改变；横向按已确认的约 `0.6875` 内移外推，候选落点为左 `(-99.328125,13.23125)`（顶面内右余量约 `0.328125`）与右 `(-100.9375,13.23125)`（顶面内左余量约 `0.0625`），右侧落点按同一外推量对应 P06 物左候选的同一坐标；端点余量较窄，待实机确认。目标是看到显式 y 保留、自动 x 随有效 size_x/offset_x 改变，且抓住后原生上攀顶部跟随实际 trigger 而非显式 y；探测范围和上攀落点只是待测现象，不预设一定可达或站稳。两个显式 y 位于常规默认挂点的上方/下方，可见性、能否挂上及站稳仍待实机确认。
- 回传证据：左右 A/C 挂点及顶部落点录屏；如执行 D，附用户预定档位与每档结果；日志（离线 `Planned`、无抓边拒绝行；安装问题原文回报）。

### 8. P08 两侧完整显式锚点（`positive-explicit-anchors`）

- 夹具：[positive-explicit-anchors](../../test/ledge-grab-fixtures/positive-explicit-anchors/D08Z01S01.json)。
- 目标：`platform-solid-santos`，id `lg-both-anchors-explicit`，候选位置 `(-100, 13, 0)`，`both`。左侧 `size_x=3, size_y=2, offset_x=1, offset_y=-1.5, anchor_x=-1.25, anchor_y=4.5`；右侧 `size_x=2, size_y=5, offset_x=-1, offset_y=-2, anchor_x=3.25, anchor_y=-6.5`。
- 起始：候选场景 `D08Z01S01` 的 S0；显式挂点位置的可观察性、可达顶面与安全站回路线待确认。
- 动作（待确认）：先 S；分别 A-left、A-right，看到悬挂后分别 C-left、C-right；同一侧保持单一变量，观察实际挂点、探测和顶面，不根据公式预判一定出现。
- 预期可见结果（待实机核实）：左右各按完整声明安装：左几何 `(3,2)`/`(1,-1.5)`/锚点 `(-1.25,4.5)`，右几何 `(2,5)`/`(-1,-2)`/锚点 `(3.25,-6.5)`。目标是两侧的挂点 x、y 都是显式最终本地坐标，不被自动公式覆盖；同时 size/offset 仍独立作用于探测范围和抓到碰撞盒后的上攀顶部。显式点明显偏离默认自动值，尤其显式正值/负值方向可能超出一眼可见区或常规动作；是否实际可挂、挂点和爬上表现只能由本项实机证据回答，失败不改夹具记为通过。
- 回传证据：两侧 A/C 录屏逐帧挂点与最终顶部位置、是否站稳；任何部分安装/失败诊断；日志（离线 `Planned`、无抓边拒绝行；运行安装错误如出现必须原文回报）。

### 9. P09 仅改尺寸、观察自动锚点/探测区/上攀顶部（`positive-size-only`）

- 夹具：[positive-size-only](../../test/ledge-grab-fixtures/positive-size-only/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-size-only`，候选位置 `(-100, 13, 0)`，`both`；只写 `left_size_x=4, left_size_y=2, right_size_x=2, right_size_y=3`，offset 与所有 anchor 均未写。
- 起始：候选场景 `D08Z01S01` 的 S0；平台顶面、周围可供不同距离试抓的空间、逐档复位方法待确认。
- 动作（待确认）：先 S；左右分别做 A，再在用户确认安全位置做 D-left、D-right，记录可触发范围的差异；两侧抓上后分别做 C-left、C-right，逐帧比较顶部相对平台与各自尺寸变化。D 的站位序列与 C 的读数基准必须先确认，不能临时选择有利阈值。
- 预期可见结果（待实机核实）：默认 offset `(0,-0.5)` 保持；左侧计划 size `(4,2)`、相对侧根的自动锚点计划值 `(0.625,-3.6875)`，右侧计划 size `(2,3)`、相对侧根的自动锚点计划值 `(-0.3125,-5.28125)`（最终位置还含各自顶角侧根）。目标现象是：左右探测区随不同宽高分开变化；悬挂位置随自动锚点因尺寸而移动；上攀时碰到的顶部随被抓住的碰撞盒尺寸而变高（左侧 y=2，右侧 y=3），默认自动锚点不应“抵消”该顶部差异。这里只给待核实的设计预期，不给可抓距离/顶部高度通过阈值；实际未变、相反或不可观察都照实回报。
- 回传证据：S；两侧 A、C 及 D 全部档位表与录屏；实际顶部/悬挂位置读数；日志（离线 `Planned`、无抓边拒绝行；安装失败等 Error 原文回报）。

### 10. P10 仅改偏移、观察自动锚点/探测区/上攀顶部（`positive-offset-only`）

- 夹具：[positive-offset-only](../../test/ledge-grab-fixtures/positive-offset-only/D08Z01S01.json)。
- 目标：`platform-solid-santos`，id `lg-offset-only`，候选位置 `(-100, 13, 0)`，`both`；只写 `left_offset_x=0.5, left_offset_y=1.25, right_offset_x=-1, right_offset_y=0.25`，两侧 size 与所有 anchor 均未写。
- 起始：候选场景 `D08Z01S01` 的 S0；可达面、偏移后探测区域是否在实机可观察位置以及 D/C 的站位/读数方法待确认。
- 动作（待确认）：先 S；两侧分别 A；在用户确认的接近路线逐档做 D-left/D-right，记录偏移不同导致的触发位置变化；两侧抓上后分别做 C-left/C-right，比较最终顶部相对原平台的坐标/画面位置。
- 预期可见结果（待实机核实）：两侧保持默认 size `(1,1)`；左侧计划的 offset 为 `(0.5,1.25)`、相对侧根的自动锚点计划值 `(0.65625,-0.34375)`；右侧 offset `(-1,0.25)`、相对侧根的自动锚点计划值 `(-1.15625,-1.34375)`（最终位置还含各自顶角侧根）。目标现象是：仅偏移也独立移动左右探测区；自动锚点随有效偏移变化；攀到顶部的参考坐标随整个被抓碰撞盒偏移而改变，即使 size_y 同为默认 1，也不能把顶部当成固定在默认高度。两侧自动锚点计划值 y 均为负；右侧 `+0.25` 是 `offset_y`，不是自动锚点 y（左侧 `offset_y=1.25` 对应自动计划值 y `-0.34375`，右侧 `offset_y=0.25` 对应自动计划值 y `-1.34375`）。这些自动锚点只是离线计划值，不是最终平台根位置；实际可见性、可抓阈值与上攀可用性待实机；不要为得到期望读数调整偏移或比较基准。
- 回传证据：S；左右 A/C 及 D 各档的完整录屏/表格；吸附、悬挂、顶部相对位置的实际记录；日志（离线 `Planned`、无抓边拒绝行；运行错误原文回报）。

### 11. P11 同时改尺寸与偏移、锚点全自动（`positive-combined-geometry`）

- 夹具：[positive-combined-geometry](../../test/ledge-grab-fixtures/positive-combined-geometry/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-combined-geometry`，候选位置 `(-100, 13, 0)`，`both`。左侧 `size_x=2, size_y=4, offset_x=1, offset_y=-2`；右侧 `size_x=4, size_y=2, offset_x=-3, offset_y=1.5`；不写任何 anchor。
- 起始：候选场景 `D08Z01S01` 的 S0；右侧偏移较远时顶面/探测区是否可达可观察、左右 D 的站位、C 的参考基准均待确认。
- 动作（待确认）：先 S；左右 A；在获批路线做 D-left/D-right 并记录各档触发边界；各启用侧抓上后做 C-left/C-right，分别比较自动锚点位置、吸附区/探测区和最终顶部，观察组合输入是否共同生效。
- 预期可见结果（待实机核实）：左侧 size `(2,4)`、offset `(1,-2)`，右侧 size `(4,2)`、offset `(-3,1.5)`；锚点全自动，相对各自侧根的离线计划值左侧 `(1.3125,-8.375)`、右侧 `(-3.625,-1.6875)`（最终位置还含各自顶角侧根）。目标现象是两侧的宽高与偏移都独立参与探测区、自动锚点和被抓碰撞盒顶部的定位，不能只看到自动锚点计划值变了就忽略探测与上攀观察。右侧 x 偏移 -3 及两侧较低/不同的自动 y 是合理配置输入，不保证在实机显示位置一定可抓、可站回；未出现的现象和安装失败均为需要回报的结果，不能以静态算术补成成功。
- 回传证据：S；左右 A/C 逐帧与 D 各档完整结果；记录实际可见挂点/顶部相对平台落点及是否有 z 或方向偏差；日志（离线 `Planned`、无抓边拒绝行；安装失败 Error 原文回报）。

### 12. P12 无关格式错误行旁边仍计划抓边（`positive-unrelated-malformed-row`）

- 夹具：[positive-unrelated-malformed-row](../../test/ledge-grab-fixtures/positive-unrelated-malformed-row/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-unrelated-malformed-row`，候选位置 `(-100, 13, 0)`；`properties` 同时含 `ledge_grab = left` 与完全无关、无 `=` 的行 `unrelated malformed row`。
- 起始：候选场景 `D08Z01S01` 的 S0；场景可达性、可用原版站立面待确认。
- 动作（待确认）：先 S；做 A-left 并尝试 C-left；再回稳做 A-right 作为阴性侧。不要因启动看到一条错误就跳过抓边观察，也不要删除那条错误行。
- 预期可见结果（待实机核实）：离线的生产决定为 `Planned` 左默认，无关行的共享解析错误不取消抓边。启动应看到该 id 的一条无关共享错误，核心文本为 `properties[1]: element 'unrelated malformed row' has no '=' separator`（离线预期恰好这一条 Error，不是抓边拒绝）；玩家可见左侧仍出现抓边/悬挂，右侧不抓。即“日志有原共享错误”与“左侧抓边可用”应同时成立才是本项目的；若实机左侧不可用或还出现别的拒绝行，原文记录为异常，不能把共享错误当作预期拒绝而记通过。
- 回传证据：该 id 完整启动日志（逐字对照上述一条 Error、报告额外行）；两侧 A 与左 C 的录屏/截图，明确左侧是否安装并可见；S 的原平台站立情况。

### 13. P13 格式正确的未知键只保留原警告（`positive-unknown-key-warning`）

- 夹具：[positive-unknown-key-warning](../../test/ledge-grab-fixtures/positive-unknown-key-warning/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-unknown-key-warning`，候选位置 `(-100, 13, 0)`；`properties` 为 `ledge_grab = left` 与格式正确的未知键 `ledge_grab_typo = 2`。
- 起始：候选场景 `D08Z01S01` 的 S0；可达顶面与操作位待确认。
- 动作（待确认）：先 S；做 A-left、挂上后 C-left；回稳做 A-right。不要为了“消掉警告”改写 typo 或增加真实调优键。
- 预期可见结果（待实机核实）：离线为 `Planned` 左默认几何，未知拼写按原平台绑定规则只警告并忽略，不改变几何也不拒绝整实例。启动应看到该 id 一条原 `UnknownKey` 警告，正文 `Unknown property 'ledge_grab_typo'; it was ignored.`；没有抓边拒绝 Error。玩家可见左侧仍按默认几何抓边/悬挂，右侧不抓；记录实际挂点/顶部只是默认候选观察，不把警告视为安装失败。
- 回传证据：该 id 全部日志原文（离线预期恰好一条 Warning、无 Error）；左右 A 及左 C 的录屏/截图与 S；若运行安装失败产生 Error，与这条无关警告分开回报。

### 14. R01 空值拒绝（`reject-empty-values`）

- 夹具：[reject-empty-values](../../test/ledge-grab-fixtures/reject-empty-values/D08Z01S01.json)。
- 目标（均由 `platform-solid-santos` 承载，三个独立拒绝实例）：`lg-empty-selector` 候选位置 `(-100,13,0)`，仅 `ledge_grab =`（空选择器）；`lg-empty-size` `(-90,13,0)`，`ledge_grab = left` 加空 `ledge_grab_left_size_x =`；`lg-empty-anchor` `(-80,13,0)`，`ledge_grab = both` 加空 `ledge_grab_right_anchor_y =`。
- 起始：候选场景 `D08Z01S01` 的 S0 隔离测试槽；各目标可达顶面与逐个观察顺序待确认，不让三个同类型对象的残影混淆。
- 动作（待确认）：每个实例先做 S，再分别做 A-left、A-right；对 `lg-empty-size`（写了 left）与 `lg-empty-anchor`（写了 both）尤其要试预期“看似启用”的那一侧，验证整实例拒绝而不是只丢坏值后仍装另一侧。
- 预期可见结果（待实机核实）：三者均整体拒绝，原平台仍可站立/使用且两侧均无抓边/悬挂残留，原平台未因空值丢失默认可用状态。离线状态均 `Rejected`、无计划；各 id 预期各一条抓边 Error，而非原平台通用空值 Warning：`EmptySelector`（核心 `the ledge-grab selector 'ledge_grab' has an empty value`）；`EmptyGeometryValue`（`the ledge-grab geometry key 'ledge_grab_left_size_x' has an empty value`）；`EmptyAnchorValue`（`the ledge-grab anchor key 'ledge_grab_right_anchor_y' has an empty value`）。
- 回传证据：三 id S 与左右 A 的各自录屏/截图（明确原平台依旧站得住且无抓边）；每 id 过滤原始日志逐字文本及总 Error 数（离线预期各 1、Warning 0）；任何部分侧被装上即为失败证据，不改记为通过。

### 15. R02 畸形数值拒绝（`reject-malformed-numbers`）

- 夹具：[reject-malformed-numbers](../../test/ledge-grab-fixtures/reject-malformed-numbers/D08Z01S01.json)。
- 目标（均由 `platform-solid-brotherhood-1` 承载）：`lg-number-text` `(-100,13,0)`，选择 `left`、`ledge_grab_left_size_x = not-a-number`；`lg-number-zero-size` `(-92,13,0)`，选择 `right`、`ledge_grab_right_size_y = 0`；`lg-number-offset-nan` `(-84,13,0)`，选择 `left`、`ledge_grab_left_offset_y = NaN`；`lg-number-anchor-infinity` `(-76,13,0)`，选择 `right`、`ledge_grab_right_anchor_x = Infinity`。
- 起始：候选场景 `D08Z01S01` 的 S0；四个候选位置的顶面、可达性及安全逐目标观察路线待确认。
- 动作（待确认）：每个 id 先 S；各做 A-left 与 A-right。对写了有效 `left`/`right` 的三个实例仍要观察另一侧，尤其确认没有“只忽略坏数字、仍装其余有效侧”。
- 预期可见结果（待实机核实）：四个实例全部整体拒绝，原实心平台保持原版可站立/可用，左右两侧均没有抓边/悬挂。离线为四条 `Rejected`、无计划；各 id 预期一条抓边 Error：`InvalidGeometryValue` 分别指出 `has invalid value 'not-a-number'; it must be a finite number greater than zero`、`has invalid value '0'; it must be a finite number greater than zero`、`has invalid value 'NaN'; it must be a finite number`（offset NaN 非有限）；以及 `InvalidAnchorValue` 指出 `has invalid value 'Infinity'; it must be a finite number`。不把拒绝或 Error 本身当失败，验收的是拒绝后无抓边残留且原平台不受损。
- 回传证据：四个 id 各自 S/左右 A 的录屏/截图与原平台可用情况；各 id 日志原文与计数（离线预期各一条 Error、无抓边安装）；报告是否有异常堆栈、场景中止或只装一侧。

### 16. R03 无效枚举选择器拒绝（`reject-invalid-enums`）

- 夹具：[reject-invalid-enums](../../test/ledge-grab-fixtures/reject-invalid-enums/D08Z01S01.json)。
- 目标：两个 `platform-solid-santos` 实例 `lg-enum-off` `(-100,13,0)`，`ledge_grab = off`；`lg-enum-none` `(-90,13,0)`，`ledge_grab = none`。
- 起始：候选场景 `D08Z01S01` 的 S0；两个目标的可达顶面与逐项站位待确认。
- 动作（待确认）：每个 id 先 S，再做 A-left 与 A-right。不要将 `off`/`none` 预当合法的禁用开关而省略错误观察。
- 预期可见结果（待实机核实）：两者都是不支持的选择器值而整体拒绝，不是静默关闭或忽略：原平台仍配置/可站立使用，两侧均无抓边残留。离线均 `Rejected`、无计划，各 id 预期一条 `UnsupportedSelector` Error，含对应 `unsupported value 'off'` / `unsupported value 'none'` 及 `supported values are 'left', 'right' and 'both'`；无解析 Warning。
- 回传证据：每 id 的 S 与左右 A 录屏/截图；各自原始 Error 全文、无 Warning 的核对；若任一值没报错、只装部分侧或损坏原平台，保留现场并回报。

### 17. R04 重复键拒绝（`reject-duplicate-keys`）

- 夹具：[reject-duplicate-keys](../../test/ledge-grab-fixtures/reject-duplicate-keys/D08Z01S01.json)。
- 目标（`platform-solid-brotherhood-1`）：`lg-duplicate-selector` `(-100,13,0)`，先 `ledge_grab = left` 后 `ledge_grab = right`；`lg-duplicate-geometry` `(-92,13,0)`，`ledge_grab = left`、`ledge_grab_left_size_x = 2` 后又 `ledge_grab_left_size_x = 3`；`lg-duplicate-anchor-case` `(-84,13,0)`，`ledge_grab = right`、`ledge_grab_right_anchor_y = -2` 后又有大写拼写 `LEDGE_GRAB_RIGHT_ANCHOR_Y = -3`。
- 起始：候选场景 `D08Z01S01` 的 S0；三者顶面可达与逐 id 观察位置待确认。
- 动作（待确认）：每个 id 先 S，再分别 A-left、A-right；对重复选择器的最后 `right`、几何最后值 3、大小写锚点最后值 -3 所指向的侧也照常尝试，确认错误不会退化为“后者覆盖仍安装”。
- 预期可见结果（待实机核实）：三个实例均整体拒绝，原平台可站立/使用，左右无抓边残留；最后一个看似有效的值不能留下安装计划。离线均 `Rejected`、无计划，各 id 预期一条抓边 Error：`DuplicateSelector`（`selector 'ledge_grab' was declared more than once`，带后一行 `ledge_grab = right`）；`DuplicateGeometryKey`（`geometry key 'ledge_grab_left_size_x' was declared more than once`，后值 3）；`DuplicateAnchorKey`（`anchor key 'LEDGE_GRAB_RIGHT_ANCHOR_Y' was declared more than once`，保留声明拼写并识别大小写不敏感重复）。
- 回传证据：三 id 各自 S 与左右 A 视频/截图；日志原文、幂等一条 Error 计数；原平台无外观/站立回归；将任何最后值被误安装的侧列为失败证据。

### 18. R05 保留 ledge_grab 命名空间缺 `=` 行拒绝（`reject-reserved-missing-separator`）

- 夹具：[reject-reserved-missing-separator](../../test/ledge-grab-fixtures/reject-reserved-missing-separator/D08Z01S01.json)。
- 目标：两个 `platform-solid-santos` 实例。`lg-reserved-geometry-missing-equals` `(-100,13,0)`：`ledge_grab = left` 旁有格式错误原文 `ledge_grab_left_size_x 2`（没有 `=`）；`lg-reserved-anchor-missing-equals` `(-90,13,0)`：`ledge_grab = right` 旁有 `ledge_grab_right_anchor_x -2`（没有 `=`）。
- 起始：候选场景 `D08Z01S01` 的 S0；两目标顶面可达与原版功能待确认。
- 动作（待确认）：每 id 先 S，再分别做 A-left 与 A-right；对有效选择器指向的 left/right 侧重点试着抓边，确认保留命名空间的坏行不会被当普通未知行后照常安装。
- 预期可见结果（待实机核实）：两个实例均整体拒绝，原平台保留可站立/可用，左右无抓边/悬挂残留。离线均 `Rejected`、无计划；各 id 预期恰好一条抓边 `MalformedGrabRow` Error（由抓边消费者认领，不应另报一条通用解析 Error），分别含 `starts with the ledge-grab key 'ledge_grab_left_size_x' but has no '=' separator` 与 `starts with the ledge-grab key 'ledge_grab_right_anchor_x' but has no '=' separator`。
- 回传证据：每 id 的 S 与左右 A 视频/截图；日志完整原文并数清错误条数（离线各一条抓边 Error、无重复通用诊断）；记录原平台是否原样可用及是否出现堆栈/部分安装。

### 19. R06 调优键指向未选择侧拒绝（`reject-tuning-unselected-side`）

- 夹具：[reject-tuning-unselected-side](../../test/ledge-grab-fixtures/reject-tuning-unselected-side/D08Z01S01.json)。
- 目标（`platform-solid-brotherhood-1`）：`lg-tuning-other-side-both-kinds` `(-100,13,0)`，选择 `right`，却写 `left_size_x = 2` 与 `left_anchor_y = 4`；`lg-tuning-other-side-offset` `(-90,13,0)`，选择 `left`，却写 `right_offset_y = 1.5`。
- 起始：候选场景 `D08Z01S01` 的 S0；两个实例的顶面可达、逐侧试抓点待确认。
- 动作（待确认）：每 id 先 S，再分别 A-left、A-right。务必试声明选择器所选的 `right`（第一实例）与 `left`（第二实例），并试被调优但未选的相反侧；观察两侧都不存在抓边。
- 预期可见结果（待实机核实）：跨侧调优是整体拒绝，不是“安装已选侧并忽略另一侧调优键”。原平台仍可站立/使用，左右均无抓边残留。离线均 `Rejected`、无计划；第一实例预期两条 Error，依次为 `GeometryForUnselectedSide` 对 `ledge_grab_left_size_x`（`targets a side that the selector does not enable`）及 `AnchorForUnselectedSide` 对 `ledge_grab_left_anchor_y`；第二实例预期一条 `GeometryForUnselectedSide` 对 `ledge_grab_right_offset_y`（offset 属几何调优，同理指向未启用侧）。
- 回传证据：两 id 的 S/左右 A 视频截图，特别注明已选侧也未装；日志逐行原文与条数（离线 2 条与 1 条 Error）；原平台可用性。

### 20. R07 没有任何 selector 的调优键拒绝，并保留原平台属性（`reject-tuning-without-selector`）

- 夹具：[reject-tuning-without-selector](../../test/ledge-grab-fixtures/reject-tuning-without-selector/D08Z01S01.json)。
- 目标（`platform-solid-santos`）：`lg-geometry-without-selector` `(-100,13,0)`，无 selector，只有 `left_size_x = 2` 和原平台键 `object_method = single`；`lg-anchor-without-selector` `(-90,13,0)`，无 selector，含原平台键 `object_method = single, x_boundary = outer` 与抓边调优 `right_anchor_x = -1.5`。
- 起始：候选场景 `D08Z01S01` 的 S0；两目标可达顶面、单平台原版表现待确认。
- 动作（待确认）：每 id 先 S；做 A-left、A-right，不能因为没写 `ledge_grab` 就把它们当作与 P01 相同的未配置对照而跳过验证。
- 预期可见结果（待实机核实）：虽无 selector，只要提供了抓边调优键就拒绝整个实例，不安装任何侧；原平台配置仍应用，`object_method = single` 与第二实例的 `x_boundary = outer` 不被剥离或改写，平台可站立/使用，无抓边残留。离线均 `Rejected`、无计划，`PlatformProperties` 保留这些原平台键，绑定到原平台属性；第一 id 预期一条 `GeometryWithoutSelector` Error，说明 `ledge_grab_left_size_x` 是在没有 `ledge_grab` 选择器时提供；第二 id 预期一条 `AnchorWithoutSelector` Error，说明 `ledge_grab_right_anchor_x` 是在没有选择器时提供。它们不是未知键 Warning，也不是静默禁用。
- 回传证据：两 id 的 S/左右 A 录屏；启动日志原文及 Error/Warning 数（离线各一条抓边 Error、无未知键 Warning）；可观察的原平台行为说明；若第二实例 x 边界在 single 下没有直接可见变化，不臆造可见差异，离线保留绑定证据只证明保留配置，原平台可靠站立仍由实机观察。

### 21. R08 抓边与 effective Fill 冲突：拒绝抓边、保留原 Fill（`reject-grab-with-fill`）

- 夹具：[reject-grab-with-fill](../../test/ledge-grab-fixtures/reject-grab-with-fill/D08Z01S01.json)。
- 目标：`platform-solid-brotherhood-1`，id `lg-grab-with-fill`，候选位置 `(-100, 13, 0)`；`ledge_grab = both`，原平台属性 `object_method = fill, x_boundary = inner, x_adjust = left, left = -63, right = -57`。不添加 `y_boundary`，不给抓边添加任何 geometry 调优。
- 起始：候选场景 `D08Z01S01` 的 S0；起点、镜头能否看清生成段、周围地形是否遮挡以及安全逐段站立路线待确认。记录真实原版基线中该 id 是否存在（Fill 通常会替换原对象）。
- 动作（待确认）：先完成加载并观察该 id 的原 Fill 结果；按用户确认路线逐段做 S，确认连续段可站立/通过。对生成结果的**最左外侧边、最右外侧边**分别做 A-left、A-right；若中间有可接近的段间边，也记录那里是否出现抓边。尝试抓边不得改变 Fill 段数量或位置。若原版 Fill 没生成可站段，先如实记录，再将抓边可见结论标“无法观察”，不改成对空地的成功。
- 预期可见结果（待实机核实）：抓边整体拒绝，但原平台 `ColliderModifer` 的 Fill 配置完整保留并先应用；预期不是留存 `(-100,13,0)` 的单个原版平台，而是原 Fill 行为替换为从 x=-63 向 -57 的实心地板段（源码/离线静态预期：默认段宽 2、Inner 表示 floor(6/2)=3 段；仅用于核对所见，绝不是已实机或运行安装证明）。至少能观察这些连续段供站立/通过，整条 Fill 结果任何侧都不得有抓边/悬挂/攀爬残留；原 Fill 的可见段数/范围才是“原平台可用”的判定，不以原对象是否被销毁判失败。离线状态 `Rejected`、无计划；预期一条 `UnsupportedFillCombination` Error（索引 1、键 `object_method`、原文 `object_method = fill`），核心 `ledge-grab cannot be combined with the effective platform configuration object_method=fill; conflicting Fill configuration 'object_method = fill' was kept, and no ledge grab was installed.`，并保留全部 Fill 原属性。
- 回传证据：加载后与抓边尝试前后的 Fill 全景录屏/截图，实际段数及相对位置（静态预期 3 段在 x≈-62、-60、-58，若实际段数/位置不同原样回报，不按算式改夹具或记通过）；每段可站立/通过的实际观察；两端及可接近段间 A 均无抓边的分侧记录；该 id 日志原文（离线一条抓边拒绝 Error，不应出现通用 Fill 边界错误，也不应见抓边已安装）；若运行安装/原 Fill 异常打印独立 Error，与拒绝诊断分开。

### 22. E01 移动、旋转、非等比缩放的探索性输入（`exploratory-transformed-platforms`）

- 夹具：[exploratory-transformed-platforms](../../test/ledge-grab-fixtures/exploratory-transformed-platforms/D08Z01S01.json)。
- 目标与起始（均候选场景 `D08Z01S01` 的 S0；变换后的可达点、朝向解释、相机/录屏能见度、观察时点待确认）：`platform-moveable-duskMountains`，id `lg-exploratory-moving`，位置 `(-100,16,0)`，`ledge_grab = both`，由移动平台原路径移动；`platform-solid-brotherhood-1`，id `lg-exploratory-rotated`，位置 `(-90,16,0)`、`rotation = (0,0,15)`，`ledge_grab = right`；`platform-solid-santos`，id `lg-exploratory-nonuniform-scale`，位置 `(-80,16,0)`、`scale = (2,1,1)`，`ledge_grab = both`。
- 动作（待确认，探索而非保证性流程）：各实例先 S；移动项记录平台运动阶段/周期，在用户确认的观察相位尝试分别 A-left、A-right（挂上时仅记录实际 C，不保证完成）；旋转项确认屏幕哪侧对应平台本地 right、left，在平台本地 right 尝试 A-right、在另一侧尝试是否不抓（由用户确认如何控制朝向）；非等比缩放项确认画面左右与本地侧对应，分别试两侧并记录吸附/悬挂相对位置。每项保持变换原值，可重复几次以区分移动相位或镜头误差，次数与相位由用户指定。
- 预期可见结果（仅探索）：离线这三件都进入支持名单并被计划（移动/缩放项 `both`、旋转项 `right`，均默认几何，见附录 A），这只是配置输入有效。运行时对移动平台、旋转根节点或非等比缩放组合**没有保证**，不预设一定抓上、挂点/顶部符合默认公式、在哪个相位出现或消失，及是否随平台运动；结果可以是可抓、部分可抓、偏移/抖动/穿过、或不出现，全部只作研究记录，不计为通过/失败门槛，也不得外推为普通未变换正例已通过。原版行为是否受安装影响也如实记录；若出现运行安装失败或异常日志请保留并回报供分析。
- 回传证据：每件至少 S、两侧触边及所有实际吸附/悬挂/掉落尝试的带时码录屏；移动项标出运动相位与相对平台位置的可见变化，旋转/缩放项标出根变换与实际本地侧对应；各 id 原始日志含任何 Error/异常/堆栈；明确写“探索性观察，不要求达到某种成功结果”，不得把本项写入保证性实机通过声明。

## 附录 A：离线生产计划基线（配置结果，不是实机证据）

下表由自动测试读取真实夹具、调用生产决定逻辑后断言；仅说明输入被解析/保留/计划成什么，供执行者理解目标和核对异常。**它不证明 Unity 安装器、原生 `CliffLede` 触发、角色动作、碰撞查询或任何玩家可见结果。** 有抓边计划的正例及探索项离线状态均为 `Planned`（P01 未配置对照为 `Disabled`、无计划；P02 不受支持对照为 `OutOfSupport`、无抓边计划）；R01–R08 全部对象为 `Rejected`、无计划。每侧值为 `size (x,y)`、`offset (x,y)`、计划 `anchor (x,y)`。**计划 anchor 的显式轴是最终平台根局部坐标；省略的自动轴则是相对该侧边角根的局部值，不能直接当作最终位置，也不是 `anchor_y=...` 的实机高度承诺。** 自动值需加上安装器从已配置实心碰撞实际水平极值顶点换算的侧原点，显式轴不减两次；混合轴按轴分别处理。未出现的侧必须不在计划内，测试已检查左右顺序、默认填充与显式覆盖。

对宽 6、顶面 `y=0.5125` 的普通非旋转平台，左侧（原生 `Left`）根为 `(3,0.5125)`，右侧（原生 `Right`）根为 `(-3,0.5125)`。因此默认自动 left 的计划值 `(0.15625,-2.09375)` 最终落在平台根局部 `(3.15625,-1.58125)`，默认自动 right 的 `(-0.15625,-2.09375)` 最终为 `(-3.15625,-1.58125)`；默认检测框中心等于侧根加 `(0,-0.5)`，分别在 `(3,0.0125)` 与 `(-3,0.0125)`，即相对实心顶面向下偏半个单位，不再位于平台水平中心。上表若同时含显式轴与自动轴，计划行保留两轴原值：例如显式 x 已是最终 x，而同行的自动 y 仍需加侧根 y 原点。若把该自动 y 公式套到本段宽 6 白盒左根，最终 y 为 `0.5125-2.09375=-1.58125`；P06/P07 使用各自实际平台，P07 的自动 x 需分别加左、右根 x。离线测试另以 -28°／-60° 的倾斜盒实际顶点检查极值选择，不走 Unity 原生变换；其他平台的实际实心顶点、缩放、单向/旋转子碰撞和侧根坐标仍由运行时碰撞体决定。本段只是普通 6 宽白盒的几何校样，不是实机观测，也不保证旋转、移动或非等比缩放探索项的抓边效果或最终坐标。

| 对象 id | 左计划（size / offset / anchor） | 右计划（size / offset / anchor） |
| --- | --- | --- |
| `lg-default-left` | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | 不启用 |
| `lg-default-right` | 不启用 | `(1,1) / (0,-0.5) / (-0.15625,-2.09375)` |
| `lg-default-both` | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | `(1,1) / (0,-0.5) / (-0.15625,-2.09375)` |
| `lg-swapped-right-wide` | 不启用 | `(4,2) / (-0.5,-1) / (-3.5,-4.1875)` |
| `lg-swapped-left-tall` | `(2,4) / (0.5,-2) / (0.8125,-8.375)` | 不启用 |
| `lg-per-side-mixed-anchors` | `(2,1) / (-0.25,-0.5) / (0.0625,-1)` | `(1,1.2) / (0,-0.6) / (-3.25,-2.5125)` |
| `lg-anchor-x-only` | `(1,1) / (0,-0.5) / (1.375,-2.09375)` | `(1,1) / (0,-0.5) / (-1.625,-2.09375)` |
| `lg-anchor-y-only` | `(1.5,1) / (0.125,-0.5) / (0.359375,-1.25)` | `(2,1) / (-0.3125,-0.5) / (-0.625,-2.25)` |
| `lg-both-anchors-explicit` | `(3,2) / (1,-1.5) / (-1.25,4.5)` | `(2,5) / (-1,-2) / (3.25,-6.5)` |
| `lg-size-only` | `(4,2) / (0,-0.5) / (0.625,-3.6875)` | `(2,3) / (0,-0.5) / (-0.3125,-5.28125)` |
| `lg-offset-only` | `(1,1) / (0.5,1.25) / (0.65625,-0.34375)` | `(1,1) / (-1,0.25) / (-1.15625,-1.34375)` |
| `lg-combined-geometry` | `(2,4) / (1,-2) / (1.3125,-8.375)` | `(4,2) / (-3,1.5) / (-3.625,-1.6875)` |
| `lg-unrelated-malformed-row` | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | 不启用 |
| `lg-unknown-key-warning` | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | 不启用 |
| `lg-exploratory-moving`（仅探索） | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | `(1,1) / (0,-0.5) / (-0.15625,-2.09375)` |
| `lg-exploratory-rotated`（仅探索） | 不启用 | `(1,1) / (0,-0.5) / (-0.15625,-2.09375)` |
| `lg-exploratory-nonuniform-scale`（仅探索） | `(1,1) / (0,-0.5) / (0.15625,-2.09375)` | `(1,1) / (0,-0.5) / (-0.15625,-2.09375)` |

P01 离线 `Disabled`，无计划/侧；P02 离线 `OutOfSupport`，无抓边计划；R01–R08 全部对象离线 `Rejected`、无计划/侧。R08 原平台 `FillableProperties` 的 `Method=Fill, XBoundary=Inner, XAdjust=Left, Left=-63, Right=-57` 在决定后保留；R07 的 `object_method=single` 与相应 `x_boundary=outer` 也在 `PlatformProperties` 中保留。离线测试只断言这些数据与替身调用顺序，不测试真实平台碰撞体生成/原生攀爬。公式、完整诊断文本/索引/严重性、共享警告归属和发布排除由自动矩阵核对；现场若与预期不同，记录实际而不是修改本页掩饰。
