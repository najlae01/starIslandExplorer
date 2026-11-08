using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Keeps an owl sprite alive: a slow breath all the time, plus talking and happy poses when that
/// art exists. Without the extra art, the breath and hops still work.
/// </summary>
public sealed class SimsimLife : MonoBehaviour
{
    const float BreathSpeed = 2.1f, BreathAmount = .014f, BeakFlapsPerSecond = 3f;

    Image image;
    Sprite rest, talking, happy;
    float talkUntil, cheerUntil;

    public void Init(Image owl, string talkingArt = null, string happyArt = null)
    {
        image = owl;
        rest = owl.sprite;
        talking = UiKit.LoadSprite(talkingArt);
        happy = UiKit.LoadSprite(happyArt);
    }

    public void Talk(float seconds) { talkUntil = Time.unscaledTime + seconds; }
    public void Cheer(float seconds) { cheerUntil = Time.unscaledTime + seconds; }

    void Update()
    {
        float now = Time.unscaledTime;
        transform.localScale = new Vector3(1f, 1f + Mathf.Sin(now * BreathSpeed) * BreathAmount, 1f);

        var pose = rest;
        if (now < cheerUntil && happy != null) pose = happy;
        else if (now < talkUntil && talking != null && Mathf.Repeat(now * BeakFlapsPerSecond, 1f) < .5f) pose = talking;
        if (image.sprite != pose) image.sprite = pose;
    }
}
