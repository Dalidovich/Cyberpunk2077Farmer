namespace Cyberpunk2077Farmer.Recognition;

public sealed record ZoneLayout(Zone Zone, int Left, int Right, int Top, int Bottom, int MinGlyphHeight, int MaxGlyphHeight)
{
    public const int MaxGlyphWidth = 20;

    public static readonly ZoneLayout Matrix = new(Zone.Matrix, 150, 839, 345, 864, 18, 24);
    public static readonly ZoneLayout Sequence = new(Zone.Sequence, 840, 1229, 335, 799, 14, 19);

    public static ZoneLayout For(Zone zone) => zone switch
    {
        Zone.Matrix => Matrix,
        Zone.Sequence => Sequence,
        _ => throw new ArgumentOutOfRangeException(nameof(zone))
    };
}
