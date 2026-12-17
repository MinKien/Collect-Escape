using UnityEngine;

// Procedural sound effects so the game has audio without any imported assets.
// Replace these with real AudioClips later if you want better sound.
public static class Sfx
{
    const int SampleRate = 44100;
    static readonly float[] WinNotes = { 523.25f, 659.25f, 783.99f, 1046.5f };
    static AudioClip pickup, gateOpen, caught, win, ambient;

    public static AudioClip Pickup
    {
        get
        {
            if (pickup == null)
                pickup = Build("sfx_pickup", 0.35f, t =>
                {
                    float f = t < 0.1f ? 880f : 1320f;
                    float local = t < 0.1f ? t : t - 0.1f;
                    return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-local * 12f) * 0.5f;
                });
            return pickup;
        }
    }

    public static AudioClip GateOpen
    {
        get
        {
            if (gateOpen == null)
                gateOpen = Build("sfx_gate", 1.6f, t =>
                {
                    float env = Mathf.Clamp01(1f - t / 1.6f);
                    float noise = Random.value * 2f - 1f;
                    return (Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.6f + noise * 0.2f) * env * 0.8f;
                });
            return gateOpen;
        }
    }

    public static AudioClip Caught
    {
        get
        {
            if (caught == null)
                caught = Build("sfx_caught", 0.9f, t =>
                {
                    const float d = 0.9f;
                    float phase = 400f * t + (60f - 400f) * t * t / (2f * d);
                    float saw = 2f * (phase - Mathf.Floor(phase)) - 1f;
                    return saw * Mathf.Clamp01(1f - t / d) * 0.5f;
                });
            return caught;
        }
    }

    public static AudioClip Win
    {
        get
        {
            if (win == null)
                win = Build("sfx_win", 0.8f, t =>
                {
                    int i = Mathf.Min(WinNotes.Length - 1, (int)(t / 0.14f));
                    float local = t - i * 0.14f;
                    return Mathf.Sin(2f * Mathf.PI * WinNotes[i] * t) * Mathf.Exp(-local * 5f) * 0.5f;
                });
            return win;
        }
    }

    // 4 second seamless loop: low eerie drone
    public static AudioClip Ambient
    {
        get
        {
            if (ambient == null)
                ambient = Build("sfx_ambient", 4f, t =>
                {
                    float mod = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 0.25f * t);
                    float s = 0.10f * Mathf.Sin(2f * Mathf.PI * 50f * t)
                            + 0.07f * Mathf.Sin(2f * Mathf.PI * 52.5f * t)
                            + 0.03f * Mathf.Sin(2f * Mathf.PI * 110f * t);
                    return s * mod;
                });
            return ambient;
        }
    }

    static AudioClip Build(string name, float duration, System.Func<float, float> sample)
    {
        int count = Mathf.CeilToInt(duration * SampleRate);
        float[] data = new float[count];
        for (int i = 0; i < count; i++)
            data[i] = Mathf.Clamp(sample(i / (float)SampleRate), -1f, 1f);
        AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
