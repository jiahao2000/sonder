using Godot;
using Sonder.Content;
using Sonder.Core;
using System.Collections.Generic;
using System.Linq;

namespace Sonder.UI;

/// <summary>
/// 碎片编排板（规格 4.4 / 图稿 04）：
/// 大幅漂浮纸页，圆形碎片节点 + 暖橘铅笔连线。
/// 点选两个节点建立连线，点击连线撤销，点空白取消选中；
/// 失败线条褪色散开、无惩罚，三次失败后突出未连接节点。
/// </summary>
public partial class ArrangementBoardOverlay : Control
{
    [Signal] public delegate void SolvedEventHandler(string strangerId);

    private StrangerData? _currentStranger;
    private string? _selectedId;
    private readonly HashSet<(string, string)> _playerEdges = new();
    private readonly Dictionary<string, Button> _nodes = new();
    private int _failCount;

    private Panel _paper = null!;
    private Control _nodeLayer = null!;
    private LineLayer _lineLayer = null!;
    private Label _titleLabel = null!;
    private Label _hintLabel = null!;
    private Button _submitButton = null!;

    private const float NodeDiameter = 130f;

    public override void _Ready()
    {
        AnchorRight = 1.0f;
        AnchorBottom = 1.0f;
        Visible = false;
        MouseFilter = MouseFilterEnum.Stop;

        var dim = new ColorRect
        {
            Color = new Color(0.05f, 0.06f, 0.08f, 0.4f),
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(dim);

        // 大幅纸页：四周留 6% 边距
        _paper = new Panel
        {
            AnchorLeft = 0.06f,
            AnchorTop = 0.06f,
            AnchorRight = 0.94f,
            AnchorBottom = 0.94f
        };
        _paper.AddThemeStyleboxOverride("panel", SonderTheme.CreatePaperPanel());
        AddChild(_paper);

        // 点击纸页空白处取消选中
        _paper.GuiInput += OnPaperInput;

        _titleLabel = new Label
        {
            Position = new Vector2(48, 36)
        };
        SonderTheme.ApplyToLabel(_titleLabel, SonderTheme.FontSizeHeading);
        _paper.AddChild(_titleLabel);

        _hintLabel = new Label
        {
            Position = new Vector2(48, 88)
        };
        SonderTheme.ApplyToLabel(_hintLabel, SonderTheme.FontSizeSmall, SonderTheme.TextSecondary);
        _paper.AddChild(_hintLabel);

        // 连线层在节点层下面
        _lineLayer = new LineLayer
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Pass
        };
        _lineLayer.EdgeClicked += OnEdgeClicked;
        _paper.AddChild(_lineLayer);

        _nodeLayer = new Control
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Pass
        };
        _paper.AddChild(_nodeLayer);

