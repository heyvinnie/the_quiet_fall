using Godot;
using System;

public partial class Player : CharacterBody3D
{
  [Export]
  public int Speed { get; set; } = 12;

  private Vector3 _velocity = Vector3.Zero;

  public override void _EnterTree()
  {
    AddToGroup("player");
    GD.Print("Player : CharacterBody3D added to group 'player'.");
  }

  public override void _PhysicsProcess(double delta)
  {
    Vector3 direction = Vector3.Zero;

    if (Input.IsActionPressed("player_move_right"))
    {
      direction.X += 1;
    }
    if (Input.IsActionPressed("player_move_left"))
    {
      direction.X -= 1;
    }
    if (Input.IsActionPressed("player_move_up"))
    {
      direction.Z -= 1;
    }
    if (Input.IsActionPressed("player_move_down"))
    {
      direction.Z += 1;
    }

    Rotation = new Vector3(0, (float)Math.Atan2(direction.X, direction.Z), 0);

    _velocity = direction.Normalized() * Speed;
    Velocity = _velocity;

    MoveAndSlide();
  }
}
