using Cyberpunk2077Farmer.Application;
using Cyberpunk2077Farmer.Imaging;
using Cyberpunk2077Farmer.Output;
using Cyberpunk2077Farmer.Training;

namespace Cyberpunk2077Farmer;

public class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var app = new FarmerApp(AppContext.BaseDirectory, ReportWriter.ForConsole(), Console.Error, TextCodePrompt.ForConsole(), new WindowsClipboard(), new WindowsScreen());
        return app.Run(args);
    }
}
