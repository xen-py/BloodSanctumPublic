using Godot;
using System;


public partial class PlacementRaycast : RayCast3D
{


   
	private Camera3D camera;


	UIManager uiManager;


	[Export] float placementTiltTolerance = 0.95f;

	[Export] public PackedScene[] TurretPrefabs;
	[Export] public int[] TurretPrices;
	[Export] public int SelectedTurretIndex = 0;

	// THESE MATERIALS ARE USED FOR OUR TURRET PLACEMENT BOX
	[Export] public Material ValidPlacementMaterial;
	[Export] public Material InvalidPlacementMaterial;

	public override void _Ready()
	{
		uiManager = GetNode("/root/MainGameScene/UI") as UIManager;
		camera = GetViewport().GetCamera3D();

	  

		base._Ready();
	}


	public override void _Process(double delta)
	{

		if (Input.IsActionJustPressed("TogglePlacement"))
		{
			Globals.Instance.g_turretPlacementEnabled = !Globals.Instance.g_turretPlacementEnabled;
		}

		// Hotbar movement so we can select which turret we wanna use!
		if (Input.IsActionJustPressed("HotbarRight"))
		{
			SelectedTurretIndex++;
			SelectedTurretIndex = Mathf.Clamp(SelectedTurretIndex, 0, 2);
			GD.Print($"SELECTED TURRET: {SelectedTurretIndex}");
		}

		else if (Input.IsActionJustPressed("HotbarLeft"))
		{
			SelectedTurretIndex--;
			SelectedTurretIndex = Mathf.Clamp(SelectedTurretIndex, 0, 2);
			GD.Print($"SELECTED TURRET: {SelectedTurretIndex}");
		}
		uiManager.HotbarSelection(SelectedTurretIndex);


		if (this.IsColliding() && Globals.Instance.g_turretPlacementEnabled)
		{

			// Here we check if it's actually a node, and if it's in the Floor group. That way we filter all other colliders, and we only do all these checks when it's on a floor collider
			//if (this.GetCollider() is Node colliderNode && !colliderNode.IsInGroup("BasicRoomGeometry")) { return; }

			Vector3 collisionPoint = this.GetCollisionPoint();

			// Dot product code to check if it's flat! YAY!!!!
			Vector3 normalAtCollisionPoint = this.GetCollisionNormal();
			float collisionPointFlatness = normalAtCollisionPoint.Dot(Vector3.Up);
			//if (collisionPointFlatness < placementTiltTolerance) return; // WAY too tilted for turret placement

			// We make our shape query now!
			PhysicsShapeQueryParameters3D physShapeQueryCheck = new PhysicsShapeQueryParameters3D();

			// this is so confusing, i hate doing vector math
			var up = normalAtCollisionPoint;
			var forward = camera.GlobalTransform.Basis.Z; // Get the rotation of camera!
			var right = forward.Cross(up).Normalized(); // cross product takes x and y gets z, z and x gets y, etc. Put in 2 get the other one, easy
			forward = up.Cross(right).Normalized(); // according to the internet this stops floating point errors when we recalculate it again???
			Basis alignedBasis = new Basis(right, up, forward);
			physShapeQueryCheck.Transform = new Transform3D(alignedBasis, collisionPoint);

			physShapeQueryCheck.Shape = new BoxShape3D(); // we give it a basic shape value here....
			((BoxShape3D)physShapeQueryCheck.Shape).Size = new Vector3(1, 2, 1); // and for some reason we have to cast it to set the size but yknow whatever....

			// and FINALLY AFTER ALL THAT STUFF, OH MY GOD:
			var checkerResults = GetWorld3D().DirectSpaceState.IntersectShape(physShapeQueryCheck, 1); // We check in the world if it intersects!

			var previewBox = GetNode<MeshInstance3D>("/root/MainGameScene/TurretBox");
			// Here we draw our little placement box...
			previewBox.Scale = ((BoxShape3D)physShapeQueryCheck.Shape).Size;

			previewBox.GlobalTransform = new Transform3D(alignedBasis, collisionPoint);

			bool isValidPlacement = true;

			foreach (var result in checkerResults)
			{
				// Convert Variant to Node using Godot's As<T>()
				Node collisionCheckNode = result["collider"].As<Node>();

				// If it's null or not in the allowed group, placement is invalid
				if (collisionCheckNode == null)
				{
					isValidPlacement = false;
					break;
				}
				else { isValidPlacement = true; }
			}

			previewBox.MaterialOverride = isValidPlacement ? ValidPlacementMaterial : InvalidPlacementMaterial;

			// And set the material depending on the results of checking!

			// If we left click, and it's only intersecting with the floor, and we have enough money....
			if (Input.IsActionJustPressed("left_click") && isValidPlacement && Globals.Instance.g_CurrentDivinity >= TurretPrices[SelectedTurretIndex])
			{
				var turret = TurretPrefabs[SelectedTurretIndex].Instantiate<Node3D>();
				// Doing it this way makes it so that our turrets don't shoot from the back of the crossbow, lol.
				turret.GlobalTransform = new Transform3D(turret.GlobalTransform.Basis, collisionPoint);

				GetTree().CurrentScene.AddChild(turret);
				Globals.Instance.g_CurrentDivinity -= TurretPrices[SelectedTurretIndex];
			}
		}

		base._Process(delta);
	}


}
