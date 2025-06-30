using combot;
public class QuickAccessCommand : Command {
    public override string[] Names => new string[] {"quickaccess"};
    public override string[] Arguments => new string[] { };
    public override string[] ArgumentDesc => new string[] { };
    public override string Description => "Shows the Quick Access menu.";
    public override void Run(params string[] args) {
        CommandHelper.GetCommand<SplashCommand>().Run(args);
    }
}