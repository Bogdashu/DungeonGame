using System;
using System.Collections.Generic;
namespace DungeonAdventure.Core;
public sealed class DungeonGame : IGameWorld
{
    public const int Exit1X = 0;
    public const int Exit1Y = 4;
    public const int Exit2X = 28;
    public const int Exit2Y = 10;
    public const int TreasureHealing = 20;
    public const int StartingAmmunition = 5;
    public const int TreasureAmmunition = 2;
    public const int ShotDamage = 50;
    private readonly DungeonMap _map = new DungeonMap();
    private Player _player;
    private readonly List<Enemy> _enemies = new List<Enemy>();
    private readonly List<Treasure> _treasures = new List<Treasure>();
    private int _turnCount;
    private int _ammunition = StartingAmmunition;
    private int _directionX = 0;
    private int _directionY = 1;

    public DungeonMap Map => _map;
    public Player Player => _player;
    public IReadOnlyList<Enemy> Enemies => _enemies.AsReadOnly();
    public IReadOnlyList<Treasure> Treasures => _treasures.AsReadOnly();
    public int TurnCount => _turnCount;
    public int Ammunition => _ammunition;
    public int DirectionX => _directionX;
    public int DirectionY => _directionY;
    public int PlayerX => _player.X;
    public int PlayerY => _player.Y;
    public int CollectedCount
    {
        get
        {
            int count = 0;
            foreach (Treasure treasure in _treasures)
                if (treasure.IsCollected) count++;
            return count;
        }
    }
    public bool IsWon => _player.IsAlive && IsExit(PlayerX, PlayerY)
        && CollectedCount == _treasures.Count;
    public bool IsLost => !_player.IsAlive;

    public DungeonGame()
    {
        _player = new Player(1, 1);
        _enemies.Add(new StationaryEnemy(7, 2));
        _enemies.Add(new StationaryEnemy(7, 5));
        _enemies.Add(new MovingEnemy(3, 10));
        _enemies.Add(new MovingEnemy(18, 8));
        _enemies.Add(new StationaryEnemy(22, 7));
        _enemies.Add(new MovingEnemy(22, 11));
        _enemies.Add(new MovingEnemy(12, 2));
        _enemies.Add(new MovingEnemy(14, 11));
        _enemies.Add(new StationaryEnemy(11, 11));
        //_enemies.Add(new StationaryEnemy(25, 13));
        _enemies.Add(new MovingEnemy(26, 3));
        _enemies.Add(new MovingEnemy(26, 9));
        _enemies.Add(new MovingEnemy(16, 14));
        _treasures.Add(new Treasure(6, 3));
        _treasures.Add(new Treasure(21, 2));
        _treasures.Add(new Treasure(13, 6));
        _treasures.Add(new Treasure(5, 13));
        _treasures.Add(new Treasure(24, 14));
    }

    public static bool IsExit(int x, int y)
    {
        return (x == Exit1X && y == Exit1Y) || (x == Exit2X && y == Exit2Y);
    }

    public string MovePlayer(int dx, int dy)
    {
        // Недопустимое действие не расходует ход и не вызывает ход противников.
        if (IsWon || IsLost) return "Игра окончена.";
        if (Math.Abs((long)dx) + Math.Abs((long)dy) != 1)
            return "Выберите одно направление.";
        if (_turnCount == int.MaxValue) return "Достигнут предел количества ходов.";
        int x = PlayerX + dx;
        int y = PlayerY + dy;
        if (!_map.IsWalkable(x, y)) return "На пути стена.";
        if (IsExit(x, y) && CollectedCount < _treasures.Count)
            return "Выход закрыт: сначала соберите все сокровища.";

        // Направление меняется только при допустимом действии.
        _directionX = dx;
        _directionY = dy;
        string result = "Игрок переместился.";
        Enemy enemy = FindEnemy(x, y);
        if (enemy != null)
        {
            enemy.TakeDamage(_player.AttackPower);
            result = "Игрок атаковал противника.";
            if (!enemy.IsAlive)
            {
                _player.SetPosition(x, y);
                result = "Противник побеждён.";
            }
        }
        else
        {
            _player.SetPosition(x, y);
        }

        foreach (Treasure treasure in _treasures)
        {
            if (!treasure.IsCollected && treasure.X == PlayerX && treasure.Y == PlayerY)
            {
                // Лечение применяется один раз при сборе сокровища.
                treasure.Collect();
                int previousHealth = _player.Health;
                _player.Heal(TreasureHealing);
                _ammunition += TreasureAmmunition;
                result = "Сокровище найдено. Восстановлено здоровья: " +
                    (_player.Health - previousHealth) + ". Получено патронов: " + TreasureAmmunition + ".";
            }
        }
        return CompleteTurn(result);
    }

