namespace Cyberpunk2077Farmer.Configuration;

public sealed record Settings(int BufferSize)
{
    public const int MinBufferSize = 4;
    public const int MaxBufferSize = 9;
}
