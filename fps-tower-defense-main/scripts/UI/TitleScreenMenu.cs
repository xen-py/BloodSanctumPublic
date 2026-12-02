using Godot;
using System;

public partial class TitleScreenMenu : Control
{

    [Export] public Button startBtn;
    [Export] public Button endBtn;

    private AudioManager audio;
    private const string MENU_CLICK = "res://audio/sfx/menu/toggle/20170101-light-switch-on-80675.mp3";
    private PackedScene gameplayScene = ResourceLoader.Load<PackedScene>("scenes/game/introTextScene.tscn");

    public override void _Ready()
    {
        audio = GetNode<AudioManager>("/root/Audio");
        audio.MusicVolumeLinear = 0.15f;
        audio.SFXVolumeLinear = 0.15f;

        startBtn.Pressed += () => startBtnClick();
        endBtn.Pressed += () => endBtnClick();

        PlayMenuTheme();

        base._Ready();
    }

    private void startBtnClick()
    {
        audio.MusicVolumeLinear = 0;
        audio.PlaySFX(MENU_CLICK);
        GetTree().ChangeSceneToPacked(gameplayScene);
    }

    private void endBtnClick()
    {
        audio.PlaySFX(MENU_CLICK);
        GetTree().Quit(0);
    }

    private void PlayMenuTheme() {
        audio.PlaySong("res://audio/music/menu.mp3");
    }

}
