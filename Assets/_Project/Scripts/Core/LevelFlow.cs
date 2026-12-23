using UnityEngine;

// Thứ tự các màn chơi và tiện ích chuyển màn, dùng chung cho GameManager và MainMenu.
public static class LevelFlow
{
    public static readonly string[] LevelScenes =
    {
        "Level01",
        "Level02",
        "Level03"
    };

    public static int LevelCount => LevelScenes.Length;

    public static int GetIndex(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            return -1;
        }

        for (int i = 0; i < LevelScenes.Length; i++)
        {
            if (LevelScenes[i] == sceneName)
            {
                return i;
            }
        }

        return -1;
    }

    public static string GetScene(int index)
    {
        return LevelScenes[Mathf.Clamp(index, 0, LevelScenes.Length - 1)];
    }

    public static bool TryGetNextScene(string currentSceneName, out string nextSceneName)
    {
        int index = GetIndex(currentSceneName);
        if (index >= 0 && index + 1 < LevelScenes.Length)
        {
            nextSceneName = LevelScenes[index + 1];
            return true;
        }

        nextSceneName = null;
        return false;
    }
}
