using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwResources;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebFrameworkSwResourcesV1ControllerTest : MdmNonParallelTester
    {
        [Theory]
        [InlineData("Day_Sunday")]
        public void WebFrameworkSwResourcesV1Controller_Load(string key)
        {
            using (var uow = DependencyResolverV1.GetSwResourcesV1UnitOfWork(TestContext))
            {
                var controller = new WebFrameworkSwResourcesV1Controller(uow).SetupForTest();

                var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Key);

                var result = controller.Load(uow.Encryptor.Encrypt(key), settings) as TrnWebApiResult<TrnDto>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Theory]
        [InlineData("Enumerations", "MdmCommandCode_")]
        public void WebFrameworkSwResourcesV1Controller_Search(string resourceSetKey, string resourceKey)
        {
            using (var uow = DependencyResolverV1.GetSwResourcesV1UnitOfWork(TestContext))
            {
                var controller = new WebFrameworkSwResourcesV1Controller(uow).SetupForTest();

                var filters = new TrnSwResourceV1Filters
                {
                    Key = new TrnStringFilter(resourceKey),
                    Language = new TrnEnumArrayFilter<TrnLanguage>(TrnLanguage.EN),
                    ResourceSetKey = new TrnStringArrayFilter(resourceSetKey)
                };

                filters.Key.Mode = TrnFilterMode.StartsWith;

                var settings = new TrnSearchSettingsV1().AddProperties(MdmProperty.Key);

                var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }
    }
}