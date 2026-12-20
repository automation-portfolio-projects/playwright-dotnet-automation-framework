namespace Gideon.Automation.ClientSide.Model.Platform.Configuration.Playwright;

public interface IPlaywrightConfiguration
{
  BrowserTypeLaunchOptions BrowserTypeLaunchOptions { get; set; }
  BrowserNewContextOptions BrowserNewContextOptions { get; set; }
  PlaywrightPageOptions PlaywrightPageOptions { get; set; }
}
