using UnityEngine;

/// <summary>
/// Quiet looping background music from Resources/Audio/Music/ambient. It goes fully silent whenever
/// speech plays, so every assessed sound is heard clearly. Stays silent while no track exists.
/// </summary>
public sealed class MusicPlayer
{
    const string Track = "Audio/Music/ambient";
    const float Volume = .22f, FadePerSecond = 5f;

    readonly AudioSource source;

    public MusicPlayer(AudioSource source)
    {
        this.source = source;
        var clip = Resources.Load<AudioClip>(Track);
        if (clip == null) return;
        source.clip = clip;
        source.loop = true;
        source.volume = 0f;
        source.Play();
    }

    /// <summary>Call every frame.</summary>
    public void Tick(bool silence)
    {
        if (source.clip == null) return;
        source.volume = Mathf.MoveTowards(source.volume, silence ? 0f : Volume, Time.unscaledDeltaTime * FadePerSecond);
    }
}
