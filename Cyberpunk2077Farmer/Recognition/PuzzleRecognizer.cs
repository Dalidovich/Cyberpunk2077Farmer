using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Solving;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Recognition;

public sealed class PuzzleRecognizer(TemplateStore store, ICodePrompt prompt)
{
    public const int MinMatrixSize = 5;
    public const int MaxMatrixSize = 8;
    public const int MinSequenceCount = 1;
    public const int MaxSequenceCount = 7;
    public const int MinSequenceLength = 2;
    public const int MaxSequenceLength = 4;

    private sealed record CodeReading(Zone Zone, int Row, int Column, GlyphPair Glyphs, GlyphMatch First, GlyphMatch Second)
    {
        public bool IsConfident => First.IsConfident && Second.IsConfident;

        public string Guess => $"{First.Symbol ?? '?'}{Second.Symbol ?? '?'}";
    }

    public Puzzle Recognize(TextImage image)
    {
        var matrixLines = ReadLines(image, Zone.Matrix);
        var sequenceLines = ReadLines(image, Zone.Sequence);
        ValidateMatrixShape(matrixLines);
        ValidateSequenceShape(sequenceLines);

        var readings = MatchCodes(matrixLines, Zone.Matrix)
            .Concat(MatchCodes(sequenceLines, Zone.Sequence))
            .ToList();
        var codes = readings.ToDictionary(r => (r.Zone, r.Row, r.Column), r => r.Guess);

        ConfirmUnsureCodes(readings, codes);

        foreach (var reading in readings)
        {
            var code = codes[(reading.Zone, reading.Row, reading.Column)];
            if (!Codes.IsCode(code))
            {
                throw new RecognitionException(new RecognitionError(reading.Zone, reading.Row, reading.Column, $"unknown code {code}"));
            }
        }

        var size = matrixLines.Count;
        var matrix = new string[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                matrix[row, column] = codes[(Zone.Matrix, row + 1, column + 1)];
            }
        }

        var sequences = sequenceLines
            .Select((line, row) => (IReadOnlyList<string>)line
                .Select((_, column) => codes[(Zone.Sequence, row + 1, column + 1)])
                .ToList())
            .ToList();

        return new Puzzle(matrix, sequences);
    }

    private static IReadOnlyList<IReadOnlyList<GlyphPair>> ReadLines(TextImage image, Zone zone)
    {
        var glyphs = GlyphExtractor.Extract(image, ZoneLayout.For(zone));
        return CodeLineReader.Read(glyphs, zone);
    }

    private static void ValidateMatrixShape(IReadOnlyList<IReadOnlyList<GlyphPair>> lines)
    {
        var size = lines.Count;
        if (size is < MinMatrixSize or > MaxMatrixSize)
        {
            throw new RecognitionException(new RecognitionError(Zone.Matrix, null, null,
                $"found {size} rows, expected {MinMatrixSize}-{MaxMatrixSize}"));
        }

        for (var row = 0; row < size; row++)
        {
            if (lines[row].Count != size)
            {
                throw new RecognitionException(new RecognitionError(Zone.Matrix, row + 1, null,
                    $"found {lines[row].Count} codes, expected {size}"));
            }
        }
    }

    private static void ValidateSequenceShape(IReadOnlyList<IReadOnlyList<GlyphPair>> lines)
    {
        if (lines.Count is < MinSequenceCount or > MaxSequenceCount)
        {
            throw new RecognitionException(new RecognitionError(Zone.Sequence, null, null,
                $"found {lines.Count} sequences, expected {MinSequenceCount}-{MaxSequenceCount}"));
        }

        for (var row = 0; row < lines.Count; row++)
        {
            if (lines[row].Count is < MinSequenceLength or > MaxSequenceLength)
            {
                throw new RecognitionException(new RecognitionError(Zone.Sequence, row + 1, null,
                    $"found {lines[row].Count} codes, expected {MinSequenceLength}-{MaxSequenceLength}"));
            }
        }
    }

    private IEnumerable<CodeReading> MatchCodes(IReadOnlyList<IReadOnlyList<GlyphPair>> lines, Zone zone)
    {
        var matcher = new GlyphMatcher(store.Load(zone));
        for (var row = 0; row < lines.Count; row++)
        {
            for (var column = 0; column < lines[row].Count; column++)
            {
                var pair = lines[row][column];
                yield return new CodeReading(zone, row + 1, column + 1, pair, matcher.Match(pair.First), matcher.Match(pair.Second));
            }
        }
    }

    private void ConfirmUnsureCodes(List<CodeReading> readings, Dictionary<(Zone, int, int), string> codes)
    {
        var confirmed = new List<(CodeReading Reading, string Code)>();
        foreach (var reading in readings.Where(r => !r.IsConfident))
        {
            var answer = prompt.AskCode(new UnsureCode(reading.Zone, reading.Row, reading.Column, reading.Guess));
            if (answer is null || !Codes.IsCode(answer))
            {
                throw new RecognitionException(new RecognitionError(reading.Zone, reading.Row, reading.Column,
                    $"code not recognized with confidence (best guess: {reading.Guess}) and not provided by user"));
            }

            confirmed.Add((reading, answer));
        }

        foreach (var (reading, code) in confirmed)
        {
            store.Save(reading.Zone, code[0], reading.Glyphs.First.Mask);
            store.Save(reading.Zone, code[1], reading.Glyphs.Second.Mask);
            codes[(reading.Zone, reading.Row, reading.Column)] = code;
        }
    }
}
