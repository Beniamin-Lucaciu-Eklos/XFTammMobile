using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwResources;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwResources;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class SwResourcesV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void SwResourcesV1Service_LoadKeyNull()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                SwResourcesV1Service svcSwResources = new SwResourcesV1Service(new SwResourcesV1RESXRepository() { UnitOfWork = uow })
                { UnitOfWork = uow };

                var settings = new TrnSearchSettingsV1()
                                .AddProperties(MdmProperty.Key, MdmProperty.Value);


                Assert.Throws<TrnMissingParameterException>(() => { svcSwResources.LoadForApi(null, settings); });
            }
        }

        [Theory]
        [InlineData("Enumerations", "MdmAlarmSeverity_")]
        public void SwResourcesV1Service_SearchByFilterMode(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                SwResourcesV1Service svcSwResources = new SwResourcesV1Service(new SwResourcesV1RESXRepository() { UnitOfWork = uow })
                { UnitOfWork = uow };

                var filters = new TrnSwResourceV1Filters();

                filters.Key = new TrnStringFilter(resourceKey);
                filters.Key.Mode = TrnFilterMode.StartsWith;
                filters.ResourceSetKey = new TrnStringArrayFilter(resourceSetKey);
                filters.Language = new TrnEnumArrayFilter<TrnLanguage>(uow.Context.User.LanguageTag.ToTrnLanguageOrDefault());

                var settings = new TrnSearchSettingsV1()
                                .AddProperties(MdmProperty.Key, MdmProperty.Value);


                var items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count > 0);

                filters.Key.Mode = TrnFilterMode.Between;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.GreaterOrEqual;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.LesserOrEqual;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.NotEqual;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.NotNull;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.Null;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);

                filters.Key.Mode = TrnFilterMode.Undefined;
                items = svcSwResources.SearchForApi(filters, settings) as TrnDataOutcome<TrnDtoCollection>;
                Assert.True(items.Info.Count == 0);
            }
        }
    }
}
