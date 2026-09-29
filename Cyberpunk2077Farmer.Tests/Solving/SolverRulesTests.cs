using Cyberpunk2077Farmer.Recognition;
using Cyberpunk2077Farmer.Solving;
using Cyberpunk2077Farmer.Tests.Support;

namespace Cyberpunk2077Farmer.Tests.Solving;

public class SolverRulesTests
{
    public static IEnumerable<object[]> Seeds() => Enumerable.Range(1, 40).Select(seed => new object[] { seed });

    [Theory]
    [MemberData(nameof(Seeds))]
    public void Solution_follows_rules_and_matches_exhaustive_search(int seed)
    {
        var random = new Random(seed);
        var size = random.Next(5, 7);
        var bufferSize = random.Next(4, 7);
        var puzzle = RandomPuzzle(random, size, random.Next(1, 5), 2, 4, random.Next(3, 7));

        var solution = PuzzleSolver.Solve(puzzle, bufferSize);
        var expected = ReferenceSolver.BestScore(puzzle, bufferSize);

        if (expected is null)
        {
            Assert.Null(solution);
            return;
        }

        Assert.NotNull(solution);
        AssertFollowsRules(puzzle, solution, bufferSize);
        var actual = new ReferenceSolver.Score(solution.CompletedSequences, solution.Path.Count);
        Assert.Equal(0, actual.CompareTo(expected));
    }

    public static Puzzle RandomPuzzle(Random random, int size, int sequenceCount, int minLength, int maxLength, int codeCount)
    {
        var codes = Codes.All.Take(codeCount).ToArray();
        var matrix = new string[size, size];
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                matrix[row, column] = codes[random.Next(codes.Length)];
            }
        }

        var sequences = Enumerable.Range(0, sequenceCount)
            .Select(_ => (IReadOnlyList<string>)Enumerable.Range(0, random.Next(minLength, maxLength + 1))
                .Select(_ => codes[random.Next(codes.Length)])
                .ToList())
            .ToList();
        return new Puzzle(matrix, sequences);
    }

    internal static void AssertFollowsRules(Puzzle puzzle, Solution solution, int bufferSize)
    {
        Assert.InRange(solution.Path.Count, 1, bufferSize);
        Assert.Equal(0, solution.Path[0].Row);
        for (var step = 2; step <= solution.Path.Count; step++)
        {
            var previous = solution.Path[step - 2];
            var current = solution.Path[step - 1];
            if (step % 2 == 0)
            {
                Assert.Equal(previous.Column, current.Column);
            }
            else
            {
                Assert.Equal(previous.Row, current.Row);
            }
        }

        Assert.Equal(solution.Path.Count, solution.Path.Distinct().Count());
        Assert.Equal(solution.Path.Select(cell => puzzle.Matrix[cell.Row, cell.Column]), solution.Buffer);
        Assert.Equal(ReferenceSolver.CompletedSequences(puzzle, solution.Buffer), solution.CompletedSequences);
        Assert.Equal(solution.CompletedSequences.Count == puzzle.Sequences.Count, solution.AllCompleted);
    }
}
