using System.Text.Json;
using Cyberpunk2077Farmer.Application;

namespace Cyberpunk2077Farmer.Configuration;

public static class SettingsLoader
{
    public const string FileName = "settings.json";

    public static Settings Load(string baseDirectory)
    {
        var path = Path.Combine(baseDirectory, FileName);
        if (!File.Exists(path))
        {
            throw new InputException($"Settings file not found: {path}");
        }

        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InputException($"Cannot read settings file: {path}");
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty(nameof(Settings.BufferSize), out var bufferSize))
            {
                throw new InputException($"Settings file {path} must contain {nameof(Settings.BufferSize)}.");
            }

            if (bufferSize.ValueKind != JsonValueKind.Number || !bufferSize.TryGetInt32(out var value))
            {
                throw new InputException($"{nameof(Settings.BufferSize)} in {path} must be an integer.");
            }

            if (value is < Settings.MinBufferSize or > Settings.MaxBufferSize)
            {
                throw new InputException($"{nameof(Settings.BufferSize)} in {path} must be between {Settings.MinBufferSize} and {Settings.MaxBufferSize}, got {value}.");
            }

            return new Settings(value);
        }
        catch (JsonException)
        {
            throw new InputException($"Settings file {path} is not valid JSON.");
        }
    }
}
