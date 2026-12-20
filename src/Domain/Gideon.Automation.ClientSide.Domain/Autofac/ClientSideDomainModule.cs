using Autofac;

using Gideon.Automation.ClientSide.Domain.Search;
using Gideon.Automation.ClientSide.Model.Domain.Search;

namespace Gideon.Automation.ClientSide.Domain.Autofac;

	public class ClientSideDomainModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			base.Load(builder);

			// Logic Steps

			// Logic Context
			builder.RegisterType<SearchContext>().As<ISearchContext>();
			builder.RegisterType<SearchSteps>().As<ISearchSteps>();
			builder.RegisterType<SearchResultsSteps>().As<ISearchResultsSteps>();
		}
	}
