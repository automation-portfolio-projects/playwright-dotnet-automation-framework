using Gideon.Automation.Model.Common.Types;

using Reqnroll;

namespace Gideon.Automation.ClientSide.Tests.Hooks;

[Binding]
public class StepsTransformation
{
    [StepArgumentTransformation]
    public static string[] TransformToListOfString(string commaSeparatedList)
    {
        return [.. commaSeparatedList.Split(";").Select(e => e.Trim())];
    }

    [StepArgumentTransformation]
    public static bool StringToBool(string value)
    {
        return Bool.Parse(value);
    }
}
