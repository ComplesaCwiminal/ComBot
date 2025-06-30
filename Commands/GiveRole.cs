using System.Collections;

public class GiveRole : Command
{

    public override string[] Names => new string[] { "giverole", "addrole", "gr"};
    public override string[] Arguments => new string[] { "guild", "user", "ulong" };
    public override string[] ArgumentDesc => new string[] { "GUILD", "USER", "Role id" };
    public override string Description => "Gives a user in a guild 1 role.";
    public override void Run(params string[] args)
    {
            try {
            var user = client.GetGuild(Convert.ToUInt64(args[1])).GetUser(Convert.ToUInt64(args[2]));
            Log(LogOutputs.All, user.ToString() + " " + user.Guild + " ");
            user.AddRoleAsync(client.GetGuild(Convert.ToUInt64(args[1])).GetRole(Convert.ToUInt64(args[3])));
            Log(LogOutputs.All, "K, giving " + user.Username + ", the role " + client.GetGuild(Convert.ToUInt64(args[1])).GetRole(Convert.ToUInt64(args[3])).Name);
        }
        catch(Exception ex)
        {
            
            Log(LogOutputs.All, "Boy thats not a user, you p/doit");
            Log(LogOutputs.All, "" + Convert.ToUInt64(args[2]).ToString() + " " + client.GetUser(Convert.ToUInt64(args[1])));
        }
    }
}

