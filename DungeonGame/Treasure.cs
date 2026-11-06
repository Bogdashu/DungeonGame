namespace DungeonAdventure.Core;

public sealed class Treasure : GameEntity
{
    private bool _isCollected;

    public bool IsCollected => _isCollected;

    public Treasure(int x, int y) : base(x, y)
    {
    }

    internal void Collect()
    {
        _isCollected = true;
    }
}
