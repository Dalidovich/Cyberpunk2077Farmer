namespace Cyberpunk2077Farmer.Recognition;

public enum Zone
{
    Matrix,
    Sequence
}

public static class ZoneExtensions
{
    public static string DisplayName(this Zone zone) => zone switch
    {
        Zone.Matrix => "matrix",
        Zone.Sequence => "sequences",
        _ => throw new ArgumentOutOfRangeException(nameof(zone))
    };
}
