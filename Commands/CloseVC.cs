using Discord;
using Discord.Audio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static combot.Program;

namespace combot.Commands
{
    internal class CloseVC : Command
    {
        public override string[] Names { get; } = {"CloseVC" };

        public override string[] Arguments => new string[] { "int"};
        public override string[] ArgumentDesc => new string[] { "CHANNEL" };
        public override string Description { get; } = "Leaves one of the connected voice channels";

        public override void Run(params string[] args)
        {
            audioClient[ulong.Parse(args[1])].StopAsync();
            audioClient[ulong.Parse(args[1])].Dispose();
            
        }
    }
}
