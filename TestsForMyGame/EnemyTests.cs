using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{
    [TestMethod]
    public void Attack_DefeatsEnemyAndPlayerMovesIntoCell()
    {
        DungeonGame game = DungeonGame.Restore(QuietState(6, 2));
        for (int i = 0; i < 3; i++) game.MovePlayer(1, 0);
        Assert.AreEqual(25, game.Enemies[0].Health);
        Assert.AreEqual(6, game.Player.X);
        Assert.AreEqual(55, game.Player.Health);
        game.MovePlayer(1, 0);
        Assert.IsFalse(game.Enemies[0].IsAlive);
        Assert.AreEqual(7, game.Player.X);
        Assert.AreEqual(55, game.Player.Health);
    }

    [TestMethod]
    public void BothTypesOfEnemy_AttackThroughTheSameTurnMethod()
    {
        GameSnapshot state = QuietState(6, 2);
        state.Enemies[2].Health = 40;
        state.Enemies[2].X = 6;
        state.Enemies[2].Y = 1;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.AreEqual(70, game.Player.Health);
        Assert.AreEqual(6, game.Enemies[2].X);
        Assert.AreEqual(1, game.Enemies[2].Y);
    }

    [TestMethod]
    public void MovingEnemy_CannotEnterAnExit()
    {
        GameSnapshot state = QuietState(5, 1);
        state.Enemies[2].Health = 40;
        state.Enemies[2].X = 1;
        state.Enemies[2].Y = DungeonGame.Exit1Y;
        DungeonGame game = DungeonGame.Restore(state);
        Assert.IsFalse(game.TryMoveEnemy(game.Enemies[2], DungeonGame.Exit1X, DungeonGame.Exit1Y));
    }

    [TestMethod]
    public void TryMoveEnemy_RejectsInvalidTargetsAndMovesToFreeCell()
    {
        GameSnapshot state = QuietState(5, 1);
        state.Enemies[2].Health = MovingEnemy.StartingHealth;
        state.Enemies[2].X = 1;
        state.Enemies[2].Y = 5;
        DungeonGame game = DungeonGame.Restore(state);
        Enemy moving = game.Enemies[2];
        Assert.IsFalse(game.TryMoveEnemy(null, 2, 5));
        Assert.IsFalse(game.TryMoveEnemy(game.Enemies[0], 6, 2));
        Assert.IsFalse(game.TryMoveEnemy(new MovingEnemy(1, 5), 2, 5));
        Assert.IsFalse(game.TryMoveEnemy(moving, 2, 6));
        Assert.IsFalse(game.TryMoveEnemy(moving, 0, 5));
        Assert.IsTrue(game.TryMoveEnemy(moving, 2, 5));
        Assert.AreEqual(2, moving.X);
        Assert.AreEqual(5, moving.Y);

        state = QuietState(1, 1);
        state.Enemies[2].Health = MovingEnemy.StartingHealth;
        state.Enemies[2].X = 5;
        state.Enemies[2].Y = 3;
        game = DungeonGame.Restore(state);
        Assert.IsFalse(game.TryMoveEnemy(game.Enemies[2], 6, 3));
    }

    [TestMethod]
    public void TryMoveEnemy_CannotEnterOccupiedCell()
    {
        GameSnapshot state = QuietState(6, 1);
        state.Enemies[2].Health = MovingEnemy.StartingHealth;
        state.Enemies[2].X = 6;
        state.Enemies[2].Y = 2;
        DungeonGame game = DungeonGame.Restore(state);
        Enemy moving = game.Enemies[2];
        Assert.IsFalse(game.TryMoveEnemy(moving, 6, 1));
        Assert.IsFalse(game.TryMoveEnemy(moving, 7, 2));
        Assert.IsFalse(game.TryMoveEnemy(game.Enemies[3], 6, 2));
        Assert.AreEqual(6, moving.X);
        Assert.AreEqual(2, moving.Y);
    }

    [TestMethod]
    public void EnemyTurn_NullWorldIsRejected()
    {
        Enemy stationary = new StationaryEnemy(2, 1);
        Enemy moving = new MovingEnemy(2, 1);
        Assert.ThrowsException<ArgumentNullException>(() => stationary.TakeTurn(null));
        Assert.ThrowsException<ArgumentNullException>(() => moving.TakeTurn(null));
    }

}
