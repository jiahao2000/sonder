using Godot;
using Sonder.World;

namespace Sonder.UI;

/// <summary>
/// 主菜单 - 绘本扉页风格（规格 4.1 / 图稿 01）：
/// 实时地铁场景背景 + 偏左悬浮的绘本扉页 + 无盒框文字菜单。
/// </summary>
public partial class MainMenu : Control
{
	private Button _continueButton = null!;
	private Button _newGameButton = null!;
	private Button _loadGameButton = null!;
	private Button _settingsButton = null!;
	private Button _quitButton = null!;

	private SaveLoadDialog? _saveLoadDialog;
	private SettingsDialog? _settingsDialog;
	private ConfirmationDialog? _newGameConfirmDialog;

	public override void _Ready()
	{
		// 设置为全屏 Control
		AnchorRight = 1.0f;
		AnchorBottom = 1.0f;

		// 立即设置鼠标可见
		Input.MouseMode = Input.MouseModeEnum.Visible;
		GD.Print("MainMenu: Setting mouse to Visible in _Ready");

		// 延迟调用再次确保鼠标可见
		CallDeferred(MethodName.EnsureMouseVisible);

		// 实时地铁场景背景（规格 4.1：缓慢运行的实时场景）
		AddChild(CreateLiveBackground());

		// 偏左的绘本扉页（图稿 01：横跨屏宽 7%–53%，上下各留 7%）
		var paperPanel = new Panel
		{
			AnchorLeft = 0.07f,
			AnchorTop = 0.07f,
			AnchorRight = 0.53f,
			AnchorBottom = 0.93f
		};
		paperPanel.AddThemeStyleboxOverride("panel", SonderTheme.CreatePaperPanel(darker: true));
		AddChild(paperPanel);

		// 底部章节行（图稿 01："末班车之后 · 23:47"）
		var chapterLine = new Label
		{
			Text = "末班车之后 · 23:47",
			AnchorTop = 1f,
			AnchorBottom = 1f,
			OffsetLeft = SonderTheme.SpacingLarge,
			OffsetTop = -44,
			GrowVertical = GrowDirection.Begin
		};
		SonderTheme.ApplyToLabel(chapterLine, SonderTheme.FontSizeCaption, SonderTheme.TextSecondary);
		paperPanel.AddChild(chapterLine);

		// 内容容器
		var contentContainer = new VBoxContainer
		{
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f,
			OffsetLeft = SonderTheme.SpacingHuge,
			OffsetTop = SonderTheme.SpacingHuge + 16,
			OffsetRight = -SonderTheme.SpacingLarge,
			OffsetBottom = -SonderTheme.SpacingLarge
		};
		contentContainer.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
		paperPanel.AddChild(contentContainer);

		// 游戏标题
		var title = new Label
		{
			Text = "SONDER",
			HorizontalAlignment = HorizontalAlignment.Left
		};
		SonderTheme.ApplyToLabel(title, SonderTheme.FontSizeTitle, SonderTheme.TextPrimary);
		contentContainer.AddChild(title);

		// 副标题（图稿 01 文案）
		var subtitle = new Label
		{
			Text = "每一个擦肩而过的人，都有一整个世界",
			HorizontalAlignment = HorizontalAlignment.Left
		};
		SonderTheme.ApplyToLabel(subtitle, SonderTheme.FontSizeSmall, SonderTheme.TextSecondary);
		contentContainer.AddChild(subtitle);

		// 间隔
		var spacer = new Control { CustomMinimumSize = new Vector2(0, SonderTheme.SpacingHuge) };
		contentContainer.AddChild(spacer);

		// 创建按钮
		_continueButton = CreateMenuButton("继续旅程");
		_continueButton.Pressed += OnContinuePressed;
		contentContainer.AddChild(_continueButton);

		_newGameButton = CreateMenuButton("新的旅程");
		_newGameButton.Pressed += OnNewGamePressed;
		contentContainer.AddChild(_newGameButton);

		_loadGameButton = CreateMenuButton("读取记忆");
		_loadGameButton.Pressed += OnLoadGamePressed;
		contentContainer.AddChild(_loadGameButton);

		_settingsButton = CreateMenuButton("设置");
		_settingsButton.Pressed += OnSettingsPressed;
		contentContainer.AddChild(_settingsButton);

		_quitButton = CreateMenuButton("离开");
		_quitButton.Pressed += OnQuitPressed;
		contentContainer.AddChild(_quitButton);

		// 创建对话框
		_saveLoadDialog = new SaveLoadDialog { Name = "SaveLoadDialog" };
		_saveLoadDialog.LoadCompleted += OnGameLoaded;
		AddChild(_saveLoadDialog);

		_settingsDialog = new SettingsDialog { Name = "SettingsDialog" };
		AddChild(_settingsDialog);

		_newGameConfirmDialog = new ConfirmationDialog
		{
			DialogText = "开始新的旅程将覆盖现有记忆。确定继续吗？",
			Title = "确认"
		};
		_newGameConfirmDialog.Confirmed += OnNewGameConfirmed;
		AddChild(_newGameConfirmDialog);

		// 检查存档状态
		CheckSaveFileExists();
	}

