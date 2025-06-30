public class PrintFCommand : Command {
    public override string[] Names => new string[]  {"printf"};
    public override string[] Arguments => new string[] { "string" };
    public override string[] ArgumentDesc => new string[] { "String to print" };
    public override string Description => "Logs a message with formatting (only strings supported, C# syntax)";
    public override void Run(params string[] args) {
        if (args.Length < 1) {
            Log("The printf function must be run with at least one argument.");
        }
        // Makes use of Linq to skip the the required number of elements.
        Log(args[1], args.Skip(2).ToArray());
    }
}