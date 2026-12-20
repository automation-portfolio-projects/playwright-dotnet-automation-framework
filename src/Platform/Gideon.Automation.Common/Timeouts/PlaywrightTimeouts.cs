namespace Gideon.Automation.Model.Common.Timeouts;

public static class PlaywrightTimeouts
{
  public static float Element => TimeSpan.FromSeconds(3).Milliseconds;
  public static float Page => TimeSpan.FromSeconds(15).Milliseconds;
  public static float Frame => TimeSpan.FromSeconds(30).Milliseconds;
  public static float Load => TimeSpan.FromSeconds(60).Milliseconds;
}
