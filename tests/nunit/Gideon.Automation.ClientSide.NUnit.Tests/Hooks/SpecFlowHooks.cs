using System.Collections;

using Autofac;

using Gideon.Automation.Model.Common.Configuration;
using Gideon.Automation.Model.Common.Configuration.Environment;
using Gideon.Automation.Model.Common.Configuration.Run;

using Microsoft.Playwright;

using NUnit.Framework;

using Reqnroll;

using Serilog;
using Log = Gideon.Automation.Model.Common.Logger.Log;
using Gideon.Automation.Model.Common.Logger;

namespace Gideon.Automation.ClientSide.Tests.Hooks;

[Binding]
public class SpecFlowHooks(
    IPage page,
    ScenarioContext scenarioContext,
    FeatureContext featureContext)
{
    private static ScenarioStepContext _stepContext;
    private static IContainer Container { get; set; }
    private static readonly ILogger Logger = Log.Logger.ForContext<SpecFlowHooks>();
    private static string _type = "";

    [BeforeTestRun]
    public static async Task BeforeTestRunAsync()
    {
        Logger.Log().Information("is started.");

        InitAutomationContainer();
        InitAutomationEnvironment();
        // ..
        await Task.Delay(100);

        Logger.Log().Information("is finished.");
    }

    [BeforeFeature]
    public static void BeforeFeature()
    {
        Logger.Log().Information("BeforeFeatureAsync");
    }

    [BeforeScenario]
    public void BeforeScenario()
    {
        Logger.Log().Information("BeforeScenarioAsync");

        string featureName = $"{featureContext.FeatureInfo.Title}({featureContext.FeatureInfo.FolderPath})";
        string scenarioName = $"{scenarioContext.ScenarioInfo.Title}";

        Logger.Log().Debug($"[BEFORE_SCENARIO] before add scenarios: [{featureName}] featureName, [{scenarioName}] scenarioName.");
    }

    [BeforeStep]
    public void BeforeStep()
    {
        Logger.Log().Information("BeforeStepAsync");
        _stepContext = scenarioContext.StepContext;
        _type = _stepContext.StepInfo.StepInstance.Keyword.Trim();
    }

    [AfterStep]
    public void AfterStep()
    {
        Logger.Log().Information("AfterStepAsync");

        if (scenarioContext.TestError == null)
        {
        }
    }

    [AfterScenario]
    public async Task AfterScenarioAsync()
    {
        if (scenarioContext.TestError != null)
        {
            await CaptureAsync();
            string message = string.IsNullOrEmpty(TestContext.CurrentContext.Result.Message)
              ? ""
              : $"{TestContext.CurrentContext.Result.Message}";
            string stacktrace = string.IsNullOrEmpty(TestContext.CurrentContext.Result.StackTrace)
              ? ""
              : $"{TestContext.CurrentContext.Result.StackTrace}";
        }

        scenarioContext?.Clear();

        Logger.Log().Information("[AFTER_SCENARIO] is finished." +
                                 $"\n\t\t\tScenarioName: [{scenarioContext?.ScenarioInfo.Title}]," +
                                 $"\n\t\t\tTest EndTime: [{DateTime.UtcNow:G}]");
    }

    [AfterFeature]
    public static void AfterFeature()
    {
    }


    [AfterTestRun]
    public static void AfterTestRun()
    {
    }

    private static void InitAutomationContainer()
    {
        var containerBuilder = TestDependencies.CreateContainerBuilder();
        Container = containerBuilder.Build();
    }

    private static void InitAutomationEnvironment()
    {
        var environmentConfig = Container.Resolve<IEnvironmentConfiguration>();

        string installPlaywright = SystemConfiguration.TestRun.InstallPlaywright;

        if (environmentConfig.RunType == RunType.Local || !string.IsNullOrEmpty(installPlaywright) && bool.Parse(installPlaywright))
        {
            Logger.Debug($"[Init Environment] when runType is [{environmentConfig.RunType}].");
            InitPlaywright();
        }

        PrintEnvironmentVariable();
    }

    private static readonly string[] PlaywrightCommands = { "install", "chromium" };

    private static void InitPlaywright()
    {
        Logger.Debug("Playwright initialization is started.");

        Logger.Debug($"Run [Playwright] with [{string.Join(",", PlaywrightCommands)}] args.");

        int result = Program.Main(PlaywrightCommands);
        if (result != 0)
        {
            throw new InvalidOperationException($"Playwright exited with code [{result}].");
        }

        Logger.Debug($"Playwright initialization is finished. Result: [{result}].");
    }

    private static void PrintEnvironmentVariable()
    {
        string environmentVariable = SystemConfiguration.TestRun.PrintEnvironmentsVariables;
        if (string.IsNullOrEmpty(environmentVariable) || !bool.Parse(environmentVariable))
        {
            return;
        }

        var environmentVariables = Environment.GetEnvironmentVariables();
        foreach (DictionaryEntry variable in environmentVariables)
        {
            Logger.Debug($"Key: [{variable.Key}], Value: [{variable.Value}].");
        }
    }

    private async Task CaptureAsync()
    {
        try
        {
            var root = Environment.GetEnvironmentVariable("TESTRUN_ARTIFACTSDIR");
            if (string.IsNullOrWhiteSpace(root))
            {
                root = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");
            }

            var directory = Path.Combine(root, "screenshots");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, $"failure-{Guid.NewGuid():N}.png");
            await page.ScreenshotAsync(new PageScreenshotOptions { Path = path, FullPage = true });
            TestContext.AddTestAttachment(path, "Screenshot on scenario failure");
        }
        catch (Exception exception)
        {
            Logger.Warning(exception, "Unable to capture failure screenshot");
        }
    }
}
