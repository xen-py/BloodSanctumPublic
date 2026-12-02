using Godot;
using Godot.Collections;
using System;
using System.ComponentModel;



[GlobalClass]
[Description]
public partial class EnemySpawnData : Resource
{

    [Export(PropertyHint.MultilineText, "List of enemies to spawn and when")]
    public Dictionary<int, string> SpawnList { get; set; } = new Dictionary<int, string>();

}
