using Discord;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class InviteMemberToServer : Command
    {
        public override string[] Names { get; } = { "sendinvite" };

        public override string[] ArgumentDesc => new string[] {  };
        public override string[] Arguments => new string[] { };
        public override string Description { get; } = "send invite";

        public override void Run(params string[] args)
        {
            //var killyou = client.GetGuild(Convert.ToUInt64(args[1]));
            // var killme = client.GetUser(Convert.ToUInt64(args[2])).SendMessageAsync(killyou);
        }
    }
}
