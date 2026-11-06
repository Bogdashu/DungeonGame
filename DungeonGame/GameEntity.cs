using System;
namespace DungeonAdventure.Core;
// Общие координаты объекта на карте.
public abstract class GameEntity
{
    private int _x;
    private int _y;
    public int X => _x;
    public int Y => _y;
    protected GameEntity(int x, int y)
    {
        SetPosition(x, y);
    }
    internal void SetPosition(int x, int y)
    {
        if (x < 0)
            throw new ArgumentOutOfRangeException(nameof(x), "Координата не может быть отрицательной.");
        if (y < 0)
            throw new ArgumentOutOfRangeException(nameof(y), "Координата не может быть отрицательной.");
        _x = x;
        _y = y;
    }
}
