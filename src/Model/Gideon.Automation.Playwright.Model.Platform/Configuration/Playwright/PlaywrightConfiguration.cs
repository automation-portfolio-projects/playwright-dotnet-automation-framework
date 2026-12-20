namespace Gideon.Automation.ClientSide.Model.Platform.Configuration.Playwright;

public class PlaywrightConfiguration : IPlaywrightConfiguration
{
  public BrowserTypeLaunchOptions BrowserTypeLaunchOptions { get; set; }
  public BrowserNewContextOptions BrowserNewContextOptions { get; set; }
  public PlaywrightPageOptions PlaywrightPageOptions { get; set; }
}
