namespace Cyberpunk2077Farmer.Application;

public class InputException(string message) : AppException(message, ExitCodes.InputError);
