namespace Cyberpunk2077Farmer.Output;

public sealed class ReportWriter(TextWriter writer, bool useColor)
{
    public static ReportWriter ForConsole() => new(Console.Out, !Console.IsOutputRedirected);

    public void Write(string text) => writer.Write(text);

    public void WriteLine(string text = "") => writer.WriteLine(text);

    public void WriteHighlighted(string text)
    {
        if (!useColor)
        {
            writer.Write(text);
            return;
        }

        writer.Flush();
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Cyan;
        writer.Write(text);
        writer.Flush();
        Console.ForegroundColor = previous;
    }
}
