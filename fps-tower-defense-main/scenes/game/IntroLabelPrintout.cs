using Godot;
using System.Threading.Tasks;

public partial class IntroLabelPrintout : Control
{
    [Export] public Label Label1;
    [Export] public Label Label2;
    [Export] public Label Label3;
    [Export] public Label Label4;

    private string label1Text;
    private string label2Text;
    private string label3Text;
    private string label4Text;

    private bool printingDone = false;
    private bool printCalled = false;

    [Export] public float PrintSpeed = 0.05f; // seconds per character
    [Export] public AudioStreamPlayer TypingSound;

    public override void _Ready()
    {
        base._Ready();

        // Save original texts
        label1Text = Label1.Text;
        label2Text = Label2.Text;
        label3Text = Label3.Text;
        label4Text = Label4.Text;

        // Clear visible text so labels start empty
        Label1.Text = "";
        Label2.Text = "";
        Label3.Text = "";
        Label4.Text = "";
    }

    public override void _Process(double delta)
    {
        if (!printCalled)
        {
            printCalled = true;
            _ = PrintAllLabelsSequentially();
        }

        if (printingDone && Input.IsKeyPressed(Key.Enter))
        {
            AudioManager audio = GetNode<AudioManager>("/root/Audio");
            audio.MusicVolumeLinear = 0.15f;
            GD.Print("ENTER HIT");
            GetTree().ChangeSceneToFile("scenes/game/MainGameScene.tscn");
        }

        base._Process(delta);
    }

    public async Task PrintTextOnLabel(Label label, string text)
    {
        label.Text = ""; // clear text first

        if (TypingSound != null && !TypingSound.Playing)
            TypingSound.Play();

        foreach (char c in text)
        {
            label.Text += c;
            await Task.Delay((int)(PrintSpeed * 1000));
        }

        if (TypingSound != null && TypingSound.Playing)
            TypingSound.Stop();
    }


    public async Task PrintAllLabelsSequentially()
    {
        await PrintTextOnLabel(Label1, label1Text);

        await Task.Delay(1000);
        await PrintTextOnLabel(Label2, label2Text);

        await Task.Delay(1000);
        await PrintTextOnLabel(Label3, label3Text);

        await Task.Delay(3000);
        await PrintTextOnLabel(Label4, label4Text);

        printingDone = true;
    }
}
