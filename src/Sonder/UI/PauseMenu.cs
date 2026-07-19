using Godot;

namespace Sonder.UI;

/// <summary>
/// 暂停菜单 - 窄幅纸页居中风格
/// 按照 2026-07-11 UI 设计规格实现
/// </summary>
public partial class PauseMenu : Control
{
	[Signal] public delegate void ResumeRequestedEventHandler();
	[Signal] public delegate void StarMapRequestedEventHandler();
	[Signal] public delegate void MainMenuRequestedEventHandler();
	[Signal] public delegate void QuitRequestedEventHandler();

	/// <summary>由 Main3D 设置：有其他 Overlay 打开时不响应 Esc（层级从内到外）。</summary>
	public System.Func<bool>? CanOpen { get; set; }

	private ConfirmationDialog? _mainMenuConfirm;

	private Panel? _panel;
	private VBoxContainer? _container;
	private Button? _resumeButton;
	private Button? _starMapButton;
	private Button? _saveButton;
	private Button? _loadButton;
	private Button? _settingsButton;
	private Button? _mainMenuButton;

	public override void _Ready()
	{
		// 设置为全屏 Control
		AnchorRight = 1.0f;
		AnchorBottom = 1.0f;

		Visible = false;
		MouseFilter = MouseFilterEnum.Stop;
		ProcessMode = ProcessModeEnum.Always;

		// 半透明遮罩背景
		var background = new ColorRect
		{
			Color = SonderTheme.OverlayDark,
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f
		};
		AddChild(background);

		// 窄幅纸页面板（图稿 07：居中，约 42% 宽、84% 高）
		_panel = new Panel
		{
			AnchorLeft = 0.5f,
			AnchorTop = 0.5f,
			AnchorRight = 0.5f,
			AnchorBottom = 0.5f,
			OffsetLeft = -265,
			OffsetTop = -300,
			OffsetRight = 265,
			OffsetBottom = 300,
			GrowHorizontal = GrowDirection.Both,
			GrowVertical = GrowDirection.Both
		};
		_panel.AddThemeStyleboxOverride("panel", SonderTheme.CreatePaperPanel());
		AddChild(_panel);

		// 内容容器（图稿 07：大留白）
		_container = new VBoxContainer
		{
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f,
			OffsetLeft = SonderTheme.SpacingHuge,
			OffsetTop = SonderTheme.SpacingHuge,
			OffsetRight = -SonderTheme.SpacingHuge,
			OffsetBottom = -SonderTheme.SpacingLarge
		};
		_container.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
		_panel.AddChild(_container);

		// 标题（图稿 07："旅程暂停"，左对齐）
		var title = new Label
		{
			Text = "旅程暂停",
			HorizontalAlignment = HorizontalAlignment.Left
		};
		SonderTheme.ApplyToLabel(title, SonderTheme.FontSizeHeading);
		_container.AddChild(title);

		// 间隔
		var spacer = new Control { CustomMinimumSize = new Vector2(0, SonderTheme.SpacingMedium) };
		_container.AddChild(spacer);

		// 继续按钮
		_resumeButton = CreateMenuButton("继续");
		_resumeButton.Pressed += OnResumePressed;
		_container.AddChild(_resumeButton);

		// 城市星图按钮
		_starMapButton = CreateMenuButton("城市星图");
		_starMapButton.Pressed += OnStarMapPressed;
		_container.AddChild(_starMapButton);

		// 保存记忆按钮
		_saveButton = CreateMenuButton("保存记忆");
		_saveButton.Pressed += OnSavePressed;
		_container.AddChild(_saveButton);

		// 读取记忆按钮
		_loadButton = CreateMenuButton("读取记忆");
		_loadButton.Pressed += OnLoadPressed;
		_container.AddChild(_loadButton);

		// 设置按钮
		_settingsButton = CreateMenuButton("设置");
		_settingsButton.Pressed += OnSettingsPressed;
		_container.AddChild(_settingsButton);

		// 返回主菜单按钮
		_mainMenuButton = CreateMenuButton("返回主菜单");
		_mainMenuButton.Pressed += OnMainMenuPressed;
		_container.AddChild(_mainMenuButton);

		// 返回主菜单二次确认（规格 4.7）
		_mainMenuConfirm = new ConfirmationDialog
		{
			DialogText = "未保存的进度将会丢失。确定返回主菜单吗？",
			Title = "确认",
			OkButtonText = "返回主菜单",
			CancelButtonText = "留下"
		};
		_mainMenuConfirm.Confirmed += OnMainMenuConfirmed;
		AddChild(_mainMenuConfirm);
	}

	private Button CreateMenuButton(string text)
	{
		var button = new Button
		{
			Text = text,
			CustomMinimumSize = new Vector2(280, 45),
			SizeFlagsHorizontal = SizeFlags.Fill
		};

		// 左对齐（图稿 07）
		button.Alignment = HorizontalAlignment.Left;

		// 应用主题
		SonderTheme.ApplyToButton(button, SonderTheme.FontSizeBody);

		return button;
	}

	public void Open()
	{
		Visible = true;
		GetTree().Paused = true;
		// 打开暂停菜单时释放鼠标
		Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	public void Close()
	{
		Visible = false;
		GetTree().Paused = false;
		// 鼠标捕获状态由 Main3D 统一恢复（可能还有星图等界面要打开）
	}

	private void OnResumePressed()
	{
		Close();
		EmitSignal(SignalName.ResumeRequested);
	}

	private void OnStarMapPressed()
	{
		Close();
		EmitSignal(SignalName.StarMapRequested);
	}

	private void OnSavePressed()
	{
		// 打开存档对话框
		var main = GetTree().Root.GetNodeOrNull<Node>("Main3D");
		if (main != null)
		{
			var saveLoadDialog = main.GetNodeOrNull<SaveLoadDialog>("UI/SaveLoadDialog");
			if (saveLoadDialog != null)
			{
				saveLoadDialog.OpenSaveDialog();
			}
		}
	}

	private void OnLoadPressed()
	{
		// 打开读档对话框
		var main = GetTree().Root.GetNodeOrNull<Node>("Main3D");
		if (main != null)
		{
			var saveLoadDialog = main.GetNodeOrNull<SaveLoadDialog>("UI/SaveLoadDialog");
			if (saveLoadDialog != null)
			{
				saveLoadDialog.OpenLoadDialog();
			}
		}
	}

	private void OnSettingsPressed()
	{
		// 打开设置对话框
		var main = GetTree().Root.GetNodeOrNull<Node>("Main3D");
		if (main != null)
		{
			var settingsDialog = main.GetNodeOrNull<SettingsDialog>("UI/SettingsDialog");
			if (settingsDialog != null)
			{
				settingsDialog.Open();
			}
		}
	}

	private void OnMainMenuPressed()
	{
		_mainMenuConfirm?.PopupCentered();
	}

	private void OnMainMenuConfirmed()
	{
		GetTree().Paused = false;
		EmitSignal(SignalName.MainMenuRequested);
		GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event.IsActionPressed("ui_cancel"))
		{
			if (Visible)
			{
				Close();
			}
			else
			{
				// 有更内层的 Overlay 打开时把 Esc 留给它们（从内到外关闭）
				if (CanOpen != null && !CanOpen())
				{
					return;
				}
				Open();
			}
			GetViewport().SetInputAsHandled();
		}
	}
}
