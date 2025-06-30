using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using combot;

namespace combot.Commands
{
    internal class Login : Command
    {
        public bool correct;
        public string[] AcceptedHashedPWs = { "ABA226FDFA2719AA9463AE0A726D7EC7DE8CC1486054FA5CA5BFE536B16862E9" };
        public override string[] Names
        {
            get;
        } = { "login", "signin","logon"};
        public override string[] Arguments => new string[] { "password" };
        public override string[] ArgumentDesc => new string[] { "Password" };

        public override string Description => "Login to allowed to use admin things!";

        public override void Run(params string[] args)
        {
            var input = args.Skip(1);
            var inputstr = "";
            foreach(string inputsring in input)
            {
                inputstr += inputsring;
            }
            foreach (string HashedPw in AcceptedHashedPWs)
            {
                if (Program.GetHashString(inputstr) == HashedPw)
                {
                    Log(HashedPw, true);
                    correct = true;
                }
            }
            if(correct)
            {
                 // doesn't currently log you in
                 Log("You are now logged in!", true);
            }
            else
            {
                Log("Incorrect", true);
            }
        }
    }
}
