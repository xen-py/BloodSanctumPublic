using Godot;
using System;
using System.Runtime.CompilerServices;

[GlobalClass]
public partial class PlayerController : CharacterBody3D
{
	public delegate void PlaceObjectDelegate(Vector3 worldPosition, Vector3 placementNormal);
	public event PlaceObjectDelegate PlaceObject;

	[Export] public float Speed = 5.0f;
	[Export] public float MaxSpeed = 50.0f;
	[Export] public float MouseSensitivity = 1f;
	[Export] public float PlayerInteractionReach = 50.0f;

	private int sprinting = 0;

	private bool lanternActive = false;
	private OmniLight3D lantern;

	private Vector3 spawnLocation;

	private Node3D cameraPivot;
	private Camera3D camera;
	private float pitch = 0f;
	private float delta_yaw = 0f;

	private CharacterBody3D playerBody;
	private Priest theHolyArms;
	private RayCast3D interactRaycast;
	private Vector2 camPivotRotate = new Vector2();
	float tempDelta = 0f;

	private bool placementModeEnabled = false;


	public override void _Ready()
	{
		// Configure node references
		theHolyArms = GetNode<Priest>("CameraPivot/PlayerCam/Priest");

		cameraPivot = GetNode<Node3D>("CameraPivot");
		camera = GetNode<Camera3D>("CameraPivot/PlayerCam");
		interactRaycast = GetNode<RayCast3D>("CameraPivot/PlayerCam/InteractRaycast");

		lantern = GetNode("CameraPivot/PlayerLantern") as OmniLight3D;
		lantern.Hide(); // just for the player because we want it to be off initially.

		Input.MouseMode = Input.MouseModeEnum.Captured;

		/* Save the player's initial position for respawning on exiting level 
		bounds */
		spawnLocation = Position;

		// The raycast will need to ignore its parented colliders
		interactRaycast.AddException(this);

		theHolyArms.HitScanPlease += DoHitscan;

		base._Ready();
	}

	// Now, to get mouse movement we want to capture any unhandled input events and check if it is the mouse move event.
	public override void _Input(InputEvent @event)
	{
		float renderDelta = (float) GetProcessDeltaTime();

		if (@event is InputEventMouseButton) {
			InputEventMouseButton buttonEvent = @event as InputEventMouseButton;

			HandleMouseButton(buttonEvent);
		}
		
		// Accumulate rotation for the camera when the player moves the mouse, but wait for _Process to avoid tearing
		if (Input.MouseMode == Input.MouseModeEnum.Captured
		&& @event is InputEventMouseMotion mouseEvent)
		{
			// Relative.X is the position relative to the last frame. This way we can get consistent movement. ScreenRelative also scales with resolution and will not break the camera.
			delta_yaw += -mouseEvent.ScreenRelative.X * MouseSensitivity * renderDelta;

			// Set up the pitch to be added to the camera pivot. Obviously clamp it so you can't look infinitely up or down lol.
			pitch -= mouseEvent.Relative.Y * MouseSensitivity * renderDelta;
			pitch = Mathf.Clamp(pitch, Mathf.DegToRad(-90), Mathf.DegToRad(90));

			// Update the hitscan location to fit user window coords
			_RawMousePos = (@event as InputEventMouseMotion).Position;
		}

		base._UnhandledInput(@event);
	}


	public override void _Process(double delta)
	{
		// Update the camera for each render frame
		camera.Rotation = new Vector3(pitch, 0, 0);
		RotateY(delta_yaw);  // RotateY is an inherited member from Node3D. In this case, we are rotating the scripts parent, the PlayerBody object.
		delta_yaw = 0;

		if (Input.IsActionJustPressed("toggle_lantern"))
		{
			if (!lanternActive) { lantern.Show(); lanternActive = true; GD.Print("SHOW LANTERN"); }
			else if (lanternActive) { lantern.Hide(); lanternActive = false; GD.Print("HIDE LANTERN"); }
		}

		base._Process(delta);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsKeyPressed(Key.Shift))
		{
			sprinting = 1;
		}
		else
		{
			sprinting = 0;
		}

