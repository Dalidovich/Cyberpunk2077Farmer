using Cyberpunk2077Farmer.Application;

namespace Cyberpunk2077Farmer.Recognition;

public class RecognitionException(RecognitionError error) : AppException(error.ToString(), ExitCodes.RecognitionError)
{
    public RecognitionError Error { get; } = error;
}
