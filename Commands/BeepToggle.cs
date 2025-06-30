using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using combot;

namespace combot.Commands
{
    internal class BeepToggle : Command
    {
        public override string[] Names => new string[] { "beeptoggle", "togglebeep", "togglebeeponmessage", "bt"};
        public override string[] Arguments => new string[] { };
        public override string[] ArgumentDesc => new string[] {};
        public override string Description => "Toggles beeping when a message is sent.";
        public override void Run(params string[] args)
        {
            if(Program.beepEnabled)
            {
                Program.beepEnabled = false;
                Log(LogOutputs.All, "Got it! disabling beeping when a message is sent!", true);
            }
            else
            {
                Program.beepEnabled = true;
                Log(LogOutputs.All, "Got it! enabling beeping when a message is sent!", true);
            }
        }
    }
}
