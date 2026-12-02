using Godot;
using System;

[GlobalClass]
public partial class ClimbAssist : Node3D
{
    [Export] bool AutomaticAssist = true;
    [Export] float AgentRadius = 0.5f;
    [Export] float AgentHeight = 2.0f;
    [Export] public float MaxStepHeight = 0.5f;
    [Export] CharacterBody3D SnapTarget;

    private RayCast3D groundSnapRay;
    private RayCast3D platformSnapRay;

    private bool SnappedToFloorLastFrame = false;
    private bool WasOnFloorLastFrame = false;

    public override void _Ready()
    {
        // Used to correct the player's elevation while navigating
        groundSnapRay = new RayCast3D() {
            Name = "GroundSnapRay",
            Position = new Vector3(0, -1, 0) * AgentHeight / 2f,
            TargetPosition = new Vector3(0, -MaxStepHeight, 0)
        };
        platformSnapRay = new RayCast3D() {
            Name = "PlatformSnapRay",
            Position = new Vector3(0, AgentHeight / 2f, -1.1f * AgentRadius) ,
            TargetPosition = new Vector3(0, -1, 0) * AgentHeight / 2f
        };

        AddChild(groundSnapRay);
        AddChild(platformSnapRay);
    }

    public override void _PhysicsProcess(double Delta) {
        if (AutomaticAssist) MoveTarget(Delta, SnapTarget.Velocity);
    }

    public void MoveTarget(double Delta, Vector3 DesiredVelocity) {
        if (SnapTarget == null) return;

        bool wasSnapped = SnapToPlatform(Delta, DesiredVelocity);

        if (!wasSnapped) {
            SnapTarget.MoveAndSlide();
            wasSnapped = SnapToGround();
        }

        // Cleanup for next frame
        WasOnFloorLastFrame = SnapTarget.IsOnFloor();
        SnappedToFloorLastFrame = wasSnapped;
    }

    private bool IsSurfaceTooSteep(Vector3 SurfaceNormal) {
        return SurfaceNormal.AngleTo(Vector3.Up) > SnapTarget.FloorMaxAngle;
    }

    /// <summary>
    /// Used to predict whether there will be a collision from moving an 
    /// object with a specific velocity
    /// </summary>
    /// <param name="Initial">The starting position of the physics object
    /// </param>
    /// <param name="DesiredVelocity">The distance to sweep for the motion test
    /// </param>
    /// <param name="Result">Provide a `null` if you don't require further 
    /// information, otherwise this will be populated with further info about 
    /// the test</param>
    private bool BodyTestMotion(Transform3D Initial, Vector3 DesiredVelocity, ref PhysicsTestMotionResult3D Result) {
        if (Result == null) Result = new PhysicsTestMotionResult3D();

        PhysicsTestMotionParameters3D testParams = new PhysicsTestMotionParameters3D() {
            From = Initial,
            Motion = DesiredVelocity
        };

        return PhysicsServer3D.BodyTestMotion(SnapTarget.GetRid(), testParams, Result);
    }

    /// <summary>Snap the player to nearby ground while falling down stairs or 
    /// slopes</summary>
    private bool SnapToGround() {
        bool wasSnapped = false;
        bool FloorDetected = groundSnapRay.IsColliding() && !IsSurfaceTooSteep(groundSnapRay.GetCollisionNormal());

        if (!SnapTarget.IsOnFloor()
            && SnapTarget.Velocity.Y <= 0
            && (SnappedToFloorLastFrame || WasOnFloorLastFrame)
            && FloorDetected) {
            PhysicsTestMotionResult3D bodyTestResult = new PhysicsTestMotionResult3D();

            if (BodyTestMotion(SnapTarget.GlobalTransform, new Vector3(0, -MaxStepHeight, 0), ref bodyTestResult)) {
                Vector3 newPosition = SnapTarget.Position;

                newPosition.Y += bodyTestResult.GetTravel().Y;
                SnapTarget.Position = newPosition;

                SnapTarget.ApplyFloorSnap();
                wasSnapped = true;
            }
        }

        return wasSnapped;
    }

    /// <summary>When the player collides with a surface, check if we can nudge
    /// them upwards to allow travel up stairs</summary>
    private bool SnapToPlatform(double Delta, Vector3 DesiredVelocity) {
        if (!SnapTarget.IsOnFloor() && !SnappedToFloorLastFrame) {
            return false;
        }

        Vector3 stepOffset = new Vector3(0, 2 * MaxStepHeight, 0);
        Vector3 expectedMotion = SnapTarget.Velocity * new Vector3(1, 0, 1) * (float)Delta;
        Transform3D expectedTransform = SnapTarget.GlobalTransform.Translated(expectedMotion + stepOffset);
        PhysicsTestMotionResult3D motionCheckResult = new PhysicsTestMotionResult3D();

        if (BodyTestMotion(expectedTransform, -stepOffset, ref motionCheckResult)
            && (motionCheckResult.GetCollider() is StaticBody3D
                || motionCheckResult.GetCollider() is CsgShape3D))
        {
            float measuredStepHeight = (expectedTransform.Origin + motionCheckResult.GetTravel() - SnapTarget.GlobalPosition).Y;

            if (measuredStepHeight > MaxStepHeight
                || measuredStepHeight <= 0.01
                || (motionCheckResult.GetCollisionPoint() - SnapTarget.GlobalPosition).Y > MaxStepHeight)
            {
                return false;
            }

            // Move the platform detection ray into position and ensure the physics engine updates its readings
            platformSnapRay.GlobalPosition = new Vector3(0, MaxStepHeight, 0) + expectedMotion.Normalized() * 0.1f;
            platformSnapRay.GlobalPosition += (
                motionCheckResult.GetCollisionCount() > 0
                ? motionCheckResult.GetCollisionPoint()
                : SnapTarget.GlobalPosition);
            platformSnapRay.ForceRaycastUpdate();

            // Teleport the character upwards to compensate for small platforms
            if (platformSnapRay.IsColliding() && !IsSurfaceTooSteep(platformSnapRay.GetCollisionNormal())) {
                SnapTarget.GlobalPosition = expectedTransform.Origin + motionCheckResult.GetTravel();
                SnapTarget.ApplyFloorSnap();
                SnappedToFloorLastFrame = true;
                return true;
            }
        }

        return false;
    }

}