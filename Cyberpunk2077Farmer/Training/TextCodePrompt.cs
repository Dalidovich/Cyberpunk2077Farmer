using Cyberpunk2077Farmer.Recognition;

namespace Cyberpunk2077Farmer.Training;

public sealed class TextCodePrompt(TextReader input, TextWriter output, bool isInteractive) : ICodePrompt
{
    public static TextCodePrompt ForConsole() => new(Console.In, Console.Out, !Console.IsInputRedirected);

    public string? AskCode(UnsureCode code)
    {
        output.WriteLine($"Unrecognized code in {code.Zone.DisplayName()} at row {code.Row}, col {code.Column} (best guess: {code.BestGuess}).");
        if (!isInteractive)
        {
            return null;
        }

        while (true)
        {
            output.Write($"Enter code ({string.Join(", ", Codes.All)}): ");
            output.Flush();
            var line = input.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(line))
            {
                return null;
            }

            var candidate = line.ToUpperInvariant();
            if (Codes.IsCode(candidate))
            {
                return candidate;
            }

            output.WriteLine($"Invalid code: {line}");
        }
    }
}
