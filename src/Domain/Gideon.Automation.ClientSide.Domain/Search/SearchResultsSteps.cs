using Gideon.Automation.ClientSide.Model.Domain.Search;

using Microsoft.Playwright;

namespace Gideon.Automation.ClientSide.Domain.Search;

	public class SearchResultsSteps(
		IPage page) : ISearchResultsSteps
	{
		public Task<string[]> GetResultsAsync()
		{
			throw new NotImplementedException();
		}

		public async Task<bool> IsCaptchaOpenedAsync()
		{
			await Task.Delay(1000);

			var curUrl = page.Url;

			return curUrl.Contains("/sorry/");
		}
	}
