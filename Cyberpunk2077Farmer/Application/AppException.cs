namespace Cyberpunk2077Farmer.Application;

public class AppException(string message, int exitCode) : Exception(message)
{
    public int ExitCode { get; } = exitCode;
}
