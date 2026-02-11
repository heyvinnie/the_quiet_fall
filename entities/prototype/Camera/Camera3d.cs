using Godot;
using System;

public partial class Camera3d : Camera3D
{
  [Export]
  public int LocalDistance { get; set; } = 100;
  public override void _EnterTree()
  {
    Projection = ProjectionType.Orthogonal;
    Size = 12;
    Near = 0.5f;
    Far = 4000f;
    TranslateObjectLocal(new Vector3(0, 0, LocalDistance));
  }

  // Called when the node enters the scene tree for the first time.
  public override void _Ready()
  {
    MakeCurrent();
  }

  // Called every frame. 'delta' is the elapsed time since the previous frame.
  public override void _Process(double delta)
  {
  }
}
