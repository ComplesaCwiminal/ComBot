
namespace combot.Game.Items;
public class EmptyItem : Item
{
    public override int maxStack => 0;
    public override int amountInStack => 0;
    public override string Name => "";
    public override string Description => "";
    public override bool useable => false;
    public bool useItem() { return true; }

}