using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

// Đọc/ghi tiến trình chơi bằng JSON tại Application.persistentDataPath.
// Settings (âm lượng, fullscreen) vẫn do GameSettings lưu qua PlayerPrefs.
public static class SaveSystem
{
    public const int CurrentVersion = 1;

    private const string SaveFileName = "savegame.json";

    private static readonly HashSet<string> CollectedPickupIds = new HashSet<string>();

    private static SaveData _data;
    private static bool _loaded;

    public static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    // Dữ liệu của lượt chơi đang lưu trên đĩa (null nếu chưa có hoặc file hỏng).
    public static SaveData Data
    {
        get
        {
            EnsureLoaded();
            return _data;
        }
    }

    // Chỉ true khi có lượt chơi dở dang để "Chơi tiếp" (save đã thắng thì không).
    public static bool HasContinuableSave
    {
        get
        {
            EnsureLoaded();
            return _data != null && !_data.completed;
        }
    }

    // Gọi khi vào scene mới để bỏ cache trong bộ nhớ và đọc lại đúng trạng thái trên đĩa.
    public static void ReloadFromDisk()
    {
        _loaded = false;
        _data = null;
        CollectedPickupIds.Clear();
    }

    public static bool IsPickupCollected(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return false;
        }

        EnsureLoaded();
        if (_data == null || _data.completed)
        {
            return false;
        }

        return CollectedPickupIds.Contains(id);
    }

    public static void MarkPickupCollected(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return;
        }

        EnsureLoaded();
        CollectedPickupIds.Add(id);
    }

    // Xoá danh sách pickup đã nhặt (dùng khi sang màn mới vì ID tính theo hierarchy từng scene).
    public static void ClearCollectedPickups()
    {
        CollectedPickupIds.Clear();
    }

    public static bool Save(SaveData data)
    {
        if (data == null)
        {
            return false;
        }

        try
        {
            data.version = CurrentVersion;
            data.savedAtUtc = DateTime.UtcNow.ToString("o");
            data.collectedPickups = new List<string>(CollectedPickupIds);

            string directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Ghi file tạm rồi thay thế để tránh save bị hỏng giữa chừng.
            string tempPath = SavePath + ".tmp";
            File.WriteAllText(tempPath, JsonUtility.ToJson(data, true), Encoding.UTF8);

            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }

            File.Move(tempPath, SavePath);

            _data = data;
            _loaded = true;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveSystem: không ghi được file save '{SavePath}': {exception.Message}");
            return false;
        }
    }

    public static void Delete()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"SaveSystem: không xoá được file save '{SavePath}': {exception.Message}");
        }

        _data = null;
        _loaded = true;
        CollectedPickupIds.Clear();
    }

    // ID ổn định cho pickup dựa trên đường dẫn hierarchy (ví dụ "Pickups/Coin_1").
    public static string GetObjectId(GameObject target)
    {
        if (target == null)
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder(target.name);
        Transform parent = target.transform.parent;
        while (parent != null)
        {
            builder.Insert(0, parent.name + "/");
            parent = parent.parent;
        }

        return builder.ToString();
    }

    private static void EnsureLoaded()
    {
        if (_loaded)
        {
            return;
        }

        _loaded = true;
        _data = ReadFromDisk();
        CollectedPickupIds.Clear();

        if (_data == null || _data.collectedPickups == null)
        {
            return;
        }

        for (int i = 0; i < _data.collectedPickups.Count; i++)
        {
            string id = _data.collectedPickups[i];
            if (!string.IsNullOrEmpty(id))
            {
                CollectedPickupIds.Add(id);
            }
        }
    }

    private static SaveData ReadFromDisk()
    {
        try
        {
            if (!File.Exists(SavePath))
            {
                return null;
            }

            string json = File.ReadAllText(SavePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null || data.version != CurrentVersion)
            {
                return null;
            }

            if (data.skillLevels == null)
            {
                data.skillLevels = Array.Empty<int>();
            }

            if (data.collectedPickups == null)
            {
                data.collectedPickups = new List<string>();
            }

            return data;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"SaveSystem: không đọc được file save '{SavePath}': {exception.Message}");
            return null;
        }
    }
}
