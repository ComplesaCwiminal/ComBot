/// <Summary>
/// A command handler.
/// Has a name, a help message, and arguments.
/// </Summary>
public abstract class Command
{
    // Cannot be a variable, as interfaces do not support those.
    // However, interfaces do support properties.
    /// <Summary>
    /// The name of the command, as typed out by the user.
    /// Cannot contain spaces, as any spaces will be removed before the command is parsed.
    /// </Summary>
    public abstract string[] Names
    {
        get;
    }
    /// <Summary>
    /// The description of the command as shown by the help command.
    /// Should not contain newlines - the text is wrapped automatically.
    /// </Summary>
    public abstract string Description {
        get;
    }
    public abstract string[] Arguments
    {
        get;
    }
    public abstract string[] ArgumentDesc
    {
        get;
    }
    protected DiscordSocketClient client;
    public int ParseInt(string arg) {
        return int.Parse(arg);
    }
    public abstract void Run(params string[] args);
    public virtual void Init(DiscordSocketClient client)
    {
        this.client = client;
    }
    public virtual void PreInit()
    {

    }
    public virtual void ConsoleReady()
    {

    }
    public virtual void OnRegister()
    {

    }
    public virtual void PostRegister() {

    }
    public virtual void OnExit() {

    }
}