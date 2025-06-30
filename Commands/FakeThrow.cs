using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Channels;
using System.Threading.Tasks;
using combot;
using Discord;

namespace combot.Commands
{
    internal class FakeThrow : Command
    {
        public override string[] Names => new string[] { "throwerror", "throwfakeerror" };
        public override string[] Arguments => new string[] { "channel", "int" };
        public override string[] ArgumentDesc => new string[] { "CHANNEL", "Error type, 1 for failed uint parse, 2 for divide by zero, 3 for null reference" };
        public override string Description => "Throws a fake error in the specified channel";
        public override async void Run(params string[] args)
        {
            // Getting the channel that the error is to be thrown into.
            // a missing or malformed argument will throw an error so this will be a try as well
            try
            {
                var channel = client.GetChannel(Convert.ToUInt64(args[1])) as SocketTextChannel;
                int chosenError = 0;

                Log(LogOutputs.All, args.Length.ToString());
                if (args.Length > 2)
                {
                    Log(LogOutputs.All, "Changing error type!");
                    chosenError = Convert.ToInt32(args[2]);
                }
                //make an ACTUAL error, but catch it so the program doesnt crash
                try
                {
                    switch (chosenError)
                    {
                        case 2: // divide by zero
                            Log(LogOutputs.All, "Error 2 for value: " + chosenError);
                            int zero = 0;
                            float lol = 1 / zero;
                            break;
                        case 3: // null reference exception
                            int[] lmao = null;
                            lmao[1] = 1;
                            break;
                        default: // cannot convert
                            Log(LogOutputs.All, "Error 1 for value: " + chosenError);
                            Convert.ToUInt64("afdfdfee87");
                            break;
                    }
                }
                catch (Exception e)
                {
                    var EmbedBuilder = new EmbedBuilder()
                    {
                        Title = "An unhandled exception by " + e.Source + " has been thrown",
                        Description = "Exception is as follows: " + e.Message,
                        Color = Color.Red
                    };
                    Embed embed = EmbedBuilder.Build();
                    await channel.SendMessageAsync(embed: embed);
                    await client.SetStatusAsync(UserStatus.Invisible);
                }
            }
            catch(Exception e)
            {
                Log("[{0}] [{1}]: A missing or malformed argument was caught: \"" + e.Message + "\"", "Error", e.Source);
            }
        }
    }
}
