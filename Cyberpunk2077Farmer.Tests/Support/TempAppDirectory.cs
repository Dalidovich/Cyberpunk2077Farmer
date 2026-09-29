using Cyberpunk2077Farmer.Configuration;
using Cyberpunk2077Farmer.Recognition;

namespace Cyberpunk2077Farmer.Tests.Support;

public sealed class TempAppDirectory : IDisposable
{
    private TempAppDirectory(string path)
    {
        Path = path;
    }

    public string Path { get; }

    public string TemplatesDirectory => System.IO.Path.Combine(Path, TemplateStore.DirectoryName);

    public string SettingsPath => System.IO.Path.Combine(Path, SettingsLoader.FileName);

    public static TempAppDirectory CreateEmpty()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Cyberpunk2077Farmer.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return new TempAppDirectory(path);
    }

    public static TempAppDirectory CreateWithAppFiles(int bufferSize = 6)
    {
        var directory = CreateEmpty();
        directory.WriteSettings($$"""{ "BufferSize": {{bufferSize}} }""");
        var source = System.IO.Path.Combine(TestPaths.BaseDirectory, TemplateStore.DirectoryName);
        foreach (var file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            var target = System.IO.Path.Combine(directory.TemplatesDirectory, System.IO.Path.GetRelativePath(source, file));
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);
            File.Copy(file, target);
        }

        return directory;
    }

    public void WriteSettings(string json) => File.WriteAllText(SettingsPath, json);

    public int CountTemplates() => Directory.EnumerateFiles(TemplatesDirectory, "*.png", SearchOption.AllDirectories).Count();

    public void Dispose()
    {
        try
        {
            Directory.Delete(Path, true);
        }
        catch (IOException)
        {
        }
    }
}
