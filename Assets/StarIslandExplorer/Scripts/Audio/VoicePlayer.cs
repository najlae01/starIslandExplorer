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
    const float ChimeLeadSeconds = .42f, TapVolume = .4f;
    AudioClip success, encouragement, tap;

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

    public bool IsSpeaking => source != null && source.isPlaying;

    public void Stop() { if (source != null) source.Stop(); }

    /// <summary>Plays a recording (or its placeholder tone) right away and returns how long it lasts.</summary>
    public float PlayNow(string resource, int placeholderIndex)
    {
        var clip = string.IsNullOrEmpty(resource) ? null : Resources.Load<AudioClip>(resource);
        if (clip == null)
        {
            Log($"missing recording '{resource}', placeholder tone {placeholderIndex + 1}");
            clip = Tone(placeholderIndex);
        }
        PlayClip(clip);
        return clip.length;
    }

    /// <summary>Plays a line only if it has been recorded. Returns its length, or 0.</summary>
    public float PlayIfRecorded(string resource)
    {
        var clip = Resources.Load<AudioClip>(resource);
        if (clip == null) return 0f;
        PlayClip(clip);
        return clip.length;
    }

    /// <summary>Plays one of Simsim's lines after the chime. Returns its length, or 0 while it isn't recorded.</summary>
    public float PlayLine(string resource)
    {
        var clip = Resources.Load<AudioClip>(resource);
        if (clip == null || source == null) return 0f;
        source.Stop();
        source.clip = clip;
        source.PlayDelayed(ChimeLeadSeconds);
        return clip.length + ChimeLeadSeconds;
    }

    /// <summary>A short, soft three-note chime for success.</summary>
    public void PlaySuccessChime()
    {
        success = success != null ? success : Chime("SuccessChime", 783.99f, 987.77f, 1174.66f);
        if (source != null) source.PlayOneShot(success);
    }

    /// <summary>A very soft note for any tap. It never plays over a recording.</summary>
    public void PlayTapChime()
    {
        if (source == null || IsSpeaking) return;
        tap = tap != null ? tap : Chime("TapChime", 1046.5f);
        source.PlayOneShot(tap, TapVolume);
    }

    /// <summary>A gentle two-note cue for "try again". It rises, so it never sounds like a failure.</summary>
    public void PlayEncouragementChime()
    {
        encouragement = encouragement != null ? encouragement : Chime("EncouragementChime", 523.25f, 659.25f);
        if (source != null) source.PlayOneShot(encouragement);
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

    static AudioClip Chime(string name, params float[] notes)
    {
        const int rate = 44100;
        const float spacing = .11f, ring = .34f;
        var data = new float[(int)(rate * (spacing * (notes.Length - 1) + ring))];
        for (int n = 0; n < notes.Length; n++)
        {
            int start = (int)(rate * spacing * n);
            for (int i = start; i < data.Length; i++)
            {
                float t = (i - start) / (float)rate;
                float envelope = Mathf.Min(1f, t / .008f) * Mathf.Exp(-t * 9f);
                data[i] += Mathf.Sin(2f * Mathf.PI * notes[n] * t) * envelope * .16f;
            }
        }
        var clip = AudioClip.Create(name, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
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
