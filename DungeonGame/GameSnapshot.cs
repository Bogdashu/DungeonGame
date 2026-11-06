using System.Collections.Generic;

namespace DungeonAdventure.Core;

// Данные для сохранения не содержат ссылок на консоль или окно приложения.
public sealed class GameSnapshot
{
    public int Version { get; set; } = -1;
    public int PlayerX { get; set; } = -1;
    public int PlayerY { get; set; } = -1;
    public int PlayerHealth { get; set; } = -1;
    public int TurnCount { get; set; } = -1;
    public int Ammunition { get; set; } = -1;
    public int DirectionX { get; set; } = 0;
    public int DirectionY { get; set; } = 0;
    public List<bool> Collected { get; set; }
    public List<EnemySnapshot> Enemies { get; set; }
}
