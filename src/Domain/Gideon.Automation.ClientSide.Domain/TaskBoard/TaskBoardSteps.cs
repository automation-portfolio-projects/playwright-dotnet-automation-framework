using Gideon.Automation.ClientSide.Model.Domain.TaskBoard;

using Microsoft.Playwright;

namespace Gideon.Automation.ClientSide.Domain.TaskBoard;

public class TaskBoardSteps(IPage page) : ITaskBoardSteps
{
    private ILocator TaskList => page.GetByRole(AriaRole.List, new() { Name = "Tasks" });
    private ILocator TaskItems => TaskList.GetByRole(AriaRole.Listitem);

    private ILocator GetTask(string title) => TaskItems.Filter(new()
    {
        Has = page.GetByText(title, new() { Exact = true })
    });

    public async Task OpenAsync(Uri address)
    {
        await page.GotoAsync(address.AbsoluteUri);
        await page.GetByRole(AriaRole.Heading, new() { Name = "Task board" }).WaitForAsync();
    }

    public async Task AddTaskAsync(string title)
    {
        await page.GetByLabel("Task name").FillAsync(title);
        await page.GetByRole(AriaRole.Button, new() { Name = "Add task" }).ClickAsync();
    }

    public async Task CompleteTaskAsync(string title)
    {
        await GetTask(title).GetByRole(AriaRole.Checkbox).CheckAsync();
    }

    public Task<bool> IsTaskVisibleAsync(string title) => GetTask(title).IsVisibleAsync();

    public Task<bool> IsTaskCompletedAsync(string title) =>
        GetTask(title).GetByRole(AriaRole.Checkbox).IsCheckedAsync();

    public Task<int> GetTaskCountAsync() => TaskItems.CountAsync();

    public Task<string> GetValidationMessageAsync() => page.GetByRole(AriaRole.Alert).InnerTextAsync();
}
