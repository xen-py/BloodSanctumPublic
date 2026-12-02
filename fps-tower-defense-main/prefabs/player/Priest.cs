using Godot;
using System;

public partial class Priest : Node3D
{
	[Signal]
	public delegate void HitScanPleaseEventHandler();

	public bool PistolDrawn = false;
	private int _PrayStage = 0;
	private bool _FireCooldown;

	[ExportCategory("Arm Animations")]
	[Export] AnimationPlayer armAnimationPlayer;
	[Export] string drawItemAnimation = "";
	[Export] string fireItemAnimation = "";
	[Export] string idleItemAnimation = "";
	[Export] string prayerAnimation = "";
	[Export] TextureRect reticle;

	[ExportCategory("Pistol Animations")]
	[Export] AnimationPlayer pistolAnimationPlayer;
	[Export] string fireAnimation = "";
	[Export] Node3D pistolObject;

	[ExportCategory("Audio")]
	[Export] AudioStream fireSfx;

	public override void _Ready() {
		if (armAnimationPlayer != null) {
			armAnimationPlayer.AnimationFinished += (StringName animName) => {
				QueueNextAnimation(armAnimationPlayer, animName);
			};
		}
	}

	public override void _Process(double delta) {
		reticle.Visible = PistolDrawn;

		// If no animations are playing, default to an idle loop
		if (
			armAnimationPlayer != null
			&& armAnimationPlayer.CurrentAnimation.Equals("")
			&& PistolDrawn)
		{
			TryAnimate(armAnimationPlayer, idleItemAnimation);
		}
	}

	public void ShowPistol() {
		if (PistolDrawn) return;

		TryAnimate(armAnimationPlayer, drawItemAnimation);

		PistolDrawn = true;

		if (pistolObject != null) {
			pistolObject.Visible = true;
		}
	}

	public void HidePistol() {
		if (!PistolDrawn) return;

		TryAnimate(armAnimationPlayer, drawItemAnimation, reversed: true);

		PistolDrawn = false;
	}

	public void FirePistol() {
		if (!PistolDrawn) {
			ShowPistol();
		} else {
			if (!_FireCooldown) {
				_FireCooldown = true;

				AudioManager audio = GetNode<AudioManager>("/root/Audio");

				if (fireSfx != null) {
					audio.PlaySFX(fireSfx);
				}

				TryAnimate(armAnimationPlayer, fireItemAnimation);
				TryAnimate(pistolAnimationPlayer, fireAnimation);

				EmitSignal(SignalName.HitScanPlease);
			}
		}
	}

	public void Pray() {
		TryAnimate(armAnimationPlayer, prayerAnimation);
	}

	private void TryAnimate(AnimationPlayer player, string animationName, bool reversed = false) {
		bool isIdle = player.CurrentAnimation.Equals("") | player.CurrentAnimation.Equals(idleItemAnimation);

		if (player != null && !animationName.Equals("") && isIdle) {
			if (reversed) {
				player.PlayBackwards(animationName);
				return;
			} else {
				player.Play(animationName);
			}
		}
	}

	private void QueueNextAnimation(AnimationPlayer player, string lastAnimationName) {

		// Very basic state machine for playing prayer once, then once in reverse, then returning to drawn state
		if (lastAnimationName.Equals(prayerAnimation)) {
			switch (_PrayStage) {
				case 0:
					TryAnimate(player, lastAnimationName, reversed: true);
					_PrayStage += 1;
					break;
				default:
					_PrayStage = 0;

					if (PistolDrawn) {
						TryAnimate(player, drawItemAnimation);
						if (pistolObject != null ) {
							pistolObject.Visible = true;
						}
					}
					break;
			}
		}

		// Update pistol visibility
		if (lastAnimationName.Equals(drawItemAnimation)
			|| (lastAnimationName.Equals(prayerAnimation) && _PrayStage == 1))
		{
			if (pistolObject != null) {
				pistolObject.Visible = PistolDrawn;
			}
		}

		if (lastAnimationName.Equals(fireItemAnimation)) {
			_FireCooldown = false;
		}
	}
}
