using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.WorkOrders;
using Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1
{
    [Collection(NonParallelCollection)]
    public class WebTammWorkOrderV1ControllerTest : MdmNonParallelTester
    {
        [Fact(Skip = "For debug use only")]
        public void WebTammWorkOrderController_SearchCommandContents()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                WebTammWorkOrderV1Controller controller = new WebTammWorkOrderV1Controller(uow).SetupForTest();

                M_PROCKEY key = new M_PROCKEY() { IDN = "0025", KPROC = "156509" };

                var filters = new CommandV1Filters();

                var result = controller.Search(key.GetId(uow.Encryptor), filters, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                HttpResponseMessage response = result.ExecuteAsync(CancellationToken.None).Result;

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                IEnumerable<CommandContentV1> contents = result.Content.Data.ConvertTo<List<CommandContentV1>>();
            }
        }


        [Fact]
        public void WebTammWorkOrderController_SearchContentsOfEnelDeviceWorkOrder()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    string idn = SampleORM.SampleIDN;
                    string codmse = SampleORM.SampleCODMSE;
                    string codute = SampleORM.SampleCODUTE;
                    var service = MdmServiceKind.Electric;
                    
                   
                    SampleDto.CreateSampleCompany(idn, uow);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(service, uow, idn, codmse, codute);

                    MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(spm.Meter.Id, uow.Encryptor);

                    var mplg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, "http://fakeurl", SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);
                    var mplgmse = SampleORM.CreateSampleM_PLGMSE(mplg, uow, idn, keyMSE.KSE);

                    ErpWorkOrderV1Controller erpController = new ErpWorkOrderV1Controller(uow).SetupForTest();
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(service, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .SupplyActivationForSecondGenerationDeviceOfElectricService();
                    sampleRequest.ExecutionMode = MdmWorkOrderExecutionMode.WorkForce;

                    var resultCreate = erpController.Enqueue(sampleRequest) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseCreate = resultCreate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WorkOrderV1 createdWorkOrder = resultCreate.Content.Data;

                    List<TammMobileActivityOutcomeV1> tammMobileOutcome = TammMobileOutcome.Outcome(uow.Context.Data.Settings.Dto).SupplyActivationForEnelSecondGenerationDevice(codmse);

                    var finalize = new WorkOrderFinalizeActionContentV1()
                    {
                        FinalizeDate = DateTime.Now,
                        EndDate = DateTime.Now,
                        Outcome = true,
                        Note = "Erp note",
                        WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                    };

                    string rawFinalize = finalize.SerializeAsJson(uow.Context);
                    var finalizeRequest = new WorkOrderActionRequestV1()
                    {
                        Action = MdmWorkOrderActionKind.Finalize,
                        ErpCode = createdWorkOrder.ErpCode,
                        Id = createdWorkOrder.Id,
                        RequestId = "IDFINALIZE",
                        Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                    };

                    var resultUpdate = erpController.Update(finalizeRequest) as TrnWebApiResult<WorkOrderV1>;
                    HttpResponseMessage responseUpdate = resultUpdate.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseCreate.StatusCode);

                    WebTammWorkOrderV1Controller webTammController = new WebTammWorkOrderV1Controller(uow).SetupForTest();

                    var filters = new CommandV1Filters();

                    var result = webTammController.Search(createdWorkOrder.Id, filters, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                    HttpResponseMessage responseSearch = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseSearch.StatusCode);

                    IEnumerable<CommandContentV1> contents = result.Content.Data.ConvertTo<List<CommandContentV1>>();

                    Assert.True(contents.Count() > 1);

                    string commandCode = MdmCommandCode.SupplyActivation;
                    filters = new CommandV1Filters() { Code = new TrnStringFilter(commandCode) };
                    result = webTammController.Search(createdWorkOrder.Id, filters, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                    responseSearch = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseSearch.StatusCode);

                    contents = result.Content.Data.ConvertTo<List<CommandContentV1>>();

                    Assert.True(contents.Count() == 1);

                    var content = contents.First();
                    Assert.True(content.Code == commandCode);
                    Assert.True(!content.Raw.IsNullOrEmpty());

                    commandCode = MdmCommandCode.UpdateDeviceToHes;
                    filters = new CommandV1Filters() { Code = new TrnStringFilter(commandCode) };
                    result = webTammController.Search(createdWorkOrder.Id, filters, new TrnSearchSettingsV1()) as TrnWebApiResult<TrnDtoCollection>;
                    responseSearch = result.ExecuteAsync(CancellationToken.None).Result;

                    Assert.Equal(HttpStatusCode.OK, responseSearch.StatusCode);

                    contents = result.Content.Data.ConvertTo<List<CommandContentV1>>();

                    Assert.True(contents.Count() == 1);

                    content = contents.First();
                    Assert.True(content.Code == commandCode);
                    Assert.True(!content.Raw.IsNullOrEmpty());

                    inTransaction.Cancel = true;
                });
            }
        }

    }
}
