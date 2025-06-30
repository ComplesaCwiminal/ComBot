using Discord;
using Discord.Audio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static combot.Program;

namespace combot.Commands
{
    internal class PlaySound : Command
    {
        public override string[] Names => new string[] { "playsound", "vcspeak" };
        public override string[] Arguments => new string[] { "ulong", "string" };
        public override string[] ArgumentDesc => new string[] { "CHANNEL", "Audio Name" };
        public override string Description => "Plays an audio file.";

        AudioOutStream discord = null;
        public override void Run(params string[] args)
        {
            var path = "";
            foreach(var str in args.Skip(2))
            {
                path += str + " ";
            }

            _ = Task.Run(async () => {

                audioClient.TryGetValue(ulong.Parse(args[1]), out IAudioClient aClient);
                if (aClient == null)
                {
                    return;
                }
                var ffmpeg = Process.Start(new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-hide_banner -i \"{path}\" -ac 2 -f s16le -ar 48000 pipe:1 ",
                UseShellExecute = false,
                RedirectStandardOutput = true,
            });
                var output = ffmpeg.StandardOutput.BaseStream;
                if (discord == null)
                {
                    discord = aClient.CreatePCMStream(AudioApplication.Mixed);
                }
                try { await output.CopyToAsync(discord); }
                finally {
                    Log("AAAAAAAAAAAA... Done...");
                    await discord.FlushAsync();
                    ffmpeg.Close();
                    discord = null;
                }
            });

        }
    }
}
