namespace Gideon.Automation.ClientSide.Model.Domain.Search;

public interface ISearchResultsSteps
{
    Task<string[]> GetResultsAsync();
    Task<bool> IsCaptchaOpenedAsync();
}
