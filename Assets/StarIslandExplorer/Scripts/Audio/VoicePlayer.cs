using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays approved recordings from Resources. While a recording is missing it plays a short
/// PLACEHOLDER tone (a different pitch per option) so taps are audible; the tone never stands in
/// for real assessment audio.
/// </summary>
public sealed class VoicePlayer
{
    readonly AudioSource source;
    readonly Dictionary<int, AudioClip> tones = new Dictionary<int, AudioClip>();

    public VoicePlayer(AudioSource source)
    {
        this.source = source;
    }

    public void Play(string resource, int placeholderIndex)
    {
        var clip = string.IsNullOrEmpty(resource) ? null : Resources.Load<AudioClip>(resource);
        if (clip == null)
        {
            Log($"missing recording '{resource}', placeholder tone {placeholderIndex + 1}");
            PlayClip(Tone(placeholderIndex));
            return;
        }
        PlayClip(clip);
    }

    public void PlayPlaceholder(int index)
    {
        Log($"placeholder tone {index + 1}");
        PlayClip(Tone(index));
    }

    void PlayClip(AudioClip clip)
    {
        if (source == null || clip == null) return;
        source.Stop();
        source.clip = clip;
        source.Play();
    }

    AudioClip Tone(int index)
    {
        index = Mathf.Clamp(index, 0, 6);
        if (tones.TryGetValue(index, out var clip)) return clip;
        const int rate = 44100;
        int length = (int)(rate * .22f);
        var data = new float[length];
        float frequency = 523.25f * Mathf.Pow(2f, index * 4f / 12f);
        for (int i = 0; i < length; i++)
        {
            float t = i / (float)rate;
            float envelope = Mathf.Min(1f, t / .01f) * Mathf.Exp(-t * 14f);
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * .35f;
        }
        clip = AudioClip.Create("PLACEHOLDER_Tone_" + index, length, 1, rate, false);
        clip.SetData(data, 0);
        tones[index] = clip;
        return clip;
    }

    static void Log(string message)
    {
#if UNITY_EDITOR
        Debug.Log("[StarIsland audio] " + message);
#endif
    }
}
