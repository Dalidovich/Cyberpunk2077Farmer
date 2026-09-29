namespace Cyberpunk2077Farmer.Tests.Support;

public static class TestPaths
{
    public static string BaseDirectory => AppContext.BaseDirectory;

    public static string Sample(string fileName) => Path.Combine(BaseDirectory, "Samples", fileName);
}
