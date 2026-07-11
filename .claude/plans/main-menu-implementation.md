# 主菜单界面实现计划

## 设计概述

创建一个简洁的主菜单界面，包含以下功能：
- 新游戏 (New Game)
- 继续游戏 (Continue) - 仅在有存档时启用
- 查看存档 (Load Game)
- 设置 (Settings)
- 退出游戏 (Quit)

## UI 设计

### 布局
```
┌────────────────────────────────────┐
│                                    │
│          SONDER                    │  (游戏标题，居中)
│                                    │
│       ┌──────────────┐            │
│       │  新游戏      │            │
│       ├──────────────┤            │
│       │  继续游戏    │  (灰色)   │
│       ├──────────────┤            │
│       │  查看存档    │            │
│       ├──────────────┤            │
│       │  设置        │            │
│       ├──────────────┤            │
│       │  退出游戏    │            │
│       └──────────────┘            │
│                                    │
└────────────────────────────────────┘
```

### 视觉风格
- 深色背景（Color(0.1, 0.1, 0.1, 1)）
- 白色标题文字，大字体
- 按钮：半透明深色背景，白色文字
- 按钮尺寸：300x60 像素
- 按钮间距：20 像素

## 技术实现

### 1. 文件结构

新建文件：
```
src/Sonder/UI/MainMenu.cs              # 主菜单控制器
src/Sonder/UI/LoadGameDialog.cs        # 存档加载对话框
src/Sonder/UI/SettingsDialog.cs        # 设置对话框
src/Sonder/MainMenu.cs                 # 主菜单场景脚本（入口）
scenes3d/main_menu.tscn                # 主菜单场景
```

### 2. MainMenu.cs 实现

```csharp
namespace Sonder.UI;

public partial class MainMenu : Control
{
    private Button _newGameButton = null!;
    private Button _continueButton = null!;
    private Button _loadGameButton = null!;
    private Button _settingsButton = null!;
    private Button _quitButton = null!;
    
    private LoadGameDialog? _loadGameDialog;
    private SettingsDialog? _settingsDialog;
    
    public override void _Ready()
    {
        // 设置背景
        // 创建标题
        // 创建按钮容器
        // 创建各个按钮
        // 连接信号
        // 检查存档状态
    }
    
    private void CheckSaveFileExists()
    {
        bool hasSave = FileAccess.FileExists("user://sonder_save_3d.json");
        _continueButton.Disabled = !hasSave;
    }
    
    private void OnNewGamePressed()
    {
        // 确认是否覆盖现有存档（如果有）
        // 重置 GameState3D
        // 切换到 main_3d.tscn
    }
    
    private void OnContinuePressed()
    {
        // 加载存档
        // 切换到 main_3d.tscn
    }
    
    private void OnLoadGamePressed()
    {
        // 显示存档对话框
    }
    
    private void OnSettingsPressed()
    {
        // 显示设置对话框
    }
    
    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
```

### 3. LoadGameDialog.cs 实现

显示存档信息的对话框：
- 存档日期时间
- 游戏进度（读取了几个陌生人）
- 加载/删除按钮

```csharp
namespace Sonder.UI;

public partial class LoadGameDialog : Control
{
    // 显示存档列表（目前只有一个存档）
    // 显示存档详情
    // 加载或删除存档
}
```

### 4. SettingsDialog.cs 实现

基础设置对话框：
- 音量控制（主音量）
- 全屏开关
- 关闭按钮

```csharp
namespace Sonder.UI;

public partial class SettingsDialog : Control
{
    private Slider? _volumeSlider;
    private CheckBox? _fullscreenCheckbox;
    
    // 音量控制
    // 全屏切换
}
```

### 5. MainMenu.cs (场景入口)

在 `src/Sonder/` 目录创建主菜单场景脚本：

```csharp
using Godot;

namespace Sonder;

public partial class MainMenu : Node
{
    public override void _Ready()
    {
        var canvasLayer = new CanvasLayer();
        AddChild(canvasLayer);
        
        var menu = new UI.MainMenu();
        canvasLayer.AddChild(menu);
    }
}
```

