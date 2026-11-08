using System.Collections.Generic;

/// <summary>Everything measured while a child works on one item, across all of its tries.</summary>
public sealed class ItemAttempt
{
    readonly List<string> choices = new List<string>();

    public int Tries => choices.Count;
    public bool? FirstCorrect { get; private set; }
    public bool? LastCorrect { get; private set; }

    /// <summary>Time on task. Pauses and feedback screens are excluded by the caller.</summary>
    public float ActiveSeconds { get; private set; }
    public float FirstTrySeconds { get; private set; }

    public int Listens;
    public int Hints;
    public int WrongTaps;

    /// <summary>Each try in order, 1-based option numbers ("placed" for drag answers), e.g. "2|1".</summary>
    public string ChoiceTrail => string.Join("|", choices);

    public void Tick(float seconds) { ActiveSeconds += seconds; }

    public void RecordTry(int chosenIndex, bool? correct)
    {
        if (Tries == 0)
        {
            FirstCorrect = correct;
            FirstTrySeconds = ActiveSeconds;
        }
        choices.Add(chosenIndex < 0 ? "placed" : (chosenIndex + 1).ToString());
        LastCorrect = correct;
    }
}
