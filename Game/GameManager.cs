using System.Drawing;

namespace combot.Game;
public class GameManager
{
    Dictionary<ulong, Dictionary<string,GameInstance>> GameInstances = new Dictionary<ulong, Dictionary<string, GameInstance>>();

    public bool startGame(ulong userID, string saveName)
    {
        var instance = new GameInstance();
        instance.startNewGame(saveName);


        if (GameInstances.TryGetValue(userID, out var userGames))
        {
            if (!userGames.TryGetValue(saveName, out var game))
            {
                userGames.Add(saveName, instance);
                return true;
            }
            return false;
        } else
        {
            var dict = new Dictionary<string, GameInstance>();
            dict.Add(saveName, instance);

            GameInstances.Add(userID, dict);
            return true;
        }
        return false;
    }

    // returns the game instance from your save name, and your ID
    public GameInstance? findGame(string SaveName, ulong userID) // We use the ID to allow duplicate games with the same name
    {
        this.GameInstances.TryGetValue(userID, out var userGames);
        userGames.TryGetValue(SaveName, out var game);
        return game;
    }

    // returns the first game instance from your ID
    public GameInstance? findGame(ulong userID) // We use the ID to allow duplicate games with the same name
    {
        this.GameInstances.TryGetValue(userID, out var userGames);
        return userGames.Values.ToArray()[0];
    }
}