using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class SendFileInChannel : Command
    {
        public override string[] Names
        {
            get;
        } = { "sendfile", "sendfileinchannel"};

        public override string Description => "Sends a file with a message";
        public override string[] Arguments => new string[] { "channel", "file", "string" };
        public override string[] ArgumentDesc => new string[] { "CHANNEL", "FILE", "Message to send with file" };

        public override void Run(params string[] args)
        {
            string message = "";
            var eee = client.GetChannel(Convert.ToUInt64(args[1])) as SocketTextChannel;
            foreach(string arg in args.Skip(3))
            {

                message += arg + " ";

            }
            Log("Attempting to send the message '" + message + "' in the channel " + eee.Name + " with the file '" + args[2] + "'");
            eee.SendFileAsync(args[2], message);
        }
    }
}
