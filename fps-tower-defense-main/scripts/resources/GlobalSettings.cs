using Godot;

public partial class GlobalSettings : Node
{
    public static GlobalSettings Instance { get; private set; }

    public int mouseSensitivity;
    public int fieldOfView;
    public bool debugDisplay;


    public override void _Ready()
    {
        Instance = this;
    }


    public override void _Process(double delta)
    {




        base._Process(delta);
    }
}