using Cyberpunk2077Farmer.Solving;

namespace Cyberpunk2077Farmer.Tests.Support;

public static class PuzzleText
{
    public static Puzzle Parse(string matrix, params string[] sequences)
    {
        var rows = matrix
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(row => row.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .ToArray();
        var cells = new string[rows.Length, rows.Length];
        for (var row = 0; row < rows.Length; row++)
        {
            for (var column = 0; column < rows.Length; column++)
            {
                cells[row, column] = rows[row][column];
            }
        }

        return new Puzzle(cells, sequences.Select(ParseSequence).ToList());
    }

    public static string FormatMatrix(Puzzle puzzle)
    {
        return string.Join('\n', Enumerable.Range(0, puzzle.Size)
            .Select(row => string.Join(' ', Enumerable.Range(0, puzzle.Size).Select(column => puzzle.Matrix[row, column]))));
    }

    public static IReadOnlyList<string> FormatSequences(Puzzle puzzle) =>
        puzzle.Sequences.Select(sequence => string.Join(' ', sequence)).ToList();

    public static string Normalize(string matrix) =>
        string.Join('\n', matrix.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    private static IReadOnlyList<string> ParseSequence(string sequence) =>
        sequence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
}
