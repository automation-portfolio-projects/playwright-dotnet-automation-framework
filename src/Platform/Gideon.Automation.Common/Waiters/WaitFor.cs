using System.Diagnostics;
using System.Text;

namespace Gideon.Automation.Model.Common.Waiters;

public static class WaitFor
{
  /// <summary>
  /// Wait for the passed function to return true. Throws exception when passed function has returned false on every call
  /// </summary>
  /// <param name="waitCondition">Function that is expected to return true before timeout. Upon retrieving true the waiter returns.</param>
  /// <param name="timeoutMessage">Verbose error message that explains why the function never returned true.</param>
  /// <param name="maxWaitTime">Maximum timeout. When it's reached, an error with the timeout message is thrown.</param>
  /// <param name="timeStep">Timeout between retries.</param>
  public static async Task ConditionAsync(
    Func<Task<bool>> waitCondition,
    string timeoutMessage,
    TimeSpan maxWaitTime,
    TimeSpan timeStep = default)
  {
    await ConditionAsync(waitCondition, timeoutMessage, maxWaitTime, ExceptionsDuringWait.Ignore, timeStep);
  }

  private static async Task ConditionAsync(
    Func<Task<bool>> waitCondition,
    string timeoutMessage,
    TimeSpan maxWaitTime,
    ExceptionsDuringWait ignoreExceptionsDuringWait,
    TimeSpan timeStep = default)
  {
    var exceptionsDuringWait = new StringBuilder();
    var stopwatch = Stopwatch.StartNew();
    TimeSpan step;
    if (timeStep == default)
    {
      var timeOfStep = TimeSpan.FromSeconds(10);
      step = TimeSpan.FromMilliseconds(maxWaitTime.TotalMilliseconds / 20);
      step = step > timeOfStep ? timeOfStep : step;
    }
    else
    {
      step = timeStep;
    }

    int checksDone = 0;

    while (stopwatch.Elapsed < maxWaitTime || checksDone == 0)
    {
      try
      {
        if (await waitCondition())
        {
          return;
        }
      }
      catch (Exception e)
      {
        switch (ignoreExceptionsDuringWait)
        {
          case ExceptionsDuringWait.Collect:
            exceptionsDuringWait.AppendLine(e.Message);
            break;
          case ExceptionsDuringWait.CollectWithStackTrace:
            exceptionsDuringWait.AppendLine(e.ToString());
            break;
          case ExceptionsDuringWait.Ignore:
          default:
            throw new ArgumentOutOfRangeException(nameof(ignoreExceptionsDuringWait), ignoreExceptionsDuringWait, null);
        }
      }

      checksDone++;
      await Task.Delay(step);
    }

    string exceptionMsg = $"Timeout after {maxWaitTime.TotalSeconds} seconds: {timeoutMessage}";
    if ((ignoreExceptionsDuringWait == ExceptionsDuringWait.Collect
         || ignoreExceptionsDuringWait == ExceptionsDuringWait.CollectWithStackTrace)
        && !string.IsNullOrEmpty(exceptionsDuringWait.ToString()))
    {
      throw new InvalidOperationException($"{exceptionMsg} . Exceptions During Wait:( {exceptionsDuringWait} )");
    }

    throw new InvalidOperationException(exceptionMsg);
  }
}
