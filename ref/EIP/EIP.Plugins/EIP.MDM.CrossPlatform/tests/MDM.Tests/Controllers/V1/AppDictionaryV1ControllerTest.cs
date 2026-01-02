using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Tobin.Dictionaries;
using Terranova.WebApi.Tobin;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class AppDictionaryV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void Search()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var controller = new TobinAppDictionaryV1Controller(uow).SetupForTest();

                var result = controller.Search();
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var dictionaries = (List<AppDictionaryV1>)(response.Content as ObjectContent<List<AppDictionaryV1>>).Value;
                AssertTrue(dictionaries.Count() == 3);
                Assert.Single(dictionaries.Where(x => x.Code == MdmConstants.AppDictionaryHesProtocols));
                Assert.Single(dictionaries.Where(x => x.Code == MdmConstants.AppDictionaryMenu));
                Assert.Single(dictionaries.Where(x => x.Code == MdmConstants.AppDictionaryMunicipalities));
            }
        }

        public static IEnumerable<object[]> BuildSearchForMenuTestData()
        {
            yield return new object[] { "it-IT", "Monitor richiesta chiavi" };
            yield return new object[] { "en-ES", "Keys request monitor" };
            yield return new object[] { null, "Keys request monitor" };
        }

        [Theory, MemberData(nameof(BuildSearchForMenuTestData))]
        public void SearchForMenu(string acceptlanguage, string expectedMenuItem)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var controller = new TobinAppDictionaryV1Controller(uow).SetupForTest();
                if (acceptlanguage != null)
                    controller.Request.Headers.AcceptLanguage.Add(new System.Net.Http.Headers.StringWithQualityHeaderValue(acceptlanguage));

                var result = controller.SearchbyCode(MdmConstants.AppDictionaryMenu);
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var dictionaries = (List<AppDictionaryV1>)(response.Content as ObjectContent<List<AppDictionaryV1>>).Value;
                AssertTrue(dictionaries.Count() == 1);
                Assert.Single(dictionaries.Where(x => x.Code == MdmConstants.AppDictionaryMenu));
                Assert.Single(dictionaries.First().Values.Where(y => y == expectedMenuItem));
            }
        }
    }
}
