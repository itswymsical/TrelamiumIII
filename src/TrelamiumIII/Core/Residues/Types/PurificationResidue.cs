using TrelamiumIII.Common.ChemicalClass;

namespace TrelamiumIII.Core.Residues.Types;

public sealed class PurificationResidue : FilmResidue
{
    private const int SOAK_TICKS = 30;
    private const int CONVERT_EVERY = 15;

    protected override FilmLook Look { get; } = new()
    {
        Threshold = 0.22f,
        NoiseScale = 0.07f,
        NoiseStrength = 0.16f,
        NoiseDrift = new Vector2(0.004f, 0.012f),

        Bands = 4f,
        SurfaceLip = 2f,

        Shadow = Rgb(163, 186, 248),
        Body = Rgb(204, 243, 249),
        Core = Rgb(143, 214, 252),

        Outline = Rgb(143, 222, 252),
        Highlight = Rgb(235, 248, 254),

        BodyAlpha = 0.88f,
        OutlineAlpha = 0.92f,
        HighlightAlpha = 0.6f,
    };

    public override float Duration => 10f * 60f;

    public override int MaxTiles => 900;

    public override int FadeInTicks => 6;

    public override int FadeOutTicks => 18;

    public override void OnLiquidContact(ref ResidueInstance instance, int liquidType, int amount)
    {
        if (liquidType == LiquidID.Lava)
        {
            instance.Life = 0f;
            return;
        }

        instance.Life -= 8f * (amount / 255f);
    }

    public override void UpdateTile(ref ResidueInstance instance)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)   // server/SP authority, like TryBreakTile
            return;

        if (instance.Age < SOAK_TICKS
            || (instance.Age + instance.X * 7 + instance.Y * 13) % CONVERT_EVERY != 0)
            return;

        if (instance.Stage != 0)
            return;

        instance.Stage = 1;

        ushort before = instance.Tile.TileType;
        WorldGen.Convert(instance.X, instance.Y, BiomeConversionID.Purity, size: 0, true, true);

        //if (instance.Tile.TileType != before)              // something actually changed
        //    Purfle(instance.WorldCenter);                  // dust / sound, on-screen only
    }
}