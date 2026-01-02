using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwModuleActivationInfoV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void TestModuleActivation()
        {
            using (var uow = DependencyResolverV1.GetSwModuleActivationInfoV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFOH", "CFGNEG", "XMDL");

                    string idn = SampleORM.SampleIDN;
                    var company = CreateAndEnableCompanyForContextUser(idn, uow);

                    var controller = new WebFrameworkSwModuleActivationInfoV1Controller(uow).SetupForTest();

                    var filters = new SwModuleActivationInfoV1Filters();

                    var settings = new TrnSearchSettingsV1();

                    Func<List<SwModuleActivationInfoV1>> search = () =>
                    {
                        filters.CompanyId = new TrnStringArrayFilter(company.Id);
                        var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                        HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                        return result.Content.Data.ConvertTo<List<SwModuleActivationInfoV1>>();
                    };

                    var items = search();

                    AssertTrue(items.Count == 0);

                    var xmld1It = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Web,
                        CMDL = "CDL1",
                        DMDL = "DMDL1",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        NMDL = "NMDL1"
                    };
                    var xmld1En = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Web,
                        CMDL = "CDL1",
                        DMDL = "DMDL1",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.EN,
                        NMDL = "NMDL1"
                    };

                    xmld1It = XMDLDB.Create(xmld1It, uow);
                    xmld1En = XMDLDB.Create(xmld1En, uow);

                    items = search();

                    AssertTrue(items.Count == 1);
                    AssertTrue(!items.First().IsActive);

                    CFGNEGDB.Create(new CFGNEG { IDN = idn, PARAM = xmld1It.CMDL, VALPARAM = "X" }, uow);

                    items = search();

                    AssertTrue(items.Count == 1);
                    AssertTrue(items.First().IsActive);


                    inTransaction.Cancel = true;
                });
            }
        }
    }
}