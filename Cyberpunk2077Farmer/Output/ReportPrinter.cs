using Cyberpunk2077Farmer.Solving;

namespace Cyberpunk2077Farmer.Output;

public sealed class ReportPrinter(ReportWriter output)
{
    private const int SolutionCellWidth = 6;

    public void PrintPuzzle(Puzzle puzzle, int bufferSize)
    {
        output.WriteLine("Matrix:");
        for (var row = 0; row < puzzle.Size; row++)
        {
            for (var column = 0; column < puzzle.Size; column++)
            {
                output.Write($"  {puzzle.Matrix[row, column]}");
            }

            output.WriteLine();
        }

        output.WriteLine();
        output.WriteLine("Sequences:");
        for (var index = 0; index < puzzle.Sequences.Count; index++)
        {
            output.WriteLine($"  {index + 1}. {string.Join(' ', puzzle.Sequences[index])}");
        }

        output.WriteLine();
        output.WriteLine($"Buffer size: {bufferSize}");
    }

    public void PrintNoSolution()
    {
        output.WriteLine("No solution: none of the sequences can be completed.");
    }

    public void PrintSolution(Puzzle puzzle, Solution solution, int bufferSize)
    {
        if (!solution.AllCompleted)
        {
            output.WriteLine("Not all sequences can be completed.");
        }

        output.WriteLine();
        output.WriteLine("Solution:");
        var steps = solution.Path
            .Select((cell, index) => (cell, step: index + 1))
            .ToDictionary(entry => entry.cell, entry => entry.step);
        for (var row = 0; row < puzzle.Size; row++)
        {
            for (var column = 0; column < puzzle.Size; column++)
            {
                var code = puzzle.Matrix[row, column];
                if (steps.TryGetValue(new Cell(row, column), out var step))
                {
                    output.WriteHighlighted($"[{step}]{code}".PadLeft(SolutionCellWidth));
                }
                else
                {
                    output.Write(code.PadLeft(SolutionCellWidth));
                }
            }

            output.WriteLine();
        }

        output.WriteLine();
        output.WriteLine("Steps:");
        for (var index = 0; index < solution.Path.Count; index++)
        {
            var cell = solution.Path[index];
            output.WriteLine($"  {index + 1}. row {cell.Row + 1}, col {cell.Column + 1} -> {solution.Buffer[index]}");
        }

        output.WriteLine();
        output.WriteLine($"Buffer: {string.Join(' ', solution.Buffer)} ({solution.Buffer.Count}/{bufferSize})");
        output.WriteLine($"Completed: {string.Join(", ", solution.CompletedSequences.Select(index => index + 1))}");
    }
}
