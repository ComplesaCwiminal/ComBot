using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static combot.Program;

namespace combot.Commands
{
    internal class BlockMessage : Command
    {
        // the first command ever made, excuse the mess
        public ulong ServerID;
        public ulong ChannelID;
        public SocketTextChannel veses;
        public override string[] Names => new string[] { "block", "blockMessage" };
        public override string[] Arguments => new string[] { "guild", "string" };
        public override string[] ArgumentDesc => new string[] { "GUILD", "Message to be blocked" };
        public override string Description => "Blocks a message in a given guild.";
        public override void Run(params string[] args)
        {
            string blockedMessage = args[2];
            foreach (var arg in args.Skip(3))
            {
                blockedMessage += " " + arg;
            }
            Program.onGetMessage += (SocketCommandContext message) =>
            {
                if (message.Message.Content.ToLower().Contains(blockedMessage.ToLower()) && message.Guild.Id == ulong.Parse(args[1]))
                {
                    message.Message.DeleteAsync();
                }
            };
        }
    }
}
