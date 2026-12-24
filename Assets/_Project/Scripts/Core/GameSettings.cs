using UnityEngine;

public static class GameSettings
{
    public const float DefaultSfxVolume = 0.7f;
    public const float DefaultMusicVolume = 0.18f;
    public const float VolumeStep = 0.1f;
    public const int DefaultMusicTrackIndex = -1;

    private const string SfxVolumeKey = "settings.sfxVolume";
    private const string MusicVolumeKey = "settings.musicVolume";
    private const string MusicTrackIndexKey = "settings.musicTrackIndex";
    private const string FullscreenKey = "settings.fullscreen";

    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat(SfxVolumeKey, DefaultSfxVolume);
        set
        {
            PlayerPrefs.SetFloat(SfxVolumeKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
            AudioManager.Instance?.SetSfxVolume(value);
        }
    }

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(MusicVolumeKey, DefaultMusicVolume);
        set
        {
            PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
            AudioManager.Instance?.SetMusicVolume(value);
        }
    }

    // -1 = "Theo màn" (dùng nhạc mặc định của scene), >= 0 = người chơi chọn bài cụ thể.
    public static int MusicTrackIndex
    {
        get => PlayerPrefs.GetInt(MusicTrackIndexKey, DefaultMusicTrackIndex);
        set
        {
            int clamped = Mathf.Max(-1, value);
            PlayerPrefs.SetInt(MusicTrackIndexKey, clamped);
            PlayerPrefs.Save();
            AudioManager.Instance?.ApplyMusicSelection(clamped);
        }
    }

    public static bool Fullscreen
    {
        get => PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            PlayerPrefs.Save();
            Screen.fullScreen = value;
        }
    }

    public static void Apply()
    {
        Screen.fullScreen = Fullscreen;
    }
}
