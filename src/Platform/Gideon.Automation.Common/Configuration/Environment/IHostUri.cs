using Gideon.Automation.Model.Common.Configuration.Run;

namespace Gideon.Automation.Model.Common.Configuration.Environment;

public interface IHostUri
{
  public string HostUri { get; set; }
}

public interface IEnvironmentTag
{
  public string Tag { get; set; }
}

public interface IRunType
{
  public RunType RunType { get; set; }
}