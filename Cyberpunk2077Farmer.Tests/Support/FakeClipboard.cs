using System.Drawing;
using Cyberpunk2077Farmer.Imaging;

namespace Cyberpunk2077Farmer.Tests.Support;

public sealed class FakeClipboard(string? imagePath = null, string? filePath = null) : IClipboard
{
    public static FakeClipboard Empty() => new();

    public Bitmap? GetImage() => imagePath is null ? null : new Bitmap(imagePath);

    public string? GetFilePath() => filePath;
}
