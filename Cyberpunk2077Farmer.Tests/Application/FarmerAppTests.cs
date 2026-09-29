using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using Cyberpunk2077Farmer.Application;
using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Output;
using Cyberpunk2077Farmer.Tests.Support;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Tests.Application;

public class FarmerAppTests
{
    private sealed record RunResult(int ExitCode, string Output, string Error);

    private static RunResult Run(string baseDirectory, params string[] args) => Run(baseDirectory, new FailingPrompt(), args);

    private static RunResult Run(string baseDirectory, ICodePrompt prompt, params string[] args) => Run(baseDirectory, prompt, FakeClipboard.Empty(), args);

    private static RunResult Run(string baseDirectory, ICodePrompt prompt, IClipboard clipboard, params string[] args) => Run(baseDirectory, prompt, clipboard, FakeScreen.Unused(), args);

    private static RunResult Run(string baseDirectory, ICodePrompt prompt, IClipboard clipboard, IScreen screen, params string[] args)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var app = new FarmerApp(baseDirectory, new ReportWriter(output, false), error, prompt, clipboard, screen);
        var exitCode = app.Run(args);
        return new RunResult(exitCode, output.ToString(), error.ToString());
    }

    [Fact]
    public void Example_output_contains_all_blocks_in_order()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(6);

        var result = Run(directory.Path, SampleData.Example.Path);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Empty(result.Error);
        var markers = new[]
        {
            "Matrix:\r\n  1C  55  1C  E9  1C",
            "Sequences:\r\n  1. 1C 1C 1C\r\n  2. 1C BD BD\r\n  3. BD E9 1C",
            "Buffer size: 6",
            "Not all sequences can be completed.",
            "Solution:",
            "Steps:\r\n  1. row 1, col ",
            "Buffer: ",
            "Completed: "
        }.Select(marker => marker.Replace("\r\n", Environment.NewLine)).ToList();
        var positions = markers.Select(marker => result.Output.IndexOf(marker, StringComparison.Ordinal)).ToList();
        Assert.All(positions, position => Assert.True(position >= 0));
        Assert.Equal(positions.Order(), positions);
        Assert.Matches(@"Buffer: (\w\w ?)+ \(\d/6\)", result.Output);
        Assert.Matches(@"\[1\]\w\w", result.Output);
    }

    [Fact]
    public void Nothing_completable_prints_message_and_exits_with_zero()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(4);

        var result = Run(directory.Path, SampleData.Cpah9.Path);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Buffer size: 4", result.Output);
        Assert.Contains("No solution", result.Output);
        Assert.DoesNotContain("Steps:", result.Output);
    }

    [Fact]
    public void Too_many_arguments_prints_usage()
    {
        var result = Run(TestPaths.BaseDirectory, SampleData.Example.Path, SampleData.Example.Path);

        Assert.Equal(ExitCodes.InputError, result.ExitCode);
        Assert.Contains(FarmerApp.Usage, result.Error);
        Assert.Empty(result.Output);
    }

    [Fact]
    public void No_argument_uses_primary_screen_capture()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(6);

        var result = Run(directory.Path, new FailingPrompt(), new FakeClipboard(imagePath: SampleData.Cpah9.Path), new FakeScreen(SampleData.Example.Path));

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains("Solution:", result.Output);
    }

    [Fact]
    public void Screen_capture_of_wrong_size_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateEmpty();
        var path = Path.Combine(directory.Path, "screen.png");
        using (var bitmap = new Bitmap(2560, 1440))
        {
            bitmap.Save(path, ImageFormat.Png);
        }

        var result = Run(TestPaths.BaseDirectory, new FailingPrompt(), FakeClipboard.Empty(), new FakeScreen(path));

        AssertInputError(result);
        Assert.Contains("2560x1440", result.Error);
    }

    [Fact]
    public void Clipboard_flag_and_empty_clipboard_is_an_input_error_with_message()
    {
        var result = Run(TestPaths.BaseDirectory, FarmerApp.ClipboardFlag);

        AssertInputError(result);
        Assert.Contains(FarmerApp.EmptyClipboardMessage, result.Error);
    }

    [Fact]
    public void Clipboard_flag_uses_image_from_clipboard()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(6);

        var result = Run(directory.Path, new FailingPrompt(), new FakeClipboard(imagePath: SampleData.Example.Path), FarmerApp.ClipboardFlag);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains("Solution:", result.Output);
    }

    [Fact]
    public void Clipboard_flag_uses_file_path_from_clipboard()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(6);

        var result = Run(directory.Path, new FailingPrompt(), new FakeClipboard(filePath: SampleData.Example.Path), FarmerApp.ClipboardFlag);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Empty(result.Error);
        Assert.Contains("Solution:", result.Output);
    }

    [Fact]
    public void Path_argument_ignores_clipboard_and_screen()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles(4);

        var result = Run(directory.Path, new FailingPrompt(), new FakeClipboard(imagePath: SampleData.Example.Path), SampleData.Cpah9.Path);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("No solution", result.Output);
    }

    [Fact]
    public void Missing_image_is_an_input_error()
    {
        var result = Run(TestPaths.BaseDirectory, Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png"));

        AssertInputError(result);
    }

    [Fact]
    public void Undecodable_image_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateEmpty();
        var path = Path.Combine(directory.Path, "broken.png");
        File.WriteAllText(path, "not an image");

        AssertInputError(Run(TestPaths.BaseDirectory, path));
    }

    [Fact]
    public void Unsupported_format_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateEmpty();
        var path = Path.Combine(directory.Path, "image.gif");
        using (var bitmap = new Bitmap(1920, 1080))
        {
            bitmap.Save(path, ImageFormat.Gif);
        }

        AssertInputError(Run(TestPaths.BaseDirectory, path));
    }

    [Theory]
    [InlineData("png")]
    [InlineData("jpg")]
    [InlineData("bmp")]
    public void Wrong_size_is_an_input_error_with_actual_size(string extension)
    {
        using var directory = TempAppDirectory.CreateEmpty();
        var path = Path.Combine(directory.Path, "small." + extension);
        var format = extension switch { "png" => ImageFormat.Png, "jpg" => ImageFormat.Jpeg, _ => ImageFormat.Bmp };
        using (var bitmap = new Bitmap(1280, 720))
        {
            bitmap.Save(path, format);
        }

        var result = Run(TestPaths.BaseDirectory, path);

        AssertInputError(result);
        Assert.Contains("1280x720", result.Error);
    }

    [Fact]
    public void Broken_settings_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles();
        directory.WriteSettings("{");

        AssertInputError(Run(directory.Path, SampleData.Example.Path));
    }

    [Fact]
    public void Missing_templates_directory_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateEmpty();
        directory.WriteSettings("""{ "BufferSize": 6 }""");

        AssertInputError(Run(directory.Path, SampleData.Example.Path));
    }

    [Fact]
    public void Template_with_unknown_symbol_is_an_input_error()
    {
        using var directory = TempAppDirectory.CreateWithAppFiles();
        var source = Directory.EnumerateFiles(Path.Combine(directory.TemplatesDirectory, "Matrix")).First();
        File.Copy(source, Path.Combine(directory.TemplatesDirectory, "Matrix", "X_0001.png"));

        AssertInputError(Run(directory.Path, SampleData.Example.Path));
    }

    [Fact]
    public void Unrecognizable_screenshot_is_a_recognition_error()
    {
        var result = Run(TestPaths.BaseDirectory, new ScriptedPrompt(), TestPaths.Sample("cpah-2.png"));

        Assert.Equal(ExitCodes.RecognitionError, result.ExitCode);
        Assert.Contains("matrix", result.Error);
        Assert.Empty(result.Output);
    }

    [Fact]
    public void Full_run_on_sample_fits_time_limit()
    {
        Run(TestPaths.BaseDirectory, SampleData.Example.Path);

        var stopwatch = Stopwatch.StartNew();
        var result = Run(TestPaths.BaseDirectory, SampleData.Cpah1.Path);
        stopwatch.Stop();

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.True(stopwatch.ElapsedMilliseconds < 1000, $"Run took {stopwatch.ElapsedMilliseconds} ms");
    }

    private static void AssertInputError(RunResult result)
    {
        Assert.Equal(ExitCodes.InputError, result.ExitCode);
        Assert.NotEmpty(result.Error);
        Assert.Empty(result.Output);
    }
}
