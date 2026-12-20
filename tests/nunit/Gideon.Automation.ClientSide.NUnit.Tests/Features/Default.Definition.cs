
using Gideon.Automation.ClientSide.Model.Domain.Search;

using Reqnroll;

namespace Gideon.Automation.ClientSide.Tests.Features
{
    [Binding, Scope(Feature = "Default")]
    public class DefaultDefinition(
        ISearchSteps searchSteps,
        ISearchResultsSteps searchResultsSteps) : DefinitionBase
    {
        [Given("user has opened {string} search engine")]
        public async Task GivenUserHasOpenedSearchEngineAsync(
            string searchEngineName)
        {
            await searchSteps.OpenAsync(searchEngineName);
        }

        [When("user search by {string} search word")]
        public async Task WhenUserSearchBySearchWordAsync(
            string value)
        {
            await searchSteps.SearchAsync(value);
        }

        [Then("user sees that captcha (.*)")]
        public async Task ThenUserSeesTheInResultAsync(
            bool expectedValue)
        {
            var actualValue = await searchResultsSteps.IsCaptchaOpenedAsync();
            actualValue
                .Should()
                .Be(expectedValue);
        }
    }
}
