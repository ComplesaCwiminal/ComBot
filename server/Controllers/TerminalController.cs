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

namespace Server.Controllers;

[ApiController]
[Route("[controller]")]
public class TerminalController : ControllerBase
{
    bool loggedIn;
    private WebSocket webSocket;
    private WebSocket streamWebSocket;
    public static WebSocket staticwebSocket;

    private readonly ILogger<TerminalController> _logger;
    private List<Task> commands = new List<Task>();

    public TerminalController(ILogger<TerminalController> logger)
    {
        _logger = logger;
    }

    [HttpGet("/terminal/{time}")]
    public async Task terminalGet(string time)
    {
        // Accept the websocket
        webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();

        var cancelToken = new CancellationTokenSource(); // used to cancel Tasks
        var date = DateTime.Now;
        var dTime = DateTime.Parse(time);
        Passwords passwords = JsonConvert.DeserializeObject<Passwords>(System.IO.File.ReadAllText("Passwords.json"));

        var buffer = new byte[1024];

        var recieveResult = await webSocket.ReceiveAsync(
            new ArraySegment<byte>(buffer), CancellationToken.None);

        Log(passwords.PasswordHash, LogOutputs.All);
        Log(passwords.username, LogOutputs.All);

        var ourHash = Program.GetHashString(passwords.PasswordHash + passwords.username);

        // The input.
        StringBuilder input = new();

        for (int i = 0; i < buffer.Length; i++)
        {
            var b = buffer[i];
            if (b == 0)
            {
                break;
            }
            input.Append((char)b);

            buffer[i] = 0;
        }

        var hash = input.ToString();

        Log(ourHash, LogOutputs.Console);
        Log(hash, LogOutputs.Console);

        if (hash.ToLower() == ourHash.ToLower()) {

        if (HttpContext.WebSockets.IsWebSocketRequest)
        {
            staticwebSocket = webSocket;
            buffer = new byte[1024 * 4];
            // if the message should be a timestamp
            bool ts = true;
            // Recieve the first message.
            recieveResult = await webSocket.ReceiveAsync(
                new ArraySegment<byte>(buffer), CancellationToken.None);
            // The input.
            input = new();
            while (!recieveResult.CloseStatus.HasValue)
            {
                var position = Output.output.Position;
                // Convert the buffer to a string.
                for (int i = 0; i < buffer.Length; i++)
                {
                    var b = buffer[i];
                    if (b == 0)
                    {
                        break;
                    }
                    input.Append((char)b);

                    buffer[i] = 0;
                }
                // Is this the end of the message?
                if (recieveResult.EndOfMessage)
                {
                    var str = input.ToString();

                        if (!ts) {
                            Log(LogOutputs.File, "> " + str);
                            string[] CommandSplit = str.Split(' ');
                            CommandSplit[0].ToLower();
                            // try to create the task and add it to the task list
                            try
                            {
                                await Task.Run(async () =>
                                {
                                    try
                                    {
                                        CommandHelper.GetCommand(CommandSplit[0]).Run(CommandSplit);
                                    }
                                    catch (System.Collections.Generic.KeyNotFoundException)
                                    {
                                        switch (CommandSplit[0])
                                        {
                                            case "guildRequest":
                                                await SendGuild(new GuildInfo("Log"));

                                                foreach (SocketGuild guild in grabAllConnectedServers())
                                                {
                                                    await SendGuild(guild);
                                                }

                                                break;
                                            case "channelRequest":
                                                if (!CommandSplit[1].Contains("-"))
                                                {
                                                    await SendChannel(grabAllChannelsInServer(ulong.Parse(CommandSplit[1])));
                                                }
                                                else
                                                {
                                                    switch (CommandSplit[1])
                                                    {
                                                        case "-5":
                                                            await SendMessageStatic("Bot Log", "./BotLogIcon128px.png", "-5 ", grabLogMessages(1024 * 150), DateTime.Now);
                                                            break;
                                                        case "-255":
                                                            await SendChannel(await grabAllDMChannels());
                                                            break;
                                                    }
                                                }
                                                break;
                                            case "messageRequest":
                                                foreach (IMessage message in (await grabMessagesfromAchannel(150, CommandSplit[1], CommandSplit[2])).Reverse())
                                                {
                                                    await SendDiscordMessage(message);
                                                }
                                                break;
                                            case "userRequest":
                                                if (CommandSplit.Length >= 2)
                                                {
                                                    if (!CommandSplit[1].Contains("-"))
                                                    {
                                                        foreach (SocketGuildUser user in grabAllUsersWithinServer(ulong.Parse(CommandSplit[1])).Reverse())
                                                        {
                                                            await SendUser(user);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    foreach (SocketUser user in await grabAllUsers())
                                                    {
                                                        await SendUser(user);
                                                    }
                                                }

                                                break;
                                            case "DMmessageRequest":
                                                foreach (IMessage message in (await grabDMMessagesFromUser(150, CommandSplit[1])).Reverse())
                                                {
                                                    await SendDiscordMessage(message);
                                                }
                                                break;
                                            case "commandRequest":
                                                foreach (Command command in CommandHelper.CommandSet)
                                                {
                                                    await SendCommand(command);
                                                }
                                                break;
                                            case "cancelRequest":
                                                //cancelToken.Cancel();
                                                break;
                                            default:
                                                Log(LogOutputs.All, CommandSplit[0] + " is not recognised as a command");
                                                break;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        Log(LogOutputs.All, "CODE ERROR: {0}", e.Message);
                                    }
                                    commands.RemoveAt(commands.Count - 1);
                                }, cancelToken.Token);

                            } catch
                            {
                                // Do something with the error ig, but make sure the ts flag swaps
                            }
                        } else
                        {
                            TimeSpan timestamp = DateTime.Parse(str) - DateTime.UnixEpoch;
                            TimeSpan now = DateTime.Now - DateTime.UnixEpoch;
                            int leniancy = 300;
                            if (now.TotalSeconds - leniancy < timestamp.TotalSeconds)
                            {
                                // good
                            }
                            else
                            {
                                await webSocket.CloseAsync(WebSocketCloseStatus.PolicyViolation, "ERROR", CancellationToken.None); // error
                            }

                        }

                    ts = !ts;
                    input.Clear();
                }
                Output.output.Seek(position, SeekOrigin.Begin);

                // Recieve the next message.
                recieveResult = await webSocket.ReceiveAsync(
                    new ArraySegment<byte>(buffer), CancellationToken.None);
            }
            // Close the socket.
            await webSocket.CloseAsync(
                recieveResult.CloseStatus.Value,
                recieveResult.CloseStatusDescription,
                CancellationToken.None
            );
        }
        else
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        }
        } else
        {
            Log("Erronious attempt to log into websocket");
        }
    }

    [HttpGet("/stream/{id}")]
    public async Task streamGet(string id)
    {
        if (HttpContext.WebSockets.IsWebSocketRequest)
        {
            streamWebSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
            Log("accepted a stream socket, that is requesting the id: " + id);
            AudioInStream inStream = null;
            IAudioClient curClient = null;
            if (audioClient.TryGetValue(ulong.Parse(id), out var client)) {
                Log("found something!");
                foreach (var audioStream in client.GetStreams().Values)
                {
                    inStream = audioStream;
                    curClient = client;
                }
            }
            
            if (inStream == null) return;
            while (true)
            {
                byte[] buffer = new byte[1024];
                await inStream.ReadAsync(buffer);
                await streamWebSocket.SendAsync(buffer, WebSocketMessageType.Binary, true, CancellationToken.None);
                if (curClient.ConnectionState == ConnectionState.Disconnected)
                {
                    Log("Closing socket with the id: " + id);
                    await streamWebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
                    return;
                }
                await streamWebSocket.ReceiveAsync(buffer, CancellationToken.None);
                if (streamWebSocket.State == WebSocketState.CloseReceived)
                {
                    Log("Closing socket with the id: " + id);
                    await streamWebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
                    return;
                }
            }
        }
    }


    class RoleInfo
    {
        public ulong Id { get; set; }
        public string Name { get; set; }
        public string color { get; set; }
        public int position { get; set; }
        public bool displaySeperate {  get; set; }
        
        public RoleInfo(SocketRole role)
        {
            this.Id = role.Id;
            this.Name = role.Name;
            this.color = role.Color.ToString();
            this.position = role.Position;
            this.displaySeperate = role.IsHoisted;
        }
    }
    class UserInfo
    {
        public string userName { get; set; }
        public string userID { get; set; }
        public string IconURL { get; set; }
        public RoleInfo[] roles { get; set; }
        public bool fromServer { get; set; }
        
        public UserInfo(SocketUser user)
        {
            fromServer = false;
            roles = new RoleInfo[0];
            userName = user.Username;
            userID = user.Id.ToString();
            if (user.GetAvatarUrl() != null)
            {
                IconURL = user.GetAvatarUrl();
            }
            else
            {
                IconURL = user.GetDefaultAvatarUrl();
            }
        }

        public UserInfo(SocketGuildUser user)
        {
            fromServer = true;
            List<RoleInfo> roles = new List<RoleInfo>();
                foreach(SocketRole role in user.Roles)
                {
                    roles.Add(new RoleInfo(role));
                }
            this.roles = roles.ToArray();
            userName = user.Username;
            userID = user.Id.ToString();
            if (user.GetAvatarUrl() != null)
            {
                IconURL = user.GetAvatarUrl();
            }
            else
            {
                IconURL = user.GetDefaultAvatarUrl();
            }
        }
    }

    // every message is mandated to come with a timestamp
    public async void socketSend(string message)
    {
        DateTime time = DateTime.Now;
        var timeBytes = Encoding.UTF8.GetBytes(time.ToString());
        var bytes = Encoding.UTF8.GetBytes(message);
        // Send the output.
        try {
        if (staticwebSocket.State == WebSocketState.Open)
        {
            await webSocket.SendAsync(new ArraySegment<byte>(timeBytes), System.Net.WebSockets.WebSocketMessageType.Text, true, CancellationToken.None);
            await webSocket.SendAsync(new ArraySegment<byte>(bytes), System.Net.WebSockets.WebSocketMessageType.Text, true, CancellationToken.None);
        }
    }  catch (WebSocketException e)
        {
            Log("A websocket error occured: " + e.Message);
        }
    }

    public static async void socketstaticSend(string message)
    {
        DateTime time = DateTime.Now;
        var timeBytes = Encoding.UTF8.GetBytes(time.ToString());
        var bytes = Encoding.UTF8.GetBytes(message);
        // Send the output.
        try
        {
            if (staticwebSocket.State == WebSocketState.Open)
            {
                await staticwebSocket.SendAsync(new ArraySegment<byte>(timeBytes), System.Net.WebSockets.WebSocketMessageType.Text, true, CancellationToken.None);
                await staticwebSocket.SendAsync(new ArraySegment<byte>(bytes), System.Net.WebSockets.WebSocketMessageType.Text, true, CancellationToken.None);
            }
        } catch (WebSocketException e)
        {
            Log("A websocket error occured: " + e.Message);
        }
    }

    public async Task SendUser(SocketUser user)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(new UserInfo(user), options);
        jsonString = "U:" + jsonString;
        socketSend(jsonString);


    }

    public async Task SendUser(SocketGuildUser user)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(new UserInfo(user), options);
        jsonString = "U:" + jsonString;
        socketSend(jsonString);
    }

