using Godot;
using Sonder.Content;
using Sonder.Core;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.UI;

/// <summary>
/// 城市星图（规格 4.6 / 图稿 06）：
/// 深夜蓝绿画布上的人物星点。已读人物点亮并显示姓名，
/// 未读人物是微弱空星。依次点击两个人物星点尝试建立联系；
/// 连接成功转为暖橘并显示"交集"文字。支持拖拽平移、滚轮缩放。
/// </summary>
public partial class StarMapOverlay : Control
{
    [Signal] public delegate void ConnectionUnlockedEventHandler(string connectionId);

    private ContentLibrary? _content;
    private GameProgress? _progress;

    private Control _canvas = null!;
    private MapLineLayer _lineLayer = null!;
    private Label _intersectionLabel = null!;
    private PanelContainer _intersectionPanel = null!;
    private readonly Dictionary<string, StarNode> _stars = new();

    private string? _selectedStrangerId;
    private readonly HashSet<(string, string)> _pendingEdges = new();

    private bool _dragging;
    private float _zoom = 1f;

    // M1 三人的三角布局（画布锚点比例，对应图稿 06）
    private static readonly Dictionary<string, Vector2> StarLayout = new()
    {
        ["old_man"] = new Vector2(0.22f, 0.52f),
        ["art_student"] = new Vector2(0.5f, 0.3f),
        ["clerk"] = new Vector2(0.8f, 0.6f)
    };

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        var background = new ColorRect
        {
            Color = SonderTheme.NightCanvas,
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(background);

        // 可平移缩放的画布
        _canvas = new Control { MouseFilter = MouseFilterEnum.Pass };
        AddChild(_canvas);

        _lineLayer = new MapLineLayer { MouseFilter = MouseFilterEnum.Ignore };
        _canvas.AddChild(_lineLayer);

        // 标题（固定在屏幕上，不随画布移动）
        var title = new Label { Text = "城市星图", Position = new Vector2(40, 30) };
        SonderTheme.ApplyToLabel(title, SonderTheme.FontSizeHeading, SonderTheme.StarGlow);
        AddChild(title);

        var subtitle = new Label
        {
            Text = "那些彼此不知道，却曾短暂相连的人",
            Position = new Vector2(40, 78)
        };
        SonderTheme.ApplyToLabel(subtitle, SonderTheme.FontSizeSmall, SonderTheme.TextOnNight with { A = 0.7f });
        AddChild(subtitle);

        var escHint = new Label
        {
            Text = "Esc · 合上手账",
            AnchorLeft = 1f, AnchorRight = 1f,
            OffsetLeft = -180, OffsetTop = 34,
            GrowHorizontal = GrowDirection.Begin
        };
        SonderTheme.ApplyToLabel(escHint, SonderTheme.FontSizeCaption, SonderTheme.TextOnNight with { A = 0.55f });
        AddChild(escHint);

        // 底部"交集"文字纸条（图稿 06 底部）
        _intersectionPanel = new PanelContainer
        {
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 0.88f,
            AnchorBottom = 0.88f,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Both,
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore
        };
        var chipStyle = new StyleBoxFlat
        {
            BgColor = SonderTheme.PaperBackground,
            CornerRadiusTopLeft = SonderTheme.CornerRadiusMedium,
            CornerRadiusTopRight = SonderTheme.CornerRadiusMedium,
            CornerRadiusBottomLeft = SonderTheme.CornerRadiusMedium,
            CornerRadiusBottomRight = SonderTheme.CornerRadiusMedium,
            ContentMarginLeft = SonderTheme.SpacingLarge,
            ContentMarginRight = SonderTheme.SpacingLarge,
            ContentMarginTop = SonderTheme.SpacingSmall,
            ContentMarginBottom = SonderTheme.SpacingSmall
        };
        _intersectionPanel.AddThemeStyleboxOverride("panel", chipStyle);
        AddChild(_intersectionPanel);

        _intersectionLabel = new Label
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(560, 0)
        };
        SonderTheme.ApplyToLabel(_intersectionLabel, SonderTheme.FontSizeSmall, SonderTheme.TextPrimary);
        _intersectionPanel.AddChild(_intersectionLabel);
    }

    public void Open(ContentLibrary content, GameProgress progress)
    {
        if (Visible)
        {
            return;
        }

        _content = content;
        _progress = progress;
        _selectedStrangerId = null;
        _pendingEdges.Clear();
        _canvas.Position = Vector2.Zero;
        _zoom = 1f;
        _canvas.Scale = Vector2.One;
        Visible = true;

        RebuildStars();
        RefreshLines();
        RefreshIntersectionText();
    }

    public void Close()
    {
        Visible = false;
    }

    private void RebuildStars()
    {
        foreach (var star in _stars.Values)
        {
            star.QueueFree();
        }
        _stars.Clear();

        if (_content == null || _progress == null)
        {
            return;
        }

        var viewportSize = GetViewportRect().Size;
        int fallbackIndex = 0;
        foreach (var (id, stranger) in _content.Strangers)
        {
            var anchor = StarLayout.TryGetValue(id, out var fixedAnchor)
                ? fixedAnchor
                : new Vector2(0.3f + 0.2f * fallbackIndex++, 0.75f);

            bool isRead = _progress.IsRead(id);
            var star = new StarNode
            {
                StrangerId = id,
                DisplayName = stranger.DisplayName,
                SceneName = SonderTheme.SceneDisplayName(stranger.SceneId),
                IsRead = isRead,
                Position = anchor * viewportSize
            };
            star.StarClicked += OnStarClicked;
            _stars[id] = star;
            _canvas.AddChild(star);
        }
    }

    private void OnStarClicked(string strangerId)
    {
        if (_progress == null || !_progress.IsRead(strangerId))
        {
            return; // 空星不可连接
        }

        if (_selectedStrangerId == null)
        {
            SetSelected(strangerId);
        }
        else if (_selectedStrangerId == strangerId)
        {
            SetSelected(null);
        }
        else
        {
            var edge = Normalize(_selectedStrangerId, strangerId);
            if (!_pendingEdges.Remove(edge))
            {
                _pendingEdges.Add(edge);
            }
            SetSelected(null);
            TryValidateConnections();
            RefreshLines();
        }
    }

    private void SetSelected(string? strangerId)
    {
        if (_selectedStrangerId != null && _stars.TryGetValue(_selectedStrangerId, out var previous))
        {
            previous.Selected = false;
        }

        _selectedStrangerId = strangerId;

        if (strangerId != null && _stars.TryGetValue(strangerId, out var star))
        {
            star.Selected = true;
        }
    }

    /// <summary>把碎片级联系数据（"old_man:oranges"）映射为人物级边集合。</summary>
    private static HashSet<(string, string)> PersonEdges(ConnectionData connection)
    {
        return connection.CorrectEdges
            .Select(edge => Normalize(OwnerOf(edge[0]), OwnerOf(edge[1])))
            .Where(edge => edge.Item1 != edge.Item2)
            .ToHashSet();
    }

    private static string OwnerOf(string fragmentRef)
    {
        var index = fragmentRef.IndexOf(':');
        return index > 0 ? fragmentRef[..index] : fragmentRef;
    }

    private void TryValidateConnections()
    {
        if (_content == null || _progress == null)
        {
            return;
        }

        foreach (var (connectionId, connection) in _content.Connections)
        {
            if (_progress.IsConnectionUnlocked(connectionId))
            {
                continue;
            }

            var required = PersonEdges(connection);
            if (required.Count > 0 && required.SetEquals(_pendingEdges))
            {
                _progress.UnlockConnection(connectionId);
                _pendingEdges.Clear();
                RefreshIntersectionText();
                EmitSignal(SignalName.ConnectionUnlocked, connectionId);
                return;
            }
        }
    }

    private void RefreshLines()
    {
        var pending = _pendingEdges
            .Select(e => (StarCenter(e.Item1), StarCenter(e.Item2)))
            .ToList();

        var unlocked = new List<(Vector2, Vector2)>();
        if (_content != null && _progress != null)
        {
            foreach (var (connectionId, connection) in _content.Connections)
            {
                if (!_progress.IsConnectionUnlocked(connectionId))
                {
                    continue;
                }

                unlocked.AddRange(PersonEdges(connection)
                    .Select(e => (StarCenter(e.Item1), StarCenter(e.Item2))));
            }
        }

        _lineLayer.SetLines(pending, unlocked);
    }

    private void RefreshIntersectionText()
    {
        if (_content == null || _progress == null)
        {
            _intersectionPanel.Visible = false;
            return;
        }

        var unlockedConnection = _content.Connections.Values
            .FirstOrDefault(c => _progress.IsConnectionUnlocked(c.Id));

        _intersectionPanel.Visible = unlockedConnection != null;
        if (unlockedConnection != null)
        {
            _intersectionLabel.Text = unlockedConnection.IntersectionText;
        }
    }

    private Vector2 StarCenter(string strangerId)
    {
        // StarNode 在 _Ready 里把自己平移了半个尺寸，中心 = Position + Size/2
        return _stars.TryGetValue(strangerId, out var star)
            ? star.Position + star.Size / 2f
            : Vector2.Zero;
    }

    private static (string, string) Normalize(string a, string b)
    {
        return string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
    }

    public override void _GuiInput(InputEvent @event)
    {
        // 拖动空白处平移画布
        if (@event is InputEventMouseButton mouseButton)
        {
            if (mouseButton.ButtonIndex == MouseButton.Left)
            {
                _dragging = mouseButton.Pressed;
            }
            else if (mouseButton.ButtonIndex == MouseButton.WheelUp && mouseButton.Pressed)
            {
                ApplyZoom(1.1f, mouseButton.Position);
            }
            else if (mouseButton.ButtonIndex == MouseButton.WheelDown && mouseButton.Pressed)
            {
                ApplyZoom(1f / 1.1f, mouseButton.Position);
            }
        }
        else if (@event is InputEventMouseMotion motion && _dragging)
        {
            _canvas.Position += motion.Relative;
        }
    }

    private void ApplyZoom(float factor, Vector2 pivot)
    {
        var newZoom = Mathf.Clamp(_zoom * factor, 0.5f, 2.0f);
        factor = newZoom / _zoom;
        _zoom = newZoom;

        // 以鼠标位置为中心缩放
        _canvas.Position = pivot + (_canvas.Position - pivot) * factor;
        _canvas.Scale = new Vector2(_zoom, _zoom);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("ui_cancel"))
        {
            Close();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>人物星点：光晕 + 星核 + 姓名。未读时是微弱空星。</summary>
    private partial class StarNode : Control
    {
        [Signal] public delegate void StarClickedEventHandler(string strangerId);

        public string StrangerId = "";
        public string DisplayName = "";
        public string SceneName = "";
        public bool IsRead;

        private bool _selected;
        public bool Selected
        {
            get => _selected;
            set { _selected = value; QueueRedraw(); }
        }

        private bool _hovered;

        public override void _Ready()
        {
            // 以星点为中心的点击区域
            Size = new Vector2(120, 120);
            Position -= Size / 2f;
            MouseFilter = MouseFilterEnum.Stop;
            MouseEntered += () => { _hovered = true; QueueRedraw(); };
            MouseExited += () => { _hovered = false; QueueRedraw(); };

            if (IsRead)
            {
                var name = new Label
                {
                    Text = DisplayName,
                    AnchorLeft = 0.5f,
                    AnchorRight = 0.5f,
                    OffsetTop = 74,
                    GrowHorizontal = GrowDirection.Both,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    MouseFilter = MouseFilterEnum.Ignore
                };
                SonderTheme.ApplyToLabel(name, SonderTheme.FontSizeSmall, SonderTheme.TextOnNight);
                AddChild(name);

                var scene = new Label
                {
                    Text = SceneName,
                    AnchorLeft = 0.5f,
                    AnchorRight = 0.5f,
                    OffsetTop = 96,
                    GrowHorizontal = GrowDirection.Both,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    MouseFilter = MouseFilterEnum.Ignore
                };
                SonderTheme.ApplyToLabel(scene, SonderTheme.FontSizeCaption, SonderTheme.TextOnNight with { A = 0.55f });
                AddChild(scene);
            }
        }

        public override void _Draw()
        {
            var center = Size / 2f;

            if (!IsRead)
            {
                // 微弱空星
                DrawCircle(center, 5f, SonderTheme.StarGlow with { A = 0.18f });
                DrawArc(center, 8f, 0, Mathf.Tau, 24, SonderTheme.StarGlow with { A = 0.25f }, 1f);
                return;
            }

            // 光晕（选中/悬停时更亮）
            float glowAlpha = _selected ? 0.4f : _hovered ? 0.28f : 0.16f;
            for (int i = 3; i >= 1; i--)
            {
                DrawCircle(center, 10f + i * 9f, SonderTheme.StarGlow with { A = glowAlpha / (i * 1.6f) });
            }

            // 星核
            var core = _selected ? SonderTheme.AccentWarmOrange : SonderTheme.StarGlow;
            DrawCircle(center, 6f, core);

            if (_selected)
            {
                DrawArc(center, 14f, 0, Mathf.Tau, 32, SonderTheme.AccentWarmOrange, 2f, antialiased: true);
            }
        }

        public override void _GuiInput(InputEvent @event)
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                EmitSignal(SignalName.StarClicked, StrangerId);
                AcceptEvent();
            }
        }
    }

    /// <summary>星图连线层：未验证的线偏灰，已解锁的交集线为暖橘微光。</summary>
    private partial class MapLineLayer : Control
    {
        private List<(Vector2, Vector2)> _pending = new();
        private List<(Vector2, Vector2)> _unlocked = new();

        public void SetLines(List<(Vector2, Vector2)> pending, List<(Vector2, Vector2)> unlocked)
        {
            _pending = pending;
            _unlocked = unlocked;
            QueueRedraw();
        }

        public override void _Draw()
        {
            foreach (var (from, to) in _pending)
            {
                DrawLine(from, to, SonderTheme.StarGlow with { A = 0.45f }, 1.5f, antialiased: true);
            }

            foreach (var (from, to) in _unlocked)
            {
                // 暖橘微光：宽淡线 + 细亮线
                DrawLine(from, to, SonderTheme.AccentWarmOrange with { A = 0.25f }, 5f, antialiased: true);
                DrawLine(from, to, SonderTheme.AccentWarmOrange, 1.8f, antialiased: true);
            }
        }
    }
}
