namespace DungeonAdventure.Core;

public sealed class EnemySnapshot
{
    public string Kind { get; set; }
    public int X { get; set; } = -1;
    public int Y { get; set; } = -1;
    public int Health { get; set; } = -1;
}
