using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using System.Text;
using combot.Database;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Threading.Channels;
using static Server.Controllers.TerminalController;
using System.IO;
using Discord.Net;
using Newtonsoft.Json;
using System.Drawing;
using combot.Game;

namespace combot
{
    public class Program
    {

        public SocketUserMessage sdsd;
        public string[] args;
        static void Main(string[] args) => new Program().RunBotAsync(args).GetAwaiter().GetResult();


        public static Dictionary<ulong, IAudioClient> audioClient = new Dictionary<ulong, IAudioClient>();
        public static Dictionary<IAudioClient, Process> ffmpegStreams = new Dictionary<IAudioClient, Process>();
        public static Dictionary<IAudioClient, AudioOutStream> audioStreams = new Dictionary<IAudioClient, AudioOutStream>();
        public static GameManager gm = new GameManager();
        public static OnGetMessage onGetMessage;
        public bool LoggedIn;
        public static bool beepEnabled = true;
        public bool recursive;
        public bool stopUpdateCycle = false;
        public DiscordSocketClient _client;
        public static DiscordSocketClient _staticclient;
        private CommandService _commands;
        private IServiceProvider _services;
        private Secrets secrets;

        public static byte[] GetHash(string inputString)
        {
            using (HashAlgorithm algorithm = SHA256.Create())
                return algorithm.ComputeHash(Encoding.UTF8.GetBytes(inputString));
        }

        public static string GetHashString(string inputString)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in GetHash(inputString))
                sb.Append(b.ToString("X2"));

