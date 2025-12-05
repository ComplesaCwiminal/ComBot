using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using static combot.Program;
using System.IO;
using Discord;
using combot;
using Newtonsoft.Json;
using System.Threading.Channels;
using System.Net.Mime;

namespace Server.Controllers;

[ApiController]
[Route("[controller]")]
public class IntercomController : ControllerBase
{
    private bool receivingAudio;
    private readonly ILogger<IntercomController> _logger;
    private List<Task> commands = new List<Task>();
    public IntercomController(ILogger<IntercomController> logger)
    {
        _logger = logger;
    }
    [HttpGet("/intercom/recv/{id}")]
    public async Task intercomRecv(string id)
    {

        var cancelToken = new CancellationTokenSource(); // used to cancel Tasks
        byte[] buffer = new byte[8192];
        Log(LogOutputs.All, "WOAH HEY. A CONNECTION???");
        if (audioClient.TryGetValue(ulong.Parse(id), out var client))
        {
            var streams = new System.Collections.Generic.Dictionary<ulong, AudioInStream>();
            var ffmpegProcesses = new System.Collections.Generic.Dictionary<ulong, Process>();
            Action<ulong, AudioInStream> addStream = (id, stream) =>
            {
                lock (streams)
                {
                    streams[id] = stream;
                    ffmpegProcesses[id] = Process.Start(new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = "-hide_banner -i pipe:0 -ac 1 -f u8 -ar 44100 pipe:1",
                        UseShellExecute = false,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                    });
                    Log("FFMPEG started guys");
                }
            };
            client.StreamCreated += async (id, stream) =>
            {
                addStream(id, stream);
                Log("Stream created for stream with ID of: " + id);
            };
            client.StreamDestroyed += async (id) =>
            {
                lock (streams)
                {

                    if (streams.ContainsKey(id))
                    {
                        streams.Remove(id);
                        Log("Stream removed for stream with ID of: " + id);
                    }
                    if (ffmpegProcesses.TryGetValue(id, out Process proc))
                    {
                        proc.Kill();
                        ffmpegProcesses.Remove(id);
                        Log("FFMPEG killed for stream with ID of: " + id);
                    }
                }
            };
            foreach (var kv in client.GetStreams())
            {
                addStream(kv.Key, kv.Value);
            }
            Log("Added streams from the client");

            Log("Started the loop");
            while (true)
            {
                var outBuf = new byte[buffer.Length];
                var tmpBuf = new float[buffer.Length];
                int streamCount;
                System.Collections.Generic.Dictionary<ulong, AudioInStream> usedStreams;
                lock (streams)
                {
                    streamCount = streams.Values.Count;
                    usedStreams = streams;
                }
                foreach (var kv in usedStreams)
                {
                    try
                    {
                        await kv.Value.ReadAsync(buffer);
                        var stream = ffmpegProcesses[kv.Key].StandardInput.BaseStream;
                        await stream.WriteAsync(buffer, 0, buffer.Length);
                        await stream.FlushAsync();
                        await ffmpegProcesses[kv.Key].StandardOutput.BaseStream.ReadAsync(buffer, CancellationToken.None);
                    }
                    catch (Exception e)
                    {
                        Log("Error reading stream: " + e.Message);
                        streamCount--;
                        continue;
                    }
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        tmpBuf[i] += (float)(buffer[i]);
                    }
                }
                for (int i = 0; i < buffer.Length; i++)
                {
                    outBuf[i] = streamCount == 0 ? (byte)0 : (byte)(Math.Clamp(tmpBuf[i] / ((float)streamCount), 0, 255));
                }
                await Response.Body.WriteAsync(outBuf, 0, outBuf.Length);
            }
        }
    }
}
