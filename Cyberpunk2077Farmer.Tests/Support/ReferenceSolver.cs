using Cyberpunk2077Farmer.Solving;

namespace Cyberpunk2077Farmer.Tests.Support;

public static class ReferenceSolver
{
    public sealed record Score(IReadOnlyList<int> Completed, int Length) : IComparable<Score>
    {
        public int CompareTo(Score? other)
        {
            ArgumentNullException.ThrowIfNull(other);
            if (Completed.Count != other.Completed.Count)
            {
                return Completed.Count.CompareTo(other.Completed.Count);
            }

            var mine = Completed.OrderDescending().ToList();
            var theirs = other.Completed.OrderDescending().ToList();
            for (var i = 0; i < mine.Count; i++)
            {
                if (mine[i] != theirs[i])
                {
                    return mine[i].CompareTo(theirs[i]);
                }
            }

            return other.Length.CompareTo(Length);
        }
    }

    public static Score? BestScore(Puzzle puzzle, int bufferSize)
    {
        Score? best = null;
        var path = new List<Cell>();

        void Visit()
        {
            if (path.Count > 0)
            {
                var completed = CompletedSequences(puzzle, path.Select(c => puzzle.Matrix[c.Row, c.Column]).ToList());
                if (completed.Count > 0)
                {
                    var score = new Score(completed, path.Count);
                    if (best is null || score.CompareTo(best) > 0)
                    {
                        best = score;
                    }
                }
            }

            if (path.Count == bufferSize)
            {
                return;
            }

            foreach (var next in Candidates(puzzle.Size, path))
            {
                path.Add(next);
                Visit();
                path.RemoveAt(path.Count - 1);
            }
        }

        Visit();
        return best;
    }

    public static IReadOnlyList<int> CompletedSequences(Puzzle puzzle, IReadOnlyList<string> buffer)
    {
        var text = " " + string.Join(' ', buffer) + " ";
        return Enumerable.Range(0, puzzle.Sequences.Count)
            .Where(index => text.Contains(" " + string.Join(' ', puzzle.Sequences[index]) + " "))
            .ToList();
    }

    public static IEnumerable<Cell> Candidates(int size, IReadOnlyList<Cell> path)
    {
        var step = path.Count + 1;
        for (var i = 0; i < size; i++)
        {
            var cell = step switch
            {
                1 => new Cell(0, i),
                _ when step % 2 == 0 => new Cell(i, path[^1].Column),
                _ => new Cell(path[^1].Row, i)
            };
            if (!path.Contains(cell))
            {
                yield return cell;
            }
        }
    }
}
