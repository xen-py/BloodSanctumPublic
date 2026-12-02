using Godot;
using System;

public partial class Credits : Control
{
	[Export] public ScrollContainer CreditsScroll;
	[Export] public float ScrollSpeed = 50f;

	[Export] public Node3D Zombies;
	[Export] public string AnimationName = "ZombieThriller";

	public override void _Ready() {
		if (Zombies != null)
		{
			foreach (Node child in Zombies.GetChildren())
			{
				var zombieNode = child.GetNodeOrNull<Node>("zombie");
				if (zombieNode == null)
					continue;

				var animPlayer = zombieNode.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
				if (animPlayer == null || !animPlayer.HasAnimation(AnimationName))
					continue;

				animPlayer.Play(AnimationName);
			}
		}

		AudioManager audioManager = GetNode<AudioManager>("/root/Audio");

		audioManager.MusicVolumeLinear = 0.15f;
		audioManager.PlaySong("res://audio/music/thriller.wav");
	}

	public override void _Process(double delta)
	{
		if (CreditsScroll != null)
		{
			var offset = CreditsScroll.ScrollVertical;
			CreditsScroll.ScrollVertical = (int)(offset + ScrollSpeed * delta);
		}
	}
}
