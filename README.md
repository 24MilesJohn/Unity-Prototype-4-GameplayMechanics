# Prototype 4 · 小球擂台与足球挑战

Unity Learn · Junior Programmer / Create with Code 第四单元练习。两个场景都用刚体控制小球，分别练习了视角移动、碰撞击退和限时强化。

## 运行

1. 下载并解压仓库，或使用 Git 克隆项目。
2. 在 Unity Hub 中添加仓库根目录，用 Unity **6000.6.9f1** 打开，等待依赖和资源导入完成。
3. 在 Project 窗口中双击下方任一场景，点击 **Play**，再点击 Game 窗口接收键盘输入。

| 场景 | 操作 | 目标 |
| --- | --- | --- |
| [小球擂台](Assets/Scenes/Prototype%204.unity) | WASD 根据视角移动，Q / E 旋转视角 | 把对手撞出擂台。拾取强化道具后，接下来 7 秒内碰撞可获得额外击退力。 |
| [足球挑战](Assets/Challenge%204/Challenge%204.unity) | W / S 前进或后退，A / D 转动视角，空格冲刺 | 守住己方球门，把来球撞进对方球门。每次冲刺都会在球后方释放烟雾。 |

## 代码导读

- [擂台移动](Assets/Scripts/PlayerController.cs) 将前后和左右输入分别映射到镜头控制点的前方和右方，让移动方向随视角变化。
- [足球冲刺](Assets/Challenge%204/Scripts/PlayerControllerX.cs) 在开局时创建烟雾发射器，按下空格时沿镜头控制点的前方增加速度，并复用发射器生成烟雾。
- [足球波次](Assets/Challenge%204/Scripts/SpawnManagerX.cs) 统计场上剩余的敌方球，清空后开始下一波并重置玩家位置。

课程基础场景和美术资源来自 [Unity Learn · Gameplay Mechanics](https://learn.unity.com/pathway/junior-programmer/unit/gameplay-mechanics)。

## 打包与资源

- 当前构建场景列表仍指向旧的 `SampleScene`。如需打包，请在 **File → Build Profiles → Scene List** 中移除失效条目，添加要打包的场景并勾选。
- 课程中的 Synty Studios 素材仅供非商业使用，详见[原始素材声明](Assets/Course%20Library/_Source_Files/_LICENSE.txt)。
