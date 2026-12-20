using System.Runtime.CompilerServices;

using Serilog;

namespace Gideon.Automation.Model.Common.Logger;

public static class LoggerExtensions
{
  public static ILogger Log(this ILogger logger,
    [CallerMemberName] string memberName = "",
    [CallerFilePath] string sourceFilePath = "",
    [CallerLineNumber] int sourceLineNumber = 0)
  {
    return logger
      .ForContext("MemberName", memberName)
      .ForContext("FilePath", sourceFilePath)
      .ForContext("LineNumber", sourceLineNumber);
  }
}
