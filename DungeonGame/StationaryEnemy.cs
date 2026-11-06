using System;

namespace DungeonAdventure.Core;

public sealed class StationaryEnemy : Enemy
{
    public const int StartingHealth = 100;
    public const int Damage = 15;

    public StationaryEnemy(int x, int y, int health = StartingHealth)
        : base(x, y, health, StartingHealth, Damage)
    {
    }

    public override string Kind => "Stationary";

    public override void TakeTurn(IGameWorld world)
    {
        if (world == null)
            throw new ArgumentNullException(nameof(world));
        if (IsAlive && IsNextToPlayer(world))
            world.DamagePlayer(AttackPower);
    }
}
