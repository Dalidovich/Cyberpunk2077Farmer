using System.Drawing;
using System.Runtime.InteropServices;
using Cyberpunk2077Farmer.Application;
using Clipboard = System.Windows.Forms.Clipboard;

namespace Cyberpunk2077Farmer.Imaging;

public sealed class WindowsClipboard : IClipboard
{
    public Bitmap? GetImage() => Access(() =>
    {
        if (!Clipboard.ContainsImage())
        {
            return null;
        }

        using var image = Clipboard.GetImage();
        return image is null ? null : new Bitmap(image);
    });

    public string? GetFilePath() => Access(() =>
    {
        if (Clipboard.ContainsFileDropList())
        {
            var files = Clipboard.GetFileDropList();
            return files.Count == 1 ? files[0] : null;
        }

        if (Clipboard.ContainsText())
        {
            var text = Clipboard.GetText().Trim().Trim('"');
            return File.Exists(text) ? text : null;
        }

        return null;
    });

    private static T? Access<T>(Func<T?> read) where T : class
    {
        try
        {
            return read();
        }
        catch (ExternalException)
        {
            throw new InputException("Cannot access the clipboard.");
        }
    }
}
