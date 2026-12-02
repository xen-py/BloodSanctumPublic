using Godot;
using System;

public partial class CandleFlickering : OmniLight3D
{
    /// <summary>
    /// The minimum amount of energy the candle can have.
    /// </summary>
    [Export] public float MinEnergy = 0.5f;
    /// <summary>
    /// The maximum amount of energy the candle can have.
    /// </summary>
    [Export] public float MaxEnergy = 1.5f;
    /// <summary>
    /// The speed at which it flickers. This is in seconds.
    /// </summary>
    [Export] public float FlickerSpeed = 0.05f;

    private float _timePassed = 0f;
    private Random _rand = new Random();

    public override void _Process(double delta)
    {
        _timePassed += (float)delta;
        if (_timePassed >= FlickerSpeed)
        {
            _timePassed = 0f;
            // Random float between MinEnergy and MaxEnergy
            float newEnergy = (float)(_rand.NextDouble() * (MaxEnergy - MinEnergy) + MinEnergy);
            this.LightEnergy = newEnergy;
        }
    }
}
