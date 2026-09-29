using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using Cyberpunk2077Farmer.Application;
using Cyberpunk2077Farmer.Imaging;

namespace Cyberpunk2077Farmer.Recognition;

public sealed class TemplateStore(string rootDirectory)
{
    public const string DirectoryName = "Templates";

    private const int MaskThreshold = 127;

    public string RootDirectory { get; } = rootDirectory;

    public static TemplateStore InBaseDirectory(string baseDirectory) => new(Path.Combine(baseDirectory, DirectoryName));

    public string ZoneDirectory(Zone zone) => Path.Combine(RootDirectory, zone.ToString());

    public IReadOnlyList<Template> Load(Zone zone)
    {
        var directory = ZoneDirectory(zone);
        if (!Directory.Exists(directory))
        {
            throw new InputException($"Template directory not found: {directory}");
        }

        return Directory.EnumerateFiles(directory)
            .Order(StringComparer.OrdinalIgnoreCase)
            .Select(file => LoadTemplate(file, zone))
            .ToList();
    }

    public void Save(Zone zone, char symbol, bool[,] mask)
    {
        var directory = ZoneDirectory(zone);
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, $"{symbol}_{NextId(directory):D4}.png");

        var width = mask.GetLength(0);
        var height = mask.GetLength(1);
        using var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                bitmap.SetPixel(x, y, mask[x, y] ? Color.White : Color.Black);
            }
        }

        bitmap.Save(path, ImageFormat.Png);
    }

    private static Template LoadTemplate(string path, Zone zone)
    {
        var name = Path.GetFileName(path);
        var symbol = ParseSymbol(name);
        if (symbol is null)
        {
            throw new InputException($"Invalid template file name: {path}. Expected <symbol>_<id>.png with symbol one of {string.Join(", ", Codes.Symbols)}.");
        }

        try
        {
            using var bitmap = new Bitmap(path);
            var image = ImageLoader.ToTextImage(bitmap, MaskThreshold);
            var mask = new bool[image.Width, image.Height];
            for (var y = 0; y < image.Height; y++)
            {
                for (var x = 0; x < image.Width; x++)
                {
                    mask[x, y] = image.IsText(x, y);
                }
            }

            return new Template(zone, symbol.Value, mask);
        }
        catch (Exception exception) when (exception is ArgumentException or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
        {
            throw new InputException($"Cannot decode template: {path}");
        }
    }

    private static char? ParseSymbol(string fileName)
    {
        if (!fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var stem = Path.GetFileNameWithoutExtension(fileName);
        if (stem.Length < 3 || stem[1] != '_' || !Codes.IsSymbol(stem[0]))
        {
            return null;
        }

        return stem[0];
    }

    private static int NextId(string directory)
    {
        var ids = Directory.EnumerateFiles(directory, "*.png")
            .Select(Path.GetFileNameWithoutExtension)
            .Select(stem => stem is { Length: > 2 } && int.TryParse(stem[2..], NumberStyles.None, CultureInfo.InvariantCulture, out var id) ? id : -1);
        return ids.DefaultIfEmpty(-1).Max() + 1;
    }
}
