using Gideon.Automation.ClientSide.Model.Domain.TaskBoard;

using Reqnroll;

namespace Gideon.Automation.ClientSide.Tests.Features;

[Binding, Scope(Feature = "Task board")]
public class TaskBoardDefinition(ITaskBoardSteps taskBoard)
{
    [Given("user has opened the local task board")]
    public async Task GivenUserHasOpenedTheLocalTaskBoardAsync()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "task-board.html");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Local task board fixture was not copied.", path);
        }

        await taskBoard.OpenAsync(new Uri(path));
    }

    [When("user adds a task named {string}")]
    public Task WhenUserAddsATaskNamedAsync(string title) => taskBoard.AddTaskAsync(title);

    [When("user adds an empty task")]
    public Task WhenUserAddsAnEmptyTaskAsync() => taskBoard.AddTaskAsync(string.Empty);

    [When("user completes the task {string}")]
    public Task WhenUserCompletesTheTaskAsync(string title) => taskBoard.CompleteTaskAsync(title);

    [Then("the task {string} is visible")]
    public async Task ThenTheTaskIsVisibleAsync(string title)
    {
        (await taskBoard.IsTaskVisibleAsync(title)).Should().BeTrue();
    }

    [Then("the task {string} is completed")]
    public async Task ThenTheTaskIsCompletedAsync(string title)
    {
        (await taskBoard.IsTaskCompletedAsync(title)).Should().BeTrue();
    }

    [Then("the task board contains {int} task")]
    [Then("the task board contains {int} tasks")]
    public async Task ThenTheTaskBoardContainsTasksAsync(int count)
    {
        (await taskBoard.GetTaskCountAsync()).Should().Be(count);
    }

    [Then("the task validation message is {string}")]
    public async Task ThenTheTaskValidationMessageIsAsync(string message)
    {
        (await taskBoard.GetValidationMessageAsync()).Should().Be(message);
    }
}
