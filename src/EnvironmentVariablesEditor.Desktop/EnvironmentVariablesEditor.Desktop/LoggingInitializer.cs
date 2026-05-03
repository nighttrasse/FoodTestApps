using NLog;
using NLog.Config;
using NLog.Targets;

namespace EnvironmentVariablesEditor.Desktop;

public static class LoggingInitializer
{
    public static ILogger Initialize()
    {
        var config = new LoggingConfiguration();

        var fileTarget = new FileTarget("logfile")
        {
            FileName = "${basedir}/logs/test-sms-wpf-app-${date:format=yyyyMMdd}.log",
            Layout = "${message}"
        };

        config.AddTarget(fileTarget);

        LogManager.Configuration = config;

        return LogManager.GetCurrentClassLogger();
    }
}
