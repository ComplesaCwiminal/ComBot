using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TutorialBot.Modules
{
    public sealed class ExceptionUtility
    {
        private ExceptionUtility()
        {

        }

        public static void LogException(Exception exc, string source)
        {
            {
                StreamWriter sw = File.AppendText("Bot Log.txt");

                sw.WriteLine("[Error]: " + exc.Message);
                sw.WriteLine(exc.StackTrace);
                sw.Close();
            }
        }
    }   
}
