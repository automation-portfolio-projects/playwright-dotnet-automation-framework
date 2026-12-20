namespace Gideon.Automation.Model.Common.Configuration;

public static class SystemConfiguration
{
  public static class Automation
  {
    public static string WriteToConsoleValue => System.Environment.GetEnvironmentVariable("AUTOMATIONCONFIGURATION_WRITETOCONSOLE");
    public static string ReportRecipients => System.Environment.GetEnvironmentVariable("AUTOMATIONREPORT_RECIPIENTS");
    public static string TargetBrowser => System.Environment.GetEnvironmentVariable("TARGETBROWSER");
    public static string TestCaseFilter => System.Environment.GetEnvironmentVariable("TESTCASESFILTER");
  }

  public static class TestRun
  {
    public static string EnvironmentTag => System.Environment.GetEnvironmentVariable("TESTRUN_AUTOMATIONENVIRONMENTTAG");
    public static string AutomationRunType => System.Environment.GetEnvironmentVariable("TESTRUN_AUTOMATIONRUNTYPE");
    public static string Headless => System.Environment.GetEnvironmentVariable("TESTRUN_ISHEADLESS");
    public static string ReportSend => System.Environment.GetEnvironmentVariable("TESTRUN_ISREPORTSENT");
    public static string PrintEnvironmentsVariables => System.Environment.GetEnvironmentVariable("TESTRUN_ISPRINTENVIROMENTSVARIABLES");
    public static string InstallPlaywright => System.Environment.GetEnvironmentVariable("TESTRUN_INSTALLPLAYWRIGHT");

    public static void SetEnvironmentVariable(string key, string value)
    {
      System.Environment.SetEnvironmentVariable(key, value);
    }
  }


  public static class Build
  {
    public static string BuildUri => System.Environment.GetEnvironmentVariable("BUILD_BUILDURI");
    public static string BuildRequestedForEmail => System.Environment.GetEnvironmentVariable("BUILD_REQUESTEDFOREMAIL");
    public static string BuildQueuedBy => System.Environment.GetEnvironmentVariable("BUILD_QUEUEDBY");
    public static string BuildSourceBranch => System.Environment.GetEnvironmentVariable("BUILD_SOURCEBRANCH");
    public static string BuildId => System.Environment.GetEnvironmentVariable("BUILD_BUILDID");
    public static string BuildNumber => System.Environment.GetEnvironmentVariable("BUILD_BUILDNUMBER");
    public static string BuildTestCaseFilter => System.Environment.GetEnvironmentVariable("TE.TestCaseFilter");
  }
}
