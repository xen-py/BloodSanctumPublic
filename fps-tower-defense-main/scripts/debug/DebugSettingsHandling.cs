using Godot;
using System;

public partial class DebugSettingsHandling : Panel
{
    private SpinBox divinitySetter;
    private SpinBox relicHealth;
    private SpinBox enemySpeed;
    private SpinBox enemyPoints;
    private SpinBox turretSpeed;
    private SpinBox turretDamage;


    private Button resetSettingsBtn;
    private Button applySettingsBtn;
    private CheckButton toggleFogBtn;
    private CheckButton renderFullbrightBtn;

    private WorldEnvironment currentEnv;


    public override void _Ready()
    {
        divinitySetter = GetNode("CurrentDivinityInput") as SpinBox;
        relicHealth = GetNode("RelicHealth") as SpinBox;
        enemyPoints = GetNode("ExtraEnemyPoints") as SpinBox;
        enemySpeed = GetNode("ExtraEnemySpeed") as SpinBox;
        turretDamage = GetNode("ExtraTurretDamage") as SpinBox;
        turretSpeed = GetNode("ExtraTurretSpeed") as SpinBox;

        resetSettingsBtn = GetNode("ResetDebugSettingsButton") as Button;
        resetSettingsBtn.Pressed += () => resetSettingsPressed();
        applySettingsBtn = GetNode("ApplyDebugSettingsButton") as Button;
        applySettingsBtn.Pressed += () => applySettingsPressed();

        toggleFogBtn = GetNode("FogToggle") as CheckButton;
        toggleFogBtn.Pressed += () => FogToggle();

        currentEnv = GetNode("/root/MainGameScene/MainEnvironment") as WorldEnvironment;

        base._Ready();
    }

    public override void _Process(double delta)
    {

   

        base._Process(delta);
    }


    private void FogToggle()
    {
        currentEnv.Environment.FogEnabled = !currentEnv.Environment.FogEnabled;
    }


    private void applySettingsPressed()
    {
        Globals.Instance.g_CurrentDivinity = (int)divinitySetter.Value;
        Globals.Instance.g_debugAddedEnemySpeed = (int)enemySpeed.Value;
        Globals.Instance.g_debugAddedTurretDamage = (int)turretDamage.Value;
        Globals.Instance.g_debugAddedTurretSpeed = (int)turretSpeed.Value;
        Globals.Instance.g_RelicHealth = (int)relicHealth.Value;
        Globals.Instance.g_debugAddedEnemyPoints = (int)enemyPoints.Value;
        GD.Print("Applied debug tweaks");
    }

    private void resetSettingsPressed()
    {
        Globals.Instance.g_CurrentDivinity = Globals.Instance.g_InitialDivinity;
        Globals.Instance.g_debugAddedEnemySpeed = 0;
        Globals.Instance.g_debugAddedTurretDamage = 0;
        Globals.Instance.g_debugAddedTurretSpeed = 0;
        Globals.Instance.g_debugAddedEnemyPoints = 0;
        Globals.Instance.g_RelicHealth = Globals.Instance.g_InitialRelicHealth;
        GD.Print("Reset debug tweaks");
    }
}
