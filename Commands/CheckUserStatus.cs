using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class CheckUserStatus : Command
    {
        public override string[] Names { get; } = { "checkuser", "checkuserstatus"};

        public override string[] Arguments => new string[] { "user" };
        public override string[] ArgumentDesc => new string[] { "USER" };
        public override string Description { get; } = "Gets whether a specified user is Online, Idle, AFK, Invisible, or Offline";

        public override void Run(params string[] args)
        {
            Log(LogOutputs.All, "" + client.GetUser(Convert.ToUInt64(args[1])).Status);
        }
    }
}
