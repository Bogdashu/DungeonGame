using System;

namespace DungeonAdventure.Core;

// Каждый тип противника самостоятельно определяет свой ход.
public abstract class Enemy : Character
{
    protected Enemy(int x, int y, int health, int maxHealth, int damage)
        : base(x, y, health, maxHealth, damage)
    {
    }

    public abstract string Kind { get; }
    public abstract void TakeTurn(IGameWorld world);

    protected bool IsNextToPlayer(IGameWorld world)
    {
        return Math.Abs(X - world.PlayerX) + Math.Abs(Y - world.PlayerY) == 1;
    }
}
