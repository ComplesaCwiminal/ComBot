using combot;
public class StartGame : Command
{
    public override string[] Names => new string[] { "startgame" };
    public override string[] Arguments => new string[] { "string", "string" };
    public override string[] ArgumentDesc => new string[] { "File Name", "The Difficulty" };
    public override string Description => "Starts a game.";

    public override void Run(params string[] args)
    {
        Program.gm.startGame(client.CurrentUser.Id, args[1]);
        Log("Started the game with the following values, Attributed to " + client.CurrentUser.Id + " (Name: " + client.CurrentUser.GlobalName + ") With the Difficulty " + args[1]);
    }
}