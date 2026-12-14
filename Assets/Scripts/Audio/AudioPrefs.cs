using UnityEngine;

public static class AudioPrefs
{
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";
    private const float DefaultVolume = 0.8f;

    public static float Music
    {
        get => PlayerPrefs.GetFloat(MusicKey, DefaultVolume);
        set => PlayerPrefs.SetFloat(MusicKey, value);
    }

    public static float Sfx
    {
        get => PlayerPrefs.GetFloat(SfxKey, DefaultVolume);
        set => PlayerPrefs.SetFloat(SfxKey, value);
    }
}