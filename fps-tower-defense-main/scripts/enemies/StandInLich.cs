using Godot;
using System;

public partial class StandInLich : Node3D
{
    [ExportCategory("Animations")]
    [Export] AnimationPlayer AnimationPlayer;
    [Export] string FloatLoop;

    public override void _Ready()
    {
        if (AnimationPlayer == null) return;

        if (FloatLoop != null && FloatLoop != "") {
            AnimationPlayer.Play(FloatLoop);
        }
    }
}
