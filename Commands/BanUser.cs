using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using combot;
using Discord;

namespace combot.Commands
{
    internal class BanUser : Command
    {
        public override string[] Names => new string[] { "banuser", "ban" };
        public override string[] Arguments => new string[] { "guild", "user", "string" };
        public override string[] ArgumentDesc => new string[] { "GUILD", "USER", "Ban Reason" };
        public override string Description => "Bans a specified user in a specified guild.";

        public override async void Run(params string[] args)
        {
            var guild = client.GetGuild(Convert.ToUInt64(args[1])) as IGuild;
            // Grab the user that is specified
            var user = await guild.GetUserAsync(Convert.ToUInt64(args[2]), CacheMode.CacheOnly);
            var BanReason = "";
            foreach (string word in args.Skip(3))
            {
                BanReason += word + " ";
            }
            Log(LogOutputs.All, user.ToString() + "\n" + user.DisplayName + "\n" + user.Status.ToString());
            try
            {
                await user.BanAsync(0, BanReason);
            } catch (Exception ex)
            {
                Log(ex.Message);
            }
            Log(LogOutputs.All, "Banned the user: \"" + user.Username + "\" for the reason: \"" + BanReason + "\"");
        }
    }
}
