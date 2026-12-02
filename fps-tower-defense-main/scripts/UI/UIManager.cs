using Godot;
using System;
using System.Threading.Tasks;

public partial class UIManager : Control
{
    public bool nightOverMenuUp = false;
    public bool gameOverMenuUp = false;
    public bool restartEnabled = false;
    public bool settingsMenuEnabled = false;
    public bool debugSettingsEnabled = false;

    private Panel generalSettings;
    private Panel debugSettings;
    [Export] public Control hotBar;
    public Control inGameUI;
    public Control settingsMenu;

    private int lastSelection = 0;  // C# doesn't have static local variables

    [ExportCategory("Various Settings")]
    [Export] public TextureRect arrow1;
    [Export] public TextureRect arrow2;
    [Export] public TextureRect arrow3;
    [Export] public TextureProgressBar relicHealthBar;
    [Export] public Label turretPlacementEnabledLabel;
    [Export] public Label divinityCount;

    [ExportCategory("Audio Data")]
    [Export] AudioStream[] menuBoom;

    private SceneTree sceneTree;

    AudioManager audio;

    private ColorRect nightOverBG;
    private Label nightOverLabel;
    private Label killCounterLabel;
    private Label pressEnterLabel;

    private ColorRect gameOverBG;
    private Label gameOverLabel1;
    private Label gameOverLabel2;
    private Label gameOverLabel3;
    private Label gameOverLabel4;

    private Button quitButton;

    public override void _Ready()
    {
        audio = GetNode<AudioManager>("/root/Audio");
        nightOverBG = GetNode("NextNightOverlay") as ColorRect;
        nightOverLabel = GetNode("NextNightOverlay/NightSurvivedText") as Label;
        killCounterLabel = GetNode("NextNightOverlay/TotalKillCounter") as Label;
        pressEnterLabel = GetNode("NextNightOverlay/PressEnterLabel") as Label;

        gameOverBG = GetNode("GameOverDialog") as ColorRect;
        gameOverLabel1 = GetNode("GameOverDialog/GameOverLabel1") as Label;
        gameOverLabel2 = GetNode("GameOverDialog/GameOverLabel2") as Label;
        gameOverLabel3 = GetNode("GameOverDialog/GameOverLabel3") as Label;
        gameOverLabel4 = GetNode("GameOverDialog/GameOverLabel4") as Label;

        inGameUI = GetNode("InGameUI") as Control;
        settingsMenu = GetNode("SettingsMenu") as Control;
        generalSettings = GetNode("SettingsMenu/Settings") as Panel;
        debugSettings = GetNode("SettingsMenu/DebugSettings") as Panel;

        quitButton = GetNode("SettingsMenu/Settings/QuitButton") as Button;



        inGameUI.Show();
        hotBar.Show();
        settingsMenu.Hide();
        settingsMenuEnabled = false;

        sceneTree = GetTree();

        base._Ready();
    }


    public override void _Process(double delta)
    {

        if (nightOverMenuUp)
        {

            if (Input.IsKeyPressed(Key.Enter))
            {

                if (Globals.Instance.g_NightsElapsed == 3) { GetTree().ChangeSceneToFile("res://scenes/game/credits.tscn"); }

                Globals.Instance.g_waveSpawningEnabled = true;

                
                
                
                nightOverMenuUp = false;
                nightOverLabel.Hide();
                pressEnterLabel.Hide();
                killCounterLabel.Hide();
                nightOverBG.Hide();
            }
            else { return; }

        }
        else if (gameOverMenuUp)
        {

            if (Input.IsKeyPressed (Key.R) && restartEnabled)
            {
                Globals.Instance.ResetRelicHealth();
                sceneTree.Paused = false;
                Input.MouseMode = Input.MouseModeEnum.Visible;
                GetTree().ChangeSceneToFile("res://scenes/game/TitleScreen.tscn");
            }

            return;
        }


        if (Globals.Instance.g_RelicHealth <= 0) { TriggerGameOverScreen(); GD.Print("GAME OVER"); return; }

        // This is in case any statement fails here.
        sceneTree.Paused = false;

        turretPlacementEnabledLabel.Visible = Globals.Instance.g_turretPlacementEnabled;
        relicHealthBar.Value = (int)Globals.Instance.g_RelicHealth;
        divinityCount.Text = ($"{Globals.Instance.g_CurrentDivinity}");

        
        // Cheap and easy way to just quit the game!
        if (quitButton.ButtonPressed)
        {
            GetTree().Quit();
        }

        // This is a custom input so that we dont spam it every frame, lol.
        if (Input.IsActionJustPressed("SettingsToggle"))
        {
            settingsMenuEnabled = !settingsMenuEnabled;
        }

        /* We probably only really wanna check this if we're in the settings menu anyways and it would make no sense
         * if hitting f2 outside of the menu still toggled it */
        if (Input.IsActionJustPressed("DebugSettingsToggle") && settingsMenuEnabled)
        {
            debugSettingsEnabled = !debugSettingsEnabled;
        }


        if (settingsMenuEnabled)
        {
           
            sceneTree.Paused = true;
            inGameUI.Hide();
            Input.MouseMode = Input.MouseModeEnum.Visible;
            settingsMenu.Show();
            
           
        }
        else
        {
            sceneTree.Paused = false;
            inGameUI.Show();
            settingsMenu.Hide();
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }

        if (debugSettingsEnabled) { debugSettings.Show(); } else { debugSettings.Hide(); }

        base._Process(delta);
    }

