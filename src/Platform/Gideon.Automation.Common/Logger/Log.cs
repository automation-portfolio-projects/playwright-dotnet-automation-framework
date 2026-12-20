using Gideon.Automation.Model.Common.Configuration;
using Gideon.Automation.Model.Common.Extensions;

using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Filters;

namespace Gideon.Automation.Model.Common.Logger;

public static class Log
{
  private const string LogTemplate = "[{Level:u4} | {Timestamp:yyyy-MM-dd HH:mm:ss}] [{MemberName}:{LineNumber}]| {Message} | [{ThreadId}:{ThreadName}] {NewLine}";
  private const string PathToLog = "Logs/log-{0}-{1}.txt";
  private static ILogger _logger;

  public static ILogger Logger => _logger ??= GetLoggerConfiguration().CreateLogger();

  private static string GetFileName(string argument)
  {
    return PathToLog.WithArguments(argument, $"{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}");
  }

  private static LoggerConfiguration GetLoggerConfiguration()
  {
    var formatProvider = new CultureInfo("en-US");

    var loggerConfiguration = new LoggerConfiguration()
      .MinimumLevel.ControlledBy(new LoggingLevelSwitch(LogEventLevel.Verbose))
      .Enrich.WithThreadId()
      .Enrich.WithThreadName()
      .Enrich.FromLogContext();

    string writeToConsoleValue = SystemConfiguration.Automation.WriteToConsoleValue;
    if (!string.IsNullOrEmpty(writeToConsoleValue) && bool.Parse(writeToConsoleValue))
    {
      loggerConfiguration.WriteTo.Console();
    }

    loggerConfiguration
      .WriteTo.Logger(l => l.Filter.ByIncludingOnly(Matching.FromSource("Panda.Automation.ClientSide.Tests"))
        .WriteTo.File(GetFileName("automation-features"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider))
      .WriteTo.Logger(l => l.Filter.ByIncludingOnly(Matching.FromSource("AutomationFramework.ClientSide.Platform"))
        .WriteTo.File(GetFileName("platform-client-side"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider))
      .WriteTo.Logger(l => l.Filter.ByIncludingOnly(Matching.FromSource("AutomationFramework.Reports"))
        .WriteTo.File(GetFileName("platform-reports"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider))
      .WriteTo.Logger(l => l.Filter.ByIncludingOnly(Matching.FromSource("Automation.ClientSide.Bootstrap"))
        .WriteTo.File(GetFileName("automation-bootstrap"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider))
      .WriteTo.Logger(l => l.Filter.ByIncludingOnly(Matching.FromSource("Panda.Automation.ClientSide.Tests.Hooks"))
        .WriteTo.File(GetFileName("automation-tests-hooks"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider))

      .WriteTo.Logger(l => l.WriteTo.File(GetFileName("all"), LogEventLevel.Verbose, LogTemplate, rollingInterval: RollingInterval.Day, formatProvider: formatProvider));

    return loggerConfiguration;
  }
}
