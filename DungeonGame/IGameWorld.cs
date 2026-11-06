namespace DungeonAdventure.Core;

// Через этот интерфейс противники получают сведения об игре и выполняют действия.
public interface IGameWorld
{
    int PlayerX { get; }
    int PlayerY { get; }
    bool TryMoveEnemy(Enemy enemy, int x, int y);
    void DamagePlayer(int damage);
}