        // 底部居中提交按钮（图稿 04："读一读这段故事"）
        _submitButton = new Button
        {
            Text = "读一读这段故事",
            AnchorLeft = 0.5f,
            AnchorRight = 0.5f,
            AnchorTop = 1.0f,
            AnchorBottom = 1.0f,
            OffsetLeft = -120,
            OffsetRight = 120,
            OffsetTop = -72,
            OffsetBottom = -28,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Begin
        };
        SonderTheme.ApplyToButton(_submitButton, SonderTheme.FontSizeBody);
        _submitButton.AddThemeColorOverride("font_color", SonderTheme.AccentWarmOrange);
        _submitButton.Pressed += OnSubmitPressed;
        _paper.AddChild(_submitButton);
    }

    public void Open(StrangerData stranger)
    {
        if (Visible)
        {
            return;
        }

        _currentStranger = stranger;
        _selectedId = null;
        _playerEdges.Clear();
        _nodes.Clear();
        _failCount = 0;
        Visible = true;

        _titleLabel.Text = stranger.DisplayName;
        _hintLabel.Text = "依照你理解的顺序，连接这些片段";

        foreach (var child in _nodeLayer.GetChildren())
        {
            child.QueueFree();
        }

        // 节点均匀散布在纸页中部（椭圆环形布局，错开高度避免机械感）
        int count = stranger.Fragments.Count;
        for (int i = 0; i < count; i++)
        {
            var fragment = stranger.Fragments[i];
            float angle = Mathf.Tau * i / count - Mathf.Pi / 2f;
            var anchor = new Vector2(
                0.5f + 0.34f * Mathf.Cos(angle),
                0.52f + 0.26f * Mathf.Sin(angle) + (i % 2 == 0 ? 0.02f : -0.02f));

            var node = CreateNode(fragment, anchor);
            _nodes[fragment.Id] = node;
            _nodeLayer.AddChild(node);
        }

        RefreshLines();
        UpdateSubmitState();
    }

    public void Close()
    {
        Visible = false;
    }

    private Button CreateNode(FragmentData fragment, Vector2 anchor)
    {
        var half = NodeDiameter / 2f;
        var node = new Button
        {
            AnchorLeft = anchor.X,
            AnchorRight = anchor.X,
            AnchorTop = anchor.Y,
            AnchorBottom = anchor.Y,
            OffsetLeft = -half,
            OffsetRight = half,
            OffsetTop = -half,
            OffsetBottom = half,
            GrowHorizontal = GrowDirection.Both,
            GrowVertical = GrowDirection.Both
        };
        ApplyNodeStyle(node, selected: false);
        node.AddThemeStyleboxOverride("focus", new StyleBoxEmpty());

        var center = new CenterContainer
        {
            AnchorRight = 1.0f,
            AnchorBottom = 1.0f,
            MouseFilter = MouseFilterEnum.Ignore
        };
        node.AddChild(center);

        var content = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        content.AddThemeConstantOverride("separation", 6);
        center.AddChild(content);

        var text = new Label
        {
            Text = fragment.Text,
            HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(NodeDiameter - 34, 0)
        };
        SonderTheme.ApplyToLabel(text, SonderTheme.FontSizeCaption, SonderTheme.TextPrimary);
        content.AddChild(text);

        var type = new Label
        {
            Text = SonderTheme.FragmentTypeName(fragment.Type),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        SonderTheme.ApplyToLabel(type, SonderTheme.FontSizeCaption, SonderTheme.AccentWarmOrange);
        content.AddChild(type);

        node.Pressed += () => OnNodeClicked(fragment.Id);
        return node;
    }

    private static void ApplyNodeStyle(Button node, bool selected)
    {
        node.AddThemeStyleboxOverride("normal", SonderTheme.CreateCircleChip(NodeDiameter, selected));
        node.AddThemeStyleboxOverride("hover", SonderTheme.CreateCircleChip(NodeDiameter, selected: true));
        node.AddThemeStyleboxOverride("pressed", SonderTheme.CreateCircleChip(NodeDiameter, selected: true));
    }

    private void OnNodeClicked(string fragmentId)
    {
        if (_selectedId == null)
        {
            SetSelected(fragmentId);
        }
        else if (_selectedId == fragmentId)
        {
            SetSelected(null);
        }
        else
        {
            var edge = Normalize(_selectedId, fragmentId);
            if (!_playerEdges.Remove(edge))
            {
                _playerEdges.Add(edge);
            }
            SetSelected(null);
            RefreshLines();
            UpdateSubmitState();
        }
    }

    private void OnEdgeClicked(string a, string b)
    {
        // 点击已有连线撤销
        _playerEdges.Remove(Normalize(a, b));
        RefreshLines();
        UpdateSubmitState();
    }

    private void OnPaperInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
        {
            SetSelected(null);
        }
    }

    private void SetSelected(string? fragmentId)
    {
        if (_selectedId != null && _nodes.TryGetValue(_selectedId, out var previous))
        {
            ApplyNodeStyle(previous, selected: false);
        }

        _selectedId = fragmentId;

        if (fragmentId != null && _nodes.TryGetValue(fragmentId, out var node))
        {
            ApplyNodeStyle(node, selected: true);
        }
    }

    private void OnSubmitPressed()
    {
        if (_currentStranger == null || _playerEdges.Count == 0)
        {
            return;
        }

        var correctEdges = _currentStranger.CorrectEdges
            .Select(e => (e[0], e[1]))
            .ToArray();

        if (GraphMatch.EdgesMatch(_playerEdges, correctEdges))
        {
            Visible = false;
            EmitSignal(SignalName.Solved, _currentStranger.Id);
            return;
        }

        // 失败：错误线条褪色散开，保留正确线条（规格 4.4）
        _failCount++;
        var correctSet = correctEdges.Select(e => Normalize(e.Item1, e.Item2)).ToHashSet();
        var wrongEdges = _playerEdges.Where(e => !correctSet.Contains(e)).ToList();
        foreach (var edge in wrongEdges)
        {
            _playerEdges.Remove(edge);
        }
        _lineLayer.FadeOutEdges(wrongEdges.Select(EdgePoints).ToList(), then: () =>
        {
            RefreshLines();
            UpdateSubmitState();
        });

        _hintLabel.Text = "这些片段似乎还没有彼此说通";

        // 三次失败后突出尚未建立连接的节点（不直接给答案）
        if (_failCount >= 3)
        {
            var connectedIds = _playerEdges.SelectMany(e => new[] { e.Item1, e.Item2 }).ToHashSet();
            foreach (var (id, node) in _nodes)
            {
                node.Modulate = connectedIds.Contains(id)
                    ? new Color(1, 1, 1, 0.55f)
                    : Colors.White;
            }
            _hintLabel.Text = "这些片段似乎还没有彼此说通——也许从被冷落的碎片开始";
        }
    }

    private void UpdateSubmitState()
    {
        _submitButton.Disabled = _playerEdges.Count == 0;
    }

    private void RefreshLines()
    {
        _lineLayer.SetEdges(_playerEdges
            .Select(e => (e.Item1, e.Item2, EdgePoints(e)))
            .ToList());
    }

    private (Vector2 From, Vector2 To) EdgePoints((string, string) edge)
    {
        var from = NodeCenter(edge.Item1);
        var to = NodeCenter(edge.Item2);
        return (from, to);
    }

    private Vector2 NodeCenter(string fragmentId)
    {
        return _nodes.TryGetValue(fragmentId, out var node)
            ? node.Position + node.Size / 2f
            : Vector2.Zero;
    }

    private static (string, string) Normalize(string a, string b)
    {
        return string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("ui_cancel"))
        {
            Close();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>
    /// 连线绘制层：暖橘铅笔线，支持点击命中撤销、失败褪色动画。
    /// </summary>
    private partial class LineLayer : Control
    {
        [Signal] public delegate void EdgeClickedEventHandler(string a, string b);

        private List<(string A, string B, (Vector2 From, Vector2 To) Points)> _edges = new();
        private List<(Vector2 From, Vector2 To)> _fadingEdges = new();
        private float _fadeAlpha;

        public void SetEdges(List<(string, string, (Vector2, Vector2))> edges)
        {
            _edges = edges;
            QueueRedraw();
        }

        public void FadeOutEdges(List<(Vector2, Vector2)> edges, System.Action then)
        {
            _fadingEdges = edges;
            _fadeAlpha = 1f;
            var tween = CreateTween();
            tween.TweenMethod(Callable.From<float>(alpha =>
            {
                _fadeAlpha = alpha;
                QueueRedraw();
            }), 1f, 0f, 0.45f);
            tween.TweenCallback(Callable.From(() =>
            {
                _fadingEdges.Clear();
                then();
                QueueRedraw();
            }));
        }

        public override void _Draw()
        {
            foreach (var edge in _edges)
            {
                DrawLine(edge.Points.From, edge.Points.To, SonderTheme.AccentWarmOrange, 3f, antialiased: true);
            }

            // 失败褪色中的线（灰褐铅笔色，规格禁止红色）
            var fade = new Color(SonderTheme.FadedLine.R, SonderTheme.FadedLine.G, SonderTheme.FadedLine.B, _fadeAlpha * 0.9f);
            foreach (var edge in _fadingEdges)
            {
                DrawLine(edge.From, edge.To, fade, 3f, antialiased: true);
            }
        }

        public override void _GuiInput(InputEvent @event)
        {
            if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click)
            {
                return;
            }

            foreach (var edge in _edges)
            {
                if (DistanceToSegment(click.Position, edge.Points.From, edge.Points.To) < 10f)
                {
                    EmitSignal(SignalName.EdgeClicked, edge.A, edge.B);
                    AcceptEvent();
                    return;
                }
            }
        }

        private static float DistanceToSegment(Vector2 point, Vector2 a, Vector2 b)
        {
            var ab = b - a;
            var lengthSquared = ab.LengthSquared();
            if (lengthSquared < 0.0001f)
            {
                return point.DistanceTo(a);
            }

            var t = Mathf.Clamp((point - a).Dot(ab) / lengthSquared, 0f, 1f);
            return point.DistanceTo(a + ab * t);
        }
    }
}
