
using Godot;
using System;
using System.Collections.Generic;
using Godot.Collections;
using System.Runtime.CompilerServices;

public partial class GameManager : Node3D
{


    private bool isNightDone = true;
    private bool waveHasStarted = false;
    private bool enemyWavesEnabledCurrently = false;
    private float nightTimer;
    int totalSpawnedEnemiesForCurrentWave;
    int currentNightNum = 0;
    private HashSet<int> triggeredSpawnTimes = new HashSet<int>();

    private float tempDelta;

    EnemySpawnData spawnData;
    private Godot.Collections.Dictionary<string, PackedScene> enemyPrefabs;
    private AudioManager audioManager;
    
    [Export] public Label nightCountLabel;
    [Export] public Label enemyCounterLabel;
    [Export] public Label nightTimerLabel;

    [Export] public Node3D gardenDoor;
    [Export] public Node3D catacombDoor;

    List<Enemy> enemyListForCounts = new List<Enemy>();

    private PackedScene creditsSequence = ResourceLoader.Load<PackedScene>("scenes/game/credits.tscn");


    // The three different possible spawning points of our enemies!
    private Node3D graveyardSpawn;
    private Node3D gardenSpawn;
    private Node3D catacombSpawn;

    private bool room1Added;
    private bool room2Added;
    private bool room3Added;


    private Godot.Collections.Dictionary<int, string> waveDataPaths = new()
    {
        { 1, "res://zombiewaves/WaveOne.tres" },
        { 2, "res://zombiewaves/WaveTwo.tres" },
        { 3, "res://zombiewaves/WaveOne.tres" }
    };

    public override void _Ready()
    {
        audioManager = GetNode<AudioManager>("/root/Audio");

        Globals.Instance.g_waveSpawningEnabled = true;
        Globals.Instance.currentRoomAttachPoint = GetNode("/root/MainGameScene/ChurchCourtyard/AttachmentPoint") as Node3D;

        graveyardSpawn = GetNode("/root/MainGameScene/GraveyardSpawn") as Node3D;
        GD.Print(graveyardSpawn);
        gardenSpawn = GetNode("/root/MainGameScene/GardenSpawn") as Node3D;
        catacombSpawn = GetNode("/root/MainGameScene/CatacombSpawn") as Node3D;



        // Load our different prefabs for our enemies here.
        enemyPrefabs = new() {
            {"zombie", GD.Load<PackedScene>("res://prefabs/enemies/zombie.tscn")},
            {"demon", GD.Load<PackedScene>("res://prefabs/enemies/demon.tscn")},
            {"lich", GD.Load<PackedScene>("res://prefabs/enemies/lich.tscn")}
        };
        base._Ready();
    }

    private void OnEnemyDied(Enemy f_deadEnemy)
    {
        GD.Print("Enemy died and is being removed from list.");
        enemyListForCounts.Remove(f_deadEnemy);
    }

    public override void _Process(double delta)
    {
        // First night, we add the graveyard spawn to the possible spawns
        // Second night, we add our garden
        // Third we add whatever the last room is
        if (currentNightNum == 1 && !room1Added)
        {
            room1Added = true;
            Globals.Instance.enemySpawnPointList.Add(graveyardSpawn);

            GD.Print(Globals.Instance.enemySpawnPointList[0]);
            GD.Print($"Spawnpoint length: {Globals.Instance.enemySpawnPointList.Count}");
        }
        else if (currentNightNum == 2 && !room2Added)
        {
            room2Added = true;
            Globals.Instance.enemySpawnPointList.Add(gardenSpawn);
            gardenDoor.Free();
        }
        else if (currentNightNum == 3 && !room3Added)
        {
            room3Added = true;
            Globals.Instance.enemySpawnPointList.Add(catacombSpawn);
            catacombDoor.Free();
        }

            tempDelta = (float)delta;
    

        // if we are done the previous night and have not started this one
        if (!Globals.Instance.g_nightStarted)
        {
            SetupNight();
            Globals.Instance.g_nightStarted = true;
        }
        else if (Globals.Instance.g_nightStarted)
        {
            if (!Globals.Instance.g_waveSpawningEnabled) { return; }
            WaveSpawner(spawnData);
        }

        base._Process(delta);
    }


    private void SetupNight()
    {
        // if we have spawned the newest room into the game (I.E, here we wait for the room selection script to change this variable
        waveHasStarted = true; // Start the next wave now
        nightTimer = 0;
        currentNightNum++;

        // add to the count of waves in globals.
        Globals.Instance.g_NightsElapsed++;
        GD.Print("Loading data for wave number " + currentNightNum);
        spawnData ??= GD.Load<EnemySpawnData>(waveDataPaths[currentNightNum]);

        nightCountLabel.Text = ($"NIGHT: {currentNightNum}");

        audioManager.MusicVolumeLinear = 0.15f;
        audioManager.PlaySong("res://audio/music/battle.wav");

        audioManager.PlaySFX("res://audio/sfx/Game u.i/zapsplat_church_bells.mp3");
    }


    private void WaveSpawner(EnemySpawnData spawnData)
    {
        enemyCounterLabel.Text = ($"ENEMIES LEFT: {enemyListForCounts.Count}");

        nightTimer += tempDelta;
        nightTimerLabel.Text = ($"NIGHT DURATION: {(int)nightTimer}");

       

        // if we have spawned enough enemies and the list of current enemies is empty then enable the next wave.
        if (triggeredSpawnTimes.Count == spawnData.SpawnList.Count && enemyListForCounts.Count == 0)
        {
            Globals.Instance.g_waveSpawningEnabled = false;
            Globals.Instance.g_nightOver = true;
            Globals.Instance.g_nightStarted = false;
            var ui = GetNode("/root/MainGameScene/UI") as UIManager;
            if (currentNightNum == 3) { ui.TriggerNightOverScreen(true); }
            else { ui.TriggerNightOverScreen(false); }
            triggeredSpawnTimes.Clear();

            GD.Print("Wave finished!");
        }

        foreach (var dataPoint in spawnData.SpawnList)
        {
         
            // cast timer to an int so there's no annoying possible missed spawns. This way we make sure we're hitting these key values.
            if (dataPoint.Key == (int)nightTimer && !triggeredSpawnTimes.Contains(dataPoint.Key))
            {
                var rand = new Random();

                Enemy enemy = (Enemy) enemyPrefabs[dataPoint.Value].Instantiate();

                enemy.NavRegion = (NavigationRegion3D)GetTree().GetNodesInGroup("instanced_regions")[0];
                var index = rand.Next(Globals.Instance.enemySpawnPointList.Count);
                GD.Print($"random num was {index}");
                GD.Print($"list length is {Globals.Instance.enemySpawnPointList.Count}");
                enemy.Position = Globals.Instance.enemySpawnPointList[index].Position;

                AddChild(enemy);

                // This is so each instance is subscribed to this function.
                enemy.EnemyDied += OnEnemyDied;
                enemyListForCounts.Add(enemy);

                GD.Print($"Spawned {enemy.Name} at {enemy.Position}");
                
                triggeredSpawnTimes.Add(dataPoint.Key);
            }
        }
    }



}
