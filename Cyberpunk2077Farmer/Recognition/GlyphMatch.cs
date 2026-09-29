namespace Cyberpunk2077Farmer.Recognition;

public sealed record GlyphMatch(char? Symbol, double Distance, double Margin)
{
    public bool IsConfident =>
        Symbol is not null
        && Distance <= GlyphMatcher.MaxConfidentDistance
        && Margin >= GlyphMatcher.MinConfidentMargin;
}
