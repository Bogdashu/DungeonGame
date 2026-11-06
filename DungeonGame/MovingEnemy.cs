using System;

namespace DungeonAdventure.Core;

public sealed class MovingEnemy : Enemy
{
    public const int StartingHealth = 50;
    public const int Damage = 15;

    public MovingEnemy(int x, int y, int health = StartingHealth)
        : base(x, y, health, StartingHealth, Damage)
    {
    }

    public override string Kind => "Moving";

    public override void TakeTurn(IGameWorld world)
    {
        if (world == null)
            throw new ArgumentNullException(nameof(world));
        if (!IsAlive) return;
        if (IsNextToPlayer(world))
        {
            world.DamagePlayer(AttackPower);
            return;
        }

        // Сначала пробуем приблизиться по горизонтали, затем по вертикали.
        int dx = Math.Sign(world.PlayerX - X);
        int dy = Math.Sign(world.PlayerY - Y);
        if (dx != 0 && world.TryMoveEnemy(this, X + dx, Y)) return;
        if (dy != 0) world.TryMoveEnemy(this, X, Y + dy);
    }
}
