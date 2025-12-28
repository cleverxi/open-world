# open-world

一个使用 Unity 制作的开放世界游戏原型仓库（持续更新中）。当前版本暂时只有“新手村 + 角色选择 + 安全区 + 小怪刷新”，美术与建模后续逐步替换。

## 环境要求

- Unity：2022.3.62f3c1（LTS）
- 平台：Windows（其他平台未验证）

## 快速开始

1. 使用 Unity Hub 打开本仓库根目录。
2. 进入 Play。
3. 选择初始种族：兽 / 人 / 天使 / 恶魔。

## 操作

- 移动：WASD
- 跳跃：Space
- 视角：鼠标移动（第三人称跟随）

## 当前内容

- 新手村占位环境（地面/道路/房屋/树）
- 出生点安全区（中心区域）
- 安全区外随机刷新小怪（哥布林，占位球体）

## 美术资源替换（Prefab 覆盖规则）

项目支持“有就用 Prefab、没有就用占位球体/程序生成环境”的自动回退机制。你只需要把对应 Prefab 放到 `Assets/Resources/` 下的指定路径。

### 玩家角色 Prefab

放置路径（任选其一或全部）：

- `Assets/Resources/Prefabs/Players/beast.prefab`
- `Assets/Resources/Prefabs/Players/human.prefab`
- `Assets/Resources/Prefabs/Players/angel.prefab`
- `Assets/Resources/Prefabs/Players/demon.prefab`

### 哥布林 Prefab

- `Assets/Resources/Prefabs/Monsters/Goblin.prefab`

### 新手村环境 Prefab

- `Assets/Resources/Prefabs/Environment/BeginnerVillage.prefab`

说明：

- 如果 Prefab 存在，将优先实例化该 Prefab。
- 如果 Prefab 不存在，将自动使用球体占位（角色/怪物）或程序生成占位环境（新手村）。



## Roadmap（计划）

- 角色模型/动画替换与基础战斗
- AI/刷怪系统扩展（种类、掉落、难度）
- 地形与场景模块化搭建
- 多人联机架构与同步（后续阶段）

