using Godot;
using Sonder.World;
using System;
using System.Collections.Generic;

namespace Sonder.UI;

/// <summary>
/// 设置（规格 4.8 / 图稿 08）：分页纸页。
/// 画面页含三套滤镜预设卡片（锁定项显示解锁线索、不可聚焦）、
/// "跟随故事"、亮度；改动即时预览，关闭时自动保存；恢复默认需二次确认。
/// </summary>
public partial class SettingsDialog : Control
{
	private readonly List<Button> _tabButtons = new();
	private readonly List<Control> _tabPages = new();

	// 画面
	private readonly List<Button> _presetCards = new();
	private readonly List<Label> _presetHints = new();
	private Label _presetValueLabel = null!;
	private CheckBox _followStoryCheckbox = null!;
	private HSlider _brightnessSlider = null!;
	private OptionButton _resolutionOption = null!;
	private CheckBox _fullscreenCheckbox = null!;

	// 声音
	private HSlider _masterVolumeSlider = null!;
	private HSlider _musicVolumeSlider = null!;
	private HSlider _ambientVolumeSlider = null!;
	private HSlider _narratorVolumeSlider = null!;
	private HSlider _uiVolumeSlider = null!;

	// 控制
	private HSlider _mouseSensitivitySlider = null!;
	private CheckBox _invertYCheckbox = null!;

	// 辅助
	private HSlider _textSpeedSlider = null!;
	private CheckBox _autoPlayCheckbox = null!;
	private CheckBox _reduceMotionCheckbox = null!;
	private HSlider _outlineStrengthSlider = null!;
	private CheckBox _subtitleBackgroundCheckbox = null!;

	private ConfirmationDialog _resetConfirm = null!;
	private bool _loading;

	private static readonly Vector2I[] Resolutions =
	{
		new(1280, 720),
		new(1920, 1080),
		new(2560, 1440),
		new(3840, 2160)
	};

	public override void _Ready()
	{
		AnchorRight = 1.0f;
		AnchorBottom = 1.0f;
		Visible = false;
		MouseFilter = MouseFilterEnum.Stop;
		ProcessMode = ProcessModeEnum.Always;

		var background = new ColorRect
		{
			Color = SonderTheme.OverlayDark,
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f
		};
		AddChild(background);

		// 宽幅纸页（图稿 08：四周约 7% 边距）
		var panel = new Panel
		{
			AnchorLeft = 0.08f,
			AnchorTop = 0.06f,
			AnchorRight = 0.92f,
			AnchorBottom = 0.94f
		};
		panel.AddThemeStyleboxOverride("panel", SonderTheme.CreatePaperPanel());
		AddChild(panel);

		var layout = new VBoxContainer
		{
			AnchorRight = 1.0f,
			AnchorBottom = 1.0f,
			OffsetLeft = SonderTheme.SpacingHuge,
			OffsetTop = SonderTheme.SpacingLarge,
			OffsetRight = -SonderTheme.SpacingHuge,
			OffsetBottom = -SonderTheme.SpacingLarge
		};
		layout.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
		panel.AddChild(layout);

		var title = new Label { Text = "设置" };
		SonderTheme.ApplyToLabel(title, SonderTheme.FontSizeHeading);
		layout.AddChild(title);

		// 分页栏（图稿 08：橘色文字 + 选中下划线）
		var tabBar = new HBoxContainer();
		tabBar.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingLarge);
		layout.AddChild(tabBar);

