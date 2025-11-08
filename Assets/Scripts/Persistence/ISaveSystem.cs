using Wargame.Model.Game;

namespace Wargame.Persistence
{
    public interface ISaveSystem
    {
        bool SaveGame(GameState gameState, string filePath);
        GameState LoadGame(string filePath);
        bool SaveExists(string filePath);
    }
}