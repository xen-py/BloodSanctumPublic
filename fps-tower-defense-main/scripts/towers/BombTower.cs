using Godot;
using System;
using System.Linq;
using System.Collections.Generic;

public partial class BombTower : Node3D
{
    [Export] Area3D collisionRadius;
    [Export] Node3D bombNode;

    List<Enemy> enemiesInRadius;

    float chargeTime;
    [Export] float chargeDuration;
    [Export] int damage;

    [Export] AudioStream explosionSfx;

    public override void _Ready()
    {
        enemiesInRadius = new List<Enemy>();

        collisionRadius.BodyEntered += OnBodyEntered;
        collisionRadius.BodyExited += OnBodyExited;
    }

    public override void _Process(double delta) {
        bombNode.Scale = 2f * (Vector3.One + 2f * (chargeTime / chargeDuration) * Vector3.One);

        bombNode.RotateY(2f * (float)Math.PI / 90f);

        base._Process(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        // Charge up while enemies are nearby, and defuse slowly while they aren't
        if (enemiesInRadius.Count > 0)
        {
            chargeTime += (float)delta;
        } else {
            chargeTime -= (float)delta / 4;
        }
        chargeTime = Mathf.Max(0, chargeTime);

        // Explosion!!
        if (chargeTime >= chargeDuration - (Globals.Instance.g_debugAddedTurretSpeed))
        {
            chargeTime = 0f;

            // Reverse iterate due to removal
            for (int i = enemiesInRadius.Count; i-- > 0;) {
                Enemy enemy = enemiesInRadius[i];

                enemy.DamageHealth(damage + Globals.Instance.g_debugAddedTurretSpeed);

                // Remove dead enemies
                if (enemy.health < 1) {
                    IgnoreEnemy(enemy);
                }
            }

            AudioManager audio = GetNode<AudioManager>("/root/Audio");

            if (explosionSfx != null) {
                audio.PlaySFX(explosionSfx);
            } else {
                GD.Print("Null Audio!!");
            }
        }

        base._Process(delta);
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
