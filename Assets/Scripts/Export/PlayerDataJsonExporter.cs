using System;
using System.IO;
using DataStructure.SaveData;
using UnityEngine;

namespace Export
{
    public static class PlayerDataJsonExporter
    {
        private static string filePath => Path.Combine(Application.persistentDataPath, "player-save.json");

        public static PlayerSaveData LoadJson()
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;

                return JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(filePath));
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load player data: {ex}");
                return null;
            }
        }
        

        public static void SaveJson(PlayerSaveData data)
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                    if (directory != null)
                        Directory.CreateDirectory(directory);

                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save JSON: {ex}");
            }
        }
    }
}

    