    public void HotbarSelection(int selection)
    {
        // Update hotbar selection
        TextureRect[] arrows = [arrow1, arrow2, arrow3];

        for (int i = 0; i < arrows.Length; i++)
        {
            if (selection == i)
                arrows[i].Show();
            else
                arrows[i].Hide();
        }

        // Determine whether to play a menu sound
        if (lastSelection != selection)
        {
            AudioManager audioManager = GetNode<AudioManager>("/root/Audio");
            audioManager.PlaySFX("res://audio/sfx/menu/toggle/20170101-light-switch-on-80675.mp3");

            lastSelection = selection;
        }
    }


    public async void TriggerNightOverScreen(bool finalNight)
    {

        if (finalNight)
        {
            sceneTree.Paused = true;
            // enable our audio to play while paused
            audio.SetProcess(true);
            settingsMenuEnabled = false;
            nightOverMenuUp = true;
            nightOverLabel.Hide();
            pressEnterLabel.Hide();
            killCounterLabel.Hide();

            nightOverBG.Show(); // Ensure it's hidden at start

            
            await Task.Delay(1000); // Wait 1 second
            audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
            nightOverLabel.Text = "YOU WIN. CONGRATULATIONS.";
            nightOverLabel.Show();

            await Task.Delay(1000); // Wait 1 second
            killCounterLabel.Show();

            await Task.Delay(1000); // Wait 1 second
            pressEnterLabel.Show();
            audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
            return;
        }
        
        sceneTree.Paused = true;
        // enable our audio to play while paused
        audio.SetProcess(true);
        settingsMenuEnabled = false;
        nightOverMenuUp = true;
        nightOverLabel.Hide();
        pressEnterLabel.Hide();
        killCounterLabel.Hide();

        nightOverBG.Show(); // Ensure it's hidden at start

        await Task.Delay(1000); // Wait 1 second
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
        nightOverLabel.Show();
       

        await Task.Delay(1000); // Wait 1 second
        killCounterLabel.Text = ($"TOTAL KILLS: {Globals.Instance.g_TotalKills}");
        killCounterLabel.Show();
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");

        await Task.Delay(1000); // Wait 1 second
        pressEnterLabel.Show();
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
    }



    public async void TriggerGameOverScreen()
    {
        gameOverMenuUp = true;
        settingsMenuEnabled = false;
        sceneTree.Paused = true;
        // enable our audio to play while paused
        audio.SetProcess(true);
        gameOverLabel1.Hide();
        gameOverLabel2.Hide();
        gameOverLabel3.Hide();
        gameOverLabel4.Hide();
        gameOverBG.Show();


        
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
        gameOverLabel1.Show();


        await Task.Delay(1000); // Wait 1 second
        gameOverLabel2.Show();
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");

        await Task.Delay(1000); // Wait 1 second
        gameOverLabel3.Show();
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");


        await Task.Delay(3000); // Wait 1 second
        gameOverLabel4.Show();
        audio.PlaySFX("res://audio/sfx/menu/NightBoom.mp3");
        restartEnabled = true;

    }

}
