# 星月之旅（Luna）

![星月之旅战斗截图](docs/images/luna-preview.png)

Unity 2D 冒险练习，包含地图探索、NPC 对话、道具收集和战斗。

技术点

- Rigidbody2D 移动配合 Animator 朝向与动作控制，触发区域处理攀爬及跳跃。
- 敌人定时巡逻与方向切换，碰撞后进入战斗。
- 协程组织攻击、技能和恢复流程，DOTween 驱动位移、淡入淡出等战斗表现。
- GameManager 维护生命、魔法、任务计数与探索／战斗状态，界面同步显示角色数值。
- 分段 NPC 对话与触发式药水、蜡烛收集，结合音效和粒子反馈。

使用 Unity 2022.3.17f1c1，保留 DOTween、Cinemachine 和原工程的 HDRP 依赖。打开 `Assets/OutdoorsScene.unity` 运行。

现成 Windows 版本见 [Releases](https://github.com/axppk/unity-luna/releases)。第三方素材和依赖沿用各自原有许可。