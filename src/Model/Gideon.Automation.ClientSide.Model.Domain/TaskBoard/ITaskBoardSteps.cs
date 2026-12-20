namespace Gideon.Automation.ClientSide.Model.Domain.TaskBoard;

public interface ITaskBoardSteps
{
    Task OpenAsync(Uri address);
    Task AddTaskAsync(string title);
    Task CompleteTaskAsync(string title);
    Task<bool> IsTaskVisibleAsync(string title);
    Task<bool> IsTaskCompletedAsync(string title);
    Task<int> GetTaskCountAsync();
    Task<string> GetValidationMessageAsync();
}
