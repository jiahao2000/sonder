using Godot;

namespace Sonder.ThirdPerson;

public partial class ThirdPersonCameraRig : Node3D
{
    [Export] public NodePath TargetPath { get; set; } = new NodePath();
    [Export] public float Distance { get; set; } = 3.5f;
    [Export] public float Height { get; set; } = 1.8f;
    [Export] public float FollowSharpness { get; set; } = 10.0f;
    [Export] public float RotationSnapSpeed { get; set; } = 3.0f;  // 摄像机自动吸附速度

    private Node3D? _target;
    private ThirdPersonPlayer? _player;
    private Camera3D _camera = null!;
    private float _yaw = 0f;
    private float _pitch = -10f;
    private bool _isMouseControlling = false;  // 是否正在用鼠标控制

    public float MouseSensitivity { get; set; } = 0.002f;
    public bool InvertY { get; set; }

    public override void _Ready()
    {
        _target = GetNodeOrNull<Node3D>(TargetPath);
        _player = _target as ThirdPersonPlayer;

        _camera = new Camera3D
        {
            Current = true,
            Far = 100.0f
        };
        AddChild(_camera);

        Input.MouseMode = Input.MouseModeEnum.Captured;

        // 从设置加载鼠标灵敏度
        LoadMouseSensitivity();

        // 初始化摄像机偏航角为人物的朝向
        if (_player != null)
        {
            _yaw = Mathf.RadToDeg(_player.Rotation.Y + Mathf.Pi);
        }

        UpdateCameraPosition();

        GD.Print($"CameraRig ready: distance={Distance}, height={Height}, sensitivity={MouseSensitivity}");
    }

    private void LoadMouseSensitivity()
    {
        var config = new ConfigFile();
        var err = config.Load("user://settings.cfg");
        if (err == Error.Ok)
        {
            // settings.cfg 存的是倍率（0.1~5.0），换算成弧度系数
            MouseSensitivity = (float)(double)config.GetValue("controls", "mouse_sensitivity", 1.0) * 0.002f;
            InvertY = (bool)config.GetValue("controls", "invert_y", false);
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            _yaw -= mouseMotion.Relative.X * MouseSensitivity;
            _pitch -= mouseMotion.Relative.Y * MouseSensitivity * (InvertY ? -1f : 1f);
            _pitch = Mathf.Clamp(_pitch, -80f, 80f);

            _isMouseControlling = true;  // 标记正在用鼠标控制

            // 将偏航角传递给玩家
            if (_player != null)
            {
                _player.CameraYaw = Mathf.DegToRad(_yaw);
            }
        }
        // 注意：Esc 由暂停菜单统一处理，这里不再切换鼠标捕获状态
    }

    public override void _Process(double delta)
    {
        // 如果玩家静止且鼠标没有在控制，将摄像机吸附到人物背后
        if (_player != null && _player.AnimationState == PlayerAnimationState.Idle && _isMouseControlling)
        {
            // 计算人物背后的目标偏航角
            float targetYaw = Mathf.RadToDeg(_player.Rotation.Y + Mathf.Pi);

            // 平滑插值到目标角度
            _yaw = Mathf.LerpAngle(_yaw, targetYaw, RotationSnapSpeed * (float)delta);

            // 检查是否已经接近目标角度
            if (Mathf.Abs(Mathf.AngleDifference(_yaw, targetYaw)) < 1.0f)
            {
                _isMouseControlling = false;  // 吸附完成
            }
        }

        // 更新玩家的摄像机偏航角
        if (_player != null)
        {
            _player.CameraYaw = Mathf.DegToRad(_yaw);
        }

        UpdateCameraPosition();
    }

    private void UpdateCameraPosition()
    {
        if (_target == null)
        {
            return;
        }

        var offsetRotation = new Vector3(Mathf.DegToRad(_pitch), Mathf.DegToRad(_yaw), 0);
        var rotationBasis = Basis.FromEuler(offsetRotation);
        var offset = rotationBasis * new Vector3(0, 0, Distance);

        var targetPos = _target.GlobalPosition + new Vector3(0, Height, 0);
        var desiredPos = targetPos + offset;

        // 射线检测，避免摄像机被障碍物遮挡
        var spaceState = GetWorld3D().DirectSpaceState;
        var query = PhysicsRayQueryParameters3D.Create(targetPos, desiredPos);

        // 排除玩家（如果玩家有 CollisionObject3D）
        if (_player is CollisionObject3D collisionObject)
        {
            query.Exclude = new Godot.Collections.Array<Rid> { collisionObject.GetRid() };
        }

        var result = spaceState.IntersectRay(query);

        Vector3 finalPos;
        if (result.Count > 0)
        {
            // 如果有碰撞，将摄像机放在碰撞点稍微靠前的位置
            var hitPosition = (Vector3)result["position"];
            var direction = (targetPos - desiredPos).Normalized();
            finalPos = hitPosition + direction * 0.2f; // 偏移0.2单位避免贴太近
        }
        else
        {
            finalPos = desiredPos;
        }

        GlobalPosition = GlobalPosition.Lerp(finalPos, FollowSharpness * (float)GetProcessDeltaTime());
        _camera.LookAt(targetPos, Vector3.Up);
    }
}