    class GuildInfo
    {
        public string guildName { get; set; }
        public string guildID { get; set; }
        public string guildDefaultChannelId { get; set; }
        public ulong? ruleChannelID { get; set; }
        public string guildDescription {get; set;}
        public string iconURL { get; set;} 
        public GuildInfo(SocketGuild guild)
        {
            if (guild.RulesChannel != null) {
                this.ruleChannelID = guild.RulesChannel.Id;
            } else
            {
                this.ruleChannelID = null;
            }
            this.guildDescription = guild.Description;
            this.iconURL = guild.IconUrl;
            guildDefaultChannelId = guild.DefaultChannel.Id.ToString();
            guildID = guild.Id.ToString();
            guildName = guild.Name;
        }
        public GuildInfo(string name)
        {
            guildID = "-5";
            guildName = name;
        }
    }

    public async Task SendGuild(SocketGuild guild)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(new GuildInfo(guild), options);

        jsonString = "S:" + jsonString;

        socketSend(jsonString);
    }

    async Task SendGuild(GuildInfo guild)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(guild, options);

        socketSend("S:" + jsonString);
    }
    class ChannelInfo
    {
        public string channelName { get; set; }
        public string channelID { get; set; }
        public string channelType { get; set; }
        public string channelCategory { get; set; }
        public string channelPosition { get; set; }

        public ChannelInfo(SocketGuildChannel channel, SocketCategoryChannel category)
        {
            channelCategory = category.Id.ToString();
            channelName = channel.Name;
            channelID = channel.Id.ToString();
            channelPosition = channel.Position.ToString();
            setType(channel.GetChannelType());
        }

        public ChannelInfo(IDMChannel dMChannel)
        {
            channelName = dMChannel.Name;
            channelID = dMChannel.Id.ToString();
            setType(dMChannel.GetChannelType());
        }

        private void setType(ChannelType? type)
        {

            switch (((int?)type))
            {
                case 0:
                    channelType = "text";  // A basic text channel
                    break;
                case 1:
                    channelType = "DM"; // DM channel, just a text channel but different
                    break;
                case 2:
                    channelType = "voice"; // Voice channel, run of the mill, similar to text channel
                    break;
                case 3:
                    channelType = "group"; // DM channel, with more users
                    break;
                case 4:
                    channelType = "category"; // Orginization, cannot be talked in, but can be moved. BE CAREFUL
                    channelPosition = "-99";
                    break;
                case 5:
                    channelType = "news"; // News Channel, also known as announcment channel (don't know how they work)
                    break;
                case 6:
                    channelType = "store"; //Store??
                    break;
                case 10:
                    channelType = "announcmentThread"; // sub channel within news
                    break;
                case 11:
                    channelType = "publicThread"; // threads, cannot be interacted with after they go dormant
                    break;
                case 12:
                    channelType = "privateThread"; // threads, private, will only shown when you have perms
                    break;
                case 13:
                    channelType = "stageVoice"; // special voice channel, for stage events, best to steer clear
                    break;
                case 14:
                    channelType = "directory"; // channel in the hub containing listed server, STEER CLEAR
                    break;
                case 15:
                    channelType = "forum"; // Can only contain threads
                    break;
                case 16:
                    channelType = "media"; // similar to forums, no extra info was provided
                    break;
                default:
                    channelType = "invalid"; // just don't bother showing, unless you want problems
                    break;
            }
        }
    }

    public async Task SendChannel(SocketCategoryChannel[] categories)
    {
        var channelList = new List<ChannelInfo>();
        foreach (var category in categories)
        {
            channelList.Add(new ChannelInfo(category, category));
            foreach (var channel in category.Channels)
            {
                channelList.Add(new ChannelInfo(channel, category));
            }
        }

        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(channelList.ToArray(), options);

        jsonString = "C:" + jsonString;

        socketSend(jsonString);
    }
    public async Task SendChannel(IDMChannel[] DMchannels)
    {
        var channels = new List<ChannelInfo>();
        foreach (var DMchannel in DMchannels)
        {
            channels.Add(new ChannelInfo(DMchannel));
        }
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = System.Text.Json.JsonSerializer.Serialize(channels.ToArray(), options);
        //Log(jsonString, LogOutputs.Console);
        jsonString = "C:" + jsonString;
        socketSend(jsonString);
    }

    class CommandInfo
    {
        public string commandName { get; set; }
        public string commandDescription { get; set; }
        public string[] arguments { get; set; }
        public string[] argumentDescriptions { get; set; }
        public int argumentCount { get; set; }
        public CommandInfo(Command command)
        {
            commandName = command.Names[0];
            commandDescription = command.Description;
            arguments = command.Arguments;
            argumentDescriptions = command.ArgumentDesc;
            argumentCount = command.Arguments.Length;
        }
    }
    public async Task SendCommand(Command command)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        CommandInfo cmdInfo = new CommandInfo(command);
        var json = System.Text.Json.JsonSerializer.Serialize(cmdInfo, options);
        var output = "D:" + json;
        socketSend(output);
    }
    class MessageAttachment
    {
        public string fileName { get; set; }
        public string url { get; set; }
        public int size { get; set; }
        public string contentType { get; set; }

        public MessageAttachment(IAttachment attachment)
        {
            fileName = attachment.Filename;
            url = attachment.Url;
            size = attachment.Size;
            contentType = attachment.ContentType;
        }
    }
    class MessageInfo
    {
        public string messageChannel { get; set; }
        public string messageContents{ get; set; }
        public string AuthorName{ get; set; }
        public string AuthorIcon { get; set; }
        public string CreationTime { get; set; }
        public string[] embedlinks { get; set; }
        public string[] embedtype { get; set; }

        public MessageAttachment[] attachments { get; set; }
        public MessageInfo(IMessage message)
        {
            embedlinks = new string[message.Embeds.Count];
            embedtype = new string[message.Embeds.Count];
            for (int i = 0; i < embedlinks.Length; i++)
            {
                embedlinks[i] = message.Embeds.ToArray()[i].Url;
                embedtype[i] = message.Embeds.ToArray()[i].Type.ToString();
            }
            List<MessageAttachment> attachmentList = new List<MessageAttachment>();
            foreach (IAttachment attachment in message.Attachments.ToArray<IAttachment>())
            {
                attachmentList.Add(new MessageAttachment(attachment));
            }
            attachments = attachmentList.ToArray();
            messageChannel = message.Channel.Id.ToString();
            messageContents = message.Content;
            AuthorName = message.Author.Username;
            if (message.Author.GetAvatarUrl() != null)
            {
                AuthorIcon = message.Author.GetAvatarUrl();
            }
            else
            {
                AuthorIcon = message.Author.GetDefaultAvatarUrl();
            }
            CreationTime = message.CreatedAt.ToString("MM/dd/yyyy, hh:mm");

        }
        public MessageInfo(SocketMessage message)
        {
            if (message.Embeds != null)
            {
                embedlinks = new string[message.Embeds.Count];
            } else
            {
                embedtype = new string[0];
            }
            for (int i = 0; i < embedlinks.Length; i++)
            {
                embedlinks[i] = message.Embeds.ToArray()[i].Url;
            }
            messageChannel = message.Channel.Id.ToString();
            messageContents = message.Content;
            AuthorName = message.Author.Username;
            if (message.Author.GetAvatarUrl() != null)
            {
                AuthorIcon = message.Author.GetAvatarUrl();
            }
            else
            {
                AuthorIcon = message.Author.GetDefaultAvatarUrl();
            }
            CreationTime = message.CreatedAt.ToString("MM/dd/yyyy, hh:mm");

        }

        public MessageInfo(string authorName, string authorIcon, string messageChannel, string messageContents, DateTime creationTime)
        {
            this.AuthorName = authorName;
            this.AuthorIcon = authorIcon;
            this.messageChannel = messageChannel;
            this.messageContents = messageContents;
            this.CreationTime = creationTime.ToString("MM/dd/yyyy, hh:mm");
        }
    }
    public async Task SendDiscordMessage(IMessage messageContents)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = System.Text.Json.JsonSerializer.Serialize(new MessageInfo(messageContents), options);
        var output = "R:" + json;
        socketSend(output);
    }
    public static async Task SendDiscordMessage(SocketMessage messageContents)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = System.Text.Json.JsonSerializer.Serialize(new MessageInfo(messageContents), options);
        var output = "R:" + json;
        // Send the output.
        if (staticwebSocket != null)
        {
            TerminalController.socketstaticSend(output);
        }
    }
    public static async Task SendMessageStatic(string messageContents)
    {
        if (staticwebSocket != null)
        {
            var output = "M:" + messageContents;
            // Send the output.
            socketstaticSend(output);
        }
    }
    public static async Task SendMessageStatic(string authorName, string authorIcon, string messageChannel, string messageContents, DateTime creationTime)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

    var json = System.Text.Json.JsonSerializer.Serialize(new MessageInfo(authorName, authorIcon, messageChannel, messageContents, creationTime), options);
    var output = "R:" + json;
        // Send the output.
        if (staticwebSocket != null) {
            socketstaticSend(output);
        }
    }
}