		// Update player position
		Vector2 inputVector = Input.GetVector(
			"move_left", "move_right",
			"move_forward", "move_backward");

		UpdateHorizontalVelocity(delta, inputVector);
		UpdateVerticalVelocity(delta);

		// Respawn the player if they exit the level
		if (Position.Y < -100.0f) {
			Velocity = Vector3.Zero;
			Position = spawnLocation;
		}

		base._PhysicsProcess(delta);
	}

	private void UpdateVerticalVelocity(double Delta) {

		Velocity = new Vector3(Velocity.X, -9.81f, Velocity.Z);

		// Enforce a terminal velocity for falling or jumping
		Velocity = new Vector3(Velocity.X, Mathf.Clamp(Velocity.Y, -MaxSpeed, MaxSpeed), Velocity.Z);
	}

	private void UpdateHorizontalVelocity(double Delta, Vector2 InputVector) {

		/* Map the InputVector's horizontal and vertical components into a 
		direction normal in world space aligned with the player's horizontal 
		plane of movement */
		Vector3 direction = new Vector3(InputVector.X, 0, InputVector.Y);

		// We just multiply these two together and we have local relative movement! Very cool.
		Vector3 localDirection = (Transform.Basis * direction).Normalized();

		// Update the player's velocity
		Velocity = new Vector3(localDirection.X * (Speed + (sprinting * (2 * Speed))), Velocity.Y, localDirection.Z * (Speed + (sprinting * (2 * Speed))) );
	}

	/// <summary>
	/// Handles the raycast and our players potential interaction with objects.
	/// </summary>
	/// <param name="f_InteractRaycast"></param>
	private void InteractHandler(RayCast3D f_InteractRaycast)
	{
		if (f_InteractRaycast.GetCollider() != null)
		{
			PlaceObject?.Invoke(f_InteractRaycast.GetCollisionPoint(), f_InteractRaycast.GetCollisionNormal());
		}
	}

	private void HandleMouseButton(InputEventMouseButton buttonEvent) {
		bool isLeftClick = buttonEvent.ButtonIndex == MouseButton.Left && buttonEvent.Pressed;
		bool isRightClick = buttonEvent.ButtonIndex == MouseButton.Right && buttonEvent.Pressed;

		/* Re-enable mouse capture on clicking into the window, but don't 
		handle further actions */
		if (isLeftClick && Input.MouseMode != Input.MouseModeEnum.Captured) {
			Input.MouseMode = Input.MouseModeEnum.Captured;
			return;
		}

		if (isLeftClick) InteractHandler(interactRaycast);

		
		if (isLeftClick) theHolyArms.FirePistol();

		if (isRightClick && theHolyArms.PistolDrawn) theHolyArms.HidePistol();
		///maybe add a sleep or an anim/event finished before playing the .Pray
		if (isRightClick && !theHolyArms.PistolDrawn) theHolyArms.Pray();
		///Praying anim feels abit rushed so maybe pause and hold halfway through

	}

	private Vector2 _RawMousePos;

	private void DoHitscan() {
		PhysicsDirectSpaceState3D space = GetWorld3D().DirectSpaceState;

		Vector3 origin = camera.ProjectRayOrigin(_RawMousePos);
		PhysicsRayQueryParameters3D query = new PhysicsRayQueryParameters3D() {
			From = origin,
			To = origin + camera.ProjectRayNormal(_RawMousePos) * 1000
		};
		query.Exclude.Add(GetRid());

		var result = space.IntersectRay(query);
		if (result.Count > 0) {
			Enemy hit = Enemy.SearchValidEnemy((Node3D)result["collider"]);
			if (hit != null) {
				hit.DamageHealth(5);
			}
		}
	}
}
