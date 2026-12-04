using UnityEngine;
using System.IO;

public static class SaveSystem
{
    private static string savePath =>
        System.IO.Path.Combine(Application.persistentDataPath, "savegame.json");

    public static void Save(GameData data)
    {
        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("Partida guardada en: " + savePath);
    }

    public static GameData Load()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);

            GameData data = JsonUtility.FromJson<GameData>(json);

            return data;
        }

        // Si no existe una partida guardada, creamos una nueva.
        return new GameData();
    }
}