using Cyberpunk2077Farmer.Imaging;

namespace Cyberpunk2077Farmer.Recognition;

public static class GlyphExtractor
{
    public static IReadOnlyList<Glyph> Extract(TextImage image, ZoneLayout layout)
    {
        var right = Math.Min(layout.Right, image.Width - 1);
        var bottom = Math.Min(layout.Bottom, image.Height - 1);
        var zoneWidth = right - layout.Left + 1;
        var zoneHeight = bottom - layout.Top + 1;
        var visited = new bool[zoneWidth, zoneHeight];
        var glyphs = new List<Glyph>();
        var stack = new Stack<(int X, int Y)>();
        var component = new List<(int X, int Y)>();

        for (var y = layout.Top; y <= bottom; y++)
        {
            for (var x = layout.Left; x <= right; x++)
            {
                if (visited[x - layout.Left, y - layout.Top] || !image.IsText(x, y))
                {
                    continue;
                }

                component.Clear();
                visited[x - layout.Left, y - layout.Top] = true;
                stack.Push((x, y));
                while (stack.Count > 0)
                {
                    var pixel = stack.Pop();
                    component.Add(pixel);
                    for (var dy = -1; dy <= 1; dy++)
                    {
                        for (var dx = -1; dx <= 1; dx++)
                        {
                            var nx = pixel.X + dx;
                            var ny = pixel.Y + dy;
                            if (nx < layout.Left || nx > right || ny < layout.Top || ny > bottom)
                            {
                                continue;
                            }

                            if (visited[nx - layout.Left, ny - layout.Top] || !image.IsText(nx, ny))
                            {
                                continue;
                            }

                            visited[nx - layout.Left, ny - layout.Top] = true;
                            stack.Push((nx, ny));
                        }
                    }
                }

                var glyph = ToGlyph(component, layout);
                if (glyph is not null)
                {
                    glyphs.Add(glyph);
                }
            }
        }

        return glyphs;
    }

    private static Glyph? ToGlyph(List<(int X, int Y)> component, ZoneLayout layout)
    {
        var minX = component.Min(p => p.X);
        var maxX = component.Max(p => p.X);
        var minY = component.Min(p => p.Y);
        var maxY = component.Max(p => p.Y);
        var width = maxX - minX + 1;
        var height = maxY - minY + 1;

        if (width > ZoneLayout.MaxGlyphWidth || height < layout.MinGlyphHeight || height > layout.MaxGlyphHeight)
        {
            return null;
        }

        var mask = new bool[width, height];
        foreach (var (x, y) in component)
        {
            mask[x - minX, y - minY] = true;
        }

        return new Glyph(minX, minY, width, height, mask);
    }
}
