
namespace combot.Game;
public abstract class Item
{
    public abstract int maxStack { get; }
    public abstract int amountInStack { get; }
    public abstract string Name { get; }
    public abstract string Description { get;}
    public abstract bool useable { get; }
    public bool useItem() { return true; }


}