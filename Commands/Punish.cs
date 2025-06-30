using System.Collections;

public class Punish : Command
{

    public override string[] Names => new string[] { "timeout", "timeoutuser","putaloserintimout"};
    public override string[] Arguments => new string[] { "guild", "user", "int" };
    public override string[] ArgumentDesc => new string[] { "GUILD", "USER", "Time out length" };
    public override string Description => "throw new NotImplementedException();";
    public override async void Run(params string[] args)
    {
        var laser = client.GetGuild(Convert.ToUInt64(args[1])) as IGuild;
        var looser = await laser.GetUserAsync(Convert.ToUInt64(args[2]), CacheMode.CacheOnly);
        var loser = looser as SocketGuildUser;
        try
        {
            await loser.SetTimeOutAsync(new TimeSpan(0, 0, Convert.ToInt32(args[3]))); // timeout time in seconds
        }
        catch(Discord.Net.HttpException e)
        {
            Log(LogOutputs.All, e.Reason);
            Log(LogOutputs.All, e.Data.Values.ToString());
        }
        Log(LogOutputs.All, "K, timing out the loser: \"" + looser.Nickname + "\" in the server:\"" + loser.Guild.Name + "\"");

    }
    
}

