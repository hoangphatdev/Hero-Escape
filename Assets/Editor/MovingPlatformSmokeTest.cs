using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Harness tạm cho smoke test M19 Moving platform. Sẽ bị xoá sau khi chạy.
public static class MovingPlatformSmokeTest
{
    private const string SessionKey = "HeroEscape.MPSmoke.Running";
    private const string FinishedKey = "HeroEscape.MPSmoke.Finished";
    private const string ExitCodeKey = "HeroEscape.MPSmoke.ExitCode";
    private const string ResultPath = "Temp/moving-platform-smoke-result.txt";

    public static void Run()
    {
        Directory.CreateDirectory("Temp");
        if (File.Exists(ResultPath))
        {
            File.Delete(ResultPath);
        }

        EditorSceneManager.OpenScene("Assets/_Project/Scenes/Level01.unity");
        SessionState.SetBool(SessionKey, true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void ResumeAfterReload()
    {
        if (SessionState.GetBool(FinishedKey, false))
        {
            SessionState.SetBool(FinishedKey, false);
            int exitCode = SessionState.GetInt(ExitCodeKey, 1);

            if (File.Exists(ResultPath))
            {
                foreach (string line in File.ReadAllLines(ResultPath))
                {
                    Debug.Log("[MP-SMOKE] " + line);
                }
            }

            EditorApplication.delayCall += () => EditorApplication.Exit(exitCode);
            return;
        }

        if (SessionState.GetBool(SessionKey, false))
        {
            SessionState.SetBool(SessionKey, false);
            EditorApplication.delayCall += () =>
            {
                GameObject runnerObject = new GameObject("MovingPlatformSmokeRunner");
                runnerObject.AddComponent<MovingPlatformSmokeRunner>();
            };
        }
    }
}
