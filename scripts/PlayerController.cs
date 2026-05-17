using Godot;

public partial class PlayerController : CharacterBody3D
{
    [ExportGroup("References")]
    [Export] private CharacterVisual _visual;

    [ExportGroup("Mouse look")]
    [Export] private float MouseSensitivity = 0.002f;

    [Export] private float PitchMin = -Mathf.Pi / 2f;

    [Export] private float PitchMax = Mathf.Pi / 2f;

    [Export] private float SpineLookYawWeight = 0f;

    [ExportGroup("Movement")]
    [Export] private float MoveSpeed    = 5f;
    [Export] private float JumpVelocity = 5f;
    [Export] private float Gravity      = 15f;

    private Camera3D _camera;
    private float _pitch;
    private Vector2 _spineLook;
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;

        if (_visual == null)
            GD.PrintErr("_visual is not assigned in the Inspector.");

        _camera = new Camera3D();
        _camera.Name = "PlayerCamera";
        
        if (_visual != null)
        {
            _visual.AttachToCameraBone(_camera);
        }
        else
        {
            AddChild(_camera); 
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
        {
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                ? Input.MouseModeEnum.Visible
                : Input.MouseModeEnum.Captured;
        }

        if (Input.MouseMode != Input.MouseModeEnum.Captured) return;
        if (@event is InputEventMouseMotion motion)
            HandleMouseMotion(motion.Relative);
    }

    public override void _PhysicsProcess(double delta)
    {
        ApplyGravityAndJump((float)delta);
        ApplyMovement();
        MoveAndSlide();
    }

    private void HandleMouseMotion(Vector2 relative)
    {
        float yawDelta   = -relative.X * MouseSensitivity;
        float pitchDelta = -relative.Y * MouseSensitivity;

        RotateY(yawDelta);

        _pitch = Mathf.Clamp(_pitch - pitchDelta, PitchMin, PitchMax);

        _spineLook.Y = _pitch;
        _visual?.SetLookDirection(_spineLook);
    }

    private void ApplyGravityAndJump(float delta)
    {
        Vector3 vel = Velocity;

        if (!IsOnFloor())
        {
            vel.Y -= Gravity * delta;
        }
        else if (Input.IsActionJustPressed("jump")) 
        {
            vel.Y = JumpVelocity;
        }

        Velocity = vel;
    }

    private void ApplyMovement()
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");

        Vector3 forward = -GlobalBasis.Z;
        Vector3 right   = GlobalBasis.X;
        Vector3 wishDir = (forward * -input.Y + right * input.X).Normalized();

        Vector3 vel = Velocity;
        vel.X = -wishDir.X * MoveSpeed;
        vel.Z = -wishDir.Z * MoveSpeed;
        Velocity = vel;
    }
}