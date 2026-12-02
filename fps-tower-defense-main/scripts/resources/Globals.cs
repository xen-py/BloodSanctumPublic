using Godot;
using Godot.Collections;


public partial class Globals : Node
{
    public static Globals Instance { get; private set; }

   

    // Debug variables for us to playtest.
    public int g_debugAddedEnemySpeed = 0;
    public int g_debugAddedEnemyPoints = 0;
    public int g_debugAddedTurretSpeed = 0;
    public int g_debugAddedTurretDamage = 0;


    // Gameplay management variables
    public bool g_nightOver = true;
    public bool g_nightStarted = false;
    public bool g_waveSpawningEnabled = true;
    public bool g_turretPlacementEnabled = false;


    // Stat tracking
    public int g_InitialDivinity = 1000;
    public int g_CurrentDivinity = 1000;
    public int g_TotalKills = 0;
    public int g_NightsElapsed = 0;
    public int g_SoulsPurified = 0;
    public int g_InitialRelicHealth = 100;
    public int g_RelicHealth = 100;

    public Godot.Collections.Array<Node3D> enemySpawnPointList = new Godot.Collections.Array<Node3D>();




    public Node3D currentRoomAttachPoint = null;

    public override void _Ready()
    {
        Instance = this;
    }

    public void ResetRelicHealth()
    {
        Globals.Instance.g_RelicHealth = Globals.Instance.g_InitialRelicHealth;
    }
}