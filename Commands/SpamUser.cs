using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class SpamUser : Command
    {
        public override string[] Names => new string[] { "spamuser", "spam", "su" };
        public override string[] Arguments => new string[] { "channel", "int", "string" };
        public override string[] ArgumentDesc => new string[] { "CHANNEL", "Times to spam", "Text to be spammed" };
        public override string Description => "Spams requested message a specified number of times in a chosen channel";
        public override void Run(params string[] args)
        {
            Task.Run(() => {
                var random = new Random();
                string message = "";
                foreach(string argument in args.Skip(3))
                {
                    message += argument + " ";
                }
                Log(LogOutputs.All, "Started spamming!");
                var channel = client.GetChannel(Convert.ToUInt64(args[1])) as SocketTextChannel;
                var timesToSpam = Convert.ToInt32(args[2]);
                for (int i = 1; i <= timesToSpam; i++)
                {
                    channel.SendMessageAsync(message);
                    Thread.Sleep((int)((random.NextDouble() + 0.5) * 1000));
                }
                Log(LogOutputs.All, "Finished spamming " + timesToSpam + " times!");
            });
        }
    }
}