    // Количество клеток позволяет интерфейсу показать полёт пули.
    public int GetShotDistance()
    {
        int distance = 0;
        int x = PlayerX + _directionX;
        int y = PlayerY + _directionY;
        while (_map.IsWalkable(x, y))
        {
            distance++;
            if (FindEnemy(x, y) != null) break;
            x += _directionX;
            y += _directionY;
        }
        return distance;
    }

    public string Shoot()
    {
        if (IsWon || IsLost) return "Игра окончена.";
        if (_ammunition == 0) return "Нет патронов.";
        if (_turnCount == int.MaxValue) return "Достигнут предел количества ходов.";
        int distance = GetShotDistance();
        Enemy enemy = FindEnemy(PlayerX + _directionX * distance, PlayerY + _directionY * distance);
        _ammunition--;
        string result = "Выстрел. Противник не задет.";
        if (enemy != null)
        {
            enemy.TakeDamage(ShotDamage);
            result = enemy.IsAlive ? "Выстрел. Противник ранен." : "Выстрел. Противник побеждён.";
        }
        return CompleteTurn(result);
    }

    private string CompleteTurn(string result)
    {
        _turnCount++;
        if (IsWon) return "Все сокровища собраны. Вы победили!";

        // После допустимого действия игрока противники делают один ход.
        int healthBefore = _player.Health;
        foreach (Enemy opponent in _enemies)
        {
            if (opponent.IsAlive) opponent.TakeTurn(this);
            if (IsLost) break;
        }
        if (_player.Health < healthBefore)
            result += " Получен урон: " + (healthBefore - _player.Health) + ".";
        if (IsLost) result += " Здоровье закончилось. Игра окончена.";
        return result;
    }

    public bool TryMoveEnemy(Enemy enemy, int x, int y)
    {
        // Противник может занять только соседнюю свободную клетку.
        if (enemy == null || !(enemy is MovingEnemy) || !enemy.IsAlive ||
            !_enemies.Contains(enemy) || IsWon || IsLost) return false;
        if (Math.Abs((long)x - enemy.X) + Math.Abs((long)y - enemy.Y) != 1)
            return false;
        if (!IsCellFree(x, y)) return false;
        enemy.SetPosition(x, y);
        return true;
    }

    public void DamagePlayer(int damage)
    {
        if (damage <= 0) throw new ArgumentOutOfRangeException(nameof(damage));
        if (!IsWon && !IsLost) _player.TakeDamage(damage);
    }

    private Enemy FindEnemy(int x, int y)
    {
        foreach (Enemy enemy in _enemies)
            if (enemy.IsAlive && enemy.X == x && enemy.Y == y) return enemy;
        return null;
    }

    private bool IsCellFree(int x, int y)
    {
        if (!_map.IsWalkable(x, y) || (x == PlayerX && y == PlayerY) ||
            IsExit(x, y) || FindEnemy(x, y) != null) return false;
        foreach (Treasure treasure in _treasures)
            if (!treasure.IsCollected && treasure.X == x && treasure.Y == y) return false;
        return true;
    }

    public GameSnapshot CaptureState()
    {
        // Снимок содержит собственные списки и не меняет действующую игру.
        GameSnapshot snapshot = new GameSnapshot();
        snapshot.Version = 6;
        snapshot.PlayerX = PlayerX;
        snapshot.PlayerY = PlayerY;
        snapshot.PlayerHealth = _player.Health;
        snapshot.TurnCount = _turnCount;
        snapshot.Ammunition = _ammunition;
        snapshot.DirectionX = _directionX;
        snapshot.DirectionY = _directionY;
        snapshot.Collected = new List<bool>();
        foreach (Treasure treasure in _treasures) snapshot.Collected.Add(treasure.IsCollected);
        snapshot.Enemies = new List<EnemySnapshot>();
        foreach (Enemy enemy in _enemies)
        {
            snapshot.Enemies.Add(new EnemySnapshot
            {
                Kind = enemy.Kind, X = enemy.X, Y = enemy.Y, Health = enemy.Health
            });
        }
        return snapshot;
    }

