using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class SetGameActivity : Command
    {
        public override string[] Names { get; } = { "setgameactivity", "setgame"};
        public override string[] Arguments => new string[] { "string" };
        public override string[] ArgumentDesc => new string[] { "Activity Type (listening, watching, streaming, competing, playing)" };

        public override string Description { get; } = "Sets the reported game that the bot is playing";

        public override void Run(params string[] args)
        {
            ActivityType lmao = ActivityType.Playing;
            if (args.Length >= 3)
            {
                switch (args[args.Length - 1].ToLower())
                {
                    //case "CustomStatus":
                      //  lmao = ActivityType.CustomStatus;
                        //break;
                    case "listening":
                        lmao = ActivityType.Listening;
                        break;
                    case "watching":
                        lmao = ActivityType.Watching;
                        break;
                    case "streaming":
                        lmao = ActivityType.Streaming;
                        break;
                    case "competing":
                        lmao = ActivityType.Competing;
                        break;
                    default:
                        lmao = ActivityType.Playing;
                        break;
                }
            }
            client.SetGameAsync(args[1], null, lmao);
                Log(LogOutputs.All, "uhhhh b " + lmao.ToString());
        }
    }
}