	/// <summary>实时地铁场景背景：灰盒车厢 + 缓慢横移的相机。</summary>
	private Control CreateLiveBackground()
	{
		var container = new SubViewportContainer
		{
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f,
			Stretch = true,
			MouseFilter = MouseFilterEnum.Ignore
		};

		var viewport = new SubViewport
		{
			OwnWorld3D = true,
			RenderTargetUpdateMode = SubViewport.UpdateMode.Always
		};
		container.AddChild(viewport);

		var world = new GreyboxWorldBuilder();
		viewport.AddChild(world);
		world.Ready += world.BuildSubwayCar;

		var environment = new WorldEnvironment
		{
			Environment = new Environment
			{
				BackgroundMode = Environment.BGMode.Color,
				// 夜行蓝灰，接近图稿的车厢夜色
				BackgroundColor = new Color(0.16f, 0.19f, 0.22f),
				AmbientLightSource = Environment.AmbientSource.Color,
				AmbientLightColor = new Color(0.52f, 0.53f, 0.55f),
				AmbientLightEnergy = 1.3f
			}
		};
		viewport.AddChild(environment);

		var camera = new Camera3D { Position = new Vector3(2.5f, 1.6f, 2.2f), Current = true };
		camera.Basis = Basis.LookingAt(new Vector3(-2, 1.2f, -1) - camera.Position, Vector3.Up);
		viewport.AddChild(camera);

		// 相机极缓慢地漂移，让背景"活着"但不抢注意力
		var drift = CreateTween().SetLoops();
		drift.TweenProperty(camera, "position:x", 4.0f, 18.0).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
		drift.TweenProperty(camera, "position:x", 2.5f, 18.0).SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);

		return container;
	}

	private Button CreateMenuButton(string text)
	{
		var button = new Button
		{
			Text = text,
			CustomMinimumSize = new Vector2(0, 44),
			// 宽度贴合文字，铅笔下划线只画在文字下方
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin
		};

		// 左对齐
		button.Alignment = HorizontalAlignment.Left;

		// 应用主题
		SonderTheme.ApplyToButton(button, SonderTheme.FontSizeBody);

		return button;
	}

	private void CheckSaveFileExists()
	{
		var saveManager = GetNodeOrNull<Core.SaveManager>("/root/SaveManager");
		if (saveManager != null)
		{
			// 检查是否有任何存档
			bool hasSave = saveManager.GetAutoSaveInfo() != null;

			if (!hasSave)
			{
				// 检查手动存档
				for (int i = 0; i < 5; i++)
				{
					if (saveManager.GetSaveInfo(i) != null)
					{
						hasSave = true;
						break;
					}
				}
			}

			// 无存档时隐藏"继续旅程"；有存档时默认聚焦（规格 4.1）
			if (_continueButton != null)
			{
				_continueButton.Visible = hasSave;
				if (hasSave)
				{
					_continueButton.CallDeferred(Control.MethodName.GrabFocus);
				}
				else
				{
					_newGameButton?.CallDeferred(Control.MethodName.GrabFocus);
				}
			}
		}
	}

	private void OnNewGamePressed()
	{
		var saveManager = GetNodeOrNull<Core.SaveManager>("/root/SaveManager");
		bool hasSave = false;

		if (saveManager != null)
		{
			hasSave = saveManager.GetAutoSaveInfo() != null;
			if (!hasSave)
			{
				for (int i = 0; i < 5; i++)
				{
					if (saveManager.GetSaveInfo(i) != null)
					{
						hasSave = true;
						break;
					}
				}
			}
		}

		if (hasSave)
		{
			_newGameConfirmDialog?.PopupCentered();
		}
		else
		{
			OnNewGameConfirmed();
		}
	}

	private void OnNewGameConfirmed()
	{
		// 重置游戏进度
		var gameState = GetNode<Core.GameState3D>("/root/GameState3D");
		gameState.Reset();

		// 切换到游戏场景
		GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
	}

	private void OnContinuePressed()
	{
		// 从最新的存档继续游戏
		var saveManager = GetNodeOrNull<Core.SaveManager>("/root/SaveManager");
		var gameState = GetNodeOrNull<Core.GameState3D>("/root/GameState3D");

		if (saveManager != null && gameState != null)
		{
			// 优先尝试加载自动存档
			var autoSaveInfo = saveManager.GetAutoSaveInfo();
			if (autoSaveInfo != null)
			{
				gameState.LoadAutoSave();
				GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
				return;
			}

			// 如果没有自动存档，查找最新的手动存档
			Core.SaveInfo? latestSave = null;
			for (int i = 0; i < 5; i++)
			{
				var saveInfo = saveManager.GetSaveInfo(i);
				if (saveInfo != null)
				{
					if (latestSave == null || string.Compare(saveInfo.SaveTime, latestSave.SaveTime) > 0)
					{
						latestSave = saveInfo;
					}
				}
			}

			if (latestSave != null)
			{
				gameState.LoadFromSlot(latestSave.Slot);
				GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
				return;
			}
		}

		// 如果没有任何存档，开始新游戏
		GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
	}

	private void OnLoadGamePressed()
	{
		_saveLoadDialog?.OpenLoadDialog();
	}

	private void OnGameLoaded(int slot)
	{
		// 存档已加载，切换到游戏场景
		GetTree().ChangeSceneToFile("res://scenes/main_3d.tscn");
	}

	private void OnSettingsPressed()
	{
		_settingsDialog?.Open();
	}

	private void OnQuitPressed()
	{
		GetTree().Quit();
	}

	private void EnsureMouseVisible()
	{
		Input.MouseMode = Input.MouseModeEnum.Visible;
		Input.SetDefaultCursorShape(Input.CursorShape.Arrow);
		GD.Print($"MainMenu: Mouse ensured visible in deferred call");
		GD.Print($"Current mouse mode: {Input.MouseMode}");
		GD.Print($"Mouse position: {GetViewport().GetMousePosition()}");
	}

	public override void _Process(double delta)
	{
		// 在主菜单中强制保持鼠标可见
		if (Input.MouseMode != Input.MouseModeEnum.Visible)
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
			GD.Print($"MainMenu: Correcting mouse mode from {Input.MouseMode} to Visible");
		}
	}
}
