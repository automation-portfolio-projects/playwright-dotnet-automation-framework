using Gideon.Automation.ClientSide.Model.Domain.Search;

namespace Gideon.Automation.ClientSide.Domain.Search;

public class SearchContext : ISearchContext
{
    public SearchContext(
        ISearchSteps searchSteps)
    {

    }

    public Task SearchAsync(
        string value)
    {
        throw new NotImplementedException();
    }
}
