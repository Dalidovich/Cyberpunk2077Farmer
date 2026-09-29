namespace Cyberpunk2077Farmer.Recognition;

public sealed record RecognitionError(Zone Zone, int? Row, int? Column, string Reason)
{
    public override string ToString()
    {
        var location = (Row, Column) switch
        {
            (int row, int column) => $" at row {row}, col {column}",
            (int row, null) => $" at row {row}",
            _ => string.Empty
        };
        return $"Recognition error in {Zone.DisplayName()}{location}: {Reason}";
    }
}
