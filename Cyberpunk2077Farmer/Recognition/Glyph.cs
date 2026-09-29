namespace Cyberpunk2077Farmer.Recognition;

public sealed record Glyph(int X, int Y, int Width, int Height, bool[,] Mask)
{
    public double CenterY => Y + Height / 2.0;
}
