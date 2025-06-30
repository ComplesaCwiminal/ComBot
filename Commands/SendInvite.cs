using Discord.Rest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class SendInvite : Command
    {
        public override string[] Names => new string[] { "sendinvite", "sinv" };
        public override string[] Arguments => new string[] { "user", "guild"};
        public override string[] ArgumentDesc => new string[] { "USER", "GUILD" };
        public override string Description => "Spams requested message a specified number of times in a chosen channel";
        public override async void Run(params string[] args)
        {
            var random = new Random();
            IUser user = await client.GetUserAsync(Convert.ToUInt64(args[1]));
            var sds = await client.GetGuild(Convert.ToUInt64(args[2])).GetInvitesAsync();
            var ErrOutInfo = client.GetGuild(Convert.ToUInt64(args[2]));
            var asdsa = sds.ToArray();
            RestInviteMetadata finalResult = null;
            for (int i = 0; i < sds.Count; i++)
            {
                if (client.GetChannel(asdsa[i].ChannelId).GetChannelType() == ChannelType.Text ) {
                    finalResult = asdsa[i];
                    break;
                }
            }
            if (finalResult != null)
            {

                user.SendMessageAsync(finalResult.Url);
            }
            else
            {
                user.SendMessageAsync("I tried to send you a server invite to " + ErrOutInfo.Name + " but I couldn't find a valid invite");
            }
                    user.SendMessageAsync(" ");
                    Thread.Sleep((int)((random.NextDouble() + 1.0) * 1000));
        }
    }
    
}