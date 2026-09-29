namespace Cyberpunk2077Farmer.Recognition;

public static class Codes
{
    public static readonly IReadOnlyList<string> All = ["1C", "55", "7A", "BD", "E9", "FF"];

    public static readonly IReadOnlyList<char> Symbols = ['1', '5', '7', '9', 'A', 'B', 'C', 'D', 'E', 'F'];

    public static bool IsCode(string value) => All.Contains(value);

    public static int IndexOf(string code)
    {
        for (var index = 0; index < All.Count; index++)
        {
            if (All[index] == code)
            {
                return index;
            }
        }

        return -1;
    }

    public static bool IsSymbol(char value) => Symbols.Contains(value);
}
