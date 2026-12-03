using System;
using System.IO;
using UnityEngine;

/// Reads/writes SaveData as JSON in Application.persistentDataPath.
/// Static so nothing needs to be placed in a scene.

public static class SaveSystem
{
    const string FileName = "save.json";
    static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

    public static bool HasSave => File.Exists(FilePath);

    public static void Save(SaveData data)
    {
        try
        {
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveSystem: failed to save to {FilePath}\n{e}");
        }
    }

    public static SaveData Load()
    {
        if (!HasSave) return new SaveData();

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            return data ?? new SaveData();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"SaveSystem: save file was unreadable, starting fresh.\n{e}");
            return new SaveData();
        }
    }

    public static void Delete()
    {
        if (HasSave) File.Delete(FilePath);
    }
}
