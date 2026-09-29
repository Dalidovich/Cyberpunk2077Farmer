namespace Cyberpunk2077Farmer.Solving;

public sealed record Solution(
    IReadOnlyList<Cell> Path,
    IReadOnlyList<string> Buffer,
    IReadOnlyList<int> CompletedSequences,
    bool AllCompleted);
