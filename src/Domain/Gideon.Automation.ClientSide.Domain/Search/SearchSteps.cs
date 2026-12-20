using Gideon.Automation.ClientSide.Model.Domain.Search;
using Gideon.Automation.Model.Common.Timeouts;

using Microsoft.Playwright;

namespace Gideon.Automation.ClientSide.Domain.Search;

public class SearchSteps(
    IPage page) : ISearchSteps
{
    private ILocator SearchInputLocator => page.Locator("//textarea[@aria-label]");
    private ILocator SearchButtonLocator => page.Locator("//div[@jsname]//input[@name='btnK']");

    public async Task OpenAsync(string value)
    {
        var url = $"https://www.{value}.com";
        await page.GotoAsync(url, new PageGotoOptions
        {
            Timeout = PlaywrightTimeouts.Page,
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
    }

    public async Task SearchAsync(
        string value)
    {
        await SearchInputLocator.FillAsync(value);
        await page.Keyboard.PressAsync("Enter");
    }
}