### 6. 场景文件 main_menu.tscn

```godot
[gd_scene load_steps=2 format=3 uid="uid://menu123"]

[ext_resource type="Script" path="res://src/Sonder/MainMenu.cs" id="1"]

[node name="MainMenu" type="Node"]
script = ExtResource("1")
```

### 7. 修改 project.godot

将主菜单设置为启动场景：
```
run/main_scene="res://scenes3d/main_menu.tscn"
```

## 实现步骤

### Phase 1: 创建基础主菜单
1. 创建 `MainMenu.cs` (UI 控制器)
2. 创建 `MainMenu.cs` (场景脚本)
3. 创建 `main_menu.tscn`
4. 实现基础 UI 布局（标题 + 5 个按钮）
5. 实现按钮响应逻辑

### Phase 2: 实现存档相关功能
1. 检测存档文件存在性
2. 实现"新游戏"逻辑（重置 GameProgress）
3. 实现"继续游戏"逻辑（加载存档）
4. 创建 `LoadGameDialog.cs`
5. 显示存档详情

### Phase 3: 实现设置功能
1. 创建 `SettingsDialog.cs`
2. 实现音量控制
3. 实现全屏切换

### Phase 4: 整合和测试
1. 修改 `project.godot` 设置主菜单为启动场景
2. 测试所有按钮功能
3. 测试场景切换流程
4. 测试存档加载

## 关键代码片段

### 场景切换
```csharp
// 从主菜单切换到游戏
GetTree().ChangeSceneToFile("res://scenes3d/main_3d.tscn");

// 从游戏返回主菜单
GetTree().ChangeSceneToFile("res://scenes3d/main_menu.tscn");
```

### 重置游戏进度
```csharp
var gameState = GetNode<GameState3D>("/root/GameState3D");
gameState.Progress = new GameProgress();  // 创建新的进度
// 注意：需要修改 GameState3D 使 Progress 可写
```

### 检查存档
```csharp
bool hasSave = FileAccess.FileExists("user://sonder_save_3d.json");
```

### 退出游戏
```csharp
GetTree().Quit();
```

## 需要修改的现有文件

### GameState3D.cs
- 将 `Progress` 属性改为可设置（用于新游戏重置）
- 添加 `Reset()` 方法清空进度

```csharp
public GameProgress Progress { get; set; } = new();

public void Reset()
{
    Progress = new GameProgress();
    // 可选：删除存档文件
    if (FileAccess.FileExists(SavePath))
    {
        DirAccess.RemoveAbsolute(SavePath);
    }
}
```

### Main3D.cs (可选)
- 添加"返回主菜单"功能（按 ESC 键）

## 设计考量

1. **新游戏确认** - 如果已有存档，点击"新游戏"时应该弹出确认对话框
2. **继续游戏禁用** - 没有存档时，"继续游戏"按钮应该禁用（灰色）
3. **简化实现** - 第一版只支持单个存档槽位
4. **设置持久化** - 设置（音量、全屏）应该保存到单独的配置文件

## 样式定义

### 按钮样式
```csharp
var styleBox = new StyleBoxFlat();
styleBox.BgColor = new Color(0.2f, 0.2f, 0.2f, 0.8f);
styleBox.BorderColor = new Color(1, 1, 1, 0.3f);
styleBox.BorderWidthAll = 2;
styleBox.CornerRadiusAll = 8;

button.AddThemeStyleboxOverride("normal", styleBox);
```

### 字体大小
- 标题：48pt
- 按钮文字：24pt
- 对话框文字：16pt

## 成功标准

- [ ] 主菜单显示正常
- [ ] 所有按钮可点击
- [ ] "新游戏"能启动游戏
- [ ] "继续游戏"能加载存档（如果存在）
- [ ] "继续游戏"在无存档时禁用
- [ ] "查看存档"能显示存档详情
- [ ] "设置"能打开设置对话框
- [ ] "退出游戏"能正常退出
- [ ] 从游戏能返回主菜单（可选）
