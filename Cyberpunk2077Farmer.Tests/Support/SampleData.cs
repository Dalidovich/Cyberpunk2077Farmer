namespace Cyberpunk2077Farmer.Tests.Support;

public sealed record SampleData(string FileName, string Matrix, string[] Sequences)
{
    public static readonly SampleData Example = new("example.png", """
        1C 55 1C E9 1C
        1C BD BD BD 55
        E9 1C E9 BD 1C
        BD BD 1C 1C BD
        E9 E9 1C BD BD
        """, ["1C 1C 1C", "1C BD BD", "BD E9 1C"]);

    public static readonly SampleData Cpah0 = new("cpah-0.png", """
        BD 7A 55 55 55 55
        BD E9 1C 7A E9 55
        1C 55 55 E9 7A 55
        E9 7A 55 7A 55 7A
        55 55 7A 7A 7A E9
        1C E9 55 BD 55 1C
        """, ["55 55 55", "E9 1C 55", "7A BD E9 55"]);

    public static readonly SampleData Cpah9 = new("cpah-9.png", """
        55 7A 1C BD 1C 1C 1C
        E9 E9 55 BD 55 55 FF
        1C 55 55 1C 55 1C 7A
        55 55 55 1C 7A 1C 1C
        FF 55 1C FF 55 1C FF
        7A 7A 7A 55 55 55 55
        E9 55 55 7A 7A FF 55
        """, ["55 FF 7A 7A"]);

    public static readonly SampleData Cpah1 = new("cpah-1.png", """
        E9 FF 1C FF 55 55 1C
        1C 1C 1C 1C E9 1C 55
        1C 1C 1C E9 BD BD 55
        BD FF BD BD 1C 1C 55
        7A E9 1C BD E9 55 1C
        BD FF 1C 7A 1C 55 7A
        55 1C 1C 1C 1C 7A 1C
        """, ["55 1C 1C 55", "1C 1C 1C"]);

    public static readonly SampleData Cpah5 = new("cpah-5.png", """
        E9 1C E9 BD 1C E9
        1C 7A 1C 55 BD 55
        7A 1C 1C 55 55 1C
        1C BD 1C 55 55 1C
        1C 55 7A 55 1C 1C
        BD BD 1C 1C 55 7A
        """, ["1C E9 7A", "BD 1C 55", "55 1C 1C", "1C 1C BD 1C", "7A 55 BD"]);

    public static IEnumerable<object[]> All() =>
        new[] { Example, Cpah0, Cpah9, Cpah1, Cpah5 }.Select(sample => new object[] { sample.FileName });

    public static IEnumerable<object[]> HeldOut() =>
        new[] { Cpah1, Cpah5 }.Select(sample => new object[] { sample.FileName });

    public static SampleData ByName(string fileName) =>
        new[] { Example, Cpah0, Cpah9, Cpah1, Cpah5 }.Single(sample => sample.FileName == fileName);

    public string Path => TestPaths.Sample(FileName);
}
