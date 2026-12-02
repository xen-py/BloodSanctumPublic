using Godot;
using System;

public partial class StartGameButton : Label
{

    // Called when the label is clicked
    private void OnLabelMouseInput(InputEvent inputEvent)
    {
        if (inputEvent is InputEventMouseButton mouseEvent)
        {
            // Check if the left mouse button was clicked
            if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
            {
                GetTree().ChangeSceneToFile("res://scenes/TitleScreen.tscn");
            }
        }
    }

}
