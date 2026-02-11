using Godot;

public partial class CameraPivot : Node3D
{
    private Player _player;

    public override void _EnterTree()
    {
        GetTree().NodeAdded += OnNodeAdded;
        GetTree().NodeRemoved += OnNodeRemoved; // optional
    }

    public override void _Ready()
    {
        // Catch the case where the player already exists before we subscribed.
        _player = GetTree().GetFirstNodeInGroup("player") as Player;
    }

    public override void _Process(double delta)
    {
        if (_player == null) return;

        GlobalPosition = _player.GlobalPosition;
    }

    public override void _ExitTree()
    {
        // Always unsubscribe.
        GetTree().NodeAdded -= OnNodeAdded;
        GetTree().NodeRemoved -= OnNodeRemoved;
    }

    private void OnNodeAdded(Node node)
    {
        if (_player != null) return;
        if (node.IsInGroup("player"))
        {
            _player = node as Player;
            GD.Print("Player found and assigned to CameraPivot.");
        }
    }

    private void OnNodeRemoved(Node node)
    {
        if (node == _player)
            _player = null;
    }
}