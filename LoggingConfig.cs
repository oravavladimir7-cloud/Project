using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Extensions.Logging;

namespace RepairDesk.Infrastructure.Logging;

public static class LoggingConfig
{
    public static ILoggerFactory CreateLoggerFactory(string logFilePath)
    {
        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day)
            .CreateLogger();

        return new SerilogLoggerFactory(logger, dispose: true);
    }
}
