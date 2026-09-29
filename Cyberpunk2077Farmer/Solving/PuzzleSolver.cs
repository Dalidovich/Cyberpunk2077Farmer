using System.Numerics;
using Cyberpunk2077Farmer.Recognition;

namespace Cyberpunk2077Farmer.Solving;

public sealed class PuzzleSolver
{
    private readonly int size;
    private readonly int bufferSize;
    private readonly int[] symbols;
    private readonly int allMask;
    private readonly SequenceAutomaton automaton;
    private readonly int[] currentPath;
    private int[] bestPath = [];
    private int bestMask;
    private int bestCount;

    private PuzzleSolver(Puzzle puzzle, int bufferSize)
    {
        size = puzzle.Size;
        this.bufferSize = bufferSize;
        symbols = new int[size * size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                symbols[row * size + column] = SymbolOf(puzzle.Matrix[row, column]);
            }
        }

        var sequences = puzzle.Sequences.Select(sequence => sequence.Select(SymbolOf).ToArray()).ToList();
        allMask = (1 << sequences.Count) - 1;
        automaton = new SequenceAutomaton(sequences, Codes.All.Count, symbols.Distinct().ToList(), bufferSize);
        currentPath = new int[bufferSize];
    }

    public static Solution? Solve(Puzzle puzzle, int bufferSize)
    {
        return new PuzzleSolver(puzzle, bufferSize).Run(puzzle);
    }

    private Solution? Run(Puzzle puzzle)
    {
        Search(0, -1, 0UL, 0, 0);
        if (bestMask == 0)
        {
            return null;
        }

        var path = bestPath.Select(index => new Cell(index / size, index % size)).ToList();
        var buffer = path.Select(cell => puzzle.Matrix[cell.Row, cell.Column]).ToList();
        var completed = Enumerable.Range(0, puzzle.Sequences.Count).Where(index => (bestMask & (1 << index)) != 0).ToList();
        return new Solution(path, buffer, completed, bestMask == allMask);
    }

    private void Search(int depth, int lastCell, ulong used, int state, int completed)
    {
        if (depth > 0 && IsBetter(completed, depth))
        {
            bestMask = completed;
            bestCount = BitOperations.PopCount((uint)completed);
            bestPath = currentPath[..depth];
        }

        if (completed == allMask || depth == bufferSize)
        {
            return;
        }

        var bound = completed | automaton.Reachable(state, bufferSize - depth);
        var boundCount = BitOperations.PopCount((uint)bound);
        if (boundCount < bestCount || (boundCount == bestCount && bound < bestMask))
        {
            return;
        }

        if (bound == bestMask && bestPath.Length <= depth + 1)
        {
            return;
        }

        var nextStep = depth + 1;
        for (var i = 0; i < size; i++)
        {
            int cell;
            if (nextStep == 1)
            {
                cell = i;
            }
            else if (nextStep % 2 == 0)
            {
                cell = i * size + lastCell % size;
            }
            else
            {
                cell = lastCell / size * size + i;
            }

            var bit = 1UL << cell;
            if ((used & bit) != 0)
            {
                continue;
            }

            var nextState = automaton.Next(state, symbols[cell]);
            currentPath[depth] = cell;
            Search(nextStep, cell, used | bit, nextState, completed | automaton.Completed(nextState));
        }
    }

    private bool IsBetter(int completed, int length)
    {
        if (completed == 0)
        {
            return false;
        }

        var count = BitOperations.PopCount((uint)completed);
        if (count != bestCount)
        {
            return count > bestCount;
        }

        if (completed != bestMask)
        {
            return completed > bestMask;
        }

        return length < bestPath.Length;
    }

    private static int SymbolOf(string code)
    {
        var index = Codes.IndexOf(code);
        return index >= 0 ? index : throw new ArgumentException($"Unknown code: {code}", nameof(code));
    }
}
