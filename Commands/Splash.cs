public class SplashCommand : Command {
    public override string[] Names => new string[]  {"splash", "showsplash"};
    public override string[] Arguments => new string[] { };
    public override string[] ArgumentDesc => new string[] { };
    public override string Description => "Shows the splash screen again.";
    public override void Run(params string[] args) {
        if (args[0] == "quickaccess") {
            BeginBlockLog(LogOutputs.All);
            QuickAccess();
            EndBlockLog();
        } else {
            ConsoleReady();
        }
    }
    public void QuickAccess() {
        BlockLog("Quick Access Items:");
        BlockLog("Derpy Brained Individuals ID: \"902718778343821352\"");
        BlockLog("Newbs ID: \"902718778343821356\"");
    }
    public override void PreInit() {
        BeginBlockLog(LogOutputs.File);
        BlockLog("ComBot logging has started!");
        QuickAccess();
        EndBlockLog();
    }
    public override void ConsoleReady()
    {
        BeginBlockLog(LogOutputs.Console);
        BlockLog("ComBot");
        QuickAccess();
        EndBlockLog();
    }
}