using Cyberpunk2077Farmer.Application;
using Cyberpunk2077Farmer.Configuration;
using Cyberpunk2077Farmer.Tests.Support;

namespace Cyberpunk2077Farmer.Tests.Configuration;

public class SettingsLoaderTests
{
    [Fact]
    public void Missing_file_is_an_error()
    {
        using var directory = TempAppDirectory.CreateEmpty();

        var exception = Assert.Throws<InputException>(() => SettingsLoader.Load(directory.Path));

        Assert.Equal(ExitCodes.InputError, exception.ExitCode);
    }

    [Theory]
    [InlineData("{ \"BufferSize\": ")]
    [InlineData("not json")]
    [InlineData("{ }")]
    [InlineData("[]")]
    [InlineData("{ \"BufferSize\": \"6\" }")]
    [InlineData("{ \"BufferSize\": 6.5 }")]
    [InlineData("{ \"BufferSize\": 3 }")]
    [InlineData("{ \"BufferSize\": 10 }")]
    public void Invalid_settings_are_an_error(string json)
    {
        using var directory = TempAppDirectory.CreateEmpty();
        directory.WriteSettings(json);

        var exception = Assert.Throws<InputException>(() => SettingsLoader.Load(directory.Path));

        Assert.Equal(ExitCodes.InputError, exception.ExitCode);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(9)]
    public void Boundary_buffer_sizes_are_accepted(int bufferSize)
    {
        using var directory = TempAppDirectory.CreateEmpty();
        directory.WriteSettings($$"""{ "BufferSize": {{bufferSize}} }""");

        var settings = SettingsLoader.Load(directory.Path);

        Assert.Equal(bufferSize, settings.BufferSize);
    }

    [Fact]
    public void Shipped_settings_file_is_valid()
    {
        var settings = SettingsLoader.Load(TestPaths.BaseDirectory);

        Assert.InRange(settings.BufferSize, Settings.MinBufferSize, Settings.MaxBufferSize);
    }
}
