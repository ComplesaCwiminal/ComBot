// Optional reflection to automatically register commands.
// Not strictly necessary, but it makes it easier.
//
// You *WILL* likely need hard-coded classes in an AOT build, (a build compiled to native code rather than an intermediary language when performance is critical)
// although it may not be in code, but instead in an XML file telling the AOT compiler
// what classes are only used by reflection.

using System.Reflection;
public static class CommandHelper {
    public delegate void CommandHook();
    public delegate void InitHook(DiscordSocketClient client);
    public static event CommandHook PreInitEvent;
    public static event InitHook InitEvent;
    public static event CommandHook ConsoleReadyEvent;
    public static event CommandHook OnExitEvent;
    public static void PreInit() {
        PreInitEvent.Invoke();
    }
    public static void Init(DiscordSocketClient client) {
        InitEvent.Invoke(client);
    }
    public static void ConsoleReady() {
        ConsoleReadyEvent.Invoke();
    }
    public static void OnExit() {
        OnExitEvent.Invoke();
    }
    public static IReadOnlySet<Command> CommandSet {
        get; private set;
    } = new HashSet<Command>();
    public static IReadOnlyDictionary<Type, Command> CommandsByType {
        get; private set;
    } = new Dictionary<Type, Command>();
    public static Dictionary<string, Command> CommandList = new();
    public static Command GetCommand<T>() {
        return CommandsByType[typeof(T)];
    }
    public static Command GetCommand(string name) {
        return CommandList[name];
    }
    public static void UpdateCommands() {
        var RWCommandSet = (HashSet<Command>)CommandSet;
        var RWCommandsByType = (Dictionary<Type, Command>)CommandsByType;
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes()) {
            if (type.IsSubclassOf(typeof(Command))) {
                var command = (Command)Activator.CreateInstance(type);
                if (command == null) {
                    continue;
                }
                if (CommandSet.Contains(command)) {
                    continue;
                }
                RWCommandSet.Add(command);
                RWCommandsByType[type] = command;
                foreach (var alias in command.Names) {
                    CommandList[alias.ToLower()] = command;
                }
                command.OnRegister();
                PreInitEvent += command.PreInit;
                InitEvent += command.Init;
                ConsoleReadyEvent += command.ConsoleReady;
                OnExitEvent += command.OnExit;
            }
        }
        foreach (var command in CommandSet) {
            command.PostRegister();
        }
    }
}