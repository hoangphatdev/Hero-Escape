using System;
using UnityEngine;

[Serializable]
public sealed class MusicTrack
{
    public string id;
    public string displayName;
    public AudioClip clip;
}

[Serializable]
public sealed class MusicSceneDefault
{
    public string sceneName;
    public string trackId;
}

/// <summary>
/// Danh sách nhạc nền dùng cho playlist và nhạc mặc định theo scene.
/// Asset được sinh tự động bởi Tools/Hero Escape/Rebuild Music Library từ Audio/BackgroundMusic/mp3.
/// </summary>
public class MusicLibrary : ScriptableObject
{
    [SerializeField] private MusicTrack[] _tracks = Array.Empty<MusicTrack>();
    [SerializeField] private MusicSceneDefault[] _sceneDefaults = Array.Empty<MusicSceneDefault>();

    public MusicTrack[] Tracks => _tracks;
    public MusicSceneDefault[] SceneDefaults => _sceneDefaults;
    public int TrackCount => _tracks != null ? _tracks.Length : 0;

    public MusicTrack GetTrack(int index)
    {
        if (_tracks == null || index < 0 || index >= _tracks.Length)
        {
            return null;
        }

        return _tracks[index];
    }

    public string GetTrackId(int index)
    {
        MusicTrack track = GetTrack(index);
        return track != null ? track.id : string.Empty;
    }

    public string GetTrackDisplayName(int index)
    {
        MusicTrack track = GetTrack(index);
        if (track == null)
        {
            return string.Empty;
        }

        return string.IsNullOrEmpty(track.displayName) ? track.id : track.displayName;
    }

    public int FindTrackIndexById(string trackId)
    {
        if (_tracks == null || string.IsNullOrEmpty(trackId))
        {
            return -1;
        }

        for (int i = 0; i < _tracks.Length; i++)
        {
            MusicTrack track = _tracks[i];
            if (track != null && string.Equals(track.id, trackId, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    public int FindTrackIndexForScene(string sceneName)
    {
        if (_sceneDefaults == null || string.IsNullOrEmpty(sceneName))
        {
            return -1;
        }

        for (int i = 0; i < _sceneDefaults.Length; i++)
        {
            MusicSceneDefault entry = _sceneDefaults[i];
            if (entry != null && string.Equals(entry.sceneName, sceneName, StringComparison.OrdinalIgnoreCase))
            {
                return FindTrackIndexById(entry.trackId);
            }
        }

        return -1;
    }

    public void Configure(MusicTrack[] tracks, MusicSceneDefault[] sceneDefaults)
    {
        _tracks = tracks ?? Array.Empty<MusicTrack>();
        _sceneDefaults = sceneDefaults ?? Array.Empty<MusicSceneDefault>();
    }
}
