using NLog;

namespace Culinary.ConsoleApp;

public class OutputService
{
    private readonly ILogger logger;

    public OutputService(ILogger logger)
    {
        this.logger = logger;
    }

    public void Info(string message)
    {
        logger.Info(message);
    }

    public void Error(string message)
    {
        logger.Error(message);
    }

    public void Prompt(string message)
    {
        logger.Trace(message);
    }
}
