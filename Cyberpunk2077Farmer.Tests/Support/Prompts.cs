using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Tests.Support;

public sealed class FailingPrompt : ICodePrompt
{
    public string? AskCode(UnsureCode code) =>
        throw new InvalidOperationException($"Unexpected prompt for {code}");
}

public sealed class ScriptedPrompt(params string?[] answers) : ICodePrompt
{
    private readonly Queue<string?> answers = new(answers);

    public List<UnsureCode> Asked { get; } = [];

    public string? AskCode(UnsureCode code)
    {
        Asked.Add(code);
        return answers.Count > 0 ? answers.Dequeue() : null;
    }
}
