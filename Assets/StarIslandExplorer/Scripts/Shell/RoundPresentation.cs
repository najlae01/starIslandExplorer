using UnityEngine;

/// <summary>Which progress decoration the shell shows in the top-right corner.</summary>
public enum ProgressStyle
{
    /// <summary>Star counter and Simsim's speech plaque (default).</summary>
    Stars,
    /// <summary>Lighthouse badge and a text-free bar that fills item by item.</summary>
    Lighthouse,
}

/// <summary>
/// How the shared shell looks while a round is on screen. Declared once per round in
/// <see cref="RoundCatalog"/>, so neither the shell nor the controller needs to know round ids.
/// </summary>
public sealed class RoundPresentation
{
    /// <summary>Resources path of the full-screen background; null keeps the default sand oasis.</summary>
    public string Background;

    /// <summary>False for rounds that draw their own Simsim, so two owls never appear.</summary>
    public bool ShowShellSimsim = true;

    /// <summary>Optional safe position for Simsim; null keeps the approved Round 8 placement.</summary>
    public Vector2? SimsimMin;
    public Vector2? SimsimMax;

    public ProgressStyle Progress = ProgressStyle.Stars;
    /// <summary>Keeps Round 8's speech plaque; other rounds can leave the owl on the board rim.</summary>
    public bool ShowSimsimSpeechPlaque = true;

    /// <summary>
    /// True for approved compositions that provide their own controls: the shell then hides its
    /// generic "Continue" and "Replay" buttons.
    /// </summary>
    public bool OwnsControls;

    public static RoundPresentation Default => new RoundPresentation();
    public static RoundPresentation Composed => new RoundPresentation { OwnsControls = true };
}
