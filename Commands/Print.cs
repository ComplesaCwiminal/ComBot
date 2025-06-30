using combot;
public class PrintCommand : Command {
    public override string[] Names => new string[] {"print", "echo"};
    public override string[] Arguments => new string[] { "string" };
    public override string[] ArgumentDesc => new string[] { "String to print" };
    public override string Description => "Outputs a message to the console and the log file.";
    public override void Run(params string[] args) {
        string output = "";
        // Makes use of Linq to skip the the required number of elements.
        foreach (var arg in args.Skip(1)) {
            output += " " + arg;
        }
        output = output.Substring(1);
        Log(output);
    }
}