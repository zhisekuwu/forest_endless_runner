# Forest Endless Runner（森林无尽跑酷）

一个基于团结引擎（Tuanjie）的 3D 无尽跑酷小游戏。角色自动向前奔跑，玩家左右换道、跳过障碍，沿途收集金币；森林路段会无限拼接，撞到树木或岩石后返回主菜单。

## 环境要求

- 引擎：团结引擎 2022.3.62t16（工程内同时记录了 Tuanjie 1.10.4），场景使用旧版 `.scene` 序列化格式。
- 用引擎打开本仓库根目录（包含 `Assets/`、`Packages/`、`ProjectSettings/` 的那一层）即可，具体版本以 `ProjectSettings/ProjectVersion.txt` 为准。
- 依赖包见 `Packages/manifest.json`：UGUI、Input System、TextMeshPro、Cinemachine、Timeline 等。

## 操作方式

| 操作 | 按键 | 说明 |
| --- | --- | --- |
| 前进 | 自动 | 沿世界 +Z 方向以 50 单位/秒匀速移动 |
| 左右换道 | `A` / `←`，`D` / `→` | 水平速度 30，活动范围 x ∈ [-32, 21] |
| 跳跃 | `空格` | 约 1.2 秒完成一次跳跃，理论高度约 15 单位 |

跳跃由协程驱动的位移模拟实现，没有重力、地面检测或 CharacterController；跳跃期间角色仍继续前进。

## 游戏流程

```text
MainMenu (Build Index 0)
  → 点击「！！点击开始！！」播放 1.5 秒镜头动画
  → 点击「开始游戏」淡出
StageSelect (Build Index 2)
  → 森林舞台模型自转，2 秒后自动进入关卡
Runner (Build Index 1)
  → 无尽跑酷：收集金币、闪避障碍
  → 撞到障碍：摔倒动画 + 镜头抖动 + 黑屏
  → 返回 MainMenu
```

注意 Build Settings 的场景顺序是 `0 MainMenu / 1 Runner / 2 StageSelect`，脚本按索引加载；舞台选择页的「游玩」按钮未绑定点击事件，进入关卡依靠计时器自动跳转。

## 功能说明

- **无尽路段**：`SegmentGenerator` 每 3 秒随机复制一段森林路段到前方 270 单位处。每段模板包含路面、树木、花草、岩石障碍与 16 枚金币，另有独立的起始路段保证开局连续。
- **金币收集**：碰到金币即播放音效、计数加一并隐藏金币。HUD 显示金币数与里程数，两条进度条分别以 30 枚金币、100 点里程为满值。
- **障碍与死亡**：树木和岩石上挂有隐形触发盒，碰撞后播放摔倒动画、镜头抖动与黑屏，约 6 秒后重载主菜单。
- **动画与镜头**：角色动画通过 `Animator.Play("Running 1" / "Jump" / "Stumble Backwards")` 直接切换（无 Animator 参数与 Transition）；Runner 相机是角色的子物体，主菜单与碰撞镜头使用独立的动画片段；淡入淡出由 UI Image 的 alpha 动画实现。
- **音频**：全部使用场景中摆放的 `AudioSource`，包含主菜单/关卡 BGM、金币、碰撞与按钮音效，没有独立的音频管理器。

## 主要目录

| 路径 | 内容 |
| --- | --- |
| `Assets/Scenes/` | `MainMenu.scene`、`StageSelect.scene`、`Runner.scene` 及起始路段预制体 |
| `Assets/Scripts/` | 全部游戏逻辑脚本（8 个 C# 文件） |
| `Assets/Animation/` | 相机与 UI 动画片段、Animator Controller |
| `Assets/Models/Taylor/` | 角色模型、跑步/跳跃动画与控制器 |
| `Assets/free-low-poly-forest/` | 森林低模资源包（树木、花草、岩石等） |
| `Assets/Materials/`、`Assets/Textures/` | 金币材质与 UI 图标 |
| `Assets/Audios/` | BGM 与音效 |
| `Assets/TextMesh Pro/` | TMP 插件与示例（UI 实际使用旧版 `UnityEngine.UI.Text`） |

## 脚本职责

| 脚本 | 挂载位置 | 职责 |
| --- | --- | --- |
| `PlayerMovement.cs` | Runner / Taylor | 自动前进、左右移动、跳跃位移、里程计数 |
| `SegmentGenerator.cs` | Runner / LevelControls | 每 3 秒随机生成下一段森林路段 |
| `MasterInfo.cs` | Runner / LevelControls | 金币与里程计数、HUD 文本、两条进度条 |
| `CollectCoin.cs` | 每段金币 | 触发收集、音效、计数并隐藏金币 |
| `CollectibleRotate.cs` | 金币与舞台模型 | 持续自转 |
| `CollisionDetect.cs` | 35 个障碍触发体 | 碰撞死亡流程：停移、摔倒、镜头抖动、黑屏、重载 |
| `MainMenuControl.cs` | MainMenu / MainMenuControls | 菜单镜头动画、UI 状态、淡出与场景加载 |
| `LoadToStage.cs` | StageSelect / StageSelectControls | 2 秒后加载 Runner |

## 已知问题

1. 路段只生成、不回收，长时间游玩时场景对象数会持续增长。
2. 35 个碰撞触发体中有 5 处音效/相机/黑屏引用为空，碰到这些障碍时死亡流程会中断。
3. 每枚金币挂了两个 `CollectibleRotate` 组件，实际转速是配置值的两倍。
4. 舞台选择页的「游玩」按钮没有 OnClick 绑定，靠计时器自动进入关卡。
5. 宝石模型与音效、宝石图标、部分 Animator Controller、TMP 示例场景等资源尚未接入玩法。
6. 项目同时启用新旧输入系统（`activeInputHandler: 2`），当前代码使用旧版 `Input` API。
7. HUD 使用 `UnityEngine.UI.Text`，中文字体依赖系统字体回退。

> 本仓库只保存游戏工程文件；编辑器侧工具缓存与会话记录未纳入版本管理。
