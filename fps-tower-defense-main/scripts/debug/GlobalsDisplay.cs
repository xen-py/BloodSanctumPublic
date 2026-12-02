using Godot;
using System;

public partial class GlobalsDisplay : Label
{

    public override void _Process(double delta)
    {
        string debugText =      $@"(DEBUG VARIABLE LISTING)
        Waves Elapsed: ({Globals.Instance.g_NightsElapsed}).
        Souls Purified: ({Globals.Instance.g_SoulsPurified}).
        Current Divinity: ({Globals.Instance.g_CurrentDivinity}).
        Relic Health: ({Globals.Instance.g_RelicHealth}).";

        this.Text = debugText;
        base._Process(delta);
    }

}
