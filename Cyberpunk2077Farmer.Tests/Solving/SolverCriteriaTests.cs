using System.Diagnostics;
using Cyberpunk2077Farmer.Solving;
using Cyberpunk2077Farmer.Tests.Support;

namespace Cyberpunk2077Farmer.Tests.Solving;

public class SolverCriteriaTests
{
    [Fact]
    public void All_completable_picks_shortest_path()
    {
        var puzzle = PuzzleText.Parse("""
            1C E9 E9 E9 E9
            55 7A E9 E9 E9
            E9 E9 E9 E9 E9
            E9 E9 E9 E9 E9
            E9 E9 E9 E9 E9
            """, "1C 55", "55 7A");

        var solution = Solve(puzzle, 6);

        Assert.True(solution.AllCompleted);
        Assert.Equal([new Cell(0, 0), new Cell(1, 0), new Cell(1, 1)], solution.Path);
        Assert.Equal(["1C", "55", "7A"], solution.Buffer);
    }

    [Fact]
    public void Partial_prefers_more_sequences_over_more_valuable_one()
    {
        var puzzle = PuzzleText.Parse("""
            1C E9 E9 BD E9
            55 7A E9 E9 E9
            E9 E9 E9 BD BD
            E9 E9 E9 E9 E9
            E9 E9 E9 E9 BD
            """, "1C 55", "55 7A", "BD BD BD BD");

        var solution = Solve(puzzle, 4);

        Assert.False(solution.AllCompleted);
        Assert.Equal([0, 1], solution.CompletedSequences);
    }

    [Fact]
    public void Equal_count_prefers_more_valuable_set()
    {
        var puzzle = PuzzleText.Parse("""
            1C E9 E9 E9 E9
            55 7A BD E9 E9
            E9 E9 E9 E9 E9
            E9 7A BD E9 E9
            E9 E9 E9 E9 E9
            """, "1C 55", "7A 7A", "BD BD");

        var solution = Solve(puzzle, 4);

        Assert.False(solution.AllCompleted);
        Assert.Equal([0, 2], solution.CompletedSequences);
        Assert.Equal(["1C", "55", "BD", "BD"], solution.Buffer);
    }

    [Fact]
    public void Equal_set_prefers_shorter_path()
    {
        var puzzle = PuzzleText.Parse("""
            E9 E9 1C E9 E9
            E9 1C 55 E9 E9
            E9 55 E9 E9 E9
            E9 E9 E9 E9 E9
            E9 E9 E9 E9 E9
            """, "1C 55", "7A FF");

        var solution = Solve(puzzle, 6);

        Assert.False(solution.AllCompleted);
        Assert.Equal([0], solution.CompletedSequences);
        Assert.Equal([new Cell(0, 2), new Cell(1, 2)], solution.Path);
    }

    [Fact]
    public void Nothing_completable_returns_no_solution()
    {
        var puzzle = PuzzleText.Parse("""
            1C 55 1C 55 1C
            55 1C 55 1C 55
            1C 55 1C 55 1C
            55 1C 55 1C 55
            1C 55 1C 55 1C
            """, "FF FF", "7A 1C");

        Assert.Null(PuzzleSolver.Solve(puzzle, 9));
    }

    [Fact]
    public void Example_with_buffer_six_cannot_complete_all_sequences()
    {
        var sample = SampleData.Example;
        var puzzle = PuzzleText.Parse(sample.Matrix, sample.Sequences);

        var solution = Solve(puzzle, 6);

        Assert.False(solution.AllCompleted);
        SolverRulesTests.AssertFollowsRules(puzzle, solution, 6);
        var expected = ReferenceSolver.BestScore(puzzle, 6)!;
        Assert.Equal(0, new ReferenceSolver.Score(solution.CompletedSequences, solution.Path.Count).CompareTo(expected));
        Assert.True(Solve(puzzle, 7).AllCompleted);
    }

    public static IEnumerable<object[]> WorstCaseSeeds() => Enumerable.Range(1, 5).Select(seed => new object[] { seed });

    [Theory]
    [MemberData(nameof(WorstCaseSeeds))]
    public void Worst_case_puzzle_is_solved_within_time_limit(int seed)
    {
        var random = new Random(seed);
        var puzzle = SolverRulesTests.RandomPuzzle(random, 8, 7, 4, 4, 6);
        PuzzleSolver.Solve(PuzzleText.Parse("1C 55\n55 1C", "1C 55"), 4);

        var stopwatch = Stopwatch.StartNew();
        var solution = PuzzleSolver.Solve(puzzle, 9);
        stopwatch.Stop();

        Assert.True(stopwatch.ElapsedMilliseconds < 1000, $"Solver took {stopwatch.ElapsedMilliseconds} ms");
        if (solution is not null)
        {
            SolverRulesTests.AssertFollowsRules(puzzle, solution, 9);
        }
    }

    private static Solution Solve(Puzzle puzzle, int bufferSize)
    {
        var solution = PuzzleSolver.Solve(puzzle, bufferSize);
        Assert.NotNull(solution);
        SolverRulesTests.AssertFollowsRules(puzzle, solution, bufferSize);
        return solution;
    }
}
