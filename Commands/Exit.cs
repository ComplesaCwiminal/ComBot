public class ExitCommand : Command {
    public override string[] Names => new string[] {"exit", "quit", "bye", "goodbye", "stop"};
    public override string[] Arguments => new string[] { };
    public override string[] ArgumentDesc => new string[] { };
    public override string Description => "Exits the program.";
    public override void Run(params string[] args) {
        Console.WriteLine("Bye!");
        Environment.Exit(0);
    }
    public override void OnExit() {
        Log(LogOutputs.All, "Bye!");
    }
}