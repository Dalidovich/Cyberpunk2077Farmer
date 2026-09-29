using Cyberpunk2077Farmer.Configuration;
using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Output;
using Cyberpunk2077Farmer.Recognition;
using Cyberpunk2077Farmer.Solving;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer.Application;

public sealed class FarmerApp(string baseDirectory, ReportWriter output, TextWriter error, ICodePrompt prompt, IClipboard clipboard, IScreen screen)
{
    public const string ClipboardFlag = "-c";
    public const string Usage = $"Usage: Cyberpunk2077Farmer.exe [image-path | {ClipboardFlag}]";
    public const string EmptyClipboardMessage = "The clipboard holds no screenshot. Copy a screenshot (or an image file) to the clipboard or pass the image path.";

    public int Run(string[] args)
    {
        try
        {
            if (args.Length > 1)
            {
                error.WriteLine(Usage);
                return ExitCodes.InputError;
            }

            var settings = SettingsLoader.Load(baseDirectory);
            var image = LoadImage(args);
            var store = TemplateStore.InBaseDirectory(baseDirectory);
            var puzzle = new PuzzleRecognizer(store, prompt).Recognize(image);

            var printer = new ReportPrinter(output);
            printer.PrintPuzzle(puzzle, settings.BufferSize);

            var solution = PuzzleSolver.Solve(puzzle, settings.BufferSize);
            if (solution is null)
            {
                printer.PrintNoSolution();
            }
            else
            {
                printer.PrintSolution(puzzle, solution, settings.BufferSize);
            }

            return ExitCodes.Success;
        }
        catch (AppException exception)
        {
            error.WriteLine(exception.Message);
            return exception.ExitCode;
        }
        catch (Exception exception)
        {
            error.WriteLine($"Unexpected error: {exception.Message}");
            return ExitCodes.InputError;
        }
    }

    private TextImage LoadImage(string[] args) => args switch
    {
        [] => LoadFromScreen(),
        [ClipboardFlag] => LoadFromClipboard(),
        [var path] => ImageLoader.LoadScreenshot(path),
        _ => throw new ArgumentOutOfRangeException(nameof(args))
    };

    private TextImage LoadFromScreen()
    {
        using var bitmap = screen.CapturePrimary();
        return ImageLoader.LoadScreenshot(bitmap);
    }

    private TextImage LoadFromClipboard()
    {
        using (var bitmap = clipboard.GetImage())
        {
            if (bitmap is not null)
            {
                return ImageLoader.LoadScreenshot(bitmap);
            }
        }

        var path = clipboard.GetFilePath();
        return path is not null ? ImageLoader.LoadScreenshot(path) : throw new InputException(EmptyClipboardMessage);
    }
}
