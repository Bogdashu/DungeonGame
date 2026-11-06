using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{
    [TestMethod]
    public void Treasure_IsCollectedOnlyOnce()
    {
        GameSnapshot state = QuietState(5, 3);
        state.PlayerHealth = 60;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.AreEqual(1, game.CollectedCount);
        Assert.AreEqual(80, game.Player.Health);
        game.MovePlayer(-1, 0);
        game.MovePlayer(1, 0);
        Assert.AreEqual(1, game.CollectedCount);
        Assert.AreEqual(80, game.Player.Health);
    }

    [TestMethod]
    public void Treasure_RestoresHealthWithoutExceedingMaximum()
    {
        GameSnapshot state = QuietState(5, 3);
        state.PlayerHealth = 65;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.AreEqual(85, game.Player.Health);
        Assert.AreEqual(1, game.CollectedCount);

        state = QuietState(5, 3);
        state.PlayerHealth = 90;
        game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.AreEqual(100, game.Player.Health);
    }

    [TestMethod]
    public void Exit_IsClosedUntilTreasuresAreCollected()
    {
        DungeonGame game = DungeonGame.Restore(QuietState(1, DungeonGame.Exit1Y));
        game.MovePlayer(-1, 0);
        Assert.AreEqual(0, game.TurnCount);
        Assert.AreEqual(1, game.Player.X);
        Assert.IsFalse(game.IsWon);
    }

    [TestMethod]
    public void Exit_AfterAllTreasures_PlayerWins()
    {
        GameSnapshot state = QuietState(1, DungeonGame.Exit1Y);
        for (int i = 0; i < state.Collected.Count; i++) state.Collected[i] = true;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(-1, 0);
        Assert.IsTrue(game.IsWon);
        Assert.AreEqual(100, game.Player.Health);
        Assert.AreEqual(1, game.TurnCount);
    }

    [TestMethod]
    public void SecondExit_AfterAllTreasures_PlayerWins()
    {
        GameSnapshot state = QuietState(DungeonGame.Exit2X - 1, DungeonGame.Exit2Y);
        for (int i = 0; i < state.Collected.Count; i++) state.Collected[i] = true;
        DungeonGame game = DungeonGame.Restore(state);
        game.MovePlayer(1, 0);
        Assert.IsTrue(game.IsWon);
    }


    [TestMethod]
    public void NewGame_BothExitsCanBeReachedWithAllTreasures()
    {
        string[] routes =
        {
            "SSSDDDSWWWDFFSASWDADADWDASAD" +
            "WDDAASWASFDWDDAAADDDAADDSWAD" +
            "DADAAAASFSSWAAWWWSSWWSSSSSSS" +
            "SDDDSSSSWWDFFWDDDSWDDDDSDDWW" +
            "WWWAFWDDDDDDDWWWSSDSFFSSSSSD" +
            "SSSSDAWWWWWWWWAAAAAAAAAAAAAA" +
            "AWWWAAAASAAAA",
            "DDDSDFFDWSWDSFFFFSSFSSSSSAAS" +
            "SSWSFWDDDWFDDWWWWDDDWDDDDDDD" +
            "DWWWSFFSSSSSSSSSSDDFFSDWWWWD" +
            "DDD"
        };
        for (int i = 0; i < routes.Length; i++)
        {
            DungeonGame game = new DungeonGame();
            foreach (char move in routes[i])
            {
                if (move == 'W') game.MovePlayer(0, -1);
                else if (move == 'S') game.MovePlayer(0, 1);
                else if (move == 'A') game.MovePlayer(-1, 0);
                else if (move == 'D') game.MovePlayer(1, 0);
                else if (move == 'F') game.Shoot();
            }
            Assert.AreEqual(5, game.CollectedCount);
            Assert.IsTrue(game.IsWon);
            Assert.AreEqual(i == 0 ? DungeonGame.Exit1X : DungeonGame.Exit2X, game.Player.X);
        }
    }

}
