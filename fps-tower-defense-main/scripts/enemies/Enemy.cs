using Godot;
using System;

public partial class Enemy : CharacterBody3D
{
	[ExportCategory("Gameplay Stats")]
    [Export] int maxHealth;
    [Export] float currentSpeed;
    private float originalSpeed;
    [Export] int killValue;
    public float remainingDistance { get; set; }

    

    public int health { get; set; }
    public bool killed { get; set; }
    [Export] public int damage;

    [ExportCategory("Pathfinding Configuration")]
    [Export] public NavigationRegion3D NavRegion;

    [ExportCategory("Audio Data")]
    [Export] AudioStream[] DeathSFX;

    


    [ExportCategory("Animations")]
    [Export] AnimationPlayer AnimationPlayer;
    [Export] string WalkAnimation;
    [Export] string AttackAnimation;
    [Export] string DieAnimation;

    [ExportCategory("ETC")]
    [Export] MeshInstance3D zombieMesh;
    private Material originalMaterial;
    private Timer slowTimer;

    [Signal]
    public delegate void EnemyDiedEventHandler(Enemy enemy);

    Label3D healthLabel;
    private NavigationAgent3D navAgent;
    private ClimbAssist climbAssist;

    public override void _Ready()
    {
        killed = false;
        if (originalMaterial != null) {
            originalMaterial = zombieMesh.GetActiveMaterial(0);
        }

        slowTimer = GetNode<Timer>("SlowTimer");
        slowTimer.Timeout += () => OnSlowTimerTimeout();

        climbAssist = GetNode<ClimbAssist>("ClimbAssist");

        // Initialize pathfinding
        navAgent = GetNode<NavigationAgent3D>("NavigationAgent3D");

        navAgent.TargetPosition = new Vector3(-45f, 3.3f, 0f);

        // Start animations
        InitializeAnimations();

        health = maxHealth;
        healthLabel = GetNode("HealthDisplay") as Label3D;
        UpdateHealthLabel();

        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        // Unundying the dead
        if (killed) return;

        // Query the navigation agent to set the movement this frame
        if (!navAgent.IsNavigationFinished()) {
            Vector3 target = navAgent.GetNextPathPosition();
            Vector3 direction = target - GlobalPosition;

            direction = direction.Normalized();

            if (GlobalPosition.DistanceTo(target) > 0.5f) {
                LookAt(target * new Vector3(1, 0, 1) + new Vector3(0, GlobalPosition.Y, 0));
            }

            Vector3 desired = direction * (currentSpeed + Globals.Instance.g_debugAddedEnemySpeed) * new Vector3(1, 0, 1);
            desired.Y = -0.981f;

            Velocity = desired;

            climbAssist.MoveTarget(delta, Velocity);

        } else {
            Globals.Instance.g_RelicHealth -= damage;
            MarkDead();
        }

        // Update Animation
        if (AnimationPlayer != null) {
            AnimationPlayer.SpeedScale = currentSpeed;
        }

        MoveAndSlide();

        if (health <= 0) {
            MarkDead();
        }

        base._Process(delta);
    }

    public void MarkDead() {
        killed = true;

        // Give the player souls, with a bonus for earlier kills
        float progressMultiplier = 1.0f + Mathf.Clamp(GlobalPosition.DistanceTo(navAgent.TargetPosition), 10f, 200f) / 100.0f;
        int scaledKillValue = Mathf.CeilToInt(killValue * progressMultiplier);
        Globals.Instance.g_CurrentDivinity += (scaledKillValue + Globals.Instance.g_debugAddedEnemyPoints);

        // Select a randomized sound effect to play
        Random random = new Random();
        AudioManager audio = GetNode<AudioManager>("/root/Audio");

        if (DeathSFX.Length > 0) {
            audio.PlaySFX(DeathSFX[random.Next(0, DeathSFX.Length)]);
        }

        // Play the death animation
        if (AnimationPlayer != null && DieAnimation != null && DieAnimation != "") {
            AnimationPlayer.Play(DieAnimation);
        }

        // Disable collision and body detection
        CollisionLayer = 0;

        Globals.Instance.g_TotalKills++;

        EmitSignal("EnemyDied", this); // Use string, not SignalName. This is easier i find?
    }

    /// <summary>
    /// Damage the health of this particular enemy. 
    /// </summary>
    /// <param name="damage">The damage to inflict.</param>
    /// <returns></returns>
    public void DamageHealth(int f_damage)
    {
        health -= f_damage;
        UpdateHealthLabel();
    }

    /// <summary>
    /// Damage the health of this particular enemy. 
    /// </summary>
    /// <param name="damage">The damage to inflict.</param>
    /// <returns></returns>
    public void SlowSpeed(int seconds)
    {
        if (slowTimer.IsStopped())
        {
            originalSpeed = currentSpeed;
            currentSpeed = originalSpeed / 2;
            slowTimer.WaitTime = seconds;
            slowTimer.Start();
            var material = (StandardMaterial3D)zombieMesh.GetActiveMaterial(0).Duplicate();
            material.AlbedoColor = new Color(0.5f, 0.5f, 1f); // Light blue
            zombieMesh.MaterialOverride = material;
        }

    }



    private void OnSlowTimerTimeout()
    {
        currentSpeed = originalSpeed;
        zombieMesh.MaterialOverride = null;
    }

    /// <summary>
    /// Returns the current health of the enemy.
    /// </summary>
    /// <returns></returns>
    public int GetCurrentHealth()
    {
        return health;
    }

    /// <summary>
    /// Sets the current speed of the enemy.
    /// </summary>
    /// <param name="f_speed">The speed to set.</param>
    /// <returns></returns>
    public void SetSpeed(int f_speed)
    {
        currentSpeed = f_speed;
    }

    void UpdateHealthLabel()
    {
        if (healthLabel != null)
            healthLabel.Text = $"HP: {health}/{maxHealth}";
    }

    private void InitializeAnimations() {
        if (AnimationPlayer == null) return;

        if (WalkAnimation != null && WalkAnimation != "") {
            AnimationPlayer.Play(WalkAnimation);
        }

        if (DieAnimation != null && DieAnimation != "") {
            AnimationPlayer.AnimationFinished += (StringName animName) => {
                if (animName.Equals(DieAnimation)) QueueFree();
            };
        }
    }

    static public Enemy SearchValidEnemy(Node3D node) {
        // We received a valid enemy object
        if (node.IsInGroup("Enemies") && node is Enemy) {
            return node as Enemy;
        }

        // The node comes from a scene with a top-level enemy object
        Node owner = node.GetOwner();
        if (owner != null && owner.IsInGroup("Enemies") && owner is Enemy) {
            return node.GetOwner() as Enemy;
        }

        // No rules found an enemy
        return null;
    }

}
