using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{

    [TestMethod]
    public void Snapshot_IsIndependentOfTheGame()
    {
        DungeonGame game = new DungeonGame();
        GameSnapshot state = game.CaptureState();
        state.Collected[0] = true;
        state.Enemies[0].Health = 0;
        Assert.AreEqual(0, game.CollectedCount);
        Assert.AreEqual(100, game.Enemies[0].Health);
    }

    [TestMethod]
    public void InvalidSave_IsRejectedWithoutChangingOriginalGame()
    {
        DungeonGame game = new DungeonGame();
        GameSnapshot state = game.CaptureState();
        state.Enemies[2].X = state.PlayerX;
        state.Enemies[2].Y = state.PlayerY;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        Assert.AreEqual(1, game.Player.X);
        Assert.AreEqual(10, game.Enemies[2].Y);
    }

    [TestMethod]
    public void Restore_RejectsMissingOrInvalidData()
    {
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(null));
        GameSnapshot state = new DungeonGame().CaptureState();
        state.Version = 1;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Version = 2;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Version = 3;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Version = 4;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Version = 5;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.Version = 6;
        state.PlayerHealth = -1;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.PlayerHealth = 100;
        state.Collected = null;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state = new DungeonGame().CaptureState();
        state.Enemies.RemoveAt(0);
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
    }

    [TestMethod]
    public void Restore_RejectsInvalidPlayerPositions()
    {
        GameSnapshot state = new DungeonGame().CaptureState();
        state.PlayerX = 0;
        state.PlayerY = 0;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.PlayerX = 6;
        state.PlayerY = 3;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state.PlayerX = DungeonGame.Exit1X;
        state.PlayerY = DungeonGame.Exit1Y;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
    }

    [TestMethod]
    public void Restore_RejectsInvalidEnemyData()
    {
        GameSnapshot state = new DungeonGame().CaptureState();
        state.Enemies[0] = null;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state = new DungeonGame().CaptureState();
        state.Enemies[0].X = 6;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state = new DungeonGame().CaptureState();
        state.Enemies[2].Kind = "Unknown";
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state = new DungeonGame().CaptureState();
        state.Enemies[2].X = 6;
        state.Enemies[2].Y = 3;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
        state = new DungeonGame().CaptureState();
        state.Enemies[2].X = 7;
        state.Enemies[2].Y = 2;
        Assert.ThrowsException<ArgumentException>(() => DungeonGame.Restore(state));
    }


}
