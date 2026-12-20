using NUnit.Framework;

using Reqnroll;

[assembly: LevelOfParallelism(2), Parallelizable(ParallelScope.Children)]
namespace Gideon.Automation.ClientSide.Tests.Features;

[Binding]
public class DefinitionBase
{
}
