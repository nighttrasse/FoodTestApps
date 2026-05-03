using NLog;
using NLog.Config;
using NLog.Targets;

namespace Culinary.ConsoleApp.Initializers;

public static class OutputInitializer
{
    public static OutputService Initialize()
    {
        // Configure NLog before any logging.
        var nlogConfig = new LoggingConfiguration();
        var consoleTarget = new ConsoleTarget("console")
        {
            Layout = "${message}"
        };
        var fileTarget = new FileTarget("file")
        {
            FileName = "${basedir}/logs/test-sms-console-app-${shortdate}.log",
            Layout = "${longdate} | ${level:uppercase=true} | ${message}"
        };
        nlogConfig.AddRule(LogLevel.Trace, LogLevel.Fatal, consoleTarget);
        nlogConfig.AddRule(LogLevel.Trace, LogLevel.Fatal, fileTarget);
        LogManager.Configuration = nlogConfig;

        var logger = LogManager.GetCurrentClassLogger();
        var output = new OutputService(logger);

        return output;
    }
}
