using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{
    [TestMethod]
    public void NewGame_HasExpectedObjects()
    {
        DungeonGame game = new DungeonGame();
        Assert.AreEqual(100, game.Player.Health);
        Assert.AreEqual(100, game.Player.MaxHealth);
        Assert.AreEqual(25, game.Player.AttackPower);
        Assert.AreEqual(12, game.Enemies.Count);
        Assert.AreEqual(5, game.Treasures.Count);
        Assert.AreEqual(29, game.Map.Width);
        Assert.AreEqual(17, game.Map.Height);
        Assert.IsFalse(game.Map.IsWalkable(0, 0));
        Assert.IsTrue(game.Map.IsWalkable(1, 1));
        Assert.IsTrue(game.Map.IsWalkable(DungeonGame.Exit1X, DungeonGame.Exit1Y));
        Assert.IsTrue(game.Map.IsWalkable(DungeonGame.Exit2X, DungeonGame.Exit2Y));
        for (int i = 0; i < game.Treasures.Count; i++)
        {
            Treasure treasure = game.Treasures[i];
            Assert.IsTrue(game.Map.IsWalkable(treasure.X, treasure.Y));
            Assert.IsTrue(Math.Abs(treasure.X - game.Player.X) + Math.Abs(treasure.Y - game.Player.Y) >= 7);
            for (int j = 0; j < i; j++)
                Assert.IsTrue(Math.Abs(treasure.X - game.Treasures[j].X) +
                    Math.Abs(treasure.Y - game.Treasures[j].Y) >= 8);
            foreach (Enemy enemy in game.Enemies)
                Assert.IsFalse(enemy.X == treasure.X && enemy.Y == treasure.Y);
        }
    }

    [TestMethod]
    public void NewGame_ContainsFiveStationaryAndEightMovingEnemies()
    {
        DungeonGame game = new DungeonGame();
        int stationary = 0;
        int moving = 0;
        HashSet<string> cells = new HashSet<string>();
        foreach (Enemy enemy in game.Enemies)
        {
            if (enemy is StationaryEnemy) stationary++;
            if (enemy is MovingEnemy) moving++;
            Assert.IsTrue(enemy.IsAlive);
            Assert.IsTrue(game.Map.IsWalkable(enemy.X, enemy.Y));
            Assert.IsTrue(cells.Add(enemy.X + "," + enemy.Y));
            Assert.IsTrue(Math.Abs(enemy.X - game.Player.X) + Math.Abs(enemy.Y - game.Player.Y) > 5);
        }
        Assert.AreEqual(4, stationary);
        Assert.AreEqual(8, moving);
        for (int i = 10; i < 12; i++)
        {
            Assert.IsInstanceOfType(game.Enemies[i], typeof(MovingEnemy));
            Assert.AreEqual(50, game.Enemies[i].Health);
            Assert.AreEqual(15, game.Enemies[i].AttackPower);
        }
        Assert.AreEqual(12, game.Enemies[6].X);
        Assert.AreEqual(2, game.Enemies[6].Y);
        Assert.AreEqual(14, game.Enemies[7].X);
        Assert.AreEqual(11, game.Enemies[7].Y);
    }

    [TestMethod]
    public void MapAndExit_RejectCoordinatesOutsideMap()
    {
        DungeonMap map = new DungeonMap();
        Assert.IsFalse(map.IsWalkable(-1, 1));
        Assert.IsFalse(map.IsWalkable(1, -1));
        Assert.IsFalse(map.IsWalkable(map.Width, 1));
        Assert.IsFalse(map.IsWalkable(1, map.Height));
        Assert.IsFalse(DungeonGame.IsExit(1, 1));
        Assert.IsTrue(DungeonGame.IsExit(DungeonGame.Exit1X, DungeonGame.Exit1Y));
        Assert.IsTrue(DungeonGame.IsExit(DungeonGame.Exit2X, DungeonGame.Exit2Y));
    }

}
