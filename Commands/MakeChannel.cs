using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class MakeChannel : Command
    {
        public override string[] Names => new string[] { "makechannel", "createchannel", "mkchnl"};
        public override string[] Arguments => new string[] { "guild", "string" };
        public override string[] ArgumentDesc => new string[] { "GUILD", "Channel Name (cannot contain spaces)" };
        public override string Description => "Makes a text channel in a server, unconfigured ofc";
        public override void Run(params string[] args)
        {
            // grabs the specified guild and creates a new text channel in it
            var guild = client.GetGuild(Convert.ToUInt64(args[1])) as SocketGuild;
            guild.CreateTextChannelAsync(args[2]);
        }
    }
}
