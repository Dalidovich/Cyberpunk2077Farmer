namespace Cyberpunk2077Farmer.Imaging;

public sealed class TextImage(int width, int height, bool[] pixels)
{
    public int Width { get; } = width;
    public int Height { get; } = height;

    public bool IsText(int x, int y) => pixels[y * Width + x];
}
