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
    internal class SendAudioToConnected : Command
    {
        private ulong Aclient;
        public override string[] Names { get; } = { "joinvoicechat", "joinvc", "entervc" };

        public override string[] Arguments => new string[] { "guild", "channel" };
        public override string[] ArgumentDesc => new string[] { "GUILD", "CHANNEL" };
        public override string Description { get; } = "Enters a voice chat and awaits further instructions";

        public override void Run(params string[] args)
        {
            if (args.Length < 3)
            {
                Log("Error: Too few arguments.");
                return;
            }
            _ = Task.Run(async () => {
                var guild = _staticclient.GetGuild(Convert.ToUInt64(args[1]));
                if (guild == null)
                {
                    Log("Error: guild not found.");
                    return;
                }
                var vChannel = guild.GetVoiceChannel(Convert.ToUInt64(args[2])) as IVoiceChannel;
                if (vChannel == null)
                {
                    Log("Error: channel not found.");
                    return;
                }
                Log(LogOutputs.All, vChannel.Name);
                IAudioClient vc = null;
                try
                {
                    vc = await vChannel.ConnectAsync();
                    vc.Connected += Vc_Connected;
                } catch(Exception e)
                {
                    Log(e.Message);
                    return;
                }

                    Log(LogOutputs.All, "Successful Connection");
                    var test = vc.GetStreams().Values.ToList();
                    audioClient.Add(ulong.Parse(args[2]), vc);

                    Aclient = ulong.Parse(args[2]);

                    vc.Disconnected += remove;
            });
        }

        private Task Vc_Connected()
        {
            Log("VC CONNECTED!");
            return null;
        }

        public async Task remove(Exception e)
        {
            Log("Disposing of an object, got exception details: " + e.Message);
            audioClient.Remove(Aclient);
        }

    }
}
