using Terraria.Localization;
using TrelamiumIII.Content.Alchemy.Reagents;
using TrelamiumIII.Content.Ingress;

namespace TrelamiumIII.Utilities;
/// <summary>
/// Adds recipe groups for items that should really already have them.
/// </summary>
public class CustomRecipeGroups : ModSystem
{
    public const string CopperBar = nameof(ItemID.CopperBar);
    public const string SilverBar = nameof(ItemID.SilverBar);
    public const string GoldBar = nameof(ItemID.GoldBar);
    public const string Fish = nameof(ItemID.Bass);
    public const string Soil = "Soil";
    public const string Dirts = nameof(ItemID.DirtBlock);
    public const string RottenChunk = nameof(ItemID.RottenChunk);

    public override void AddRecipeGroups()
    {
        RegisterRecipeGroup(CopperBar, displayItem: ItemID.CopperBar, items: [ItemID.CopperBar, ItemID.TinBar]);
        RegisterRecipeGroup(SilverBar, displayItem: ItemID.SilverBar, items: [ItemID.SilverBar, ItemID.TungstenBar]);
        RegisterRecipeGroup(GoldBar, displayItem: ItemID.GoldBar, items: [ItemID.GoldBar, ItemID.PlatinumBar]);

        RegisterRecipeGroup(Fish, displayItem: ItemID.Bass, items: [
            2290, 2297, 2298, 2299, 2300, 2301, 2302, 2303, 2304, 2305, 2306, 2307,
            2308, 2309, 2310, 2311, 2312, 2313, 2314, 2315, 2316, 2317, 2318, 2319, 2321, 4401, 4402]);

        RegisterRecipeGroup(Soil, displayItem: ItemID.DirtBlock, items: 
            [
            ItemID.DirtBlock, ItemID.MudBlock, ItemID.AshBlock, ModContent.ItemType<PeatBlock>(),
            ItemID.SandBlock, ItemID.ClayBlock
            ]);

        RegisterRecipeGroup(RottenChunk, displayItem: ItemID.RottenChunk, items: [ItemID.RottenChunk, ItemID.Vertebrae]);

        RegisterRecipeGroup(Dirts, displayItem: ItemID.DirtBlock, items: 
            [ItemID.DirtBlock, ItemID.MudBlock, ModContent.ItemType<PeatBlock>()]);
    }

    private static void RegisterRecipeGroup(string name, int displayItem, params int[] items)
    {
        var group = new RecipeGroup(
            () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(displayItem)}",
            items);

        RecipeGroup.RegisterGroup(name, group);
    }

    /// <summary>
    /// Used to craft bottled water out of rain. Checks for <see cref="Main.LocalPlayer"/>'s ZoneRain property and <see cref="Main.raining"/>, so it can be used as a rain check.
    /// </summary>
    public static Condition RainingForBottles { get; private set; } = null!;

    public override void Load()
    {
        base.Load();
        RainingForBottles = new Condition(Mod.GetLocalization("Conditions.RainingForBottles", () => "In the Rain"), () => Main.LocalPlayer.ZoneRain && Main.raining);
    }

    public override void AddRecipes()
    {
        Recipe iceBlade = Recipe.Create(ItemID.IceBlade);
        iceBlade.AddIngredient(ItemID.IceBlock, 30)
            .AddIngredient(ItemID.FallenStar, 4)
            .AddCondition(Condition.InSnow)
            .AddTile(TileID.IceMachine)
            .Register();

        Recipe fertilizer = Recipe.Create(ItemID.Fertilizer);
        fertilizer.AddIngredient(ItemID.PoopBlock, 3)
            .AddRecipeGroup(CustomRecipeGroups.Fish)
            .AddRecipeGroup(CustomRecipeGroups.Dirts, 3)
            .AddTile(TileID.WorkBenches)
            .Register();

        Recipe placeableHealingPot = Recipe.Create(ItemID.PlaceableHealingPotion);
        placeableHealingPot.AddIngredient(ItemID.LesserHealingPotion)
            .AddTile(TileID.WorkBenches)
            .Register();

        Recipe torch = Recipe.Create(ItemID.Torch, 3);
        torch.AddIngredient(ItemID.Wood, 1)
            .AddIngredient(ModContent.ItemType<CharcoalItem>(), 1)
            .Register();

        Recipe bottledWater = Recipe.Create(ItemID.BottledWater);
        bottledWater.AddIngredient(ItemID.Bottle)
            .AddCondition(RainingForBottles)
            .Register();

        Recipe mud = Recipe.Create(ItemID.MudBlock);
        mud.AddIngredient(ItemID.DirtBlock)
            .AddCondition(RainingForBottles)
            .Register();
    }
}