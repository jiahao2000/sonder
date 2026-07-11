# 分支重组计划

## 目标
1. 重命名两个功能分支，使命名更清晰
2. 整理文件结构，使 2D 分支只包含 2D 代码，3D 分支只包含 3D 代码
3. 公共功能两个分支都保留
4. 后续开发在 3D 分支上进行

## 当前状态分析

### feat/m1-vertical-slice (2D 分支)
**包含:**
- 2D GDScript 代码: `core/`, `player/`, `systems/`
- 2D 场景: `scenes/main.tscn`, `scenes/main.gd`
- 共享数据: `data/content/`, `data/resources/`, `data/content_library.gd`
- 测试: `test/unit/` (GUT 测试)
- 文档: `docs/`, `AGENTS.md`
- GUT 插件: `addons/gut/`

**状态:** ✅ 2D 版本功能完整

### codex/3d-csharp-migration (3D 分支)
**包含:**
- **保留了所有 2D GDScript 代码** (core/, player/, systems/, scenes/)
- 3D C# 代码: `src/Sonder/` (22 个 .cs 文件)
- 3D 场景: `scenes3d/main_3d.tscn`
- C# 项目文件: `Sonder.csproj`, `Sonder.sln`, `Sonder.slnx`
- 共享数据: `data/content/`, `data/resources/`, `data/content_library.gd`
- C# 测试: `test/csharp/` (xUnit)
- 额外文档: `docs/playtest/`, `docs/status/`, `docs/legacy/`
- 两个 autoload: `GameState` (GDScript) + `GameState3D` (C#)
- `project.godot` 主场景指向 `scenes3d/main_3d.tscn`

**状态:** ✅ 3D 迁移完成，但混合了 2D 代码

## 问题识别

1. **3D 分支混合了 2D 和 3D 代码**
   - 包含完整的 2D GDScript 系统 (core/, player/, systems/, scenes/)
   - 同时有 3D C# 实现
   - 两套系统并存，容易混淆

2. **分支命名不清晰**
   - `feat/m1-vertical-slice` 不体现是 2D 版本
   - `codex/3d-csharp-migration` 带有临时性质（migration）

3. **重复的公共代码**
   - `data/content_library.gd` 在两个分支都有，但应该共享

## 重组方案

### 新分支命名

- `feat/m1-vertical-slice` → **`2d-gdscript`**
- `codex/3d-csharp-migration` → **`3d-csharp`** (默认开发分支)

### 文件结构规划

#### 公共文件 (两个分支都保留)
```
data/
  ├── content/
  │   ├── strangers.json
  │   └── connections.json
  └── resources/
docs/
  └── superpowers/  # 设计文档
.gitignore
project.godot  # 各分支配置不同的 main_scene
README.md (如果有)
```

#### 2D 分支特有 (`2d-gdscript`)
```
core/
  ├── game_state.gd  # 2D autoload
  └── graph_match.gd
player/
  └── player.gd  # 2D CharacterBody2D
systems/
  ├── narrator.gd
  ├── star_map.gd
  ├── fragment_field.gd
  ├── arrangement_board.gd
  ├── scene_controller.gd
  └── edge_lines.gd
scenes/
  ├── main.tscn
  └── main.gd
data/
  └── content_library.gd  # GDScript 版本
test/
  └── unit/  # GUT 测试
addons/
  └── gut/  # GUT 测试框架
```

**project.godot 配置:**
- `run/main_scene="res://scenes/main.tscn"`
- `config/features=["4.7", "GL Compatibility"]` (无 C#)
- `autoload: GameState="*res://core/game_state.gd"`

#### 3D 分支特有 (`3d-csharp`)
```
src/Sonder/
  ├── Core/
  │   ├── GameState3D.cs  # 3D autoload
  │   ├── GameProgress.cs
  │   └── GraphMatch.cs
  ├── Content/
  │   ├── ContentLibrary.cs  # C# 版本
  │   ├── FragmentData.cs
  │   ├── StrangerData.cs
  │   └── ConnectionData.cs
  ├── ThirdPerson/
  │   ├── ThirdPersonPlayer.cs
  │   ├── ThirdPersonCameraRig.cs
  │   └── PlayerAnimationState.cs
  ├── Interaction/
  │   ├── Interactable3D.cs
  │   ├── InteractionSensor.cs
  │   └── InteractionPrompt.cs
  ├── World/
  │   ├── GreyboxWorldBuilder.cs
  │   ├── ScenePortal3D.cs
  │   └── StrangerSpawner3D.cs
  ├── UI/
  │   ├── NarratorOverlay.cs
  │   ├── StarMapOverlay.cs
  │   ├── FragmentCaptureOverlay.cs
  │   └── ArrangementBoardOverlay.cs
  ├── Main3D.cs
  └── Main3DSimple.cs
scenes3d/
  ├── main_3d.tscn
  └── test_simple.tscn
test/csharp/
  └── Sonder.Tests/  # xUnit 测试
Sonder.csproj
Sonder.sln
Sonder.slnx
playtest.sh
docs/
  ├── playtest/
  ├── status/
  └── legacy/
```

**project.godot 配置:**
- `run/main_scene="res://scenes3d/main_3d.tscn"`
- `config/features=["4.7", "C#", "GL Compatibility"]`
- `autoload: GameState3D="*res://src/Sonder/Core/GameState3D.cs"`

#### 删除的冗余文件

**从 3D 分支删除:**
- `core/` (GDScript 2D 核心)
- `player/` (GDScript 2D 玩家)
- `systems/` (GDScript 2D 系统)
- `scenes/main.tscn`, `scenes/main.gd` (2D 场景)
- `data/content_library.gd` (GDScript 版本，用 C# 版本)
- `test/unit/` (GUT 测试)
- `addons/gut/` (不需要 GUT)
- `GameState` autoload 配置（只保留 GameState3D）

**从 2D 分支删除:**
- 无（2D 分支已经是纯净的）

## 执行步骤

### Phase 1: 准备工作
1. ✅ 确认两个分支的 working tree 都是干净的
2. 创建备份分支（可选）

### Phase 2: 清理 3D 分支
**在 `.worktrees/3d-csharp-migration/` (codex/3d-csharp-migration 分支)**

1. 删除 2D 特定目录:
   - `rm -rf core/ player/ systems/ scenes/ test/unit/ addons/gut/`

2. 删除 GDScript content_library:
   - `rm data/content_library.gd data/content_library.gd.uid`

3. 更新 `project.godot`:
   - 移除 `GameState` autoload
   - 只保留 `GameState3D` autoload
   - 确认 `run/main_scene="res://scenes3d/main_3d.tscn"`

4. 更新 `.gitignore`:
   - 确保 C# 项目文件不在 ignore 列表中（需要跟踪）

5. 提交更改:
   ```
   git add -A
   git commit -m "refactor: remove 2D GDScript code from 3D branch
   
   - Remove core/, player/, systems/, scenes/ (2D only)
   - Remove data/content_library.gd (use C# version)
   - Remove test/unit/ and addons/gut/ (use xUnit)
   - Update project.godot to only use GameState3D autoload
   - 3D branch now contains only 3D C# implementation
   
   Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
   ```

### Phase 3: 更新 2D 分支配置
**在主目录 (feat/m1-vertical-slice 分支)**

1. 更新 `project.godot`:
   - 移除 `[dotnet]` 节和 C# 配置
   - 从 `config/features` 中移除 `"C#"`
   - 确认 `run/main_scene="res://scenes/main.tscn"`

2. 确认 `.gitignore` 包含 C# 项目文件规则

3. 提交更改:
   ```
   git commit -am "refactor: remove C# configuration from 2D branch
   
   - Remove [dotnet] section from project.godot
   - Remove C# from config/features
   - 2D branch is now pure GDScript
   
   Co-Authored-By: Claude Opus 4.8 (1M context) <noreply@anthropic.com>"
   ```

### Phase 4: 重命名分支
**在主目录**

1. 重命名本地分支:
   ```bash
   git branch -m feat/m1-vertical-slice 2d-gdscript
   cd .worktrees/3d-csharp-migration
   git branch -m codex/3d-csharp-migration 3d-csharp
   ```

2. 更新远程分支:
   ```bash
   # 推送新分支名
   git push origin 2d-gdscript
   git push origin 3d-csharp
   
   # 删除旧远程分支
   git push origin --delete feat/m1-vertical-slice
   git push origin --delete codex/3d-csharp-migration
   
   # 设置上游跟踪
   git branch --set-upstream-to=origin/2d-gdscript 2d-gdscript
   cd .worktrees/3d-csharp-migration
   git branch --set-upstream-to=origin/3d-csharp 3d-csharp
   ```

### Phase 5: 更新文档
1. 更新 `AGENTS.md` (在两个分支)
2. 添加 `README.md` 说明分支策略（如果需要）

### Phase 6: 验证
1. 在 2D 分支运行测试:
   ```bash
   godot --headless -d -s addons/gut/gut_cmdln.gd -gdir=res://test/unit -gexit
   ```

2. 在 3D 分支编译和测试:
   ```bash
   dotnet build
   dotnet test
   ```

3. 确认两个分支都能正常运行

## 风险和注意事项

1. **远程分支重命名会影响其他协作者**
   - 需要通知团队成员更新本地仓库

2. **Worktree 重命名后路径改变**
   - 可能需要重新创建 worktree

3. **IDE 配置可能需要更新**
   - VS Code, Rider 等的项目配置

4. **CI/CD 流程需要更新**
   - 如果有自动化流程依赖分支名

## 成功标准

- [ ] 2D 分支 (`2d-gdscript`) 只包含 GDScript 代码
- [ ] 3D 分支 (`3d-csharp`) 只包含 C# 代码
- [ ] 公共数据文件在两个分支都存在
- [ ] 两个分支的测试都能通过
- [ ] 分支命名清晰，无临时性质
- [ ] 文档已更新，反映新的分支结构
