using TrelamiumIII.Core.Alchemy;

namespace TrelamiumIII.Content.Items.Ammo;

public class CatalyticShell : SoluteItem, IAlmanacDefined
{
    AlmanacEntry IAlmanacDefined.AlmanacEntry => new()
    {
        AlmanacPotency = 1,
        Temperaments = Temperament.Catalytic,
    };

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.width = Item.height = 18;
        Item.maxStack = Item.CommonMaxStack;
        Item.ammo = Type;
    }
}