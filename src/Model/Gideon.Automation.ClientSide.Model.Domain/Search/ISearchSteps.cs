namespace Gideon.Automation.ClientSide.Model.Domain.Search;

public interface ISearchSteps
{
    Task OpenAsync(string value);
    Task SearchAsync(string value);
}