		var pencilSeparator = new HSeparator();
		pencilSeparator.AddThemeStyleboxOverride("separator", new StyleBoxLine
		{
			Color = new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, 0.2f)
		});
		layout.AddChild(pencilSeparator);

		// 分页内容
		var pageHost = new Control
		{
			SizeFlagsVertical = SizeFlags.ExpandFill
		};
		layout.AddChild(pageHost);

		string[] tabNames = { "画面", "声音", "控制", "辅助" };
		Action<VBoxContainer>[] builders = { BuildDisplayPage, BuildAudioPage, BuildControlPage, BuildAccessibilityPage };

		for (int i = 0; i < tabNames.Length; i++)
		{
			var index = i;
			var tabButton = new Button
			{
				Text = tabNames[i],
				FocusMode = FocusModeEnum.None
			};
			SonderTheme.ApplyToButton(tabButton, SonderTheme.FontSizeBody);
			tabButton.Pressed += () => SelectTab(index);
			tabBar.AddChild(tabButton);
			_tabButtons.Add(tabButton);

			var scroll = new ScrollContainer
			{
				AnchorRight = 1.0f,
				AnchorBottom = 1.0f,
				HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
				Visible = false
			};
			pageHost.AddChild(scroll);

			// 外层留出滚动条宽度，避免内容贴边
			var margin = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
			margin.AddThemeConstantOverride("margin_right", (int)SonderTheme.SpacingLarge);
			margin.AddThemeConstantOverride("margin_top", (int)SonderTheme.SpacingSmall);
			scroll.AddChild(margin);

			var page = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
			page.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingLarge);
			margin.AddChild(page);
			_tabPages.Add(scroll);

			builders[i](page);
		}

		// 底部按钮行
		var bottomRow = new HBoxContainer();
		layout.AddChild(bottomRow);

		var resetButton = new Button { Text = "恢复默认", FocusMode = FocusModeEnum.None };
		SonderTheme.ApplyToButton(resetButton, SonderTheme.FontSizeSmall);
		resetButton.AddThemeColorOverride("font_color", SonderTheme.TextSecondary);
		resetButton.Pressed += () => _resetConfirm.PopupCentered();
		bottomRow.AddChild(resetButton);

		bottomRow.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });

		var applyButton = new Button { Text = "应用并返回" };
		SonderTheme.ApplyToButton(applyButton, SonderTheme.FontSizeBody);
		applyButton.AddThemeColorOverride("font_color", SonderTheme.AccentWarmOrange);
		applyButton.Pressed += CloseAndSave;
		bottomRow.AddChild(applyButton);

		_resetConfirm = new ConfirmationDialog
		{
			Title = "确认",
			DialogText = "把所有设置恢复为默认值吗？",
			OkButtonText = "恢复默认",
			CancelButtonText = "保留当前设置"
		};
		_resetConfirm.Confirmed += OnResetConfirmed;
		AddChild(_resetConfirm);

		SelectTab(0);
		LoadSettings();
	}

	// ========== 分页 ==========

	private void SelectTab(int index)
	{
		for (int i = 0; i < _tabButtons.Count; i++)
		{
			bool active = i == index;
			_tabPages[i].Visible = active;
			_tabButtons[i].AddThemeColorOverride("font_color",
				active ? SonderTheme.AccentWarmOrange : SonderTheme.TextSecondary);
			_tabButtons[i].AddThemeStyleboxOverride("normal",
				active ? SonderTheme.CreateButtonHover() : SonderTheme.CreateButtonNormal());
		}
	}

	// ========== 画面 ==========

	private void BuildDisplayPage(VBoxContainer page)
	{
		// 画面风格标题行：左标题，右当前预设名
		var styleHeader = new HBoxContainer();
		page.AddChild(styleHeader);
		styleHeader.AddChild(CreateSectionLabel("画面风格"));
		styleHeader.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
		_presetValueLabel = new Label();
		SonderTheme.ApplyToLabel(_presetValueLabel, SonderTheme.FontSizeBody, SonderTheme.TextSecondary);
		styleHeader.AddChild(_presetValueLabel);

		// 三张预设卡片（图稿 08：唯一使用盒框的选项）
		var cardRow = new HBoxContainer();
		cardRow.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingMedium);
		page.AddChild(cardRow);

		for (int i = 0; i < FilterPresetController.PresetNames.Length; i++)
		{
			var index = i;
			var card = new Button
			{
				CustomMinimumSize = new Vector2(150, 64),
				SizeFlagsHorizontal = SizeFlags.ExpandFill
			};
			card.Pressed += () => OnPresetCardPressed(index);
			cardRow.AddChild(card);
			_presetCards.Add(card);

			var cardContent = new VBoxContainer
			{
				AnchorRight = 1.0f,
				AnchorBottom = 1.0f,
				MouseFilter = MouseFilterEnum.Ignore,
				Alignment = BoxContainer.AlignmentMode.Center
			};
			card.AddChild(cardContent);

			var nameLabel = new Label
			{
				Text = FilterPresetController.PresetNames[i],
				HorizontalAlignment = HorizontalAlignment.Center,
				MouseFilter = MouseFilterEnum.Ignore
			};
			SonderTheme.ApplyToLabel(nameLabel, SonderTheme.FontSizeBody);
			cardContent.AddChild(nameLabel);

			// 解锁线索（锁定时显示）
			var hint = new Label
			{
				Text = FilterPresetController.UnlockHints[i],
				HorizontalAlignment = HorizontalAlignment.Center,
				AutowrapMode = TextServer.AutowrapMode.WordSmart,
				MouseFilter = MouseFilterEnum.Ignore,
				Visible = false
			};
			SonderTheme.ApplyToLabel(hint, SonderTheme.FontSizeCaption, SonderTheme.TextDisabled);
			cardContent.AddChild(hint);
			_presetHints.Add(hint);
		}

		// 跟随故事（恢复剧情自动切换）
		_followStoryCheckbox = CreateCheckBox("跟随故事（滤镜随剧情自动变化）");
		_followStoryCheckbox.Toggled += OnFollowStoryToggled;
		page.AddChild(_followStoryCheckbox);

		// 亮度
		(_brightnessSlider, var brightnessRow) = CreateSliderRow("亮度", 50, 150, 1, v => $"{(int)v}%");
		_brightnessSlider.ValueChanged += OnBrightnessChanged;
		page.AddChild(brightnessRow);

		// 分辨率
		page.AddChild(CreateSectionLabel("分辨率"));
		_resolutionOption = new OptionButton
		{
			CustomMinimumSize = new Vector2(240, 40),
			SizeFlagsHorizontal = SizeFlags.ShrinkBegin
		};
		foreach (var resolution in Resolutions)
		{
			_resolutionOption.AddItem($"{resolution.X} × {resolution.Y}");
		}
		ApplyPaperDropdownStyle(_resolutionOption);
		_resolutionOption.ItemSelected += OnResolutionChanged;
		page.AddChild(_resolutionOption);

		_fullscreenCheckbox = CreateCheckBox("全屏模式");
		_fullscreenCheckbox.Toggled += OnFullscreenToggled;
		page.AddChild(_fullscreenCheckbox);
	}

	private FilterPresetController? FindFilterController()
	{
		return GetTree().GetFirstNodeInGroup("filter_controller") as FilterPresetController;
	}

	private void OnPresetCardPressed(int index)
	{
		var controller = FindFilterController();
		if (controller != null && !controller.IsUnlocked(index))
		{
			return;
		}

		controller?.SetPlayerChoice(index);
		if (!_loading)
		{
			_followStoryCheckbox.SetPressedNoSignal(false);
			SaveSettings();
		}
		RefreshPresetCards();
	}

	private void OnFollowStoryToggled(bool pressed)
	{
		if (pressed)
		{
			FindFilterController()?.SetPlayerChoice(FilterPresetController.FollowStory);
		}
		if (!_loading)
		{
			SaveSettings();
		}
		RefreshPresetCards();
	}

	/// <summary>刷新滤镜卡片的选中态与锁定态。</summary>
	private void RefreshPresetCards()
	{
		var controller = FindFilterController();
		int active = controller?.ActivePreset ?? FilterPresetController.PresetMist;
		bool followStory = controller == null || controller.PlayerChoice == FilterPresetController.FollowStory;
		_followStoryCheckbox.SetPressedNoSignal(followStory);
		_presetValueLabel.Text = FilterPresetController.PresetNames[active];

		for (int i = 0; i < _presetCards.Count; i++)
		{
			bool unlocked = controller?.IsUnlocked(i) ?? i == FilterPresetController.PresetMist;
			bool selected = i == active;
			var card = _presetCards[i];

			card.Disabled = !unlocked;
			// 锁定项不可通过键盘聚焦（规格 7）
			card.FocusMode = unlocked ? FocusModeEnum.All : FocusModeEnum.None;
			_presetHints[i].Visible = !unlocked;

			var style = new StyleBoxFlat
			{
				BgColor = selected
					? new Color(SonderTheme.AccentWarmOrange.R, SonderTheme.AccentWarmOrange.G, SonderTheme.AccentWarmOrange.B, 0.12f)
					: new Color(1, 1, 1, unlocked ? 0.4f : 0.15f),
				BorderColor = selected
					? SonderTheme.AccentWarmOrange
					: new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, unlocked ? 0.35f : 0.15f),
				CornerRadiusTopLeft = SonderTheme.CornerRadiusMedium,
				CornerRadiusTopRight = SonderTheme.CornerRadiusMedium,
				CornerRadiusBottomLeft = SonderTheme.CornerRadiusMedium,
				CornerRadiusBottomRight = SonderTheme.CornerRadiusMedium,
				ContentMarginTop = SonderTheme.SpacingSmall,
				ContentMarginBottom = SonderTheme.SpacingSmall
			};
			style.SetBorderWidthAll(selected ? 2 : 1);
			card.AddThemeStyleboxOverride("normal", style);
			card.AddThemeStyleboxOverride("hover", style);
			card.AddThemeStyleboxOverride("pressed", style);
			card.AddThemeStyleboxOverride("disabled", style);
			card.AddThemeStyleboxOverride("focus", style);
		}
	}

	private void OnBrightnessChanged(double value)
	{
		FindFilterController()?.SetBrightness((float)value / 100f);
		if (!_loading)
		{
			SaveSettings();
		}
	}

	private void OnResolutionChanged(long index)
	{
		Core.DisplayManager.Apply(_fullscreenCheckbox.ButtonPressed, (int)index);
		if (!_loading)
		{
			SaveSettings();
		}
	}

	private void OnFullscreenToggled(bool pressed)
	{
		// 全屏使用屏幕原生分辨率；退回窗口时恢复所选分辨率并居中
		Core.DisplayManager.Apply(pressed, _resolutionOption.Selected);
		_resolutionOption.Disabled = pressed;
		if (!_loading)
		{
			SaveSettings();
		}
	}

	// ========== 声音 ==========

	private void BuildAudioPage(VBoxContainer page)
	{
		(_masterVolumeSlider, var masterRow) = CreateSliderRow("主音量", 0, 100, 1, v => $"{(int)v}%");
		_masterVolumeSlider.ValueChanged += v => OnBusVolumeChanged("Master", v);
		page.AddChild(masterRow);

		(_musicVolumeSlider, var musicRow) = CreateSliderRow("音乐", 0, 100, 1, v => $"{(int)v}%");
		_musicVolumeSlider.ValueChanged += v => OnBusVolumeChanged("Music", v);
		page.AddChild(musicRow);

		(_ambientVolumeSlider, var ambientRow) = CreateSliderRow("环境", 0, 100, 1, v => $"{(int)v}%");
		_ambientVolumeSlider.ValueChanged += v => OnBusVolumeChanged("Ambient", v);
		page.AddChild(ambientRow);

		(_narratorVolumeSlider, var narratorRow) = CreateSliderRow("旁白", 0, 100, 1, v => $"{(int)v}%");
		_narratorVolumeSlider.ValueChanged += v => OnBusVolumeChanged("Narrator", v);
		page.AddChild(narratorRow);

		(_uiVolumeSlider, var uiRow) = CreateSliderRow("界面", 0, 100, 1, v => $"{(int)v}%");
		_uiVolumeSlider.ValueChanged += v => OnBusVolumeChanged("UI", v);
		page.AddChild(uiRow);
	}

	private void OnBusVolumeChanged(string busName, double value)
	{
		var busIndex = busName == "Master" ? 0 : AudioServer.GetBusIndex(busName);
		if (busIndex != -1)
		{
			AudioServer.SetBusVolumeDb(busIndex, Mathf.LinearToDb((float)value / 100f));
		}
		if (!_loading)
		{
			SaveSettings();
		}
	}

	// ========== 控制 ==========

	private void BuildControlPage(VBoxContainer page)
	{
		(_mouseSensitivitySlider, var sensitivityRow) = CreateSliderRow("鼠标灵敏度", 0.1, 5.0, 0.1, v => $"{v:F1}x");
		_mouseSensitivitySlider.ValueChanged += OnMouseSensitivityChanged;
		page.AddChild(sensitivityRow);

		_invertYCheckbox = CreateCheckBox("反转视角（上下）");
		_invertYCheckbox.Toggled += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(_invertYCheckbox);

		// 按键查看（M1 只读展示）
		page.AddChild(CreateSectionLabel("按键"));
		var keys = new Label
		{
			Text = "移动  W A S D / 方向键\n奔跑  Shift\n交互  E / Enter\n城市星图  M\n暂停  Esc"
		};
		SonderTheme.ApplyToLabel(keys, SonderTheme.FontSizeSmall, SonderTheme.TextSecondary);
		keys.AddThemeConstantOverride("line_spacing", 8);
		page.AddChild(keys);
	}

	private void OnMouseSensitivityChanged(double value)
	{
		var cameraRig = GetTree().Root.GetNodeOrNull<ThirdPerson.ThirdPersonCameraRig>("Main3D/CameraRig");
		if (cameraRig != null)
		{
			cameraRig.MouseSensitivity = (float)value * 0.002f;
		}
		if (!_loading)
		{
			SaveSettings();
		}
	}

	// ========== 辅助 ==========

	private void BuildAccessibilityPage(VBoxContainer page)
	{
		(_textSpeedSlider, var textSpeedRow) = CreateSliderRow("文字速度", 1, 3, 1,
			v => v switch { 1 => "舒缓", 3 => "轻快", _ => "适中" });
		_textSpeedSlider.ValueChanged += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(textSpeedRow);

		_autoPlayCheckbox = CreateCheckBox("旁白自动播放");
		_autoPlayCheckbox.Toggled += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(_autoPlayCheckbox);

		_reduceMotionCheckbox = CreateCheckBox("减少动态效果");
		_reduceMotionCheckbox.Toggled += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(_reduceMotionCheckbox);

		(_outlineStrengthSlider, var outlineRow) = CreateSliderRow("描边强度", 0, 2, 1,
			v => v switch { 0 => "无", 2 => "强", _ => "中" });
		_outlineStrengthSlider.ValueChanged += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(outlineRow);

		_subtitleBackgroundCheckbox = CreateCheckBox("字幕半透明背景");
		_subtitleBackgroundCheckbox.Toggled += _ => { if (!_loading) SaveSettings(); };
		page.AddChild(_subtitleBackgroundCheckbox);
	}

	// ========== 通用控件 ==========

	private static Label CreateSectionLabel(string text)
	{
		var label = new Label { Text = text };
		SonderTheme.ApplyToLabel(label, SonderTheme.FontSizeBody);
		return label;
	}

	/// <summary>下拉框改为纸页风格，替换默认深灰主题。</summary>
	private static void ApplyPaperDropdownStyle(OptionButton option)
	{
		var style = new StyleBoxFlat
		{
			BgColor = new Color(1, 1, 1, 0.5f),
			BorderColor = new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, 0.35f),
			CornerRadiusTopLeft = SonderTheme.CornerRadiusSmall,
			CornerRadiusTopRight = SonderTheme.CornerRadiusSmall,
			CornerRadiusBottomLeft = SonderTheme.CornerRadiusSmall,
			CornerRadiusBottomRight = SonderTheme.CornerRadiusSmall,
			ContentMarginLeft = SonderTheme.SpacingMedium,
			ContentMarginRight = SonderTheme.SpacingMedium,
			ContentMarginTop = SonderTheme.SpacingSmall,
			ContentMarginBottom = SonderTheme.SpacingSmall
		};
		style.SetBorderWidthAll(1);

		foreach (var state in new[] { "normal", "hover", "pressed", "focus", "disabled" })
		{
			option.AddThemeStyleboxOverride(state, style);
		}
		option.AddThemeColorOverride("font_color", SonderTheme.TextPrimary);
		option.AddThemeColorOverride("font_hover_color", SonderTheme.AccentWarmOrange);
		option.AddThemeColorOverride("font_pressed_color", SonderTheme.AccentWarmOrange);
		option.AddThemeColorOverride("font_focus_color", SonderTheme.TextPrimary);
		option.AddThemeFontSizeOverride("font_size", SonderTheme.FontSizeBody);
	}

	private static CheckBox CreateCheckBox(string text)
	{
		var checkbox = new CheckBox { Text = text };
		checkbox.AddThemeFontSizeOverride("font_size", SonderTheme.FontSizeBody);
		checkbox.AddThemeColorOverride("font_color", SonderTheme.TextPrimary);
		checkbox.AddThemeColorOverride("font_hover_color", SonderTheme.AccentWarmOrange);
		checkbox.AddThemeColorOverride("font_pressed_color", SonderTheme.TextPrimary);
		return checkbox;
	}

	/// <summary>滑杆行（图稿 08）：左标签、右数值，下方暖橘轨道滑杆。</summary>
	private static (HSlider Slider, Control Row) CreateSliderRow(
		string label, double min, double max, double step, Func<double, string> format)
	{
		var column = new VBoxContainer();
		column.AddThemeConstantOverride("separation", (int)SonderTheme.SpacingSmall);

		var header = new HBoxContainer();
		column.AddChild(header);

		var nameLabel = new Label { Text = label };
		SonderTheme.ApplyToLabel(nameLabel, SonderTheme.FontSizeBody);
		header.AddChild(nameLabel);

		header.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });

		var valueLabel = new Label();
		SonderTheme.ApplyToLabel(valueLabel, SonderTheme.FontSizeBody, SonderTheme.TextSecondary);
		header.AddChild(valueLabel);

		var slider = new HSlider
		{
			MinValue = min,
			MaxValue = max,
			Step = step,
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			CustomMinimumSize = new Vector2(0, 20)
		};

		// 轨道：浅铅笔线；已填充部分：暖橘
		var track = new StyleBoxFlat
		{
			BgColor = new Color(SonderTheme.PencilLine.R, SonderTheme.PencilLine.G, SonderTheme.PencilLine.B, 0.18f),
			CornerRadiusTopLeft = 3,
			CornerRadiusTopRight = 3,
			CornerRadiusBottomLeft = 3,
			CornerRadiusBottomRight = 3,
			ContentMarginTop = 3,
			ContentMarginBottom = 3
		};
		var fill = new StyleBoxFlat
		{
			BgColor = SonderTheme.AccentWarmOrange,
			CornerRadiusTopLeft = 3,
			CornerRadiusTopRight = 3,
			CornerRadiusBottomLeft = 3,
			CornerRadiusBottomRight = 3,
			ContentMarginTop = 3,
			ContentMarginBottom = 3
		};
		slider.AddThemeStyleboxOverride("slider", track);
		slider.AddThemeStyleboxOverride("grabber_area", fill);
		slider.AddThemeStyleboxOverride("grabber_area_highlight", fill);

		valueLabel.Text = format(slider.Value);
		slider.ValueChanged += v => valueLabel.Text = format(v);
		column.AddChild(slider);

		return (slider, column);
	}

	// ========== 打开 / 关闭 / 持久化 ==========

	public void Open()
	{
		Visible = true;
		LoadSettings();
		RefreshPresetCards();
	}

	private void CloseAndSave()
	{
		SaveSettings();
		Visible = false;
	}

	private void OnResetConfirmed()
	{
		_loading = true;
		_followStoryCheckbox.SetPressedNoSignal(true);
		FindFilterController()?.SetPlayerChoice(FilterPresetController.FollowStory);
		_brightnessSlider.Value = 100;
		_resolutionOption.Selected = 0;
		_resolutionOption.Disabled = false;
		_fullscreenCheckbox.SetPressedNoSignal(false);
		Core.DisplayManager.Apply(fullscreen: false, resolutionIndex: 0);
		_masterVolumeSlider.Value = 100;
		_musicVolumeSlider.Value = 100;
		_ambientVolumeSlider.Value = 100;
		_narratorVolumeSlider.Value = 100;
		_uiVolumeSlider.Value = 100;
		_mouseSensitivitySlider.Value = 1.0;
		_invertYCheckbox.SetPressedNoSignal(false);
		_textSpeedSlider.Value = 2;
		_autoPlayCheckbox.SetPressedNoSignal(false);
		_reduceMotionCheckbox.SetPressedNoSignal(false);
		_outlineStrengthSlider.Value = 1;
		_subtitleBackgroundCheckbox.SetPressedNoSignal(true);
		_loading = false;

		SaveSettings();
		RefreshPresetCards();
	}

	private void SaveSettings()
	{
		var config = new ConfigFile();
		config.Load("user://settings.cfg"); // 保留其他系统写入的键（如滤镜解锁通知）

		config.SetValue("display", "fullscreen", _fullscreenCheckbox.ButtonPressed);
		config.SetValue("display", "resolution_index", _resolutionOption.Selected);
		config.SetValue("display", "brightness", _brightnessSlider.Value / 100.0);
		// visual_style 由 FilterPresetController 负责写入

		config.SetValue("audio", "master_volume", _masterVolumeSlider.Value);
		config.SetValue("audio", "music_volume", _musicVolumeSlider.Value);
		config.SetValue("audio", "ambient_volume", _ambientVolumeSlider.Value);
		config.SetValue("audio", "narrator_volume", _narratorVolumeSlider.Value);
		config.SetValue("audio", "ui_volume", _uiVolumeSlider.Value);

		config.SetValue("controls", "mouse_sensitivity", _mouseSensitivitySlider.Value);
		config.SetValue("controls", "invert_y", _invertYCheckbox.ButtonPressed);

		config.SetValue("accessibility", "text_speed", _textSpeedSlider.Value);
		config.SetValue("accessibility", "auto_play", _autoPlayCheckbox.ButtonPressed);
		config.SetValue("accessibility", "reduce_motion", _reduceMotionCheckbox.ButtonPressed);
		config.SetValue("accessibility", "outline_strength", _outlineStrengthSlider.Value);
		config.SetValue("accessibility", "subtitle_background", _subtitleBackgroundCheckbox.ButtonPressed);

		config.Save("user://settings.cfg");
	}

	private void LoadSettings()
	{
		var config = new ConfigFile();
		if (config.Load("user://settings.cfg") != Error.Ok)
		{
			RefreshPresetCards();
			return;
		}

		_loading = true;

		_fullscreenCheckbox.SetPressedNoSignal((bool)config.GetValue("display", "fullscreen", false));
		_resolutionOption.Selected = (int)config.GetValue("display", "resolution_index", 0);
		_resolutionOption.Disabled = _fullscreenCheckbox.ButtonPressed;
		_brightnessSlider.Value = (double)config.GetValue("display", "brightness", 1.0) * 100.0;

		_masterVolumeSlider.Value = (double)config.GetValue("audio", "master_volume", 100.0);
		_musicVolumeSlider.Value = (double)config.GetValue("audio", "music_volume", 100.0);
		_ambientVolumeSlider.Value = (double)config.GetValue("audio", "ambient_volume", 100.0);
		_narratorVolumeSlider.Value = (double)config.GetValue("audio", "narrator_volume", 100.0);
		_uiVolumeSlider.Value = (double)config.GetValue("audio", "ui_volume", 100.0);

		_mouseSensitivitySlider.Value = (double)config.GetValue("controls", "mouse_sensitivity", 1.0);
		_invertYCheckbox.SetPressedNoSignal((bool)config.GetValue("controls", "invert_y", false));

		_textSpeedSlider.Value = (double)config.GetValue("accessibility", "text_speed", 2.0);
		_autoPlayCheckbox.SetPressedNoSignal((bool)config.GetValue("accessibility", "auto_play", false));
		_reduceMotionCheckbox.SetPressedNoSignal((bool)config.GetValue("accessibility", "reduce_motion", false));
		_outlineStrengthSlider.Value = (double)config.GetValue("accessibility", "outline_strength", 1.0);
		_subtitleBackgroundCheckbox.SetPressedNoSignal((bool)config.GetValue("accessibility", "subtitle_background", true));

		_loading = false;
		RefreshPresetCards();
	}

	public override void _Input(InputEvent @event)
	{
		if (Visible && @event.IsActionPressed("ui_cancel"))
		{
			CloseAndSave();
			GetViewport().SetInputAsHandled();
		}
	}
}
