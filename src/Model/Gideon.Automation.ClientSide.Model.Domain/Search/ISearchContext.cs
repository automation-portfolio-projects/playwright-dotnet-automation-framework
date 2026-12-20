namespace Gideon.Automation.ClientSide.Model.Domain.Search;

public interface ISearchContext
{
    Task SearchAsync(string value);
}
