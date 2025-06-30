using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutorialBot;

namespace combot.Commands
{
    internal class DmTalk : Command
    {
        public override string[] Names => new string[] { "dm", "speakdm" };
        public override string[] Arguments => new string[] { "ulong", "string" };
        public override string[] ArgumentDesc => new string[] { "USER", "Message to say to the user" };
        public override string Description => "Sends a message to the specified channel.";

        public override async void Run(params string[] args)
        {
            string text = "";
            // foreach argument, past the first two
            foreach (string argument in args.Skip(2))
            {
                // collect the text, and seperate with spaces
                if (text == "")
                {
                    text += argument;
                }
                else
                {
                    text += " " + argument;
                }
            }

            try
            {
                // Why is this names veses?
                // get the user
                var veses = await client.GetDMChannelAsync(ulong.Parse(args[1]));
                if(veses == null)
                {
                    veses = await (await client.GetUserAsync(ulong.Parse(args[1]))).CreateDMChannelAsync();
                }
                // and then send the collected message
                await veses.SendMessageAsync(text);
                Log("OK! Sent \"" + text + "\" to: " + veses.Name, true);

            }
            catch (System.NullReferenceException e)
            {
                // did you ever notice how none of the argument things are the same?
                // yeah, me neither...
                Log("One or more arguments are missing from the command.", true);
                Log(LogOutputs.All, "Stacktrace is: " + e.StackTrace);
            }
            catch (System.FormatException e)
            {
                // Seriously tho
                Log("The channel ID failed to convert.", true);
                Log(LogOutputs.All, "Stacktrace is: " + e.StackTrace);
            }
        }
    }
}
