using Godot;
using System;
using System.Collections.Generic;

public partial class IceTower : Node3D
{
    [Export] Area3D collisionRadius;
    [Export] Node3D IceNode;


    List<Enemy> enemiesInRadius;
    List<Enemy> sortedEnemyList;

    float timeSinceLastFired;
    [Export] float firingInterval;
    [Export] int slowAmount;

    Node3D furthestAlongEnemy;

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
                    IceNode.LookAt(targetPoint.GlobalTransform.Origin, Vector3.Up);
                    enemy.SlowSpeed(slowAmount);
                }
            }
        }

        base._Process(delta);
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
        TrackEnemy(NearestValidEnemy(body));
    }

    private void OnBodyExited(Node3D body)
    {
        IgnoreEnemy(NearestValidEnemy(body));
    }

    private Enemy NearestValidEnemy(Node3D node) {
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
