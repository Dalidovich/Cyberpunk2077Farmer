using System.Drawing;
using Cyberpunk2077Farmer.Imaging;

namespace Cyberpunk2077Farmer.Tests.Support;

public sealed class FakeScreen(string? imagePath = null) : IScreen
{
    public static FakeScreen Unused() => new();

    public Bitmap CapturePrimary() => imagePath is null ? throw new InvalidOperationException("Screen must not be captured.") : new Bitmap(imagePath);
}
