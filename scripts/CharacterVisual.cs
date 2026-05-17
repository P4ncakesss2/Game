using Godot;

public partial class CharacterVisual : Node3D
{
    [ExportGroup("Camera Attachment")]
    [Export] private string CameraBone = "Head_2";
    
    [Export] private Vector3 CameraOffset = new Vector3(0f, 0.25f, 0.1f);
    [Export] private Vector3 CameraRotationDegrees = new Vector3(0f, 180f, 0f); 

    [ExportGroup("Spine bones (pitch only)")]
    [Export] private Godot.Collections.Dictionary<string, Vector2> LookBones = new()
    {
        {"Hips_2",    new Vector2(0f, 0.2f)},
        {"Stomach_2", new Vector2(0f, 0.2f)},
        {"Thorax_2",  new Vector2(0f, 0.2f)},
        {"Neck_2", new Vector2(0f, 0.2f)},
        {"Head_2", new Vector2(0f, 0.2f)}
    };

    [ExportGroup("Head / neck bones (pitch + yaw)")]
    [Export] private Godot.Collections.Dictionary<string, Vector2> HeadLookBones = new()
    {
        {"Neck_2", new Vector2(0.5f, 0.5f)},
        {"Head_2", new Vector2(0.5f, 0.5f)}
    };

    public Skeleton3D Skeleton { get; private set; }
    private LookModifier _lookModifier;

    public override void _Ready()
    {
        Skeleton = FindChildOfType<Skeleton3D>(this);
        if (Skeleton == null)
        {
            GD.PrintErr($"No Skeleton3D found under '{Name}'.");
            return;
        }

        _lookModifier = new LookModifier();
        Skeleton.AddChild(_lookModifier);
        _lookModifier.Init(LookBones, HeadLookBones);
    }

    public void SetLookDirection(Vector2 dir)     => _lookModifier?.SetLookDirection(dir);
    public void SetHeadLookDirection(Vector2 dir) => _lookModifier?.SetHeadLookDirection(dir);

    public void AttachToCameraBone(Node3D node)
    {
        if (Skeleton == null) return;

        BoneAttachment3D attachment = new BoneAttachment3D
        {
            BoneName = CameraBone,
            Name = "CameraAttachment"
        };

        Skeleton.AddChild(attachment);
        attachment.AddChild(node);

        node.Position = CameraOffset;
        node.RotationDegrees = CameraRotationDegrees;
    }

    private static T FindChildOfType<T>(Node node) where T : Node
    {
        foreach (Node child in node.GetChildren())
        {
            if (child is T match) return match;
            T result = FindChildOfType<T>(child);
            if (result != null) return result;
        }
        return null;
    }
}