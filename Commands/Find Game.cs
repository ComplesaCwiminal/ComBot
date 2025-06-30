using combot;
public class FindGame : Command
{
    public override string[] Names => new string[] { "findgame" };
    public override string[] Arguments => new string[] { "user", "string" };
    public override string[] ArgumentDesc => new string[] { "User", "File Name" };
    public override string Description => "Finds a game.";

    public override void Run(params string[] args)
    {

        var foundGame = Program.gm.findGame((args.Length > 3 ? args[2] : client.CurrentUser.Id.ToString()), ulong.Parse(args[1]));
        Log("Started the game with the following values, Attributed to " + client.CurrentUser.Id + " (Name: " + client.CurrentUser.GlobalName + ") With the Difficulty " + args[1]);
    }
}