            return sb.ToString();
        }

        public void CommandLoop()
        {
            while (true)
            {
                Console.Write("\r> ");
                string input = Console.ReadLine() ?? "exit";
                Log(LogOutputs.File, "> " + input);
                string[] CommandSplit = input.Split(' ');
                CommandSplit[0].ToLower();

                try
                {
                    CommandHelper.GetCommand(CommandSplit[0]).Run(CommandSplit);
                }
                catch (System.Collections.Generic.KeyNotFoundException)
                {
                    Log(LogOutputs.All, CommandSplit[0] + " is not recognised as a command");
                }
            }
        }

        // The PosixSignalContext is not used.
        public void ExitHandler(PosixSignalContext _ = null)
        {
            CommandHelper.OnExit();
            Environment.Exit(0);
        }

        public async Task RunBotAsync(string[] args)
        {

            onGetMessage = (a) => { };
            this.args = args;
            // InputHandler().Start();
            CommandHelper.UpdateCommands();
            CommandHelper.PreInit();

            var config = new DiscordSocketConfig()
            {
                GatewayIntents = GatewayIntents.All,
                LogLevel = LogSeverity.Debug
            };
            _client = new DiscordSocketClient(config);
            _staticclient = _client;
            _commands = new CommandService();

            _services = new ServiceCollection()
                .AddSingleton(_client)
                .AddSingleton(_commands)
                .AddDbContext<PointsDBContext>()
                .BuildServiceProvider();

            Console.Title = "Discord Bot Debugger";
            Console.BackgroundColor = ConsoleColor.Black;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.Clear();
            CommandHelper.ConsoleReady();
            Console.WriteLine("Loading...");
            secrets = JsonConvert.DeserializeObject<Secrets>(File.ReadAllText("secrets.json"));

            _client.Log += _client_Log;
            await RegisterCommandsAsync();

            await _client.LoginAsync(TokenType.Bot, secrets.Token);

            _client.Ready += _client_Ready;
            _client.SlashCommandExecuted += SlashCommandHandler;

            await _client.StartAsync();
            CommandHelper.Init(_client);

            // As of https://github.com/dotnet/runtime/pull/55333, this method also works on Windows
            PosixSignalRegistration.Create(PosixSignal.SIGINT, ExitHandler);
            PosixSignalRegistration.Create(PosixSignal.SIGTERM, ExitHandler);
            var server = new Server.Server(args);
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Green;
            CommandLoop();

            ExitHandler();
        }

        private async Task SlashCommandHandler(SocketSlashCommand command)
        {
            switch (command.Data.Name)
            {
                case "give-points":
                    try
                    {
                        await command.DeferAsync();
                        var discordUser = (SocketGuildUser)command.Data.Options.ToArray()[0].Value; // args[1]
                        int.TryParse(((long)command.Data.Options.ToArray()[1].Value).ToString(), out var pointAmount); // args[2]
                        var pointType = ((string)command.Data.Options.ToArray()[2].Value).ToLower(); //args[3]
                                                                                                     //Stream fileStream;
                        string dbLoc = "PointsDatabase.json";
                        // var fileStream = File.Open(dbLoc, FileMode.OpenOrCreate);
                        Dictionary<ulong, PointUser> pointsPrev;
                        try
                        {
                            var sr = new StreamReader(dbLoc);
                            var asd = sr.ReadToEnd();
                            sr.Close();
                            pointsPrev = JsonConvert.DeserializeObject<Dictionary<ulong, PointUser>>(asd);

                        }
                        catch (Exception ex)
                        {
                            pointsPrev = new Dictionary<ulong, PointUser>();
                        }

                        PointUser user = null;
                        //fileStream.Close();
                        if (pointsPrev != null)
                        {
                            pointsPrev.TryGetValue(discordUser.Id, out user);

                            if (user == null)
                            {
                                var dict = new Dictionary<string, int>();
                                dict.Add(pointType, pointAmount);
                                var pUser = new PointUser();
                                pUser.pointDictionary = dict;
                                pUser.userName = discordUser.Username;
                                pointsPrev.Add(discordUser.Id, pUser);
                            }
                            else
                            {
                                user.addPoints(pointType, pointAmount);
                            }
                        }
                        else
                        {
                            var dict = new Dictionary<string, int>();
                            dict.Add(pointType, pointAmount);
                            var pUser = new PointUser();
                            pUser.pointDictionary = dict;
                            pUser.userName = discordUser.Username;
                            pointsPrev = new Dictionary<ulong, PointUser>();
                            pointsPrev.Add(discordUser.Id, pUser);
                        }
                        //pointsList.RemoveAt(0);
                        var json = JsonConvert.SerializeObject(pointsPrev);
                        File.WriteAllText(dbLoc, json);
                        command.ModifyOriginalResponseAsync(async (MessageProperties properties) =>
                        {
                            properties.Flags = MessageFlags.Ephemeral;
                            properties.Content = "Finished!";
                            //await command.RespondAsync("Finished!", ephemeral: true);
                        });
                    }
                    catch (Exception ex)
                    {
                        Log(ex.Source);
                        command.ModifyOriginalResponseAsync(async (MessageProperties properties) =>
                        {

                            properties.Flags = MessageFlags.Ephemeral;
                            properties.Content = "FAILED! \n" + ex.Message;
                            //await command.RespondAsync("Finished!", ephemeral: true);
                        });
                    }
                    break;
                case "read-points":
                    var discordUser2 = (SocketGuildUser)command.Data.Options.ToArray()[0].Value; // args[1]
                    string dbLoc2 = "PointsDatabase.json";
                    Dictionary<ulong, PointUser> pointsPrev2;
                    try
                    {
                        var sr = new StreamReader(dbLoc2);
                        var asd = sr.ReadToEnd();
                        sr.Close();
                        pointsPrev2 = JsonConvert.DeserializeObject<Dictionary<ulong, PointUser>>(asd);

                    }
                    catch (Exception ex)
                    {
                        Log("Lmao we failed entirely " + ex.Message);
                        return;
                    }
                    pointsPrev2.TryGetValue(discordUser2.Id, out var point);
                    string message = "";
                    if (point != null)
                    {
                        for (int i = 0; i < point.pointDictionary.Count; i++)
                        {
                            message += point.pointDictionary.Keys.ToArray()[i] + ": " + point.pointDictionary.Values.ToArray()[i] + "\n";
                        }

                        command.RespondAsync(message);
                    }
                    else
                    {
                        command.RespondAsync("No user found");
                    }
                    break;
                case "start-game":
                    gm.startGame(command.User.Id, command.Data.Options.ToArray()[0].Value.ToString());
                    command.RespondAsync("Done.");
                    break;
                case "render-frame":
                    /*
                    var Gi = gm.findGame(command.User.Id);
                    await command.DeferAsync(ephemeral: true);
                    var room = Gi.renderImage();
                    await command.ModifyOriginalResponseAsync(x =>
                        x.Content = room
                    );
                    */
                    await command.RespondAsync("Nil", ephemeral: true);
                    CommandHelper.GetCommand("joinvc").Run(["joinvc", "899325741320261633", "1258710456663805953"]);
                    break;
                case "self-destruct":
                    var pw = (string)command.Data.Options.ToArray()[0];
                    await command.RespondAsync(GetHashString(pw));
                    break;
                case "nothing-suspicious":
                    CommandHelper.GetCommand("joinvc").Run(["joinvc", "899325741320261633", "1258710456663805953"]);
                    break;
                default:
                    await command.RespondAsync("You have either found your way into an exploit, or bug; Or you have found I command I don't care about", ephemeral: true);
                    break;
            }
        }

        public async Task _client_Ready()
        {
            var pointCommand = new SlashCommandBuilder()
                .WithName("give-points")
                .WithDescription("Gives points of a desired type to a defined user")
                .AddOption("user", ApplicationCommandOptionType.User, "The user to give points to", isRequired: true)
                .AddOption("amount", ApplicationCommandOptionType.Integer, "The amount of points to give; I believe it can be negative", isRequired: true)
                .AddOption("type", ApplicationCommandOptionType.String, "The point type, which can be any type", isRequired: true)
                .WithDefaultMemberPermissions(GuildPermission.Administrator);
            var readPointsCommand = new SlashCommandBuilder()
                .WithName("read-points")
                .WithDescription("reads out the amount of points a user has")
                .AddOption("user", ApplicationCommandOptionType.User, "The user to read points from", isRequired: true);
            var startGameCommand = new SlashCommandBuilder()
                .WithName("start-game")
                .WithDescription("creates a new game")
                .AddOption("save-name", ApplicationCommandOptionType.String, "The name of the save file")
                .AddOption("difficulty", ApplicationCommandOptionType.String, "The difficulty, choose between easy, normal, and hard");
            var renderFrameCommand = new SlashCommandBuilder()
                .WithName("render-frame")
                .WithDescription("Renders a frame of your game; You need to have started a game to use this");
            var selfDestructCommand = new SlashCommandBuilder()
                .WithName("self-destruct")
                .WithDescription("Self destructs a server")
                .AddOption("Password", ApplicationCommandOptionType.String, "The password", isRequired: true)
                .AddOption("Server", ApplicationCommandOptionType.String, "Server to send the users to", isRequired: false);
            var movePlayer = new SlashCommandBuilder()
                .WithName("move-player")
                .WithDescription("Moves the player up down left or right, along with other interactions such as opening the inventory, and attacking");
            var nothingSuspicious = new SlashCommandBuilder()
                .WithName("nothing-suspicious")
                .WithDescription("Does absolutely nothing.");

            RequestOptions options = new RequestOptions()
            {
                AuditLogReason = "I needed to"
            };
            try
            {
                await _client.CreateGlobalApplicationCommandAsync(pointCommand.Build(), options);
                await _client.CreateGlobalApplicationCommandAsync(readPointsCommand.Build(), options);
                await _client.CreateGlobalApplicationCommandAsync(startGameCommand.Build(), options);
                await _client.CreateGlobalApplicationCommandAsync(renderFrameCommand.Build(), options);
                await _client.CreateGlobalApplicationCommandAsync(nothingSuspicious.Build(), options);
            }
            catch (Exception ex)
            {
                Log("AAAAAAAAAAAAAAAAAAAAA");
                Log(ex.Message);
            }

        }

        private Task _client_Log(LogMessage arg)
        {
            Log("[{0}] [{1}]: {2}", arg.Severity, arg.Source, arg.Message);
            return Task.CompletedTask;
        }

        public async Task RegisterCommandsAsync()
        {
            _client.MessageReceived += HandleCommandAsync;
            await _commands.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
        }

        public static SocketGuild[] grabAllConnectedServers()
        {
            return _staticclient.Guilds.ToArray<SocketGuild>();
        }

        public static SocketCategoryChannel[] grabAllChannelsInServer(ulong guildID)
        {
            return _staticclient.GetGuild(guildID).CategoryChannels.ToArray<SocketCategoryChannel>();
        }

        public static async Task<IDMChannel[]> grabAllDMChannels()
        {
            var dmChannels = new List<IDMChannel>();
            var users = await grabAllUsers();
            foreach (var user in users)
            {
                try
                {
                    dmChannels.Add(await user.CreateDMChannelAsync());

                }
                catch (HttpException ex)
                {
                }
            }
            dmChannels.Concat((await _staticclient.GetDMChannelsAsync()).ToList());
            return dmChannels.ToArray();
        }

        public static async Task<IMessage[]> grabDMMessagesFromUser(int amount, string channelID)
        {
            var stack = (await (await _staticclient.GetDMChannelAsync(ulong.Parse(channelID))).GetMessagesAsync(amount).FlattenAsync<IMessage>());
            return stack.ToArray<IMessage>();
        }

        public static string grabLogMessages(int amount)
        {
            using (var reader = new StreamReader("Bot Log.txt"))
            {
                if (reader.BaseStream.Length > amount)
                {
                    reader.BaseStream.Seek(-amount, SeekOrigin.End);
                }
                string _temp;
                string line = "";
                while ((_temp = reader.ReadLine()) != null)
                {
                    line += _temp;
                }
                return line;
            }

        }

        public static SocketGuildUser[] grabAllUsersWithinServer(ulong guildToSearch)
        {
            return _staticclient.GetGuild(guildToSearch).Users.ToArray();

        }

        public static async Task<SocketUser[]> grabAllUsers()
        {
            Dictionary<ulong, SocketUser> _temp = new Dictionary<ulong, SocketUser>();

            foreach (SocketGuild guild in _staticclient.Guilds)
            {
                foreach (SocketGuildUser user in guild.Users.ToList<SocketUser>())
                {
                    if (!_temp.ContainsKey(user.Id))
                    {
                        _temp.Add(user.Id, user);
                    }
                }
            }
            return _temp.Values.ToArray();

        }

        public static async Task<IMessage[]> grabMessagesfromAchannel(int amount, string guildID, string channelID)
        {
            var stack = await _staticclient.GetGuild(ulong.Parse(guildID)).GetTextChannel(ulong.Parse(channelID)).GetMessagesAsync(amount).FlattenAsync<IMessage>();
            return stack.ToArray<IMessage>();
        }

        public delegate void OnGetMessage(SocketCommandContext arg);

        private async Task HandleCommandAsync(SocketMessage arg)
        {
            await SendDiscordMessage(arg);
            var message = arg as SocketUserMessage;
            if (message != null)
            {

                sdsd = message;
                var context = new SocketCommandContext(_client, message);
                onGetMessage(context);
                if (message.Author.IsBot) return;
                if (context.Guild != null)
                {
                    Log("User: " + context.User.Username + " in server: " + context.Guild.Name + " in channel: " + context.Channel.Name + " Said: " + context.Message, true);
                }
                else
                {
                    Log("User: " + context.User.Username + " in channel: " + context.Channel.Name + " Said: " + context.Message, true);
                }
                if (beepEnabled)
                {
                    Console.Beep();
                }
                int argPos = 0;
                if (message.HasStringPrefix(",", ref argPos))
                {

                    var result = await _commands.ExecuteAsync(context, argPos, _services);
                    if (!result.IsSuccess) Log(result.ErrorReason, true);
                    if (result.Error.Equals(CommandError.UnmetPrecondition)) await message.Channel.SendMessageAsync(result.ErrorReason);
                }
            }
        }

        public void ErrorHandler(Exception e)
        {
            Log("[Error]: " + e.Message, true);
            Log(e.StackTrace, true);
        }
    }
}
