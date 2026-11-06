using System;
using System.IO;
using System.Text.Json;
using DungeonAdventure.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DungeonAdventure.Tests;

[TestClass]
public partial class DungeonGameTests
{
    // В отдельных проверках положение игрока задаётся через данные сохранения.
    private static GameSnapshot QuietState(int x, int y)
    {
        GameSnapshot state = new DungeonGame().CaptureState();
        state.PlayerX = x;
        state.PlayerY = y;
        state.Enemies[2].Health = 0;
        state.Enemies[3].Health = 0;
        state.Enemies[5].Health = 0;
        state.Enemies[6].Health = 0;
        state.Enemies[7].Health = 0;
        state.Enemies[10].Health = 0;
        state.Enemies[11].Health = 0;
        return state;
    }

}
