using Godot;
using System;

[GlobalClass]
public partial class SessionData : Resource
{
    [Export] public int NightsElapsed = 0;
    [Export] public int SoulsPurified = 0;

    [Export] public int InitialDivinity = 100;
    [Export] public int currentDivinity = 100;

    [Export] public int currentRelicHealth = 100;
}
