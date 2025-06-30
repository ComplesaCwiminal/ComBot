public class SetActivity : Command {
    public override string[] Names => new string[] {"setactivity"};
    public override string[] Arguments => new string[] { "string" };
    public override string[] ArgumentDesc => new string[] { "User Status, invisible, DoNotDisturb, Idle, Afk, Offline" };
    public override string Description => "Sets the user status.";
    public override void Run(params string[] args) {
        UserStatus status = UserStatus.Online;
        switch(args[1].ToLower())
        {
            case "invisible":
                status = UserStatus.Invisible;
                break;  
            case "donotdisturb":
                status = UserStatus.DoNotDisturb;
                break;
            case "idle":
                status = UserStatus.Idle;
                break;
            case "afk":
                status = UserStatus.AFK;
                break;
            case "offling":
                status = UserStatus.Offline;
                break;
            default:
                break;
        }
        client.SetStatusAsync(status);
        Log(LogOutputs.All, "Alr, setting the status to " + status + "!");
    }
}