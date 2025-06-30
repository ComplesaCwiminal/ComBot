using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutorialBot;

namespace combot.Commands
{
    internal class Talk : Command
    {
        // the first command ever made, excuse the mess
        public ulong ServerID;
        public ulong ChannelID;
        public SocketTextChannel veses;
        public override string[] Names => new string[]  {"talk","speak"};
        public override string[] Arguments => new string[] { "channel", "string" };
        public override string[] ArgumentDesc => new string[] { "CHANNEL", "Message to say in the channel" };
        public override string Description => "Sends a message to the specified channel.";
        public override void Run(params string[] args)
        {
            int i = 0;
            string text = "";
            if (args.Length >= 2)
            {
                i++;
            }
            foreach (string argument in args.Skip(2))
            {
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
                    veses = client.GetChannel(Convert.ToUInt64(args[1])) as SocketTextChannel;

                    veses.SendMessageAsync(text);
                    Log("OK! Sent \"" + text + "\" in the guild: " + veses.Guild.Name + " in the channel: " + veses.Name, true);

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
