using System;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{
    [TestMethod]
    public void NewGame_StartsWithFiveRoundsAndFacingDown()
    {
        DungeonGame game = new DungeonGame();
        Assert.AreEqual(5, game.Ammunition);
        Assert.AreEqual(0, game.DirectionX);
        Assert.AreEqual(1, game.DirectionY);
    }

    [TestMethod]
    public void Shot_DefeatsMovingEnemyInOneHitAndStopsAtFirstEnemy()
    {
        GameSnapshot state = QuietState(4, 2);
        state.DirectionX = 1;
        state.DirectionY = 0;
        state.Enemies[2].Health = MovingEnemy.StartingHealth;
        state.Enemies[2].X = 6;
        state.Enemies[2].Y = 2;
        DungeonGame game = DungeonGame.Restore(state);
        Assert.AreEqual(2, game.GetShotDistance());
        game.Shoot();
        Assert.IsFalse(game.Enemies[2].IsAlive);
        Assert.AreEqual(100, game.Enemies[0].Health);
        Assert.AreEqual(4, game.Ammunition);
        Assert.AreEqual(1, game.TurnCount);
    }

    [TestMethod]
    public void Shot_DefeatsStationaryEnemyInTwoHits()
    {
        GameSnapshot state = QuietState(5, 2);
        state.DirectionX = 1;
        state.DirectionY = 0;
        DungeonGame game = DungeonGame.Restore(state);
        game.Shoot();
        Assert.AreEqual(50, game.Enemies[0].Health);
        game.Shoot();
        Assert.IsFalse(game.Enemies[0].IsAlive);
        Assert.AreEqual(3, game.Ammunition);
        Assert.AreEqual(2, game.TurnCount);
    }

    [TestMethod]
    public void Shot_IsStoppedByWallAndStillConsumesTurn()
    {
        GameSnapshot state = QuietState(2, 2);
        state.DirectionX = 1;
        state.DirectionY = 0;
        DungeonGame game = DungeonGame.Restore(state);
        Assert.AreEqual(0, game.GetShotDistance());
        game.Shoot();
        Assert.AreEqual(100, game.Enemies[0].Health);
        Assert.AreEqual(4, game.Ammunition);
        Assert.AreEqual(1, game.TurnCount);
    }

    [TestMethod]
    public void Shot_WithoutAmmunitionDoesNotConsumeTurn()
    {
        GameSnapshot state = QuietState(1, 1);
        state.Ammunition = 0;
        DungeonGame game = DungeonGame.Restore(state);
        Assert.AreEqual("Нет патронов.", game.Shoot());
        Assert.AreEqual(0, game.TurnCount);
    }

    [TestMethod]
    public void Wall_DoesNotChangeShootingDirection()
    {
        DungeonGame game = new DungeonGame();
        game.MovePlayer(-1, 0);
        Assert.AreEqual(0, game.DirectionX);
        Assert.AreEqual(1, game.DirectionY);
        game.MovePlayer(1, 0);
        Assert.AreEqual(1, game.DirectionX);
        Assert.AreEqual(0, game.DirectionY);
    }

    [TestMethod]
    public void Treasure_AddsTwoRoundsOnlyOnce()
    {
        DungeonGame game = DungeonGame.Restore(QuietState(5, 3));
        game.MovePlayer(1, 0);
        Assert.AreEqual(7, game.Ammunition);
        game.MovePlayer(-1, 0);
        game.MovePlayer(1, 0);
        Assert.AreEqual(7, game.Ammunition);
    }

    [TestMethod]
    public void Restore_RejectsInvalidDirectionAndAmmunition()
    {
        GameSnapshot state = new DungeonGame().CaptureState();
        state.DirectionX = 1;
        state.DirectionY = 1;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.DirectionX = 0;
        state.Ammunition = -1;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Ammunition = 6;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
    }
    [TestMethod]
    public void Shot_EnemyRespondsAfterAHit()
    {
        GameSnapshot state = QuietState(6, 2);
        state.DirectionX = 1;
        state.DirectionY = 0;
        DungeonGame game = DungeonGame.Restore(state);
        game.Shoot();
        Assert.AreEqual(50, game.Enemies[0].Health);
        Assert.AreEqual(85, game.Player.Health);
        game.Shoot();
        Assert.IsFalse(game.Enemies[0].IsAlive);
        Assert.AreEqual(85, game.Player.Health);
    }

}
