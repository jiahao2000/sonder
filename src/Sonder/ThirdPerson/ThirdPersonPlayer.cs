using Godot;
using Sonder.World;

namespace Sonder.ThirdPerson;

public partial class ThirdPersonPlayer : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 4.0f;
    [Export] public float RunSpeed { get; set; } = 6.5f;
    [Export] public float Acceleration { get; set; } = 18.0f;
    [Export] public float RotationSpeed { get; set; } = 12.0f;

    public PlayerAnimationState AnimationState { get; private set; } = PlayerAnimationState.Idle;
    public float CameraYaw { get; set; } = 0f;

    private CharacterModel _model = null!;
    private float _gaitPhase;
    private float _swingAmplitude;
    private float _breathTime;

    public override void _Ready()
    {
        // 碰撞体：底部贴地、顶部盖过头
        AddChild(new CollisionShape3D
        {
            Shape = new CapsuleShape3D { Radius = 0.3f, Height = 1.8f },
            Position = new Vector3(0, 0.9f, 0)
        });

        _model = CharacterModelBuilder.Build(this, new CharacterModelBuilder.Appearance
        {
            Outfit = new Color(0.4f, 0.5f, 0.7f),   // 蓝灰外套
            Pants = new Color(0.3f, 0.3f, 0.4f),
            Skin = new Color(0.95f, 0.87f, 0.8f),
            Hair = new Color(0.25f, 0.2f, 0.18f)
        });
    }

    public override void _PhysicsProcess(double delta)
    {
        var input = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // 根据摄像机方向计算移动方向
        // W/S 基于摄像机朝向的前后，A/D 基于摄像机朝向的左右
        var cameraForward = new Vector3(Mathf.Sin(CameraYaw), 0, Mathf.Cos(CameraYaw));
        var cameraRight = new Vector3(Mathf.Cos(CameraYaw), 0, -Mathf.Sin(CameraYaw));
        var wishDir = (cameraRight * input.X + cameraForward * input.Y).Normalized();

        var speed = Input.IsActionPressed("run") ? RunSpeed : WalkSpeed;

        var targetVelocity = wishDir.LengthSquared() > 0.001f
            ? wishDir * speed
            : Vector3.Zero;

        Velocity = Velocity.Lerp(targetVelocity, Acceleration * (float)delta);
        MoveAndSlide();

        // 人物始终朝向移动方向（如果在移动）
        if (targetVelocity.LengthSquared() > 0.001f)
        {
            var targetRotation = Mathf.Atan2(-wishDir.X, -wishDir.Z);
            Rotation = new Vector3(0, Mathf.LerpAngle(Rotation.Y, targetRotation, RotationSpeed * (float)delta), 0);
        }
        // 停止移动时保持当前朝向

        AnimationState = targetVelocity.LengthSquared() < 0.001f
            ? PlayerAnimationState.Idle
            : Input.IsActionPressed("run") ? PlayerAnimationState.Run : PlayerAnimationState.Walk;

        AnimateModel((float)delta);
    }

    /// <summary>程序化动画：走 / 跑时四肢绕关节摆动，静止时轻微呼吸浮动。</summary>
    private void AnimateModel(float delta)
    {
        _breathTime += delta;

        var (stride, amplitude) = AnimationState switch
        {
            PlayerAnimationState.Run => (11.0f, 0.8f),
            PlayerAnimationState.Walk => (7.5f, 0.55f),
            _ => (0f, 0f)
        };

        if (stride > 0f)
        {
            _gaitPhase += delta * stride;
        }

        // 起步 / 停步时摆幅平滑过渡，避免四肢瞬间归位
        _swingAmplitude = Mathf.Lerp(_swingAmplitude, amplitude, 8f * delta);
        var swing = Mathf.Sin(_gaitPhase) * _swingAmplitude;

        _model.LeftLegPivot.Rotation = new Vector3(swing, 0, 0);
        _model.RightLegPivot.Rotation = new Vector3(-swing, 0, 0);

        // 手臂与同侧腿反相摆动，保留基础外张角
        _model.LeftArmPivot.Rotation = new Vector3(-swing * 0.7f, 0, 0.14f);
        _model.RightArmPivot.Rotation = new Vector3(swing * 0.7f, 0, -0.14f);

        // 待机呼吸：头部极轻微起伏
        var breathOffset = AnimationState == PlayerAnimationState.Idle
            ? Mathf.Sin(_breathTime * 2f) * 0.008f
            : 0f;
        _model.Head.Position = new Vector3(0, 1.72f + breathOffset, 0);
    }
}
