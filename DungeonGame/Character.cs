using System;
namespace DungeonAdventure.Core;
// Персонаж имеет здоровье и может получать урон.
public abstract class Character : GameEntity
{
    private int _health;
    private readonly int _maxHealth;
    private readonly int _attackPower;
    public int Health => _health;
    public int MaxHealth => _maxHealth;
    public int AttackPower => _attackPower;
    public bool IsAlive => _health > 0;
    protected Character(int x, int y, int health, int maxHealth, int attackPower)
        : base(x, y)
    {
        if (maxHealth <= 0 || health < 0 || health > maxHealth || attackPower <= 0)
            throw new ArgumentOutOfRangeException(nameof(health), "Некорректные параметры персонажа.");
        _health = health;
        _maxHealth = maxHealth;
        _attackPower = attackPower;
    }
    internal void TakeDamage(int damage)
    {
        if (damage <= 0)
            throw new ArgumentOutOfRangeException(nameof(damage));
        _health = Math.Max(0, _health - damage);
    }
    internal void Heal(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        // Здоровье не может превысить максимальное значение персонажа.
        _health = (int)Math.Min(_maxHealth, (long)_health + amount);
    }
}