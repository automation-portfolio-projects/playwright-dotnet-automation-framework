using Autofac;

using Gideon.Automation.ClientSide.Model.Platform.Configuration.Playwright;
using Gideon.Automation.Model.Common.Configuration;
using Gideon.Automation.Model.Common.Configuration.Environment;
using Gideon.Automation.Model.Common.Configuration.Run;
using Gideon.Automation.Model.Common.Extensions;

using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;


namespace Gideon.Automation.ClientSide.Platform.Autofac;

public class PlatformPlaywrightModule : Module
{
    private static IConfigurationRoot _configurationRoot;
    private static IConfigurationRoot ConfigurationRoot => _configurationRoot ??= GetConfigurationBuilder().Build();

    protected override void Load(ContainerBuilder builder)
    {
        base.Load(builder);

        RegisterConfiguration(builder);
        RegisterEnvironment(builder);
        RegisterPlaywright(builder);
    }

    private static string GetEnvironmentTag()
    {
        string environmentConfigLabelFromPipeline = SystemConfiguration.TestRun.EnvironmentTag;

        string envTag = !string.IsNullOrEmpty(environmentConfigLabelFromPipeline)
          ? environmentConfigLabelFromPipeline
          : ConfigurationRoot.GetSection("EnvironmentTag").Value;

        SystemConfiguration.TestRun.SetEnvironmentVariable("TESTRUN_AUTOMATIONENVIRONMENTTAG", envTag);

        return envTag;
    }

    private static RunType GetRunType()
    {
        string runTypeFromEnvVar = SystemConfiguration.TestRun.AutomationRunType;

        string envTag = !string.IsNullOrEmpty(runTypeFromEnvVar)
          ? runTypeFromEnvVar
          : ConfigurationRoot.GetSection("RunType").Value;

        var runType = envTag.ToEnum<RunType>();

        return runType;
    }

    private static IConfigurationBuilder GetConfigurationBuilder()
    {
        var value = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("environments.json", optional: true, reloadOnChange: true)
            .AddJsonFile("environment.json", optional: true, reloadOnChange: true)
            .AddJsonFile("playwright.json", optional: true, reloadOnChange: true);

        return value;
    }

    private static void RegisterConfiguration(
      ContainerBuilder builder)
    {
        var playwrightConfiguration = new PlaywrightConfiguration();
        ConfigurationRoot.Bind("PlaywrightConfiguration", playwrightConfiguration);
        builder.Register(_ => playwrightConfiguration)
          .AsImplementedInterfaces()
          .SingleInstance();
    }

    private static void RegisterEnvironment(
      ContainerBuilder builder)
    {
        var environmentConfigurations = new List<EnvironmentConfiguration>();
        ConfigurationRoot.Bind("AutomationEnvironments", environmentConfigurations);

        var environmentConfiguration = environmentConfigurations.Single(i => i.Tag == GetEnvironmentTag());
        ConfigurationRoot.Bind("EnvironmentConfiguration", environmentConfiguration);
        builder.Register(_ =>
        {
            environmentConfiguration.RunType = GetRunType();
            return environmentConfiguration;
        })
          .As<IEnvironmentConfiguration>()
          .SingleInstance();
    }

    private static void RegisterPlaywright(
      ContainerBuilder builder)
    {
        bool isHeadless;
        builder.Register(_ => Playwright.CreateAsync().GetAwaiter().GetResult())
          .As<IPlaywright>()
          .SingleInstance();

        builder.Register(c =>
        {
            isHeadless = GetBrowserHeadlessOption(c);
            var browserTypeLaunchOptions = c.Resolve<IPlaywrightConfiguration>().BrowserTypeLaunchOptions;
            browserTypeLaunchOptions.Headless = isHeadless;
            browserTypeLaunchOptions.ChromiumSandbox = true;
            browserTypeLaunchOptions.SlowMo = isHeadless
          ? 0
          : browserTypeLaunchOptions.SlowMo;
            if (isHeadless)
            {
                browserTypeLaunchOptions.Args = browserTypeLaunchOptions.Args?
                    .Where(arg => arg != "--start-maximized").ToArray();
            }

            //if (GetRunType() == RunType.Pipeline)
            //{
            //	browserTypeLaunchOptions.Args = null;
            //}

            //if (GetRunType() == RunType.Local)
            //{

            //}

            return c.Resolve<IPlaywright>()
          .Chromium
          .LaunchAsync(browserTypeLaunchOptions)
          .GetAwaiter()
          .GetResult();
        }).As<IBrowser>()
          .SingleInstance();

        builder.Register(c =>
        {
            var browser = c.Resolve<IBrowser>();
            var browserNewContextOptions = c.Resolve<IPlaywrightConfiguration>().BrowserNewContextOptions;
            var configuration = c.Resolve<IPlaywrightConfiguration>();
            browserNewContextOptions.ViewportSize = GetBrowserHeadlessOption(c)
                ? configuration.PlaywrightPageOptions?.ViewportSize ?? new ViewportSize { Width = 1920, Height = 1080 }
                : ViewportSize.NoViewport;
            SystemConfiguration.TestRun.SetEnvironmentVariable("TARGETBROWSER", $"Chromium v.{browser.Version}");
            return browser
          .NewContextAsync(browserNewContextOptions)
          .GetAwaiter()
          .GetResult();
        }).As<IBrowserContext>()
          .SingleInstance();

        builder.Register(c => c.Resolve<IBrowserContext>().NewPageAsync().GetAwaiter().GetResult())
          .As<IPage>()
          .SingleInstance();
    }

    private static bool GetBrowserHeadlessOption(
      IComponentContext context)
    {
        string environmentVariableForHeadless = SystemConfiguration.TestRun.Headless;
        bool value = !string.IsNullOrEmpty(environmentVariableForHeadless)
          ? bool.Parse(environmentVariableForHeadless)
          : context.Resolve<IPlaywrightConfiguration>().BrowserTypeLaunchOptions.Headless!.Value;

        return value;
    }
}
