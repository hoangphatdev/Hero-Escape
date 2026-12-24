#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Quét toàn bộ mp3 trong Audio/BackgroundMusic/mp3 và sinh Resources/MusicLibrary.asset.
/// Tự chạy một lần khi mở project nếu asset chưa có; có thể chạy lại qua menu Tools.
/// </summary>
public static class MusicLibraryGenerator
{
    private const string MusicFolder = "Assets/_Project/Audio/BackgroundMusic/mp3";
    private const string ResourcesFolder = "Assets/_Project/Resources";
    private const string LibraryPath = ResourcesFolder + "/MusicLibrary.asset";

    private static readonly (string Scene, string TrackId)[] DefaultSceneTracks =
    {
        ("MainMenu", "04. Peaceful Village"),
        ("Level01", "07. Spirits Forest (loop)"),
        ("Level02", "11. Dangerous Cave"),
        ("Level03", "26. Demon King Castle (loop)")
    };

    [InitializeOnLoadMethod]
    private static void ScheduleAutoBuild()
    {
        EditorApplication.delayCall += TryAutoBuild;
    }

    private static void TryAutoBuild()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += TryAutoBuild;
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<MusicLibrary>(LibraryPath) != null)
        {
            return;
        }

        BuildLibrary(true);
    }

    [MenuItem("Tools/Hero Escape/Rebuild Music Library")]
    public static void RebuildFromMenu()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Music Library", "Thoát Play mode trước khi dựng lại Music Library.", "OK");
            return;
        }

        BuildLibrary(true);
    }

    private static void BuildLibrary(bool logResult)
    {
        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
        {
            AssetDatabase.CreateFolder("Assets/_Project", "Resources");
        }

        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { MusicFolder });
        List<string> clipPaths = new List<string>();
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (!string.IsNullOrEmpty(path) && path.StartsWith(MusicFolder, StringComparison.OrdinalIgnoreCase))
            {
                clipPaths.Add(path);
            }
        }

        if (clipPaths.Count == 0)
        {
            Debug.LogWarning($"[MusicLibraryGenerator] Không tìm thấy AudioClip nào trong {MusicFolder}.");
            return;
        }

        clipPaths.Sort(StringComparer.OrdinalIgnoreCase);

        // Nhạc nền dài nên để Streaming để tránh nạp/decompress toàn bộ vào RAM.
        for (int i = 0; i < clipPaths.Count; i++)
        {
            AudioImporter importer = AssetImporter.GetAtPath(clipPaths[i]) as AudioImporter;
            if (importer == null)
            {
                continue;
            }

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (settings.loadType == AudioClipLoadType.Streaming && !settings.preloadAudioData)
            {
                continue;
            }

            settings.loadType = AudioClipLoadType.Streaming;
            settings.preloadAudioData = false;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        List<MusicTrack> tracks = new List<MusicTrack>();
        for (int i = 0; i < clipPaths.Count; i++)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPaths[i]);
            if (clip == null)
            {
                continue;
            }

            string id = Path.GetFileNameWithoutExtension(clipPaths[i]);
            tracks.Add(new MusicTrack
            {
                id = id,
                displayName = CleanDisplayName(id),
                clip = clip
            });
        }

        if (tracks.Count == 0)
        {
            Debug.LogWarning($"[MusicLibraryGenerator] Không nạp được AudioClip nào trong {MusicFolder}.");
            return;
        }

        MusicLibrary existing = AssetDatabase.LoadAssetAtPath<MusicLibrary>(LibraryPath);
        MusicSceneDefault[] sceneDefaults = BuildSceneDefaults(existing, tracks);
        MusicLibrary library = existing != null ? existing : ScriptableObject.CreateInstance<MusicLibrary>();
        library.Configure(tracks.ToArray(), sceneDefaults);

        if (existing == null)
        {
            AssetDatabase.CreateAsset(library, LibraryPath);
        }
        else
        {
            EditorUtility.SetDirty(library);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (logResult)
        {
            Debug.Log($"[MusicLibraryGenerator] Đã cập nhật {LibraryPath} với {tracks.Count} bài nhạc.");
        }
    }

    private static MusicSceneDefault[] BuildSceneDefaults(MusicLibrary existing, List<MusicTrack> tracks)
    {
        if (existing != null && existing.SceneDefaults != null && existing.SceneDefaults.Length > 0)
        {
            return existing.SceneDefaults;
        }

        List<MusicSceneDefault> defaults = new List<MusicSceneDefault>();
        for (int i = 0; i < DefaultSceneTracks.Length; i++)
        {
            string trackId = DefaultSceneTracks[i].TrackId;
            bool found = false;
            for (int t = 0; t < tracks.Count; t++)
            {
                if (string.Equals(tracks[t].id, trackId, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                continue;
            }

            defaults.Add(new MusicSceneDefault
            {
                sceneName = DefaultSceneTracks[i].Scene,
                trackId = trackId
            });
        }

        return defaults.ToArray();
    }

    private static string CleanDisplayName(string id)
    {
        return Regex.Replace(id, @"^\d+\.\s*", string.Empty);
    }
}
#endif
