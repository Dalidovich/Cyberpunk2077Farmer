using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Cyberpunk2077Farmer.Application;

namespace Cyberpunk2077Farmer.Imaging;

public static class ImageLoader
{
    public const int RequiredWidth = 1920;
    public const int RequiredHeight = 1080;
    public const int TextThreshold = 150;

    private static readonly Guid[] SupportedFormats = [ImageFormat.Png.Guid, ImageFormat.Jpeg.Guid, ImageFormat.Bmp.Guid];

    public static TextImage LoadScreenshot(string path)
    {
        if (!File.Exists(path))
        {
            throw new InputException($"File not found: {path}");
        }

        using var bitmap = Decode(path);
        return LoadScreenshot(bitmap);
    }

    public static TextImage LoadScreenshot(Bitmap bitmap)
    {
        if (bitmap.Width != RequiredWidth || bitmap.Height != RequiredHeight)
        {
            throw new InputException($"Unsupported image size {bitmap.Width}x{bitmap.Height}, expected {RequiredWidth}x{RequiredHeight}.");
        }

        return ToTextImage(bitmap, TextThreshold);
    }

    public static TextImage ToTextImage(Bitmap bitmap, int threshold)
    {
        var width = bitmap.Width;
        var height = bitmap.Height;
        var pixels = new bool[width * height];
        var data = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var stride = data.Stride;
            var row = new byte[stride];
            for (var y = 0; y < height; y++)
            {
                Marshal.Copy(data.Scan0 + y * stride, row, 0, stride);
                for (var x = 0; x < width; x++)
                {
                    var offset = x * 4;
                    var brightest = Math.Max(row[offset], Math.Max(row[offset + 1], row[offset + 2]));
                    pixels[y * width + x] = brightest > threshold;
                }
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }

        return new TextImage(width, height, pixels);
    }

    private static Bitmap Decode(string path)
    {
        Stream stream;
        Image image;
        try
        {
            stream = File.OpenRead(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InputException($"Cannot read file: {path}");
        }

        using (stream)
        {
            try
            {
                image = Image.FromStream(stream);
            }
            catch (Exception exception) when (exception is ArgumentException or OutOfMemoryException or ExternalException)
            {
                throw new InputException($"Cannot decode image: {path}");
            }

            using (image)
            {
                if (!SupportedFormats.Contains(image.RawFormat.Guid))
                {
                    throw new InputException($"Unsupported image format: {path}. Supported formats: PNG, JPG, BMP.");
                }

                return new Bitmap(image);
            }
        }
    }
}
