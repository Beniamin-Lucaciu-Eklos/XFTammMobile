using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModules;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwModules;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class SwModuleV1ControllerTest : MdmNonParallelTester
    {
        [Fact]
        public void SwModuleV1Controller_SearchLoad()
        {
            using (var uow = DependencyResolverV1.GetSwModuleV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "XMDL");

                    var controller = new WebFrameworkSwModuleV1Controller(uow).SetupForTest();

                    var filters = new SwModuleV1Filters();

                    var settings = new TrnSearchSettingsV1();

                    Func<List<SwModuleV1>> search = () =>
                    {
                        var result = controller.Search(filters, settings) as TrnWebApiResult<TrnDtoCollection>;

                        HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                        return result.Content.Data.ConvertTo<List<SwModuleV1>>();
                    };

                    Action<XMDL, SwModuleV1> validate = (xmdl, dto) =>
                    {
                        AssertTrue(xmdl.APPN == dto.Application.Value);
                        AssertTrue(xmdl.CMDL == dto.InternalCode);
                        AssertTrue(xmdl.DMDL == dto.Description);
                        AssertTrue(xmdl.NMDL == dto.Code);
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

                    var xmld2It = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Web,
                        CMDL = "CDL2",
                        DMDL = "DMDL2",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        NMDL = "NMDL2"
                    };
                    var xmld2En = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Web,
                        CMDL = "CDL2",
                        DMDL = "DMDL2",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.EN,
                        NMDL = "NMDL2"
                    };

                    var xmld3It = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Mobile,
                        CMDL = "CDL3",
                        DMDL = "DMDL3",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.IT,
                        NMDL = "NMDL3"
                    };
                    var xmld3En = new XMDL
                    {
                        APPN = CrossPlatform.Core.Abstractions.TrnApplicationKind.Mobile,
                        CMDL = "CDL3",
                        DMDL = "DMDL3",
                        LNG = CrossPlatform.Core.Abstractions.TrnLanguage.EN,
                        NMDL = "NMDL3"
                    };

                    xmld1It = XMDLDB.Create(xmld1It, uow);
                    xmld1En = XMDLDB.Create(xmld1En, uow);
                    xmld2It = XMDLDB.Create(xmld2It, uow);
                    xmld2En = XMDLDB.Create(xmld2En, uow);
                    xmld3It = XMDLDB.Create(xmld3It, uow);
                    xmld3En = XMDLDB.Create(xmld3En, uow);

                    filters.Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web, TrnApplicationKind.Mobile);

                    items = search();

                    AssertTrue(items.Count == 3);

                    filters.Application = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile);

                    items = search();

                    AssertTrue(items.Count == 1);

                    filters.Application = null;
                    filters.Code = new TrnStringArrayFilter(xmld3It.NMDL);
                    filters.Description = new TrnStringFilter(xmld3It.DMDL);

                    items = search();

                    AssertTrue(items.Count == 1);

                    validate(xmld3It, items.First());

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}