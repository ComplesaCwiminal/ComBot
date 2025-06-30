using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class SpamFMs : Command
    {
        public override string[] Names => new string[] { "spamdm", "sdm" };
        public override string[] Arguments => new string[] { "user", "int", "string" };
    public override string[] ArgumentDesc => new string[] { "USER", "Times it should spam", "Message to spam" };
        public override string Description => "Spams requested message a specified number of times in a chosen channel";
        public override void Run(params string[] args)
        {
            Task.Run(async () => {
                var random = new Random();
                string message = "";
                foreach (string argument in args.Skip(3))
                {
                    message += argument + " ";
                }
                Log(LogOutputs.All, "Started spamming!");
                var user = await client.GetUserAsync(Convert.ToUInt64(args[1]));
                var timesToSpam = Convert.ToInt32(args[2]);
                for (int i = 1; i <= timesToSpam; i++)
                {
                    user.SendMessageAsync(message);
                    Thread.Sleep((int)((random.NextDouble() + 1.0) * 1000));
                }
                Log(LogOutputs.All, "Finished spamming " + timesToSpam + " times!");
            });
        }
    }
    
}