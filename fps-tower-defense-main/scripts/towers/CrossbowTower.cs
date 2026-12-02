using Godot;
using System;
using System.Collections.Generic;

public partial class CrossbowTower : Node3D
{
    [Export] Area3D collisionRadius;
    [Export] Node3D crossbowNode;
    [Export] Node3D projectileFirePoint;

    List<Enemy> enemiesInRadius;
    List<Enemy> sortedEnemyList;

    float timeSinceLastFired;
    [Export] float firingInterval;
    [Export] int damage;

    Node3D furthestAlongEnemy;

    [ExportCategory("Audio Data")]
    [Export] AudioStream[] ShotSFX;

    public override void _Ready()
    {
        enemiesInRadius = new List<Enemy>();
        sortedEnemyList = new List<Enemy>();

        collisionRadius.BodyEntered += OnBodyEntered;
        collisionRadius.BodyExited += OnBodyExited;
    }

    public override void _Process(double delta)
    {
        timeSinceLastFired += (float)delta;

        if (timeSinceLastFired >= firingInterval - (Globals.Instance.g_debugAddedTurretSpeed))
        {
            timeSinceLastFired = 0f;

            SortEnemyListByProgress(enemiesInRadius);

            if (sortedEnemyList.Count > 0)
            {
                furthestAlongEnemy = sortedEnemyList[0];
                Enemy enemy = furthestAlongEnemy as Enemy;

                if (enemy != null)
                {
                    Node3D targetPoint = furthestAlongEnemy.GetNode<Node3D>("ProjectileTarget");
                    crossbowNode.LookAt(targetPoint.GlobalTransform.Origin, Vector3.Up);
                    enemy.DamageHealth(damage + Globals.Instance.g_debugAddedTurretDamage);

                    // Select a randomized sound effect to play
                    PlayShotSfx();
                }
            }
        }

        base._Process(delta);
    }

    void PlayShotSfx() {
        Random random = new Random();
        AudioManager audio = GetNode<AudioManager>("/root/Audio");

        if (ShotSFX.Length > 0) {
            audio.PlaySFX(ShotSFX[random.Next(0, ShotSFX.Length)]);
        }
    }

    void SortEnemyListByProgress(List<Enemy> f_enemyListSorted)
    {
        if (f_enemyListSorted.Count == 0)
            return;

        f_enemyListSorted.Sort((a, b) => b.remainingDistance.CompareTo(a.remainingDistance));
        sortedEnemyList = f_enemyListSorted;
    }

    private void OnBodyEntered(Node3D body)
    {
        TrackEnemy(Enemy.SearchValidEnemy(body));
    }

    private void OnBodyExited(Node3D body)
    {
        IgnoreEnemy(Enemy.SearchValidEnemy(body));
    }

    private void TrackEnemy(Enemy enemy) {
        if (enemy != null && !enemiesInRadius.Contains(enemy)) {
            enemiesInRadius.Add(enemy);
        }
    }

    private void IgnoreEnemy(Enemy enemy) {
        if (enemy != null && enemiesInRadius.Contains(enemy)) {
            enemiesInRadius.Remove(enemy);
        }
    }
}
