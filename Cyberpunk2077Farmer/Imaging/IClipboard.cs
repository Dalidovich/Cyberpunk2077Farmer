using System.Drawing;

namespace Cyberpunk2077Farmer.Imaging;

public interface IClipboard
{
    Bitmap? GetImage();

    string? GetFilePath();
}
