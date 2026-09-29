using System.Drawing;
using System.Drawing.Imaging;
using Cyberpunk2077Farmer.Application;
using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Output;
using Cyberpunk2077Farmer.Recognition;
using Cyberpunk2077Farmer.Tests.Support;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Tests.Training;

public class TrainingTests
{
    private const int DamagedRow = 3;
    private const int DamagedColumn = 3;

    [Fact]
    public void Confirmed_code_saves_two_templates_and_next_run_needs_no_prompt()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles();
        var imagePath = CreateDamagedExample(directory);
        var templatesBefore = directory.CountTemplates();
        var prompt = new ScriptedPrompt("E9");
        var store = TemplateStore.InBaseDirectory(directory.Path);

        var puzzle = new PuzzleRecognizer(store, prompt).Recognize(ImageLoader.LoadScreenshot(imagePath));

        var asked = Assert.Single(prompt.Asked);
        Assert.Equal(new UnsureCode(Zone.Matrix, DamagedRow, DamagedColumn, asked.BestGuess), asked);
        Assert.Equal(templatesBefore + 2, directory.CountTemplates());
        Assert.Equal(PuzzleText.Normalize(SampleData.Example.Matrix), PuzzleText.FormatMatrix(puzzle));

        var rerun = new PuzzleRecognizer(store, new FailingPrompt()).Recognize(ImageLoader.LoadScreenshot(imagePath));

        Assert.Equal(PuzzleText.Normalize(SampleData.Example.Matrix), PuzzleText.FormatMatrix(rerun));
    }

    [Fact]
    public void Empty_input_fails_with_recognition_error_and_saves_nothing()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles();
        var imagePath = CreateDamagedExample(directory);
        var templatesBefore = directory.CountTemplates();
        var output = new StringWriter();
        var error = new StringWriter();
        var prompt = new TextCodePrompt(new StringReader(Environment.NewLine), output, true);
        var app = new FarmerApp(directory.Path, new ReportWriter(output, false), error, prompt, FakeClipboard.Empty(), FakeScreen.Unused());

        var exitCode = app.Run([imagePath]);

        Assert.Equal(ExitCodes.RecognitionError, exitCode);
        Assert.Equal(templatesBefore, directory.CountTemplates());
        Assert.Contains($"Unrecognized code in matrix at row {DamagedRow}, col {DamagedColumn}", output.ToString());
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void Non_interactive_input_fails_with_recognition_error_and_saves_nothing()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles();
        var imagePath = CreateDamagedExample(directory);
        var templatesBefore = directory.CountTemplates();
        var output = new StringWriter();
        var prompt = new TextCodePrompt(new StringReader("E9" + Environment.NewLine), output, false);
        var app = new FarmerApp(directory.Path, new ReportWriter(output, false), new StringWriter(), prompt, FakeClipboard.Empty(), FakeScreen.Unused());

        var exitCode = app.Run([imagePath]);

        Assert.Equal(ExitCodes.RecognitionError, exitCode);
        Assert.Equal(templatesBefore, directory.CountTemplates());
    }

    [Fact]
    public void Invalid_input_is_asked_again_case_insensitively()
    {
        var output = new StringWriter();
        var prompt = new TextCodePrompt(new StringReader($"zz{Environment.NewLine}e9{Environment.NewLine}"), output, true);

        var answer = prompt.AskCode(new UnsureCode(Zone.Sequence, 1, 2, "E?"));

        Assert.Equal("E9", answer);
        Assert.Contains("Unrecognized code in sequences at row 1, col 2 (best guess: E?).", output.ToString());
        Assert.Equal(2, output.ToString().Split("Enter code (1C, 55, 7A, BD, E9, FF):").Length - 1);
    }

    private static string CreateDamagedExample(TempAppDirectory directory)
    {
        var screenshot = ImageLoader.LoadScreenshot(SampleData.Example.Path);
        var lines = CodeLineReader.Read(GlyphExtractor.Extract(screenshot, ZoneLayout.Matrix), Zone.Matrix);
        var glyph = lines[DamagedRow - 1][DamagedColumn - 1].Second;

        using var bitmap = new Bitmap(SampleData.Example.Path);
        using (var graphics = Graphics.FromImage(bitmap))
        using (var brush = new SolidBrush(Color.White))
        {
            graphics.FillRectangle(brush, glyph.X, glyph.Y, glyph.Width, glyph.Height);
        }

        var path = Path.Combine(directory.Path, "damaged.png");
        bitmap.Save(path, ImageFormat.Png);
        return path;
    }
}
