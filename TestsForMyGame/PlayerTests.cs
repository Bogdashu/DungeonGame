using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{
    [TestMethod]
    public void PlayerConstructor_RejectsInvalidCoordinatesAndHealth()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Player(-1, 1));
        ArgumentOutOfRangeException error = Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => new Player(1, -1));
        Assert.AreEqual("y", error.ParamName);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Player(1, 1, 101));
    }

    [TestMethod]
    public void Wall_DoesNotConsumeTurnOrMoveEnemies()
    {
        DungeonGame game = new DungeonGame();
        game.MovePlayer(-1, 0);
        Assert.AreEqual(0, game.TurnCount);
        Assert.AreEqual(1, game.Player.X);
        Assert.AreEqual(3, game.Enemies[2].X);
        Assert.AreEqual(10, game.Enemies[2].Y);
    }

    [TestMethod]
    public void ValidMove_MovingEnemiesApproachAndStationaryStay()
    {
        DungeonGame game = new DungeonGame();
        game.MovePlayer(1, 0);
        Assert.AreEqual(1, game.TurnCount);
        Assert.AreEqual(2, game.Player.X);
        Assert.AreEqual(7, game.Enemies[0].X);
        Assert.AreEqual(2, game.Enemies[0].Y);
        Assert.AreEqual(2, game.Enemies[2].X);
        Assert.AreEqual(10, game.Enemies[2].Y);
    }

    [TestMethod]
    public void ZeroHealth_EndsGame()
    {
        GameSnapshot state = QuietState(6, 2);
        state.PlayerHealth = 10;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.IsTrue(game.IsLost);
        Assert.AreEqual(0, game.Player.Health);
        Assert.AreEqual("Игра окончена.", game.MovePlayer(-1, 0));
    }

    [TestMethod]
    public void Constructors_RejectInvalidHealth()
    {
        Assert.AreEqual(0, new Player(1, 1, 0).Health);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Player(1, 1, -1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new StationaryEnemy(1, 1, 101));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new MovingEnemy(1, 1, -1));
    }

    [TestMethod]
    public void MovePlayer_InvalidDirectionDoesNotConsumeTurn()
    {
        DungeonGame game = new DungeonGame();
        Assert.AreEqual("Выберите одно направление.", game.MovePlayer(0, 0));
        Assert.AreEqual("Выберите одно направление.", game.MovePlayer(1, 1));
        Assert.AreEqual("Выберите одно направление.", game.MovePlayer(2, 0));
        Assert.AreEqual("Выберите одно направление.", game.MovePlayer(int.MinValue, 0));
        Assert.AreEqual(0, game.TurnCount);
        Assert.AreEqual(1, game.Player.X);
        Assert.AreEqual(1, game.Player.Y);
        Assert.AreEqual(10, game.Enemies[2].Y);
    }

    [TestMethod]
    public void MovePlayer_AtTurnLimitDoesNotChangeState()
    {
        GameSnapshot state = QuietState(1, 1);
        state.TurnCount = int.MaxValue;
        DungeonGame game = DungeonGame.Restore(state);
        Assert.AreEqual("Достигнут предел количества ходов.", game.MovePlayer(1, 0));
        Assert.AreEqual(int.MaxValue, game.TurnCount);
        Assert.AreEqual(1, game.Player.X);
    }

    [TestMethod]
    public void DamagePlayer_ChecksDamageAndDoesNotGoBelowZero()
    {
        IGameWorld world = new DungeonGame();
        DungeonGame game = (DungeonGame)world;
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => world.DamagePlayer(0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => world.DamagePlayer(-10));
        Assert.AreEqual(100, game.Player.Health);
        world.DamagePlayer(200);
        Assert.AreEqual(0, game.Player.Health);
        Assert.IsTrue(game.IsLost);
        world.DamagePlayer(10);
        Assert.AreEqual(0, game.Player.Health);
    }

}
