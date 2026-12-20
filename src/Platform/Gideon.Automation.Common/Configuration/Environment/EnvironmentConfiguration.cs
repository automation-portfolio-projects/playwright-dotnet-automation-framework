using Gideon.Automation.Model.Common.Configuration.Run;

namespace Gideon.Automation.Model.Common.Configuration.Environment;

public sealed class EnvironmentConfiguration : IEnvironmentConfiguration
{
  public string HostUri { get; set; }
  public string Tag { get; set; }
  public RunType RunType { get; set; }
}
