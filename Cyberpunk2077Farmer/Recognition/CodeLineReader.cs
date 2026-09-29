namespace Cyberpunk2077Farmer.Recognition;

public static class CodeLineReader
{
    public const int PairMaxLeftEdgeDistance = 22;
    public const int LineCenterTolerance = 12;

    public static IReadOnlyList<IReadOnlyList<GlyphPair>> Read(IReadOnlyList<Glyph> glyphs, Zone zone)
    {
        return GroupLines(glyphs)
            .Select((line, index) => PairLine(line, zone, index + 1))
            .ToList();
    }

    private static List<List<Glyph>> GroupLines(IReadOnlyList<Glyph> glyphs)
    {
        var lines = new List<List<Glyph>>();
        foreach (var glyph in glyphs.OrderBy(g => g.CenterY))
        {
            var current = lines.Count > 0 ? lines[^1] : null;
            if (current is null || glyph.CenterY - current[0].CenterY > LineCenterTolerance)
            {
                lines.Add([glyph]);
            }
            else
            {
                current.Add(glyph);
            }
        }

        return lines;
    }

    private static List<GlyphPair> PairLine(List<Glyph> line, Zone zone, int row)
    {
        var ordered = line.OrderBy(g => g.X).ToList();
        var pairs = new List<GlyphPair>();
        var index = 0;
        while (index < ordered.Count)
        {
            var column = pairs.Count + 1;
            if (index + 1 >= ordered.Count || ordered[index + 1].X - ordered[index].X >= PairMaxLeftEdgeDistance)
            {
                throw new RecognitionException(new RecognitionError(zone, row, column,
                    $"unpaired glyph at x={ordered[index].X}, y={ordered[index].Y}"));
            }

            pairs.Add(new GlyphPair(ordered[index], ordered[index + 1]));
            index += 2;
        }

        return pairs;
    }
}
