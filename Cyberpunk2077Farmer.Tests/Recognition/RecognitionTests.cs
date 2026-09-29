using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Recognition;
using Cyberpunk2077Farmer.Tests.Support;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Tests.Recognition;

public class RecognitionTests
{
    private static PuzzleRecognizer CreateRecognizer(ICodePrompt prompt) =>
        new(TemplateStore.InBaseDirectory(TestPaths.BaseDirectory), prompt);

    [Theory]
    [MemberData(nameof(SampleData.All), MemberType = typeof(SampleData))]
    public void Recognizes_sample_with_initial_templates(string fileName)
    {
        var sample = SampleData.ByName(fileName);

        var puzzle = CreateRecognizer(new FailingPrompt()).Recognize(ImageLoader.LoadScreenshot(sample.Path));

        Assert.Equal(PuzzleText.Normalize(sample.Matrix), PuzzleText.FormatMatrix(puzzle));
        Assert.Equal(sample.Sequences, PuzzleText.FormatSequences(puzzle));
    }

    [Theory]
    [MemberData(nameof(SampleData.HeldOut), MemberType = typeof(SampleData))]
    public void Recognizes_held_out_sample_confidently(string fileName)
    {
        var sample = SampleData.ByName(fileName);
        var image = ImageLoader.LoadScreenshot(sample.Path);

        foreach (var zone in new[] { Zone.Matrix, Zone.Sequence })
        {
            var matcher = new GlyphMatcher(TemplateStore.InBaseDirectory(TestPaths.BaseDirectory).Load(zone));
            var lines = CodeLineReader.Read(GlyphExtractor.Extract(image, ZoneLayout.For(zone)), zone);
            var glyphs = lines.SelectMany(line => line).SelectMany(pair => new[] { pair.First, pair.Second });
            Assert.All(glyphs, glyph => Assert.True(matcher.Match(glyph).IsConfident));
        }
    }

    [Fact]
    public void Initial_templates_cover_all_symbols_in_both_zones()
    {
        var store = TemplateStore.InBaseDirectory(TestPaths.BaseDirectory);

        foreach (var zone in new[] { Zone.Matrix, Zone.Sequence })
        {
            var symbols = store.Load(zone).Select(template => template.Symbol).Distinct().Order();
            Assert.Equal(Codes.Symbols.Order(), symbols);
        }
    }

    [Fact]
    public void Cursor_over_cell_does_not_produce_wrong_matrix()
    {
        var prompt = new ScriptedPrompt();

        var exception = Record.Exception(() =>
            CreateRecognizer(prompt).Recognize(ImageLoader.LoadScreenshot(TestPaths.Sample("cpah-2.png"))));

        var recognitionError = Assert.IsType<RecognitionException>(exception);
        Assert.Equal(Zone.Matrix, recognitionError.Error.Zone);
    }
}
