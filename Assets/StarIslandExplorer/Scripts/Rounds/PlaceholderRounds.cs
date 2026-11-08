/// <summary>Generic "pick one of three pictures" screen for rounds whose art is not designed yet.</summary>
public sealed class PlaceholderChoiceRound : RoundView
{
    readonly string instruction;

    public PlaceholderChoiceRound(string instruction)
    {
        this.instruction = instruction;
    }

    protected override void Build()
    {
        PlaceholderPanel();
        Ui.Label(instruction + "\n[PLACEHOLDER ITEM]", Stage, 28);
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            PlaceholderOption("صورة مؤقتة " + (n + 1), n, () => Host.RecordInteraction("placeholder option " + (n + 1)));
        }
    }
}

/// <summary>Generic "listen, then pick the matching recording" screen (e.g. Close Star Echoes).</summary>
public sealed class PlaceholderAudioChoiceRound : RoundView
{
    protected override void Build()
    {
        Ui.Label("استمع ثم اختر التسجيل المطابق\n[PLACEHOLDER ITEM]", Stage, 28);
        for (int i = 0; i < 3; i++)
        {
            int n = i;
            PlaceholderOption("صوت مؤقت " + (n + 1), n, () => Host.PlayPlaceholderAudio(n));
        }
    }
}
