using UnityEngine;

// Volume settings saved in PlayerPrefs (0..1).
public static class GameSettings
{
    public static float Master
    {
        get { return PlayerPrefs.GetFloat("vol_master", 1f); }
        set { PlayerPrefs.SetFloat("vol_master", Mathf.Clamp01(value)); PlayerPrefs.Save(); Apply(); }
    }

    public static float Music
    {
        get { return PlayerPrefs.GetFloat("vol_music", 0.6f); }
        set { PlayerPrefs.SetFloat("vol_music", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    public static float Sfx
    {
        get { return PlayerPrefs.GetFloat("vol_sfx", 0.8f); }
        set { PlayerPrefs.SetFloat("vol_sfx", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    public static void Apply()
    {
        AudioListener.volume = Master;
    }
}
