namespace DungeonAdventure.Core;

public sealed class Player : Character
{
    public const int StartingHealth = 100;
    public const int Damage = 25;

    public Player(int x, int y, int health = StartingHealth)
        : base(x, y, health, StartingHealth, Damage)
    {
    }
}
