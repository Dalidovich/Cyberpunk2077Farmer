namespace Cyberpunk2077Farmer.Recognition;

public sealed class GlyphMatcher
{
    public const int GridWidth = 16;
    public const int GridHeight = 24;
    public const double MaxConfidentDistance = 0.25;
    public const double MinConfidentMargin = 0.05;

    private readonly IReadOnlyList<(char Symbol, bool[] Grid, double Aspect)> templates;

    public GlyphMatcher(IEnumerable<Template> templates)
    {
        this.templates = templates
            .Select(t => (t.Symbol, ToGrid(t.Mask), Aspect(t.Mask)))
            .ToList();
    }

    public GlyphMatch Match(Glyph glyph)
    {
        var grid = ToGrid(glyph.Mask);
        var aspect = Aspect(glyph.Mask);
        var bestBySymbol = new Dictionary<char, double>();

        foreach (var template in templates)
        {
            var distance = Distance(grid, aspect, template.Grid, template.Aspect);
            if (!bestBySymbol.TryGetValue(template.Symbol, out var current) || distance < current)
            {
                bestBySymbol[template.Symbol] = distance;
            }
        }

        if (bestBySymbol.Count == 0)
        {
            return new GlyphMatch(null, double.PositiveInfinity, double.PositiveInfinity);
        }

        var ranked = bestBySymbol.OrderBy(entry => entry.Value).ToList();
        var margin = ranked.Count > 1 ? ranked[1].Value - ranked[0].Value : double.PositiveInfinity;
        return new GlyphMatch(ranked[0].Key, ranked[0].Value, margin);
    }

    public static double Distance(bool[,] first, bool[,] second)
    {
        return Distance(ToGrid(first), Aspect(first), ToGrid(second), Aspect(second));
    }

    private static double Distance(bool[] first, double firstAspect, bool[] second, double secondAspect)
    {
        var union = 0;
        var mismatches = 0;
        for (var i = 0; i < first.Length; i++)
        {
            if (first[i] || second[i])
            {
                union++;
                if (first[i] != second[i])
                {
                    mismatches++;
                }
            }
        }

        var shape = union == 0 ? 0 : (double)mismatches / union;
        return shape + Math.Abs(firstAspect - secondAspect);
    }

    private static double Aspect(bool[,] mask) => (double)mask.GetLength(0) / mask.GetLength(1);

    private static bool[] ToGrid(bool[,] mask)
    {
        var width = mask.GetLength(0);
        var height = mask.GetLength(1);
        var grid = new bool[GridWidth * GridHeight];
        for (var gy = 0; gy < GridHeight; gy++)
        {
            var y = gy * height / GridHeight;
            for (var gx = 0; gx < GridWidth; gx++)
            {
                var x = gx * width / GridWidth;
                grid[gy * GridWidth + gx] = mask[x, y];
            }
        }

        return grid;
    }
}
