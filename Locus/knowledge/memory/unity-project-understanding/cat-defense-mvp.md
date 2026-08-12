---
id: kd_53c5dad0-2c2a-4a6b-8d46-c33290387dd9
type: memory
path: unity-project-understanding/cat-defense-mvp.md
title: cat-defense-mvp
inheritInjectMode: true
summaryEnabled: true
commandEnabled: false
readOnly: false
inheritAiConfig: true
createdAt: 1785383655066
updatedAt: 1785385070733
---

# cat-defense-mvp

## Summary
猫咪横版塔防首个可玩版本的场景、脚本与素材结构缓存。

<!-- locus:body:start -->
- 主关卡场景：`Assets/Scenes/SampleScene.unity`，使用 Area1 背景，正交相机，横屏布局。
- 玩法脚本位于 `Assets/CatDefense/Scripts/`：CatDefenseGame 负责金币、5 波敌人、城墙生命、胜负和 UI；CatTowerSlot 负责点击部署/升级；CatTower 自动索敌；CatEnemy 移动/受伤；CatProjectile 使用对象池。
- 当前配置：3 条路线、每路 2 个部署位；3 种猫咪（C1/C5/C11）；3 种普通敌人（Enemy Reg 1/2/3）；初始金币 450；城墙生命 100。
- UI 使用素材包 `Png/Ui` 中的 CoinBar、WaveBar、YellowBox、SettingBtn、WinPopUp、LosePopUp 等。
- 相关角色、敌人、Area、Bullets 与 UI PNG 已导入为 Sprite（PPU 100，关闭 Mipmap）。敌人场景引用压缩为每类 18 张行走帧和 15 张死亡帧。
- 性能优化：启动时预热 48 个敌人和 24 发子弹；敌人和子弹都循环复用；猫咪射击及敌人死亡动画改为无协程状态更新；增量 GC 时间片限制为 1 ms。
- 自动验证：可部署 6 座炮塔，子弹池和击杀金币正常；暂停/继续正常；加速完整 5 波可进入胜利面板。
<!-- locus:body:end -->
