using Autofac;

using Gideon.Automation.ClientSide.Bootstrap;

using Reqnroll;
using Reqnroll.Autofac;

using Serilog;

using Log = Gideon.Automation.Model.Common.Logger.Log;
using Gideon.Automation.Model.Common.Logger;

namespace Gideon.Automation.ClientSide.Tests.Hooks;

public class TestDependencies
{
    private static ILogger Logger => Log.Logger.ForContext<TestDependencies>();

    [ScenarioDependencies]
    public static ContainerBuilder CreateContainerBuilder()
    {
        Logger.Log().Information("is started.");

        var builder = new Bootstrapper();
        builder.ConfigureServices();
        builder.Builder.RegisterTypes(
            [.. typeof(TestDependencies)
                .Assembly.GetTypes()
                .Where(t => Attribute.IsDefined(t, typeof(BindingAttribute)))]).InstancePerLifetimeScope();

        Logger.Log().Information("is finished.");
        return builder.Builder;
    }
}