    // Восстановленная игра возвращается только после проверки всех данных.
    public static DungeonGame Restore(GameSnapshot snapshot)
    {
        if (snapshot == null || snapshot.Version != 6 ||
            snapshot.TurnCount < 0 || snapshot.PlayerHealth < 0 ||
            snapshot.PlayerHealth > DungeonAdventure.Core.Player.StartingHealth ||
            snapshot.Collected == null || snapshot.Enemies == null ||
            snapshot.Ammunition < 0 ||
            Math.Abs((long)snapshot.DirectionX) + Math.Abs((long)snapshot.DirectionY) != 1)
            throw new ArgumentException("Некорректный файл сохранения.");

        if (snapshot.Collected.Count != 5 || snapshot.Enemies.Count != 12)
            throw new ArgumentException("Некорректное количество объектов в сохранении.");

        DungeonGame game = new DungeonGame();
        if (!game._map.IsWalkable(snapshot.PlayerX, snapshot.PlayerY))
            throw new ArgumentException("Некорректные координаты игрока.");
        game._player = new Player(snapshot.PlayerX, snapshot.PlayerY, snapshot.PlayerHealth);
        game._turnCount = snapshot.TurnCount;
        game._ammunition = snapshot.Ammunition;
        game._directionX = snapshot.DirectionX;
        game._directionY = snapshot.DirectionY;
        for (int i = 0; i < snapshot.Collected.Count; i++)
        {
            if (snapshot.Collected[i]) game._treasures[i].Collect();
        }
        if (game._ammunition > StartingAmmunition + TreasureAmmunition * game.CollectedCount)
            throw new ArgumentException("Некорректное количество патронов.");
        foreach (Treasure treasure in game._treasures)
        {
            if (!treasure.IsCollected && treasure.X == game.PlayerX && treasure.Y == game.PlayerY)
                throw new ArgumentException("Игрок не может находиться на несобранном сокровище.");
        }
        if (IsExit(game.PlayerX, game.PlayerY) &&
            (game.CollectedCount != game._treasures.Count || game.IsLost))
            throw new ArgumentException("Некорректное состояние выхода.");

        game._enemies.Clear();
        for (int i = 0; i < snapshot.Enemies.Count; i++)
        {
            EnemySnapshot data = snapshot.Enemies[i];
            if (data == null || !game._map.IsWalkable(data.X, data.Y))
                throw new ArgumentException("Некорректные координаты противника.");
            Enemy enemy;
            if (i == 0 || i == 1 || i == 4 || i == 8)
            {
                int expectedX = i == 4 ? 22 : (i == 8 ? 11 : 7);
                int expectedY = i == 0 ? 2 : (i == 1 ? 5 : (i == 4 ? 7 : 11));
                if (data.Kind != "Stationary" || data.X != expectedX || data.Y != expectedY ||
                    data.Health < 0 || data.Health > StationaryEnemy.StartingHealth)
                    throw new ArgumentException("Некорректное состояние неподвижного противника.");
                enemy = new StationaryEnemy(data.X, data.Y, data.Health);
            }
            else
            {
                if (data.Kind != "Moving" || data.Health < 0 || data.Health > MovingEnemy.StartingHealth)
                    throw new ArgumentException("Некорректное состояние подвижного противника.");
                enemy = new MovingEnemy(data.X, data.Y, data.Health);
            }
            if (enemy.IsAlive)
            {
                if ((enemy.X == game.PlayerX && enemy.Y == game.PlayerY) ||
                    IsExit(enemy.X, enemy.Y) || game.FindEnemy(enemy.X, enemy.Y) != null)
                    throw new ArgumentException("Объекты занимают одну клетку.");
                foreach (Treasure treasure in game._treasures)
                    if (!treasure.IsCollected && treasure.X == enemy.X && treasure.Y == enemy.Y)
                        throw new ArgumentException("Противник находится на сокровище.");
            }
            game._enemies.Add(enemy);
        }

        return game;
    }
}
