namespace Cyberpunk2077Farmer.Solving;

public sealed record Puzzle(string[,] Matrix, IReadOnlyList<IReadOnlyList<string>> Sequences)
{
    public int Size => Matrix.GetLength(0);
}
