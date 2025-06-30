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
    internal class StopTalking : Command
    {
        public override string[] Names { get; } = {"stoptalking"};

        public override string[] Arguments => new string[] { "channel"};
        public override string[] ArgumentDesc => new string[] { "CHANNEL" };
        public override string Description { get; } = "Leaves one of the connected voice channels";

        public override void Run(params string[] args)
        {
            audioClient.TryGetValue(ulong.Parse(args[1]), out IAudioClient aClient);
            
            if (aClient != null)
            {
                audioClient.Remove(ulong.Parse(args[1]));
                aClient.StopAsync();
            } else
            {
                Log(LogOutputs.All, "Uh oh! No channel!");
            }
        }
    }
}
