using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace combot.Commands
{
    internal class TakeRole : Command
    {
        public override string[] Names => new string[] { "takerole" };
        public override string[] Arguments => new string[] { "guild", "user", "ulong" };
        public override string[] ArgumentDesc => new string[] { "GUILD", "USER", "Role ID to remove"};
        public override string Description => "takes a chosen role from a user";
        public override void Run(params string[] args)
        {
                var cum = client.GetGuild(Convert.ToUInt64(args[1])).GetUser(Convert.ToUInt64(args[2]));
                cum.RemoveRoleAsync(Convert.ToUInt64(args[3]));
        }
    }
}
