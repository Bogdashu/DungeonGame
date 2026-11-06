using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

public partial class DungeonGameTests
{


    [TestMethod]
    public void SaveAndLoad_RestoreCompleteState()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            GameSnapshot state = QuietState(5, 3);
            state.PlayerHealth = 60;
            DungeonGame before = DungeonGame.Restore(state);
            before.Shoot();
            before.MovePlayer(1, 0);
            Assert.AreEqual(80, before.Player.Health);
            Assert.AreEqual(1, before.CollectedCount);
            Assert.AreEqual(6, before.Ammunition);
            IGameStorage storage = new JsonGameStorage();
            storage.Save(path, before.CaptureState());
            DungeonGame after = DungeonGame.Restore(storage.Load(path));
            Assert.AreEqual(before.TurnCount, after.TurnCount);
            Assert.AreEqual(before.Player.X, after.Player.X);
            Assert.AreEqual(before.Player.Y, after.Player.Y);
            Assert.AreEqual(before.Player.Health, after.Player.Health);
            Assert.AreEqual(before.CollectedCount, after.CollectedCount);
            Assert.AreEqual(before.Ammunition, after.Ammunition);
            Assert.AreEqual(before.DirectionX, after.DirectionX);
            Assert.AreEqual(before.DirectionY, after.DirectionY);
            for (int i = 0; i < before.Treasures.Count; i++)
                Assert.AreEqual(before.Treasures[i].IsCollected, after.Treasures[i].IsCollected);
            for (int i = 0; i < before.Enemies.Count; i++)
            {
                Assert.AreEqual(before.Enemies[i].Kind, after.Enemies[i].Kind);
                Assert.AreEqual(before.Enemies[i].X, after.Enemies[i].X);
                Assert.AreEqual(before.Enemies[i].Y, after.Enemies[i].Y);
                Assert.AreEqual(before.Enemies[i].Health, after.Enemies[i].Health);
            }
            before.MovePlayer(0, -1);
            after.MovePlayer(0, -1);
            Assert.AreEqual(before.Player.X, after.Player.X);
            Assert.AreEqual(before.Player.Y, after.Player.Y);
            Assert.AreEqual(before.Player.Health, after.Player.Health);
            for (int i = 0; i < before.Enemies.Count; i++)
            {
                Assert.AreEqual(before.Enemies[i].X, after.Enemies[i].X);
                Assert.AreEqual(before.Enemies[i].Y, after.Enemies[i].Y);
                Assert.AreEqual(before.Enemies[i].Health, after.Enemies[i].Health);
            }
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void SaveTwice_LoadsTheLatestState()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            DungeonGame game = new DungeonGame();
            IGameStorage storage = new JsonGameStorage();
            game.MovePlayer(1, 0);
            storage.Save(path, game.CaptureState());
            game.MovePlayer(1, 0);
            storage.Save(path, game.CaptureState());
            DungeonGame loaded = DungeonGame.Restore(storage.Load(path));
            Assert.AreEqual(2, loaded.TurnCount);
            Assert.AreEqual(game.Player.X, loaded.Player.X);
            Assert.AreEqual(game.Player.Y, loaded.Player.Y);
            Assert.AreEqual(12, loaded.Enemies.Count);
            for (int i = 10; i < 12; i++)
            {
                Assert.IsTrue(loaded.Enemies[i].IsAlive);
                Assert.AreEqual(game.Enemies[i].X, loaded.Enemies[i].X);
                Assert.AreEqual(game.Enemies[i].Y, loaded.Enemies[i].Y);
                Assert.AreEqual(game.Enemies[i].Health, loaded.Enemies[i].Health);
            }
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void SaveBeforeFirstMove_IsRejected()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        IGameStorage storage = new JsonGameStorage();
        Assert.ThrowsException<InvalidOperationException>(() => storage.Save(path, new DungeonGame().CaptureState()));
        Assert.IsFalse(File.Exists(path));
    }

    [TestMethod]
    public void Storage_RejectsEmptyPathAndMissingFile()
    {
        IGameStorage storage = new JsonGameStorage();
        GameSnapshot state = new DungeonGame().CaptureState();
        Assert.ThrowsException<ArgumentException>(() => storage.Save(" ", state));
        Assert.ThrowsException<ArgumentException>(() => storage.Load(""));
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        Assert.ThrowsException<FileNotFoundException>(() => storage.Load(path));
    }

    [TestMethod]
    public void Save_InvalidStatePreservesPreviousFile()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            DungeonGame game = new DungeonGame();
            game.MovePlayer(1, 0);
            IGameStorage storage = new JsonGameStorage();
            storage.Save(path, game.CaptureState());
            string previous = File.ReadAllText(path);
            GameSnapshot invalid = game.CaptureState();
            invalid.PlayerX = 0;
            Assert.ThrowsException<ArgumentException>(() => storage.Save(path, invalid));
            Assert.AreEqual(previous, File.ReadAllText(path));
            Assert.AreEqual(game.Player.X, DungeonGame.Restore(storage.Load(path)).Player.X);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void MalformedJson_IsRejected()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            File.WriteAllText(path, "{ invalid json");
            IGameStorage storage = new JsonGameStorage();
            Assert.ThrowsException<JsonException>(() => storage.Load(path));
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }
}
