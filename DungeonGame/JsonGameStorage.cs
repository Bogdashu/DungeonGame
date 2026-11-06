using System;
using System.IO;
using System.Text.Json;

namespace DungeonAdventure.Core;

public sealed class JsonGameStorage : IGameStorage
{
    public void Save(string path, GameSnapshot snapshot)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Путь не задан.");
        DungeonGame game = DungeonGame.Restore(snapshot);
        if (snapshot.TurnCount < 1) throw new InvalidOperationException("Сначала сделайте хотя бы один ход.");
        string json = JsonSerializer.Serialize(game.CaptureState(), new JsonSerializerOptions { WriteIndented = true });
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            // Сначала записываем временный файл, затем заменяем сохранение.
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    public GameSnapshot Load(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Путь не задан.");
        string json = File.ReadAllText(path);
        GameSnapshot snapshot = JsonSerializer.Deserialize<GameSnapshot>(json);
        // Проверяем снимок до передачи данных вызывающей стороне.
        DungeonGame.Restore(snapshot);
        return snapshot;
    }
}
