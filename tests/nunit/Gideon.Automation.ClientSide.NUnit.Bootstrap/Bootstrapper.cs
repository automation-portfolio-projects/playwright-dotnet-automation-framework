using Autofac;

using Gideon.Automation.ClientSide.Domain.Autofac;
using Gideon.Automation.ClientSide.Platform.Autofac;
using Gideon.Automation.Model.Common.Logger;

using Serilog;

using Log = Gideon.Automation.Model.Common.Logger.Log;

namespace Gideon.Automation.ClientSide.Bootstrap;

public class Bootstrapper
{
  private ContainerBuilder _builder;
  public ContainerBuilder Builder => _builder ??= new ContainerBuilder();
  private static ILogger Logger => Log.Logger.ForContext<Bootstrapper>();

  public void ConfigureServices()
  {
    Logger.Log().Information("is started.");

    // TAF
    Builder.RegisterModule<PlatformPlaywrightModule>();

    // Domain
    Builder.RegisterModule<ClientSideDomainModule>();

    // Services

    Logger.Log().Information("is finished.");
  }
}
