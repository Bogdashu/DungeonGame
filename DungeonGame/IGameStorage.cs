namespace DungeonAdventure.Core;

public interface IGameStorage
{
    void Save(string path, GameSnapshot snapshot);
    GameSnapshot Load(string path);
}
