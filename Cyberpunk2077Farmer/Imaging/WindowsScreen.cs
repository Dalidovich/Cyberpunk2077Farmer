using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Cyberpunk2077Farmer.Application;

namespace Cyberpunk2077Farmer.Imaging;

public sealed class WindowsScreen : IScreen
{
    public Bitmap CapturePrimary()
    {
        System.Windows.Forms.Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        var screen = Screen.PrimaryScreen ?? throw new InputException("No primary screen found.");
        var bounds = screen.Bounds;
        var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
            return bitmap;
        }
        catch (Exception exception) when (exception is Win32Exception or ExternalException)
        {
            bitmap.Dispose();
            throw new InputException("Cannot capture the primary screen.");
        }
    }
}
