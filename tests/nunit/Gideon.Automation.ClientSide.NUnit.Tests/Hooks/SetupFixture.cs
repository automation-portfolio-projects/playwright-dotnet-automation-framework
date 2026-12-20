using Gideon.Automation.Model.Common.Logger;

using NUnit.Framework;

using Serilog;

using Log = Gideon.Automation.Model.Common.Logger.Log;

namespace Gideon.Automation.ClientSide.Tests.Hooks;

[SetUpFixture]
public class SetupFixture
{
    private static readonly ILogger Logger = Log.Logger.ForContext<SetupFixture>();

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Logger.Log().Information("OneTimeSetUp");
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        Logger.Log().Information("OneTimeSetUp");
    }
}
