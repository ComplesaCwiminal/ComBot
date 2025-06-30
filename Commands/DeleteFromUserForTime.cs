using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using combot;
using Discord;

namespace combot.Commands
{
    internal class DeleteFromUserForTime : Command
    {
        public static IUser userData;
        public override string[] Names => new string[] { "timeout", "deletefromuser", "to", "rmes" };
        public override string[] Arguments => new string[] { "ulong", "int"};
        public override string[] ArgumentDesc => new string[] { "Not Implemented", "Not Implemented" };
        public override string Description => "Removes any message from a user for a specified time in seconds, if a channel is supplied, it will not apply there.";
        public override async void Run(params string[] args)
        {
            /*
            var user = client.GetUser(Convert.ToUInt64(args[1])) as IUser;
            userData = user;
            Task.Run(async () =>
            {
                await user.SendMessageAsync("I'm sorry, you have been prevented from sending messages for " + args[2] + " seconds...");
                Thread.Sleep(836);
                await user.SendMessageAsync("I'm fucking with you, I am not sorry.");
                Thread.Sleep(1525);
                await user.SendMessageAsync("You are timed out tho.");

            });
            foreach (User usner in Program.UsersList)
            {
                if (usner.Id == userData.Id)
                {
                    usner.timedOut = true;
                    break;
                }
            }
            var timer = new System.Timers.Timer(Convert.ToInt32(args[2]) * 1000);
            timer.Elapsed += TimerDone;
            timer.AutoReset = false;
            timer.Enabled = true;
            */
        }

        public static void TimerDone(object source, ElapsedEventArgs e)
        {
            /*
            foreach (User user in Program.UsersList)
            {
                if (user.Id == userData.Id)
                {

                    user.timedOut = false;
                }
            }
            userData.SendMessageAsync("Ok fine I forgive you now");
            */
        }
    }
}
