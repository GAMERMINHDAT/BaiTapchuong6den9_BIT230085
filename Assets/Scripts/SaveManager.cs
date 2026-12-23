using System.IO;
using UnityEngine;

// Ghi và đọc file JSON trong Application.persistentDataPath
public static class SaveManager
{
    private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    // Trả về null nếu chưa có file save
    public static SaveData Load()
    {
        if (!File.Exists(FilePath)) return null;
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
    }
}
