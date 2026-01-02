using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CMD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static System.FormattableString;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        public class TestConstant
        {
            public const string PrefixCodute = "CODUTETEST";
            public const string EnelGemisPrefix = "XXXXXXK";
        }

        public class SupplyPointMeterV1WithCommand
        {
            public Guid ReplyId { get; set; }
            public string SupplyPointCode { get; set; }
            public string SerialNumber { get; set; }
            public bool IsValidResponse { get; set; }
            public bool IsValidPublish { get; set; }
            public DateTime? Timestamp { get; set; }
        }

        private void BuildDefaultCommandSettings(IMdmUnitOfWork uow, string companyId)
        {
            uow.Framework.CreateDefaultCommandSettings(companyId, new Abstractions.V1.SwSettings.DefaultWorkOrderCommandSettingsV1()
            {
                AlternativeSupplyPointCode = null,
                BidirectionalSupply = false,
                BidirectionalSupplyTariffCode = "BIDIR",
                BillingPeriodicity = 15,
                BillingStartDate = DateTime.Today,
                CalendarCode = "it_cal",
                CompanyCode = "ccode",
                CustomNumberOfTokenValidityDays1 = null,
                CustomNumberOfTokenValidityDays2 = null,
                CustomTariff1 = null,
                CustomTariff2 = null,
                CustomTariff3 = null,
                CustomTariff4 = null,
                DeviceDisplayCode = "DCODE",
                DeviceDisplayCustomCode1 = null,
                DeviceDisplayCustomCode2 = null,
                DeviceDisplayCustomCode3 = null,
                DeviceDisplayCustomCode4 = null,
                DeviceDisplayCustomerCode = null,
                DeviceDisplayCustomMessage1 = null,
                DeviceDisplayCustomMessage2 = null,
                DeviceDisplayCustomMessage3 = null,
                DeviceDisplayCustomMessage4 = null,
                DeviceDisplayCustomMessage5 = null,
                DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization,
                DeviceDisplaySupplyContractStartDate = DateTime.Today,
                DeviceDisplayTraderDescription = null,
                DeviceDisplayTraderPhoneNumber = null,
                DisconnectableSupply = false,
                EnabledCategoriesForCompanyCode = null,
                GeographicalAreaCode = null,
                LoadProfileSamplingFrequency = 15,
                MonoPhaseDeviceAvailablePower = 3000,
                MonoPhaseDeviceEngagedPower = 3000,
                NetworkConnectionKind = null,
                PegiCode = "1",
                PrimaryElementRatioTransformer = 125,
                ReadingDay = 1,
                ReadingMonth = 1,
                ReadingRecurrence = 31,
                ReductionFactor = 100,
                SecondaryElementRatioTransformer = 100,
                SemiDirectDeviceAvailablePower = 3000,
                SemiDirectDeviceEngagedPower = 3000,
                SupplyEndDate = DateTime.Today,
                SupplyStartDate = DateTime.Today,
                TariffConfigurations = null,
                ThreePhaseDeviceAvailablePower = 3000,
                ThreePhaseDeviceEngagedPower = 3000,
                Tsen = 255,
                UnidirectionalSupplyTariffCode = "UNID",
            });
        }


        [Fact]
        public void SerializeJson_Test()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var aaa = new WorkOrderUpdateStatusActionContentV1()
                {
                    Status = MdmWorkOrderRequestedStatus.Cancel,
                    DeliveredDate = DateTime.Now.AddHours(-2),
                    Note = "Asking for Cancellation"
                }.SerializeAsJson(uow.Context);
                //{
                //    DateTimeFormat = new System.Runtime.Serialization.DateTimeFormat("yyyy-MM-ddTHH:mm:ss")
                //});

                WorkOrderUpdateStatusActionContentV1 updateStatus = new WorkOrderUpdateStatusActionContentV1()
                {
                    Status = MdmWorkOrderRequestedStatus.Cancel,
                    DeliveredDate = DateTime.Now.AddHours(-2),
                    Note = "Asking for Cancellation"
                };

                string json = updateStatus.SerializeAsJson(uow.Context);
            }
        }

        public static IEnumerable<object[]> GetEnelTwoBeat_TerranovaWorkForce_Remote_DeviceReprogramming_monoCommand_Data()
        {
            yield return new object[] { "0010", "0010", true, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", false, true, true, true, CancellationToken.None }; //RS false
            yield return new object[] { "0010", "0010", true, false, true, true, CancellationToken.None }; //AR false
            yield return new object[] { "0010", "0010", true, true, false, true, CancellationToken.None }; //OR false
            yield return new object[] { "0010", "0010", true, true, true, false, CancellationToken.None }; //OS false
        }
        /* Note:
            1) The Due Date of Work Order created in the Test must be in the future
            2) Minimum data needed to perform the test:
                -) Data Source=172.31.60.68;Initial Catalog=TMdmDevelop_Tests
                -) Plugin Constants 172.31.60.68 DevelopTest, existing SINFO and 2BEAT M_PLG with IDN 0010 */
        [Theory, MemberData(nameof(GetEnelTwoBeat_TerranovaWorkForce_Remote_DeviceReprogramming_monoCommand_Data))]
        public async Task WorkOrderService_Electric_EnelTwoBeat_TerranovaWorkForce_Remote_DeviceReprogramming_monoCommand_TestAsync(string companyInternalId, string externalCompanyCode, bool okRS, bool okAR, bool okOR, bool okOS, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE");

                    MdmServiceKind service = MdmServiceKind.Electric;
                    SupplyPointV1DbRepository repoSupply = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    CreateElectricSupplyPointInstalled(service, 1, repoSupply, MdmHesPluginKind.EnelTwoBeat, uow);

                    var spid = SearchCreated(service, repoSupply).First();
                    string supplyPointCode = spid.Code;
                    string meterSerialNumber = spid.Meter.SerialNumber;

                    string erpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.Remote;

                    IWorkOrderV1Service woService = null;
                    WorkOrderV1 woCreated = null;
                    WorkOrderV1 woLoaded = null;
                    CommandV1Constraints cmdConstraints = null;
                    CommandEnqueuingResponseV1 response = null;

                    List<InternalCommandV1> iCmdItems = null;
                    InternalCommandHesV1 iCmdHes = null;

                    int iteration = 100;
                    Guid hesTicket = Guid.NewGuid();

                    // Get IWorkOrderV1Service
                    #region code for get IWorkOrderV1Service

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoMasssiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
                    var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
                    var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    woService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMasssiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                    { UnitOfWork = uow };

                    #endregion

                    //### 1) Create + WorkFlowManager
                    // Create DeviceReprogrammingElectric
                    #region code for create DeviceReprogrammingElectric

                    bool validateWorkOrder = false;

                    string requestId = Guid.NewGuid().ToString();

                    string jsonRawContent = null;

                    string workOrderCode = MdmWorkOrderCode.DeviceReprogramming;

                    var rip = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_Generic(uow.Context);
                    jsonRawContent = rip.SerializeAsJson(uow.Context);

                    WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, erpCode, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

                    var resultEnqueue = woService.EnqueueForExternalApi(woReq, validateWorkOrder) as TrnDataOutcome<WorkOrderV1>;

                    woCreated = resultEnqueue.Data;

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    bool processCreated = woLoaded != null && woLoaded.RequestId == requestId;
                    if (!processCreated)
                        AssertTrue(false, "DeviceReprogrammingElectric process not created");

                    cmdConstraints = new CommandV1Constraints()
                    {
                        WorkOrderId = woLoaded.Id,
                        WorkOrderRequestId = woLoaded.RequestId,
                    };
                    #endregion

                    // WorkFlow Manager --> do nothing
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                        .ConfigureAwait(false);
                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool afterRR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.New, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 0;
                    if (!afterRR)
                        AssertTrue(false, "WorkFlowManager failed after RR");
                    //### END 1)

                    //### 2) Validate + WorkFlowManager
                    // Validate
                    await woService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool afterRV = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1;
                    if (!afterRV)
                        AssertTrue(false, "WorkFlowManager failed after RV");

                    // WorkFlow Manager, creates the commands in table M_PROCD
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                        .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool beforeRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.New;
                    if (!beforeRS)
                        AssertTrue(false, "WorkFlowManager failed before RS");
                    //### END 2)

                    //### 3) Send Request + WorkFlowManager
                    bool phase3 = true;
                    if (phase3)
                    {
                        // Send Request                       
                        List<InternalCommandHesV1> commandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        List<InternalCommandHesV1> incorrectCommandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        bool validateEnqueueForHes = commandItems != null && commandItems.Count == 1 && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                        if (!validateEnqueueForHes)
                            AssertTrue(false, "search command of EnqueueForHes");

                        iCmdHes = commandItems.Where(x => x.WorkOrder.Id == woLoaded.Id).First();
                        if (iCmdHes.HesTicket.HasValue)
                            hesTicket = iCmdHes.HesTicket.Value;
                        response = EnelTwoBeatCreateRSCommandResponseV1(iCmdHes, companyInternalId, hesTicket, uow);
                        response.Status = !okRS ? MdmCommandRequestedStatus.Failed : response.Status;
                        response.FailureInfo = !okRS ? new CommandFailureInfoV1() : null;
                        woService.UpdateCommandByResponse(iCmdHes, response);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okRS)
                        {
                            bool afterOkRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending;
                            if (!afterOkRS)
                                AssertTrue(false, "WorkFlowManager failed after completed RS");
                        }
                        else
                        {
                            bool afterFailRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailRS)
                                AssertTrue(false, "WorkFlowManager failed after failed RS");
                        }
                    }
                    //### END 3)

                    //### 4) Answer Request + WorkFlowManager
                    bool phase4 = true && okRS;
                    if (phase4)
                    {
                        ////Answer Request
                        iCmdHes = repoCommands.LoadForInternalCommandHes(iCmdItems.First().Id);
                        iCmdHes.RequestAnswerDate = DateTime.Now;
                        iCmdHes.RequestAnswerContent = new CommandAnswerContentV1(); // Note(!!!): for test it is sufficient that it is different from null
                        iCmdHes.Status = !okAR ? MdmCommandStatus.Failed : iCmdHes.Status;
                        iCmdHes.FailureInfo = !okAR ? new CommandFailureInfoV1() : null;

                        repoCommands.Update(iCmdHes);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okAR)
                        {
                            bool afterOkAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending;
                            if (!afterOkAR)
                                AssertTrue(false, "WorkFlowManager failed after completed AR");
                        }
                        else
                        {
                            bool afterFailAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailAR)
                                AssertTrue(false, "WorkFlowManager failed after failed AR");
                        }
                    }
                    //### END 4)

                    //### 5) Outcome Received + PhaseUpdater
                    bool phase5 = phase4 && okAR;
                    if (phase5)
                    {
                        //Outcome Received
                        string cmdCode = "RIP";
                        string result = !okOR ? "FAILED" : "OK";
                        var xmlEnelTwoBeatPublishCmo = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCmoList xmlns:ns2=\"http://twobeat.enel.com/publishcmo/types/1.0\" ns2:responseListIdentifier=\"{hesTicket.ToString()}\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-05T15:45:15.456+02:00\"><ns2:publishCmo ns2:replyId=\"100a-asdf-1234-adsf-0100\" ns2:itemId=\"1\" ns2:result=\"{result}\" ns2:timestamp=\"2019-08-05T15:44:30.000+02:00\" ns2:workOrderTypeCode=\"{cmdCode}\" ns2:supplyPointId=\"{supplyPointCode}\" ns2:status=\"EXE\" ns2:normalStatusWord=\"1000010011001001\" ns2:extendedStatusWord=\"0100000000000000\" ns2:executionDate=\"2019-08-05T15:44:30.000+02:00\" ns2:executionStatus=\"O\" ns2:meterSerialNumber=\"{meterSerialNumber}\" ns2:partialProgramming=\"false\"><ns2:billingData ns2:billingDate=\"2019-08-05T15:38:37.000+02:00\"><ns2:importedActive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedReactive/><ns2:importedReactiveCapacitive/><ns2:importedReactiveInductive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedMaxPower ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\"/></ns2:billingData></ns2:publishCmo></ns2:publishCmoList>";

                        InternalCommandV1 cmdOR = repoEnelTwoBeatXml.ParsePublishCmoForInternalCommands(xmlEnelTwoBeatPublishCmo).First();
                        iCmdHes = repoCommands.LoadForInternalCommandHes(iCmdItems.First().Id);
                        iCmdHes.OutcomeContent = cmdOR.OutcomeContent;
                        iCmdHes.Status = MdmCommandStatus.Received;
                        repoCommands.Update(iCmdHes);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        bool beforeOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Received;
                        if (!beforeOR)
                            AssertTrue(false, "WorkFlowManager failed before OR");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okOR)
                        {
                            bool afterOkOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Completed;
                            if (!afterOkOR)
                                AssertTrue(false, "WorkFlowManager failed after completed OR");
                        }
                        else
                        {
                            bool afterFailOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailOR)
                                AssertTrue(false, "WorkFlowManager failed after failed OR");
                        }
                    }
                    //### END 5)

                    //### 6) Outcome Sent + WorkFlowManager
                    bool phase6 = phase5 && okOR;
                    if (phase6)
                    {
                        //Outcome Sent
                        InternalWorkOrderV1 iwo = repoWorkOrders.Load(woLoaded.Id);
                        iwo.CommunicationStatus = !okOS ? MdmWorkOrderMacroPhaseStatus.Failed : MdmWorkOrderMacroPhaseStatus.Completed;
                        repoWorkOrders.Update(iwo);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);

                        if (okOS)
                        {
                            bool afterOkOS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed);
                            if (!afterOkOS)
                                AssertTrue(false, "WorkFlowManager failed after completed OS");
                        }
                        else
                        {
                            bool afterFailOS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed);
                            if (!afterFailOS)
                                AssertTrue(false, "WorkFlowManager failed after falied OS");
                        }
                    }
                    //### END 6)

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetEnelTwoBeat_TerranovaWorkForce_Remote_DataReading_monoCommand_Data()
        {
            yield return new object[] { "0010", "0010", true, true, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", false, true, true, true, true, CancellationToken.None };  //RS false and Reading Ok
            yield return new object[] { "0010", "0010", false, true, true, true, false, CancellationToken.None }; //RS false and Reading No
            yield return new object[] { "0010", "0010", true, false, true, true, true, CancellationToken.None }; //AR false and Reading Ok
            yield return new object[] { "0010", "0010", true, false, true, true, false, CancellationToken.None }; //AR false and Reading No
            yield return new object[] { "0010", "0010", true, true, false, true, true, CancellationToken.None }; //OR false and Reading Ok
            yield return new object[] { "0010", "0010", true, true, false, true, false, CancellationToken.None }; //OR false and Reading No
            yield return new object[] { "0010", "0010", true, true, true, false, true, CancellationToken.None }; //OS false and Reading Ok
            yield return new object[] { "0010", "0010", true, true, true, false, false, CancellationToken.None }; //OS false and Reading No
        }

        /* Note:
            1) The Due Date of Work Order created in the Test must be in the future
            2) Minimum data needed to perform the test:
                -) Data Source=172.31.60.68;Initial Catalog=TMdmDevelop_Tests
                -) Plugin Constants 172.31.60.68 DevelopTest, existing SINFO and 2BEAT M_PLG with IDN 0010 */
        [Theory, MemberData(nameof(GetEnelTwoBeat_TerranovaWorkForce_Remote_DataReading_monoCommand_Data))]
        public async Task WorkOrderService_Electric_EnelTwoBeat_TerranovaWorkForce_Remote_DataReading_monoCommand_TestAsync(string companyInternalId, string externalCompanyCode, bool okRS, bool okAR, bool okOR, bool okOS, bool withReading, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE");

                    MdmServiceKind service = MdmServiceKind.Electric;
                    SupplyPointV1DbRepository repoSupply = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    CreateElectricSupplyPointInstalled(service, 1, repoSupply, MdmHesPluginKind.EnelTwoBeat, uow);

                    var spid = SearchCreated(service, repoSupply).First();
                    string supplyPointCode = spid.Code;
                    string meterSerialNumber = spid.Meter.SerialNumber;

                    string erpCode = MdmErpCode.TerranovaReadings;
                    MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.Remote;
                    string workOrderCode = MdmWorkOrderCode.DataReading;

                    IWorkOrderV1Service woService = null;
                    WorkOrderV1 woCreated = null;
                    WorkOrderV1 woLoaded = null;
                    CommandV1Constraints cmdConstraints = null;
                    CommandEnqueuingResponseV1 response = null;

                    InternalWorkOrderV1 iwo = null;
                    List<InternalCommandV1> iCmdItems = null;
                    InternalCommandHesV1 iCmdHes = null;

                    int iteration = 100;
                    Guid hesTicket = Guid.NewGuid();
                    string requestId = Guid.NewGuid().ToString();

                    var spidRRO = new SupplyPointMeterV1WithCommand()
                    {
                        ReplyId = hesTicket,
                        SupplyPointCode = supplyPointCode,
                        SerialNumber = meterSerialNumber,
                        IsValidResponse = !okAR ? false : true,
                        IsValidPublish = !okOR ? false : true,
                    };
                    List<SupplyPointMeterV1WithCommand> spidRROItems = new List<SupplyPointMeterV1WithCommand>();
                    spidRROItems.Add(spidRRO);

                    // Get IWorkOrderV1Service
                    #region code for get IWorkOrderV1Service

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoMasssiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
                    var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
                    var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    woService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMasssiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                    { UnitOfWork = uow };

                    #endregion

                    //### 1) Create + WorkFlowManager
                    // Create DataReadingElectric
                    #region code for create DeviceReprogrammingElectric

                    bool validateWorkOrder = false;

                    string jsonRawContent = null;

                    var rip = SampleEnelTwoBeat.BuildWorkOrder_DataReading(MdmDataReadingCode.Totalizers, new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1), null);
                    jsonRawContent = rip.SerializeAsJson(uow.Context);

                    WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, erpCode, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

                    var resultEnqueue = woService.EnqueueForExternalApi(woReq, validateWorkOrder) as TrnDataOutcome<WorkOrderV1>;

                    woCreated = resultEnqueue.Data;

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    bool processCreated = woLoaded != null && woLoaded.RequestId == requestId;
                    if (!processCreated)
                        AssertTrue(false, "DeviceReprogrammingElectric process not created");

                    cmdConstraints = new CommandV1Constraints()
                    {
                        WorkOrderId = woLoaded.Id,
                        WorkOrderRequestId = woLoaded.RequestId,
                    };
                    #endregion

                    // WorkFlow Manager --> do nothing
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                       .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool afterRR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.New, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 0;
                    if (!afterRR)
                        AssertTrue(false, "WorkFlowManager failed after RR");
                    //### END 1)

                    //### 2) Validate + WorkFlowManager
                    // Validate
                    await woService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                       .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool afterRV = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1;
                    if (!afterRV)
                        AssertTrue(false, "WorkFlowManager failed after RV");

                    // WorkFlow Manager, creates the commands in table M_PROCD
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                       .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    bool beforeRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.New;
                    if (!beforeRS)
                        AssertTrue(false, "WorkFlowManager failed before RS");
                    //### END 2)

                    //### 3) Send Request + UnlockWorkOrdersToBeNotified
                    bool phase3 = true;
                    if (phase3)
                    {
                        // Send Request
                        List<InternalCommandHesV1> commandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        List<InternalCommandHesV1> incorrectCommandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        bool validateEnqueueForHes = commandItems != null && commandItems.Count == 1 && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                        if (!validateEnqueueForHes)
                            AssertTrue(false, "search command of EnqueueForHes");

                        iCmdHes = commandItems.Where(x => x.WorkOrder.Id == woLoaded.Id).First();
                        response = EnelTwoBeatCreateRSCommandResponseV1(iCmdHes, companyInternalId, hesTicket, uow);
                        response.Status = !okRS ? MdmCommandRequestedStatus.Failed : response.Status;
                        response.FailureInfo = !okRS ? new CommandFailureInfoV1() : null;
                        woService.UpdateCommandByResponse(iCmdHes, response);

                        await woService.WorkFlowManagerAsync(iteration, 100, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okRS)
                        {
                            bool afterOkRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending;
                            if (!afterOkRS)
                                AssertTrue(false, "WorkFlowManager failed after completed RS");
                        }
                        else
                        {
                            bool afterFailRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailRS)
                                AssertTrue(false, "WorkFlowManager failed after failed RS");
                        }
                    }
                    //### END 3)

                    //### 4) Answer Request + UnlockWorkOrdersToBeNotified
                    bool phase4 = true && okRS;
                    if (phase4)
                    {
                        ////Answer Request
                        var xmlEnelTwoBeatRroResponseList = CreateXMLRroResponseList(spidRROItems);
                        InternalCommandV1 cmdAR = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName, xmlEnelTwoBeatRroResponseList).First();
                        iCmdHes = repoCommands.LoadForInternalCommandHes(iCmdItems.First().Id);
                        iCmdHes.RequestAnswerDate = cmdAR.RequestAnswerDate;
                        iCmdHes.RequestAnswerContent = cmdAR.RequestAnswerContent;
                        iCmdHes.Status = cmdAR.Status;
                        repoCommands.Update(iCmdHes);

                        await woService.WorkFlowManagerAsync(iteration, 100, cancellationToken)
                            .ConfigureAwait(false);


                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okAR)
                        {
                            bool afterOkAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending;
                            if (!afterOkAR)
                                AssertTrue(false, "WorkFlowManager failed after completed AR");
                        }
                        else
                        {
                            bool afterFailAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailAR)
                                AssertTrue(false, "WorkFlowManager failed after failed AR");
                        }
                    }
                    //### END 4)

                    //### 5) Outcome Received + WorkFlowManager + UnlockWorkOrdersToBeNotified
                    bool phase5 = phase4 && okAR;
                    if (phase5)
                    {
                        //Outcome Received
                        var xmlEnelTwoBeatPublishRroList = CreateXMLPublishRroList(spidRROItems);
                        InternalCommandV1 cmdOR = repoEnelTwoBeatXml.ParsePublishRroForInternalCommands(xmlEnelTwoBeatPublishRroList).First();
                        iCmdHes = repoCommands.LoadForInternalCommandHes(iCmdItems.First().Id);
                        iCmdHes.OutcomeContent = cmdOR.OutcomeContent;
                        iCmdHes.Status = MdmCommandStatus.Received;
                        repoCommands.Update(iCmdHes);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        bool beforeOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Received;
                        if (!beforeOR)
                            AssertTrue(false, "WorkFlowManager failed before OR");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 100, cancellationToken)
                           .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        if (okOR)
                        {
                            bool afterOkOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Completed;
                            if (!afterOkOR)
                                AssertTrue(false, "WorkFlowManager failed after completed OR");
                        }
                        else
                        {
                            bool afterFailOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.New) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailOR)
                                AssertTrue(false, "WorkFlowManager failed after failed OR");
                        }
                    }
                    //### END 5)

                    bool phaseExeOk = okRS && okAR && okOR;
                    MdmWorkOrderMacroPhaseStatus woExeStatus = !phaseExeOk ? MdmWorkOrderMacroPhaseStatus.Failed : MdmWorkOrderMacroPhaseStatus.Completed;

                    //### 6) Process Expired + WorkFlowManager
                    // Process eExpired
                    iwo = repoWorkOrders.Load(woLoaded.Id);
                    iwo.DueDate = DateTime.Now.AddDays(-1);
                    repoWorkOrders.Update(iwo);

                    // WorkFlow Manager
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                       .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    if (phaseExeOk)
                    {
                        bool afterOkExpired = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, woExeStatus, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.New);
                        if (!afterOkExpired)
                            AssertTrue(false, "WorkFlowManager failed after completed Process Expired");
                    }
                    else
                    {
                        bool afterFailExpired = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, woExeStatus, MdmWorkOrderMacroPhaseStatus.New);
                        if (!afterFailExpired)
                            AssertTrue(false, "WorkFlowManager failed after failed Process Expired");
                    }
                    //### END 6)


                    //### 7) Outcome Sent + WorkFlowManager
                    //Outcome Sent
                    iwo = repoWorkOrders.Load(woLoaded.Id);
                    iwo.Status = !withReading ? MdmWorkOrderStatus.Failed : MdmWorkOrderStatus.Completed;
                    iwo.CommunicationStatus = !okOS ? MdmWorkOrderMacroPhaseStatus.Failed : MdmWorkOrderMacroPhaseStatus.Completed;
                    repoWorkOrders.Update(iwo);

                    // WorkFlow Manager
                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                       .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    if (okOS && withReading)
                    {
                        bool afterOkOS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, woExeStatus, MdmWorkOrderMacroPhaseStatus.Completed);
                        if (!afterOkOS)
                            AssertTrue(false, "WorkFlowManager falied after completed OS");
                    }
                    else if (!okOS && withReading)
                    {
                        bool afterFailOSWithReading = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, woExeStatus, MdmWorkOrderMacroPhaseStatus.Failed);
                        if (!afterFailOSWithReading)
                            AssertTrue(false, "WorkFlowManager falied after falied OS");
                    }
                    else if (!okOS && !withReading)
                    {
                        bool afterFailOSWithReading = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, woExeStatus, MdmWorkOrderMacroPhaseStatus.Failed);
                        if (!afterFailOSWithReading)
                            AssertTrue(false, "WorkFlowManager falied after falied OS");
                    }
                    else
                    {
                        bool afterFailOSNoReading = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, woExeStatus, MdmWorkOrderMacroPhaseStatus.Completed);
                        if (!afterFailOSNoReading)
                            AssertTrue(false, "WorkFlowManager falied after falied OS");
                    }
                    //### END 7)

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetEnelTwoBeat_TerranovaWorkForce_WorkForce_DeviceReprogramming_monoCommandData()
        {
            yield return new object[] { "0010", "0010", true, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", false, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", true, false, true, true, CancellationToken.None };//RS false
            yield return new object[] { "0010", "0010", true, true, false, true, CancellationToken.None }; //AR false
            yield return new object[] { "0010", "0010", true, true, true, false, CancellationToken.None }; //OR false
        }
        /* Note:
            1) The Due Date of Work Order created in the Test must be in the future
            2) Minimum data needed to perform the test:
                -) Data Source=172.31.60.68;Initial Catalog=TMdmDevelop_Tests
                -) Plugin Constants 172.31.60.68 DevelopTest, existing SINFO and 2BEAT M_PLG with IDN 0010 */
        [Theory, MemberData(nameof(GetEnelTwoBeat_TerranovaWorkForce_WorkForce_DeviceReprogramming_monoCommandData))]
        public async Task WorkOrderService_Electric_EnelTwoBeat_TerranovaWorkForce_WorkForce_DeviceReprogramming_monoCommandAsync(string companyInternalId, string externalCompanyCode, bool okFinalize, bool okRS, bool okAR, bool okOR, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE");

                    MdmServiceKind service = MdmServiceKind.Electric;
                    SupplyPointV1DbRepository repoSupply = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    CreateElectricSupplyPointInstalled(service, 1, repoSupply, MdmHesPluginKind.EnelTwoBeat, uow);

                    var spid = SearchCreated(service, repoSupply).First();
                    string supplyPointCode = spid.Code;
                    string meterSerialNumber = spid.Meter.SerialNumber;

                    string erpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.WorkForce;

                    IWorkOrderV1Service woService = null;
                    WorkOrderV1 woCreated = null;
                    WorkOrderV1 woLoaded = null;
                    CommandV1Constraints cmdConstraints = null;
                    CommandEnqueuingResponseV1 response = null;

                    List<InternalCommandV1> iCmdItems = null;
                    InternalCommandV1 devRepro = null;
                    InternalCommandV1 updateHes = null;
                    string devReproCode = MdmCommandCode.DeviceReprogramming;
                    string updateHesCode = MdmCommandCode.UpdateDeviceToHes;

                    InternalCommandHesV1 iCmdHes = null;
                    List<InternalCommandHesV1> commandItems = null;
                    List<InternalCommandHesV1> incorrectCommandItems = null;

                    int maxItemsPerIteration = 100;
                    Guid hesTicket = Guid.NewGuid();

                    // Get IWorkOrderV1Service
                    #region code for get IWorkOrderV1Service

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoMasssiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
                    var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
                    var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    woService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMasssiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                    { UnitOfWork = uow };

                    #endregion

                    //### 1) Create + PhaseUpdater
                    // Create DeviceReprogrammingElectric
                    #region code for create DeviceReprogrammingElectric

                    bool validateWorkOrder = false;

                    string requestId = Guid.NewGuid().ToString();

                    string jsonRawContent = null;

                    string workOrderCode = MdmWorkOrderCode.DeviceReprogramming;

                    var rip = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_Generic(uow.Context);
                    jsonRawContent = rip.SerializeAsJson(uow.Context);

                    WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, erpCode, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

                    var resultEnqueue = woService.EnqueueForExternalApi(woReq, validateWorkOrder) as TrnDataOutcome<WorkOrderV1>;

                    woCreated = resultEnqueue.Data;

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    bool processCreated = woLoaded != null && woLoaded.RequestId == requestId;
                    if (!processCreated)
                        AssertTrue(false, "DeviceReprogrammingElectric process not created");

                    cmdConstraints = new CommandV1Constraints()
                    {
                        WorkOrderId = woLoaded.Id,
                        WorkOrderRequestId = woLoaded.RequestId,
                    };
                    #endregion

                    // WorkFlow Manager, PhaseUpdater creates the commands in table M_PROCD
                    await woService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    commandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                    incorrectCommandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                    bool validateEnqueueForHes = (commandItems == null || commandItems.Count == 0) && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                    if (!validateEnqueueForHes)
                        AssertTrue(false, "search command of EnqueueForHes");

                    await woService.WorkFlowManagerAsync(maxItemsPerIteration, 1, cancellationToken)
                        .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    commandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                    bool beforeFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending && (commandItems == null || commandItems.Count == 0);
                    if (!beforeFinalize)
                        AssertTrue(false, "WorkFlow Manager falied before Finalize");
                    //### END 1)

                    //### 2) Finalize + PhaseUpdater                  
                    bool phase2 = true;
                    if (phase2)
                    {
                        //Finalize
                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        woLoaded = UpdateWorkOrderDeviceReprogrammingElectric(woService, woLoaded, okFinalize);
                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        bool workedWellFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Received;
                        if (!workedWellFinalize)
                            AssertTrue(false, "Finalize did not work well");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(maxItemsPerIteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        devRepro = iCmdItems.Where(x => x.Code == devReproCode).FirstOrDefault();
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).FirstOrDefault();

                        if (okFinalize)
                        {
                            bool afterOkFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.New;
                            if (!afterOkFinalize)
                                AssertTrue(false, "WorkFlow Manager falied after completed Finalize");
                        }
                        else
                        {
                            bool afterFailFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailFinalize)
                                AssertTrue(false, "WorkFlow Manager falied after failed Finalize");
                        }
                    }
                    //### END 2)

                    //### 3) Send Request + PhaseUpdater
                    bool phase3 = true && okFinalize;
                    if (phase3)
                    {
                        // Send Request
                        commandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        incorrectCommandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        validateEnqueueForHes = commandItems != null && commandItems.Count == 1 && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                        if (!validateEnqueueForHes)
                            AssertTrue(false, "search command of EnqueueForHes");

                        iCmdHes = commandItems.Where(x => x.WorkOrder.Id == woLoaded.Id).First();
                        response = EnelTwoBeatCreateRSCommandResponseV1(iCmdHes, companyInternalId, hesTicket, uow);
                        response.Status = !okRS ? MdmCommandRequestedStatus.Failed : response.Status;
                        response.FailureInfo = !okRS ? new CommandFailureInfoV1() : null;
                        woService.UpdateCommandByResponse(iCmdHes, response);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(maxItemsPerIteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        devRepro = iCmdItems.Where(x => x.Code == devReproCode).First();
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();

                        if (okRS)
                        {
                            bool afterOkRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Pending;
                            if (!afterOkRS)
                                AssertTrue(false, "WorkFlow Manager falied after completed RS");
                        }
                        else
                        {
                            bool afterFailRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailRS)
                                AssertTrue(false, "WorkFlow Manager falied after failed RS");
                        }
                    }
                    //### END 3)

                    //### 4) Answer Request + PhaseUpdater
                    bool phase4 = phase3 && okRS;
                    if (phase4)
                    {
                        ////Answer Request
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();
                        updateHes.RequestAnswerDate = DateTime.Now;
                        updateHes.RequestAnswerContent = new CommandAnswerContentV1(); // Note(!!!): for test it is sufficient that it is different from null
                        updateHes.Status = !okAR ? MdmCommandStatus.Failed : iCmdHes.Status;
                        updateHes.FailureInfo = !okAR ? new CommandFailureInfoV1() : null;
                        repoCommands.Update(updateHes);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(maxItemsPerIteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        devRepro = iCmdItems.Where(x => x.Code == devReproCode).First();
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();

                        if (okAR)
                        {
                            bool afterOkAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Pending;
                            if (!afterOkAR)
                                AssertTrue(false, "WorkFlow Manager falied after completed AR");
                        }
                        else
                        {
                            bool afterFailAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailAR)
                                AssertTrue(false, "WorkFlow Manager falied after failed AR");
                        }
                    }
                    //### END 4)

                    //### 5) Outcome Received + PhaseUpdater
                    bool phase5 = phase4 && okAR;
                    if (phase5)
                    {
                        //Outcome Received
                        string result = !okOR ? "FAILED" : "OK";
                        var xmlEnelTwoBeatEnterMeterResponse = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"{hesTicket.ToString()}\" ns2:result=\"{result}\"/>";

                        InternalCommandV1 cmdOR = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlEnelTwoBeatEnterMeterResponse).First();
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();
                        updateHes.ExecutionDate = cmdOR.ExecutionDate;
                        updateHes.OutcomeContent = cmdOR.OutcomeContent;
                        updateHes.Status = MdmCommandStatus.Received;
                        repoCommands.Update(updateHes);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        devRepro = iCmdItems.Where(x => x.Code == devReproCode).First();
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();

                        bool beforeOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Received;
                        if (!beforeOR)
                            AssertTrue(false, "WorkFlow Manager falied before OR");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(maxItemsPerIteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        devRepro = iCmdItems.Where(x => x.Code == devReproCode).First();
                        updateHes = iCmdItems.Where(x => x.Code == updateHesCode).First();

                        if (okOR)
                        {
                            bool afterOkOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Completed;
                            if (!afterOkOR)
                                AssertTrue(false, "WorkFlow Manager falied after completed OR");
                        }
                        else
                        {
                            bool afterFailOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && devRepro.Status == MdmCommandStatus.Completed && updateHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailOR)
                                AssertTrue(false, "WorkFlow Manager falied after failed OR");
                        }
                    }
                    //### END 5)

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetEnelTwoBeat_TerranovaWorkForce_WorkForce_Install_monoCommandData()
        {
            yield return new object[] { "0010", "0010", true, true, true, true, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", false, true, true, true, true, true, true, CancellationToken.None };
            yield return new object[] { "0010", "0010", true, false, true, true, true, true, true, CancellationToken.None };//RS Install false
            yield return new object[] { "0010", "0010", true, true, false, true, true, true, true, CancellationToken.None }; //AR Install false
            yield return new object[] { "0010", "0010", true, true, true, false, true, true, true, CancellationToken.None }; //OR Install false
            yield return new object[] { "0010", "0010", true, true, true, true, false, true, true, CancellationToken.None }; //RS MeasurementReprogramming false
            yield return new object[] { "0010", "0010", true, true, true, true, true, false, true, CancellationToken.None }; //AR MeasurementReprogramming false
            yield return new object[] { "0010", "0010", true, true, true, true, true, true, false, CancellationToken.None }; //OR MeasurementReprogramming false
        }

        /* Note:
            1) The Due Date of Work Order created in the Test must be in the future
            2) Minimum data needed to perform the test:
                -) Data Source=172.31.60.68;Initial Catalog=TMdmDevelop_Tests
                -) Plugin Constants 172.31.60.68 DevelopTest, existing SINFO and 2BEAT M_PLG with IDN 0010 */
        [Theory, MemberData(nameof(GetEnelTwoBeat_TerranovaWorkForce_WorkForce_Install_monoCommandData))]
        public async Task WorkOrderService_Electric_EnelTwoBeat_TerranovaWorkForce_WorkForce_Install_monoCommandAsync(string companyInternalId, string externalCompanyCode, bool okFinalize, bool okInstallRS, bool okInstallAR, bool okInstallOR, bool okMeasurementReprogrammingRS, bool okMeasurementReprogrammingAR, bool okMeasurementReprogrammingOR, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_PROCLOG", "M_PLG", "M_PLG", "M_PLGMSE");

                    MdmServiceKind service = MdmServiceKind.Electric;
                    SupplyPointV1DbRepository repoSupply = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    CreateElectricSupplyPointInstalled(service, 1, repoSupply, MdmHesPluginKind.EnelTwoBeat, uow);

                    var spid = SearchCreated(service, repoSupply).First();
                    string supplyPointCode = spid.Code;
                    string meterSerialNumber = spid.Meter.SerialNumber;

                    string erpCode = MdmErpCode.TerranovaWorkForce;
                    MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.WorkForce;

                    IWorkOrderV1Service woService = null;
                    WorkOrderV1 woCreated = null;
                    WorkOrderV1 woLoaded = null;
                    CommandV1Constraints cmdConstraints = null;
                    CommandEnqueuingResponseV1 response = null;

                    List<InternalCommandV1> iCmdItems = null;
                    InternalCommandV1 install = null;
                    InternalCommandV1 addDevHes = null;
                    InternalCommandV1 measurementReprogramming = null;
                    string installCode = MdmCommandCode.Installation;
                    string addDevHesCode = MdmCommandCode.AddDeviceToHes;
                    string measurementReprogrammingCode = MdmCommandCode.MeasurementReprogramming;

                    InternalCommandHesV1 iCmdHes = null;
                    List<InternalCommandHesV1> commandItems = null;
                    List<InternalCommandHesV1> incorrectCommandItems = null;

                    int iteration = 100;
                    Guid hesTicket = Guid.NewGuid();

                    // Get IWorkOrderV1Service
                    #region code for get IWorkOrderV1Service

                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoMasssiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
                    var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
                    var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    woService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMasssiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                    { UnitOfWork = uow };

                    #endregion

                    //### 1) Create + PhaseUpdater
                    // Create InstallationElectric
                    #region code for create InstallationElectric

                    bool validateWorkOrder = false;

                    string requestId = Guid.NewGuid().ToString();

                    string jsonRawContent = null;

                    string workOrderCode = MdmWorkOrderCode.Installation;

                    var rip = SampleEnelTwoBeat.BuildWorkOrder_InstallationElectric();
                    jsonRawContent = rip.SerializeAsJson(uow.Context);

                    WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, erpCode, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

                    var resultEnqueue = woService.EnqueueForExternalApi(woReq, validateWorkOrder) as TrnDataOutcome<WorkOrderV1>;

                    woCreated = resultEnqueue.Data;

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);

                    bool processCreated = woLoaded != null && woLoaded.RequestId == requestId;
                    if (!processCreated)
                        AssertTrue(false, "InstallationElectric process not created");

                    cmdConstraints = new CommandV1Constraints()
                    {
                        WorkOrderId = woLoaded.Id,
                        WorkOrderRequestId = woLoaded.RequestId,
                    };
                    #endregion

                    // WorkFlow Manager, PhaseUpdater creates the commands in table M_PROCD
                    await woService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                        .ConfigureAwait(false);

                    woLoaded = LoadWorkOrder(woService, woCreated.Id);
                    iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                    commandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                    incorrectCommandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                    bool validateEnqueueForHes = (commandItems == null || commandItems.Count == 0) && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                    if (!validateEnqueueForHes)
                        AssertTrue(false, "search command of EnqueueForHes");

                    bool beforeFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Pending && (commandItems == null || commandItems.Count == 0);
                    if (!beforeFinalize)
                        AssertTrue(false, "WorkFlow Manager falied before Finalize");
                    //### END 1)

                    //### 2) Finalize + PhaseUpdater                  
                    bool phase2 = true;
                    if (phase2)
                    {
                        //Finalize
                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        woLoaded = UpdateWorkOrderInstallationElectric(woService, woLoaded, okFinalize, woLoaded.DeviceSerialNumber);
                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);

                        bool workedWellFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Received;
                        if (!workedWellFinalize)
                            AssertTrue(false, "Finalize did not work well");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).FirstOrDefault();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).FirstOrDefault();

                        if (okFinalize)
                        {
                            bool afterOkFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.New;
                            if (!afterOkFinalize)
                                AssertTrue(false, "WorkFlow Manager falied after completed Finalize");
                        }
                        else
                        {
                            bool afterFailFinalize = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 1 && iCmdItems.First().Status == MdmCommandStatus.Failed;
                            if (!afterFailFinalize)
                                AssertTrue(false, "WorkFlow Manager falied after failed Finalize");
                        }
                    }
                    //### END 2)

                    //### 3) Send Install Request + PhaseUpdater
                    bool phase3 = true && okFinalize;
                    if (phase3)
                    {
                        // Send Install Request
                        commandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        incorrectCommandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        bool validateInstallEnqueueForHes = commandItems != null && commandItems.Count == 1 && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                        if (!validateInstallEnqueueForHes)
                            AssertTrue(false, "search command of EnqueueForHes");

                        iCmdHes = commandItems.Where(x => x.WorkOrder.Id == woLoaded.Id).First();
                        response = EnelTwoBeatCreateRSCommandResponseV1(iCmdHes, companyInternalId, hesTicket, uow);
                        response.Status = !okInstallRS ? MdmCommandRequestedStatus.Failed : response.Status;
                        response.FailureInfo = !okInstallRS ? new CommandFailureInfoV1() : null;
                        woService.UpdateCommandByResponse(iCmdHes, response);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();

                        if (okInstallRS)
                        {
                            bool afterOkRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Pending;
                            if (!afterOkRS)
                                AssertTrue(false, "WorkFlow Manager falied after completed Install RS");
                        }
                        else
                        {
                            bool afterFailRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailRS)
                                AssertTrue(false, "WorkFlow Manager falied after failed Install RS");
                        }
                    }
                    //### END 3)

                    //### 4) Answer Install Request + PhaseUpdater
                    bool phase4 = phase3 && okInstallRS;
                    if (phase4)
                    {
                        ////Answer Install Request
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        addDevHes.RequestAnswerDate = DateTime.Now;
                        addDevHes.RequestAnswerContent = new CommandAnswerContentV1(); // Note(!!!): for test it is sufficient that it is different from null
                        addDevHes.Status = !okInstallAR ? MdmCommandStatus.Failed : iCmdHes.Status;
                        addDevHes.FailureInfo = !okInstallAR ? new CommandFailureInfoV1() : null;
                        repoCommands.Update(addDevHes);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();

                        if (okInstallAR)
                        {
                            bool afterOkAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Pending;
                            if (!afterOkAR)
                                AssertTrue(false, "WorkFlow Manager falied after completed Install AR");
                        }
                        else
                        {
                            bool afterFailAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailAR)
                                AssertTrue(false, "WorkFlow Manager falied after failed Install AR");
                        }
                    }
                    //### END 4)

                    //### 5) Outcome Install Received + PhaseUpdater
                    bool phase5 = phase4 && okInstallAR;
                    if (phase5)
                    {
                        //Outcome Install Received
                        string result = !okInstallOR ? "FAILED" : "OK";
                        var xmlEnelTwoBeatPublishCmo = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterMeterResponse xmlns:ns2=\"http://twobeat.enel.com/entermeter/types/1.0\" ns2:replyId=\"{hesTicket.ToString()}\" ns2:result=\"{result}\"/>";

                        InternalCommandV1 cmdOR = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterMeterResponseQueueName, xmlEnelTwoBeatPublishCmo).First();
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        addDevHes.ExecutionDate = cmdOR.ExecutionDate;
                        addDevHes.OutcomeContent = cmdOR.OutcomeContent;
                        addDevHes.Status = MdmCommandStatus.Received;
                        repoCommands.Update(addDevHes);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();


                        bool beforeOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Received;
                        if (!beforeOR)
                            AssertTrue(false, "WorkFlow Manager falied before Install OR");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).FirstOrDefault();

                        if (okInstallOR)
                        {
                            bool afterOkOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.New;
                            if (!afterOkOR)
                                AssertTrue(false, "WorkFlow Manager falied after completed Install OR");
                        }
                        else
                        {
                            bool afterFailOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 2 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Failed;
                            if (!afterFailOR)
                                AssertTrue(false, "WorkFlow Manager falied after failed Install OR");
                        }
                    }
                    //### END 5)

                    //### 6) Send MeasurementReprogramming Request + PhaseUpdater
                    bool phase6 = phase5 && okInstallOR;
                    if (phase6)
                    {
                        // Send MeasurementReprogramming Request
                        commandItems = SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        incorrectCommandItems = SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(woService, woCreated.SupplyPointCode);
                        bool validateMeasurementReprogrammingEnqueueForHes = commandItems != null && commandItems.Count == 1 && (incorrectCommandItems == null || incorrectCommandItems.Count == 0);
                        if (!validateMeasurementReprogrammingEnqueueForHes)
                            AssertTrue(false, "search command of EnqueueForHes");

                        iCmdHes = commandItems.Where(x => x.WorkOrder.Id == woLoaded.Id).First();
                        response = EnelTwoBeatCreateRSCommandResponseV1(iCmdHes, companyInternalId, hesTicket, uow);
                        response.Status = !okMeasurementReprogrammingRS ? MdmCommandRequestedStatus.Failed : response.Status;
                        response.FailureInfo = !okMeasurementReprogrammingRS ? new CommandFailureInfoV1() : null;
                        woService.UpdateCommandByResponse(iCmdHes, response);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();

                        if (okMeasurementReprogrammingRS)
                        {
                            bool afterOkRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Pending;
                            if (!afterOkRS)
                                AssertTrue(false, "WorkFlow Manager falied after completed MeasurementReprogramming RS");
                        }
                        else
                        {
                            bool afterFailRS = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Failed;
                            if (!afterFailRS)
                                AssertTrue(false, "WorkFlow Manager falied after failed MeasurementReprogramming RS");
                        }
                    }
                    //### END 6)

                    //### 7) Answer MeasurementReprogramming Request + PhaseUpdater
                    bool phase7 = phase6 && okMeasurementReprogrammingRS;
                    if (phase7)
                    {
                        ////Answer MeasurementReprogramming Request
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();
                        measurementReprogramming.RequestAnswerDate = DateTime.Now;
                        measurementReprogramming.RequestAnswerContent = new CommandAnswerContentV1(); // Note(!!!): for test it is sufficient that it is different from null
                        measurementReprogramming.Status = !okMeasurementReprogrammingAR ? MdmCommandStatus.Failed : iCmdHes.Status;
                        measurementReprogramming.FailureInfo = !okMeasurementReprogrammingAR ? new CommandFailureInfoV1() : null;
                        repoCommands.Update(measurementReprogramming);

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();

                        if (okMeasurementReprogrammingAR)
                        {
                            bool afterOkAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Pending;
                            if (!afterOkAR)
                                AssertTrue(false, "WorkFlow Manager falied after completed MeasurementReprogramming AR");
                        }
                        else
                        {
                            bool afterFailAR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Failed;
                            if (!afterFailAR)
                                AssertTrue(false, "WorkFlow Manager falied after failed MeasurementReprogramming AR");
                        }
                    }
                    //### END 7)

                    //### 8) Outcome MeasurementReprogramming Received + PhaseUpdater
                    bool phase8 = phase7 && okMeasurementReprogrammingAR;
                    if (phase8)
                    {
                        //Outcome MeasurementReprogramming Received
                        string result = !okMeasurementReprogrammingOR ? "FAILED" : "OK";
                        var xmlEnelTwoBeatEnterLpResponse = $"<?xml version=\"1.0\" encoding=\"UTF - 8\" standalone=\"yes\"?><ns2:enterLpResponseList xmlns:ns2=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" ns2:requestListIdentifier=\"{hesTicket.ToString()}\" ns2:responseStatus=\"OK\" ns2:informationAboutTheError=\"\"><ns2:enterLpResponse ns2:replyId=\"0\" ns2:itemId=\"0\" ns2:result=\"{result}\"/></ns2:enterLpResponseList>";

                        InternalCommandV1 cmdOR = repoEnelTwoBeatXml.ParseEnterResponse(JMSEnelTwoBeatContants.EnterLpResponseQueueName, xmlEnelTwoBeatEnterLpResponse).First();
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();
                        measurementReprogramming.ExecutionDate = cmdOR.ExecutionDate;
                        measurementReprogramming.OutcomeContent = cmdOR.OutcomeContent;
                        measurementReprogramming.Status = MdmCommandStatus.Received;
                        repoCommands.Update(measurementReprogramming);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();

                        bool beforeOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.InProgress, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Received;
                        if (!beforeOR)
                            AssertTrue(false, "WorkFlow Manager falied before MeasurementReprogramming OR");

                        // WorkFlow Manager
                        await woService.WorkFlowManagerAsync(iteration, 1, cancellationToken)
                            .ConfigureAwait(false);

                        woLoaded = LoadWorkOrder(woService, woCreated.Id);
                        iCmdItems = SearchInternalCommand(repoCommands, cmdConstraints);
                        install = iCmdItems.Where(x => x.Code == installCode).First();
                        addDevHes = iCmdItems.Where(x => x.Code == addDevHesCode).First();
                        measurementReprogramming = iCmdItems.Where(x => x.Code == measurementReprogrammingCode).First();

                        if (okMeasurementReprogrammingOR)
                        {
                            bool afterOkOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Completed;
                            if (!afterOkOR)
                                AssertTrue(false, "WorkFlow Manager falied after completed MeasurementReprogramming OR");
                        }
                        else
                        {
                            bool afterFailOR = ValidateWorkOrderStatus(woLoaded, MdmWorkOrderStatus.Failed, MdmWorkOrderMacroPhaseStatus.Completed, MdmWorkOrderMacroPhaseStatus.Failed, MdmWorkOrderMacroPhaseStatus.Disabled) && iCmdItems.Count == 3 && install.Status == MdmCommandStatus.Completed && addDevHes.Status == MdmCommandStatus.Completed && measurementReprogramming.Status == MdmCommandStatus.Failed;
                            if (!afterFailOR)
                                AssertTrue(false, "WorkFlow Manager falied after failed MeasurementReprogramming OR");
                        }
                    }
                    //### END 8)

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private static CompanyMainInfoV1 GetDefaultCompany()
        {
            //SINFOKEY keySINFO = new SINFOKEY() { IDN = "0010" };
            //string keySINFOString = keySINFO.GetId(uow.Encryptor);

            return new CompanyMainInfoV1() { Id = "fUl1RRE-MAkqICkkNQ" }; // Sinfo IDN 0010
        }

        private static HesPluginMainInfoV1 GetTerranovaPlugin()
        {
            //M_PLGKEY keyMplg = new M_PLGKEY()
            //{
            //    IDN = "0010",
            //    KPL = "001"
            //};

            //string keyMPLGString = keyMplg.GetId(uow.Encryptor);

            return new HesPluginMainInfoV1() { Id = "dEB9TEFdSXYQIj0xIAwuPBQ" }; // PLG IDN 0010, KPL 001        
        }

        private static HesPluginMainInfoV1 GetTwoBeatPlugin()
        {
            //M_PLGKEY keyMplg = new M_PLGKEY()
            //{
            //    IDN = "0010",
            //    KPL = "002"
            //};

            //string keyMPLGString = keyMplg.GetId(uow.Encryptor);

            return new HesPluginMainInfoV1() { Id = "fUl1RUFdSXYQIj0xIAwuPBQ" }; // PLG IDN 0010, KPL 002
        }

        private void CreateElectricSupplyPointInstalled(MdmServiceKind service, int spidCount, ISupplyPointV1Repository repoSupply, MdmHesPluginKind hesPlugin, IMdmUnitOfWork uow)
        {
            WarehouseMeterV1DbRepository repoWarehouse = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            SupplyPointMeterV1DbRepository repoSupplMeter = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            CompanyMainInfoV1 company = GetDefaultCompany();
            var idn = TrnModelKey.FromId<SINFOKEY>(company.Id, uow.Encryptor).IDN;
            var mplg = SampleORM.CreateSampleM_PLG(hesPlugin, "url", "urlws", uow, idn, true);
            var plugin = new HesPluginMainInfoV1() { Id = mplg.GetId(uow.Encryptor), Description = mplg.DPL };

            for (int i = 0; i < spidCount; i++)
            {
                var supplyPoint = CreateSupplyPoint(service, i, company, repoSupply, uow.Context);
                var warehouseMeter = CreateWarehouseMeter(service, i, company, plugin, repoWarehouse, uow.Context);
                CreateMeterPluginConnection(warehouseMeter.Id, mplg, uow);
                CreateSupplyPointMeter(service, i, repoSupplMeter, supplyPoint, warehouseMeter, uow.Context);
            }
        }

        private void CreateMeterPluginConnection(string deviceId, M_PLG mplg, IMdmUnitOfWork uow)
        {
            var msekey = TrnModelKey.FromId<MSEKEY>(deviceId, uow.Encryptor);
            M_PLGMSEDB.Create(new M_PLGMSE { IDN = msekey.IDN, KSE = msekey.KSE, KPL = mplg.KPL }, uow);
        }

        private SupplyPointV1 CreateSupplyPoint(MdmServiceKind service, int index, CompanyMainInfoV1 company, ISupplyPointV1Repository repoSupply, ITrnContext context)
        {
            string suffix = index < 10 ? $"00{index}" : (index < 1000 ? $"0{index}" : $"{index}");
            SupplyPointV1 supply = new SupplyPointV1();
            supply.Accessibility = MdmAccessibilityKind.Accessible.Wrap();
            supply.Code = $"{TestConstant.PrefixCodute}{suffix}";
            supply.Company = company;
            supply.ConnectionDate = DateTime.Now;
            supply.Id = "";
            supply.IsMaster = false;
            supply.Location = "world";
            supply.MasterCode = supply.Code;
            supply.Note = "";
            supply.Plant = null;
            supply.Position = new PositionV1()
            {
                Id = "xxxx",
                ServedMunicipality = new ServedMunicipalityV1(),
                ServedMunicipalityStreet = new ServedMunicipalityStreetV1(),
                GPSPoint = new GPSPointV1()
            };
            supply.RemovalDate = null;
            supply.Service = service.Wrap();
            return repoSupply.Create(service, supply);
        }

        private WarehouseMeterV1 CreateWarehouseMeter(MdmServiceKind service, int index, CompanyMainInfoV1 company, HesPluginMainInfoV1 plugin, IWarehouseMeterV1Repository repoWarehouse, IMdmContext context)
        {
            string suffix = index < 10 ? $"00{index}" : (index < 1000 ? $"0{index}" : $"{index}");
            WarehouseMeterV1 warehouse = new WarehouseMeterV1();
            warehouse.Brand = $"brand";
            warehouse.CommunicationParameters = new DeviceCommunicationParametersV1();
            warehouse.Company = company;
            warehouse.Description = $"descr {index}";
            warehouse.Digits = 1;
            warehouse.Id = "";
            warehouse.Kind = MdmMeterKind.Meter.Wrap();
            warehouse.MaximumSize = 1000;
            warehouse.MinimumSize = 0;
            warehouse.Model = $"model";
            warehouse.Plugin = plugin;
            warehouse.SerialNumber = $"{TestConstant.EnelGemisPrefix}{suffix}";
            warehouse.RemoteReadingId = "#";
            warehouse.Service = service.Wrap();
            warehouse.Sim = null;
            warehouse.SizeClass = MdmExternalSizeClassKind.Gme.Wrap();
            warehouse.Status = MdmDeviceStatusKind.Available.Wrap();
            return repoWarehouse.Create(service, warehouse);
        }

        private void CreateSupplyPointMeter(MdmServiceKind service, int index, ISupplyPointMeterV1Repository repoSupplMeter,
            SupplyPointV1 supplypoint, WarehouseMeterV1 warehousemeter, IMdmContext context)
        {
            SupplyPointMeterV1 supplMeter = new SupplyPointMeterV1();
            supplMeter.Id = "";
            supplMeter.InstallationDate = DateTime.Now.AddDays(-1);
            supplMeter.Meter = warehousemeter;
            supplMeter.RemovalDate = DateTime.MaxValue;
            supplMeter.SupplyPoint = supplypoint;
            repoSupplMeter.Create(service, supplMeter);
        }

        private static List<SupplyPointExtendedV1> SearchCreated(MdmServiceKind service, SupplyPointV1DbRepository repoSupply)
        {
            var constraints = new SupplyPointV1Constraints() { Service = service };
            var filters = new SupplyPointV1Filters() { Code = new TrnStringArrayFilter() };
            filters.Code.Value = (new string[1] { TestConstant.PrefixCodute }).ToList();
            filters.Code.Mode = TrnFilterMode.Like;
            var spidItems = repoSupply.SearchForExtended(constraints, filters, new TrnSearchSettingsV1());
            return spidItems;
        }

        private List<InternalCommandHesV1> SearchCommandEnqueueForHes_NoDataReadingTotalizersCmd(IWorkOrderV1Service workOrderService, string supplyPointCode)
        {
            //(!!!) search of WorkOrderV1Service.EnqueueForHes()
            var commandItems = workOrderService.SearchForSingleCommandStrategyforTest();

            if (commandItems == null || commandItems.Count == 0)
                return null;

            return commandItems.Where(x => x.SupplyPointCode == supplyPointCode).ToList();
        }

        private List<InternalCommandHesV1> SearchCommandEnqueueForHes_YesDataReadingTotalizersCmd(IWorkOrderV1Service workOrderService, string supplyPointCode)
        {
            //(!!!) search of WorkOrderV1Service.EnqueueForHes()
            var commandItems = workOrderService.SearchForGroupedCommandsStrategyforTest();

            if (commandItems == null || commandItems.Count == 0)
                return null;

            return commandItems.Where(x => x.SupplyPointCode == supplyPointCode).ToList();
        }

        private WorkOrderV1 LoadWorkOrder(IWorkOrderV1Service workOrderService, string workOrderId)
        {
            var resultSearch = workOrderService.LoadForApi(workOrderId, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;
            return resultSearch.Data.ConvertTo<WorkOrderV1>();
        }

        private string CreateXMLRroResponseList(List<SupplyPointMeterV1WithCommand> items)
        {
            StringBuilder str = new StringBuilder();

            str.Append($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            str.Append($"<ns2:enterRroResponseList xmlns:ns2=\"http://twobeat.enel.com/enterrro/types/1.0\" ns2:requestListIdentifier=\"677f31f3-04b5-4d23-bb3a-f7b646c6c6d8\" ns2:responseStatus=\"OK\">");
            int index = 0;
            foreach (var item in items)
            {
                str.Append($"<ns2:enterRroResponse ns2:replyId=\"{item.ReplyId}\" ns2:itemId=\"{index}\" ns2:result=\"{(!item.IsValidResponse ? "FAILED" : "OK")}\"/>");
                index++;
            }
            str.Append("</ns2:enterRroResponseList>");

            return str.ToString();
        }

        private string CreateXMLPublishRroList(List<SupplyPointMeterV1WithCommand> items)
        {
            StringBuilder str = new StringBuilder();

            str.Append($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            str.Append($"<ns2:publishRroList xmlns:ns2=\"http://twobeat.enel.com/publishrro/types/1.0\" ns2:responseListIdentifier=\"1568975523287\" ns2:numberOfRecords=\"3\" ns2:currentDate=\"2019-10-11T09:27:30.540+02:00\">");
            int index = 0;

            foreach (var item in items)
            {
                index++;
                str.Append($"<ns2:publishRro ns2:replyId=\"{item.ReplyId.ToString()}\" ns2:itemId=\"{index}\" ns2:result=\"{(!item.IsValidPublish ? "FAILED" : "OK")}\" ns2:timestamp=\"2019-10-11T12:27:30.539+02:00\" ns2:supplyPointId =\"{item.SupplyPointCode}\" ns2:status=\"EXE\" ns2:meterSerialNumber =\"{item.SerialNumber}\">");
                str.Append($"<ns2:billingData ns2:dataValidation=\"A\" ns2:billingDate=\"2019-10-11T12:09:46.000+02:00\">");
                str.Append($"<ns2:importedActive ns2:t1=\"436870.6\" ns2:t2=\"218870.24\" ns2:t3=\"608164.84\" ns2:t4=\"0.0\" ns2:total=\"263905.68\"/>");
                str.Append($"<ns2:importedReactive/>");
                str.Append($"<ns2:importedReactiveCapacitive ns2:t1 =\"106428.64\" ns2:t2=\"36273.84\" ns2:t3=\"41875.04\" ns2:t4=\"0.0\" ns2:total=\"184577.52\"/>");
                str.Append($"<ns2:importedReactiveInductive ns2:t1 =\"163450.32\" ns2:t2=\"132737.8\" ns2:t3=\"441312.6\" ns2:t4=\"0.0\" ns2:total=\"737500.72\"/>");
                str.Append($"<ns2:importedMaxPower ns2:t1 =\"34.8\" ns2:t2=\"33.6\" ns2:t3=\"30.4\" ns2:t4=\"0.0\"/>");
                str.Append($"<ns2:exportedActive/><ns2:exportedReactive/>");
                str.Append($"<ns2:exportedReactiveCapacitive/><ns2:exportedReactiveInductive/><ns2:exportedMaxPower/>");
                str.Append($"</ns2:billingData>");
                str.Append($"</ns2:publishRro>");
            }

            str.Append($"</ns2:publishRroList>");
            return str.ToString();
        }

        private WorkOrderV1 UpdateWorkOrderDeviceReprogrammingElectric(IWorkOrderV1Service workOrderService, WorkOrderV1 wo, bool outcome)
        {
            return UpdateWorkOrder(workOrderService, wo, outcome, string.Empty);
        }

        private WorkOrderV1 UpdateWorkOrderInstallationElectric(IWorkOrderV1Service workOrderService, WorkOrderV1 wo, bool outcome, string installedDeviceSerialNumber)
        {
            return UpdateWorkOrder(workOrderService, wo, outcome, installedDeviceSerialNumber);
        }

        private WorkOrderV1 UpdateWorkOrder(IWorkOrderV1Service workOrderService, WorkOrderV1 wo, bool outcome, string installedDeviceSerialNumber)
        {
            WorkOrderReadingElectricContentV1 reading = new WorkOrderReadingElectricContentV1()
            {
                DeviceSerialNumber = wo.DeviceSerialNumber,
                Timestamp = DateTime.Now,
                SamplingKind = MdmReadingSamplingKind.Instantaneous,
                Type = MdmElectricReadingType.ImportedActive,
                ValueRate1 = 10,
                ValueTotal = 10,
            };

            var jsonReading = reading.SerializeAsJson(workOrderService.UnitOfWork.Context.Data.Settings.Dto.Json.With(x =>
                                                        x.DateFormatString("yyyy-MM-ddTHH:mm:ss")));

            List<WorkOrderContentV1> readings = new List<WorkOrderContentV1>();
            readings.Add(new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = jsonReading
            });

            List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
            var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
            tammMobileActivityOutcome.ActivityCode = wo.Code;

            tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
            tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

            tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "000000000",
            };
            tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
            {
                Format = TammMobileStatusWordStringRawContentFormat.Enel,
                Value = "000000000",
            };
            tammMobileOutcome.Add(tammMobileActivityOutcome);


            WorkOrderFinalizeActionContentV1 finalize = new WorkOrderFinalizeActionContentV1()
            {


                Outcome = outcome,
                StartDate = null,
                EndDate = null,
                FinalizeDate = DateTime.Now,
                Note = !outcome ? "Error" : string.Empty,
                Readings = readings,
                WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(workOrderService.UnitOfWork.Context.Data.Settings.Dto.Json)), // TODO: gestire meglio
                RemovedDeviceSerialNumber = string.Empty,
                InstalledDeviceSerialNumber = installedDeviceSerialNumber,
            };

            var jsonFinalize = finalize.SerializeAsJson(
                                    workOrderService.UnitOfWork.Context.Data.Settings.Dto.Json.With(x =>
                                        x.DateFormatString("yyyy-MM-ddTHH:mm:ss")));

            WorkOrderContentV1 content = new WorkOrderContentV1()
            {
                Format = TrnStringRawContentFormat.Json,
                Raw = jsonFinalize
            };
            WorkOrderActionRequestV1 actionRequest = new WorkOrderActionRequestV1()
            {
                Id = wo.Id,
                RequestId = wo.RequestId,
                Action = MdmWorkOrderActionKind.Finalize,
                Content = content,
                ErpCode = wo.ErpCode,
            };

            var resultSearch = workOrderService.UpdateForExternalApi(actionRequest) as TrnDataOutcome<WorkOrderV1>;
            return resultSearch.Data;
        }

        private List<InternalCommandV1> SearchInternalCommand(CommandV1DbRepository repoCommands, CommandV1Constraints constraints)
        {
            return repoCommands.SearchForCommandInfo(constraints, new CommandV1Filters(), new TrnSearchSettingsV1());
        }

        private bool ValidateInternalWorkOrderStatus(InternalWorkOrderV1 iwo, MdmWorkOrderStatus woStatus, MdmWorkOrderMacroPhaseStatus woReqStatus, MdmWorkOrderMacroPhaseStatus woExeStatus, MdmWorkOrderMacroPhaseStatus woComStatus)
        {
            return iwo.Status == woStatus && iwo.RequestStatus == woReqStatus && iwo.ExecutionStatus == woExeStatus && iwo.CommunicationStatus == woComStatus;
        }

        private bool ValidateWorkOrderStatus(WorkOrderV1 wo, MdmWorkOrderStatus woStatus, MdmWorkOrderMacroPhaseStatus woReqStatus, MdmWorkOrderMacroPhaseStatus woExeStatus, MdmWorkOrderMacroPhaseStatus woComStatus)
        {
            return wo.Status == woStatus && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Request).First().Status == woReqStatus
                && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Execution).First().Status == woExeStatus
                && wo.MacroPhases.Where(x => x.Kind == MdmWorkOrderMacroPhaseKind.Communications).First().Status == woComStatus;
        }

        private CommandEnqueuingResponseV1 EnelTwoBeatCreateRSCommandResponseV1(InternalCommandHesV1 iCmdHes, string companyInternalId, Guid hesTicket, IMdmUnitOfWork uow)
        {
            string queueName = EnelTwoBeatV1MappingHelper.MapJmsRequestQueueName(iCmdHes.Code, iCmdHes.WorkOrderCode);

            var messageVersion = EnelTwoBeatV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, null);

            string message = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessage(iCmdHes, messageVersion, uow.Context);

            var jmsMessage = new QueueTextMessageV1()
            {
                CompanyInternalId = companyInternalId,
                Timestamp = DateTime.Now,
                QueueName = queueName,
                Value = message
            };

            CommandEnqueuingResponseV1 response = new CommandEnqueuingResponseV1()
            {
                Id = iCmdHes.Id,
                Status = MdmCommandRequestedStatus.Delivered,
                FailureInfo = null,
                RequestSentDate = DateTime.Now,
                RequestContent = new CommandRequestContentV1()
                {
                    Target = EnelTwoBeatV1MappingHelper.MapCommandRequestTarget(queueName),
                    Raw = jmsMessage.Value
                },
                HesQueueMessage = jmsMessage,
                RequestAnswerDate = null,
                RequestAnswerContent = null,
                HesTicket = hesTicket,
                OutcomeContent = null,
                ExecutionDate = null,
            };

            return response;
        }

        [Fact]
        public void WorkOrderService_ExtractCommandReadingsFromWorkOrderFinalizeActionContent()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string removedSerialNumber = "18B4E5MA800002352";
                string installedSerialNumber = "08T4E5A7414012829";

                WorkOrderReadingElectricContentV1 readingRemoved1 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = removedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Type = MdmElectricReadingType.ImportedActive,
                    ValueRate1 = 1,
                    ValueRate2 = 2,
                    ValueRate3 = 3,
                    ValueRate4 = 4,
                    ValueRate5 = 5,
                    ValueRate6 = 6,
                };
                WorkOrderReadingElectricContentV1 readingRemoved2 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = removedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = (MdmReadingSamplingKind)3,
                    Type = MdmElectricReadingType.ExportedActive,
                    ValueRate1 = 11,
                    ValueTotal = 11,
                };
                WorkOrderReadingElectricContentV1 readingRemoved3 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = removedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Type = MdmElectricReadingType.ExportedMaxPower,
                    ValueRate1 = 1,
                    ValueRate2 = 2,
                    ValueRate3 = 3,
                    ValueRate4 = 4,
                    ValueRate5 = 5,
                    ValueRate6 = 6,
                    ValueTotal = 7,
                };
                WorkOrderReadingElectricContentV1 readingInstalled1 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = installedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = MdmReadingSamplingKind.Instantaneous,
                    Type = MdmElectricReadingType.ImportedActive,
                    ValueRate1 = 12,
                    ValueTotal = 12,
                };
                WorkOrderReadingElectricContentV1 readingInstalled2 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = installedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = (MdmReadingSamplingKind)2,
                    Type = MdmElectricReadingType.ExportedActive,
                    ValueRate1 = 13,
                    ValueTotal = 13,
                };
                WorkOrderReadingElectricContentV1 readingInstalled3 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = installedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = MdmReadingSamplingKind.BillingPeriod,
                    Origin = MdmReadingOrigin.DataReading,
                    Type = MdmElectricReadingType.ExportedActive,
                    ValueRate1 = 14,
                    ValueTotal = 14,
                };
                WorkOrderReadingElectricContentV1 readingInstalled4 = new WorkOrderReadingElectricContentV1()
                {
                    DeviceSerialNumber = installedSerialNumber,
                    Timestamp = DateTime.Now,
                    SamplingKind = MdmReadingSamplingKind.BillingPeriod,
                    Origin = MdmReadingOrigin.DataReading,
                    Type = MdmElectricReadingType.ImportedMaxPower,
                    ValueRate1 = 1,
                    ValueRate2 = 1,
                    ValueRate3 = 1,
                    ValueRate4 = 1,
                    ValueRate5 = 1,
                    ValueRate6 = 1,
                    ValueTotal = null,
                };

                List<WorkOrderContentV1> readings = new List<WorkOrderContentV1>();
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingRemoved1.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingRemoved2.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingRemoved3.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingInstalled1.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingInstalled2.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingInstalled3.SerializeAsJson(uow.Context)
                });
                readings.Add(new WorkOrderContentV1()
                {
                    Format = TrnStringRawContentFormat.Json,
                    Raw = readingInstalled4.SerializeAsJson(uow.Context)
                });

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    RemovedDeviceSerialNumber = removedSerialNumber,
                    InstalledDeviceSerialNumber = installedSerialNumber,
                    Note = "Erp note",
                    Readings = readings,
                };

                var extractedRemovedReadings = workOrderService.ExtractCommandReadingsFromWorkOrderFinalizeActionContent(finalize, MdmServiceKind.Electric, removedSerialNumber, MdmCommandCode.Removal, uow.Context);
                var extractedInstalledReadings = workOrderService.ExtractCommandReadingsFromWorkOrderFinalizeActionContent(finalize, MdmServiceKind.Electric, installedSerialNumber, MdmCommandCode.Installation, uow.Context);

                AssertTrue(extractedRemovedReadings.Count == 3);

                AssertTrue(extractedRemovedReadings.Where(x => x.DeviceSerialNumber == removedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.Instantaneous &&
                x.Origin.Value == MdmReadingOrigin.Removal &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit &&
                x.Value == 21).Count() == 1);

                AssertTrue(extractedRemovedReadings.Where(x => x.DeviceSerialNumber == removedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.Instantaneous &&
                x.Origin.Value == MdmReadingOrigin.Removal &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc &&
                x.Value == readingRemoved2.ValueTotal).Count() == 1);

                AssertTrue(extractedRemovedReadings.Where(x => x.DeviceSerialNumber == removedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.Instantaneous &&
                x.Origin.Value == MdmReadingOrigin.Removal &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Exc &&
                x.Value == readingRemoved3.ValueTotal).Count() == 1);

                AssertTrue(extractedInstalledReadings.Count == 4);

                AssertTrue(extractedInstalledReadings.Where(x => x.DeviceSerialNumber == installedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.Instantaneous &&
                x.Origin.Value == MdmReadingOrigin.Installation &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Wit &&
                x.Value == readingInstalled1.ValueTotal).Count() == 1);

                AssertTrue(extractedInstalledReadings.Where(x => x.DeviceSerialNumber == installedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.Instantaneous &&
                x.Origin.Value == MdmReadingOrigin.Installation &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc &&
                x.Value == readingInstalled2.ValueTotal).Count() == 1);

                AssertTrue(extractedInstalledReadings.Where(x => x.DeviceSerialNumber == installedSerialNumber &&
               x.ReadingType.Value == MdmReadingType.BillingPeriod &&
               x.Origin.Value == MdmReadingOrigin.DataReading &&
               x.PhysicalQuantity.Value == MdmReadingMeasureType.Tot_EnActive_Exc &&
               x.Value == readingInstalled3.ValueTotal).Count() == 1);

                AssertTrue(extractedInstalledReadings.Where(x => x.DeviceSerialNumber == installedSerialNumber &&
                x.ReadingType.Value == MdmReadingType.BillingPeriod &&
                x.Origin.Value == MdmReadingOrigin.DataReading &&
                x.PhysicalQuantity.Value == MdmReadingMeasureType.PeakPower_Active_Wit &&
                x.Value == ((new double?[] { readingInstalled4.ValueRate1, readingInstalled4.ValueRate2, readingInstalled4.ValueRate3, readingInstalled4.ValueRate4, readingInstalled4.ValueRate5, readingInstalled4.ValueRate6 }).Max() ?? 0)).Count() == 1);
            }

        }

        [Fact]
        public void WorkOrderService_EnqueueForHesForWorkForceOrderCommands()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var service = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = "0001";
                    string setupIdnex = "0001";
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;

                    var serialNumber = "08T4E5A7414012806";
                    var supplyPointCode = "IT017E90000006";

                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, serialNumber, supplyPointCode, setupMmuDmon, setupDmof, setupPlugin, null, null);

                    M_WFO m_wfo = SampleORM.BuildSampleM_WFO(new M_WFO()
                    {
                        IDN = setupIdn,
                        FST = MdmWorkForceOrderStatus.HesCommandToBeSent,
                        CODUTE = supplyPointCode,
                        CODMSE = serialNumber
                    });

                    m_wfo = M_WFODB.Create(m_wfo, uow);

                    AddDeviceToHesElectricCommandContentExtendedV1 addDevHes = new AddDeviceToHesElectricCommandContentExtendedV1()
                    {
                        DeviceSerialNumber = serialNumber,
                        DeviceId = "a81022d939d7",
                        TariffCode = "EDYB3FM",
                        StatusWord = "1111",
                        ExtendedStatusWord = "0000000000000000",
                        ExtendedStatusWord2 = "0000000000000001",
                        ExtendedStatusWord3 = "1000000000000000",
                        HwVersion = "M21233",
                        SwVersion = "62",
                        FixedSwVersion = "03",
                        LoadProfileSamplingFrequency = 15u,
                        CalendarCode = "it_cal",
                        DisconnectableSupply = true,
                        ReadingDay = 31u,
                        ReadingMonth = 1u,
                        ReadingRecurrence = 1u,
                        BidirectionalSupply = true,
                        GeographicalAreaCode = "21008OLT",
                        WorkForceExecutionTimestamp = DateTime.Now.AddMinutes(-10),
                    };
                    var jsonRawContent = addDevHes.SerializeAsJson(uow.Context);

                    M_CMD m_cmd = SampleORM.BuildSampleM_CMD(new M_CMD()
                    {
                        IDN = m_wfo.IDN,
                        KCMD = m_wfo.KWFO,
                        TSRC = MdmCommandSource.WorkForceOrder,
                        DKEY = CommandV1MappingHelper.MapInternalCodeToMdmCommandCode(MdmCommandCode.AddDeviceToHes),
                        FST = MdmCommandStatus.New,
                        FPY = true,
                        DAT = jsonRawContent
                    });

                    m_cmd = M_CMDDB.Create(m_cmd, uow);

                    var queueCommands = service.EnqueueForHes();

                    Assert.True(queueCommands != null && queueCommands.Count == 1);
                    Assert.False(queueCommands[0].EnqueuingResponse.HesQueueMessage.IsNullOrWhiteSpace());

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EmptyMassiveWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var serviceWo = BuildWorkOrderService(uow, repoWorkOrders, repoCommands);
                    var serviceEnelTB = BuildIEnelTwoBeatV1Service(uowEnelTB);

                    DateTime setupMmuDmon = DateTime.Today.AddMonths(-6);
                    DateTime? setupDmof = null;
                    string setupIdn = SampleORM.SampleIDN;
                    string setupIdnex = SampleORM.SampleIDN;
                    MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                    MdmServiceKind setupService = MdmServiceKind.Electric;


                    var woSetup1 = new WorkOrderEnvironmentSetup();
                    woSetup1.Create(uow, setupService, setupIdn, setupIdnex, "08T4E5A7414012801", "IT017E90000001", setupMmuDmon, setupDmof, setupPlugin, null, null);

                    SINFO setupSinfo = woSetup1.Sinfo;
                    M_PLG setupMplg = woSetup1.Mplg;
                    CompanyMainInfoV1 setupCompany = woSetup1.Company;

                    uow.Context.User.CompanyIdItems.Clear();
                    uow.Context.User.CompanyIdItems.Add(setupCompany.Id);

                    DateTime dtNow = DateTime.Now;
                    DateTime requestDueDate = DateTime.Today.AddDays(3);
                    string requestErpCode = MdmErpCode.TerranovaWorkForce;
                    string requestWorkOrderCode = MdmWorkOrderCode.SupplyActivation;
                    MdmWorkOrderExecutionMode requestMode = MdmWorkOrderExecutionMode.Remote;
                    string requestOperatorDescription = "UT";
                    DateTime requestStartDate = DateTime.Today;

                    string requestExternalId1 = "CA1";

                    var requestContent1 = new WorkOrderSupplyActivationElectricContentV1
                    {
                        AvailablePowerT1 = 3300,
                        AvailablePowerT2 = 3300,
                        AvailablePowerT3 = 3300,
                        AvailablePowerT4 = 3300,
                        AvailablePowerT5 = 3300,
                        AvailablePowerT6 = 3300,
                        BidirectionalSupply = false,
                        BillingPeriodicity = 1,
                        BillingStartDate = dtNow,
                        CurrentBidirectionalSupply = false,
                        CurrentSupplyStatus = MdmSupplyStatus.Disconnected,
                        DeviceDisplayCode = "0001",
                        DisconnectableSupply = true,
                        EngagedPowerT1 = 3300,
                        EngagedPowerT2 = 3300,
                        EngagedPowerT3 = 3300,
                        EngagedPowerT4 = 3300,
                        EngagedPowerT5 = 3300,
                        EngagedPowerT6 = 3300,
                        LoadProfileSamplingFrequency = 15,
                        PegiCode = "001",
                    };

                    var request1 = new MassiveWorkOrderRequestV1
                    {
                        Code = requestWorkOrderCode,
                        Content = new WorkOrderContentV1 { Format = TrnStringRawContentFormat.Json, Raw = requestContent1.SerializeAsJson(uow.Context) },
                        DueDate = requestDueDate,
                        ErpCode = requestErpCode,
                        ExecutionMode = requestMode,
                        ExternalCompanyCode = setupSinfo.IDNEX,
                        ExternalId = requestExternalId1,
                        LinkedId = null,
                        OperatorDescription = requestOperatorDescription,
                        Service = setupService,
                        StartDate = requestStartDate,
                        WorkOrderRequests = (new WorkOrderRequestMainInfoV1[] {
                            new WorkOrderRequestMainInfoV1 { RequestId = "REQ3", DeviceSerialNumber = null, SupplyPointCode = null},
                        }).ToList(),
                    };

                    var result1 = serviceWo.EnqueueForMassiveExternalApi(request1);
                    AssertTrue(result1.Info.Status == TrnDataOutcomeStatus.Success);

                    var mwoFilters = new MassiveWorkOrderV1Filters { ExternalId = new TrnStringArrayFilter(new string[] { request1.ExternalId }), Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.InProgress) };
                    var inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1 && ((inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().SupplyPointsInvolvedCounter ?? 0) == 0));

                    M_CAMKEY mcamKey1 = TrnModelKey.FromId<M_CAMKEY>(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().Id, uow.Encryptor);

                    DateTime ucd = DateTime.Now.AddHours(-10);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    qb.Append($"update M_CAM set UCD = '{ucd.GetDbValue(StringDateMode.yyyyMMddHHmmss)}' where IDN ='{mcamKey1.IDN}' and kcam='{mcamKey1.KCAM}'");
                    int affectedRowsCount = qb.Execute();

                    int totWo1 = request1.WorkOrderRequests.Count();

                    AssertTrue(affectedRowsCount == totWo1);

                    await serviceWo.ApplyMassiveWorkOrdersUpdateProceduresAsync(0, 0, cancellationToken)
                        .ConfigureAwait(false);

                    mwoFilters.Status = new TrnEnumFilter<MdmMassiveWorkOrderStatus>(MdmMassiveWorkOrderStatus.Finished);

                    inProgressMWo = serviceWo.SearchMassive(mwoFilters, new TrnSearchSettingsV1());

                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).Count() == 1);
                    AssertTrue(inProgressMWo.Where(x => x.ExternalId == requestExternalId1).First().EndDate.HasValue);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_ImportCommandsRawDataAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_EPROCD");

                    var serviceWo = BuildWorkOrderService(uow);

                    string idn = SampleORM.SampleIDN;
                    DateTime dt = DateTime.Now;
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                    var sourceItems = new List<Tuple<M_PROCD, M_EPROCD>>();

                    const int nRows = 1003;
                    for (int i = 0; i < nRows; i++)
                    {
                        string kproc = qb.NewId(x => x.Idn(idn).Sequence("M_PROC").Size(6));
                        string kse = qb.NewId(x => x.Idn(idn).Sequence("MSE").Size(6));

                        var procd = new M_PROCD()
                        {
                            IDN = idn,
                            KPROC = kproc,
                            DAT = $"PROCDDAT{i}",
                            DATAR = $"PROCDDATAR{i}",
                            DATOR = $"PROCDDATOR{i}",
                            DATRS = $"PROCDDATRS{i}",
                            DKEY = $"PROCDDKEY{i}",
                            DTAR = dt.AddSeconds(i),
                            DTEX = dt.AddSeconds(i + 2000),
                            DTOR = dt.AddSeconds(i + 2001),
                            DTR = dt.AddSeconds(i + 2002),
                            DTRS = dt.AddSeconds(i + 2003),
                            FPY = true,
                            FSTD = $"PROCDFSTD{i}",
                            HESTKT = Guid.NewGuid(),
                            HESTKTGRP = Guid.NewGuid(),
                            KSE = kse,
                        };

                        var eprocd = new M_EPROCD()
                        {
                            HESTKT = procd.HESTKT.Value,
                            HESTKTGRP = procd.HESTKTGRP,
                            DATOR = $"EPROCDDATOR{i}",
                            DTOR = procd.DTOR.Value.AddMonths(1),
                        };

                        switch (i)
                        {
                            case 1000:
                                procd.FST = MdmCommandStatus.Received;

                                break;
                            case 1001:
                                procd.FST = MdmCommandStatus.Completed;
                                break;
                            case 1002:
                                procd.FST = MdmCommandStatus.Failed;
                                break;
                            default:
                                procd.FST = i % 2 == 0 ? MdmCommandStatus.New : MdmCommandStatus.Pending;
                                break;
                        }

                        sourceItems.Add(new Tuple<M_PROCD, M_EPROCD>(procd, eprocd));
                    }

                    sourceItems.ForEach(x =>
                    {
                        M_PROCDDB.Create(x.Item1, uow);
                        M_EPROCDDB.Create(x.Item2, uow);
                    });

                    long oldMarker = long.Parse(DateTime.Now.AddHours(-(MdmConstants.DefaultProcessingMarkerCleanupHours + 1)).ToString("yyMMddHHmmssfff", CultureInfo.InvariantCulture));

                    qb = uow.CreateQueryBuilder();
                    qb.Append("update M_EPROCD set ptag = @PTAG");
                    qb.AddParam("PTAG", oldMarker);
                    int rows = qb.Execute();

                    AssertTrue(rows == sourceItems.Count);

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    await serviceWo.ImportCommandsRawDataAsync(nRows - 1, 2, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append("select * from M_PROCD");
                    var updatedProcdItems = qb.Search<M_PROCD>();

                    AssertTrue(updatedProcdItems.Count == sourceItems.Count);
                    updatedProcdItems.ForEach(x =>
                    {
                        var sourceItem = sourceItems.First(y => x.IDN == y.Item1.IDN && x.KPROC == y.Item1.KPROC && x.DKEY == y.Item1.DKEY);
                        var sourceProcd = sourceItem.Item1;
                        var sourceEprocd = sourceItem.Item2;

                        Validate(sourceProcd.IDN, x.IDN);
                        Validate(sourceProcd.KPROC, x.KPROC);
                        Validate(sourceProcd.DAT, x.DAT);
                        Validate(sourceProcd.DATAR, x.DATAR);
                        Validate(sourceProcd.DATRS, x.DATRS);
                        Validate(sourceProcd.DKEY, x.DKEY);
                        Validate(sourceProcd.DTAR, x.DTAR, true);
                        Validate(sourceProcd.DTEX, x.DTEX, true);
                        Validate(sourceProcd.DTR, x.DTR, true);
                        Validate(sourceProcd.DTRS, x.DTRS, true);
                        Validate(sourceProcd.FPY, x.FPY);
                        Validate(sourceProcd.FSTD, x.FSTD);
                        Validate(sourceProcd.HESTKT.ToString(), x.HESTKT.ToString());
                        Validate(sourceProcd.HESTKTGRP.ToString(), x.HESTKTGRP.ToString());
                        Validate(sourceProcd.KSE, x.KSE);

                        switch (sourceProcd.FST)
                        {
                            case MdmCommandStatus.New:
                            case MdmCommandStatus.Pending:
                                Validate(sourceEprocd.DATOR, x.DATOR);
                                Validate(sourceEprocd.DTOR, x.DTOR, true);
                                break;

                            default:
                                Validate(sourceProcd.DATOR, x.DATOR);
                                Validate(sourceProcd.DTOR, x.DTOR, true);
                                break;
                        }

                    });

                    qb = uow.CreateQueryBuilder();
                    qb.Append("select * from M_EPROCD");
                    var finalEprocdItems = qb.Search<M_PROCD>();

                    AssertTrue(finalEprocdItems.Count == 0);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_UnmarkAllWorkOrderDataForCleanupTest(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            using (var uowEnelTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var serviceWo = BuildWorkOrderService(uow);

                    Func<int, long> getLongPtag = (shift) =>
                    {
                        string tag = Invariant($"{DateTime.Now.AddHours(-shift):yyMMddHHmmssfff}");
                        return long.Parse(tag);
                    };

                    string okPtag = "30000101000000000";
                    long okPtagLong = getLongPtag(0);
                    string oldPtag = "20000101000000000";
                    long oldPtagLong = getLongPtag(MdmConstants.DefaultProcessingMarkerCleanupHours + 1);
                    string idn = "ABCD";

                    SampleORM.CreateSampleSINFO(uow, SampleORM.BuildSampleSINFO(idn));

                    //M_PROC//

                    var mprocOk = M_PROCDB.Create(new M_PROC()
                    {
                        IDN = idn,
                        REQID = "OK",
                        EXMD = MdmWorkOrderExecutionMode.Remote,
                        SRC = "W",
                        ACTC = MdmInternalWorkOrderCode.AccountTransfer,
                        CODUTE = "0001",
                        KS = MdmServiceKind.Electric,
                        DTE = DateTime.Now,
                        PRTY = 0,
                        FST = MdmWorkOrderStatus.InProgress,
                        DAT = "dat",
                        UCD = DateTime.Now,
                        UPS = "ups",
                    }, uow);

                    mprocOk.PTAG = okPtag;
                    M_PROCDB.Update(mprocOk, uow);

                    var mprocOld = M_PROCDB.Create(new M_PROC()
                    {
                        IDN = idn,
                        REQID = "OLD",
                        EXMD = MdmWorkOrderExecutionMode.Remote,
                        SRC = "W",
                        ACTC = MdmInternalWorkOrderCode.AccountTransfer,
                        CODUTE = "0001",
                        KS = MdmServiceKind.Electric,
                        DTE = DateTime.Now,
                        PRTY = 0,
                        FST = MdmWorkOrderStatus.InProgress,
                        DAT = "dat",
                        UCD = DateTime.Now,
                        UPS = "ups",
                    }, uow);

                    mprocOld.PTAG = oldPtag;
                    M_PROCDB.Update(mprocOld, uow);

                    mprocOk = M_PROCDB.Load(new M_PROCKEY { IDN = mprocOk.IDN, KPROC = mprocOk.KPROC }, uow);
                    mprocOld = M_PROCDB.Load(new M_PROCKEY { IDN = mprocOld.IDN, KPROC = mprocOld.KPROC }, uow);

                    Assert.True(mprocOk.PTAG == okPtag);
                    Assert.True(mprocOld.PTAG == oldPtag);

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    mprocOk = M_PROCDB.Load(new M_PROCKEY { IDN = mprocOk.IDN, KPROC = mprocOk.KPROC }, uow);
                    mprocOld = M_PROCDB.Load(new M_PROCKEY { IDN = mprocOld.IDN, KPROC = mprocOld.KPROC }, uow);

                    Assert.False(mprocOk.PTAG.IsNullOrEmpty());
                    Assert.True(mprocOk.PTAG == okPtag);
                    Assert.True(mprocOld.PTAG.IsNullOrEmpty());

                    //M_PROCD//

                    var procdOk = new M_PROCD()
                    {
                        IDN = idn,
                        KPROC = "0001",
                        DKEY = "A",
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCDDB.Create(procdOk, uow);
                    procdOk.PTAG = okPtag;
                    M_PROCDDB.Update(procdOk, uow);

                    var procdOld = new M_PROCD()
                    {
                        IDN = idn,
                        KPROC = "0002",
                        DKEY = "B",
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCDDB.Create(procdOld, uow);
                    procdOld.PTAG = oldPtag;
                    M_PROCDDB.Update(procdOld, uow);

                    procdOk = M_PROCDDB.Load(new M_PROCDKEY { IDN = procdOk.IDN, KPROC = procdOk.KPROC, DKEY = procdOk.DKEY }, uow);
                    procdOld = M_PROCDDB.Load(new M_PROCDKEY { IDN = procdOld.IDN, KPROC = procdOld.KPROC, DKEY = procdOld.DKEY }, uow);

                    Assert.True(procdOk.PTAG == okPtag);
                    Assert.True(procdOld.PTAG == oldPtag);

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    procdOk = M_PROCDDB.Load(new M_PROCDKEY { IDN = procdOk.IDN, KPROC = procdOk.KPROC, DKEY = procdOk.DKEY }, uow);
                    procdOld = M_PROCDDB.Load(new M_PROCDKEY { IDN = procdOld.IDN, KPROC = procdOld.KPROC, DKEY = procdOld.DKEY }, uow);

                    Assert.False(procdOk.PTAG.IsNullOrEmpty());
                    Assert.True(procdOk.PTAG == okPtag);
                    Assert.True(procdOld.PTAG.IsNullOrEmpty());

                    //M_PROCDADD//

                    var procdaddOk = new M_PROCDADD()
                    {
                        IDN = idn,
                        KPROC = "0001",
                        DKEY = "A",
                        DTR = DateTime.Now,
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCDADDDB.Create(procdaddOk, uow);
                    procdaddOk.PTAG = okPtag;
                    M_PROCDADDDB.Update(procdaddOk, uow);

                    var procdaddOld = new M_PROCDADD()
                    {
                        IDN = idn,
                        KPROC = "0002",
                        DKEY = "B",
                        DTR = DateTime.Now,
                        FST = MdmCommandStatus.New,
                    };
                    M_PROCDADDDB.Create(procdaddOld, uow);
                    procdaddOld.PTAG = oldPtag;
                    M_PROCDADDDB.Update(procdaddOld, uow);

                    procdaddOk = M_PROCDADDDB.Load(new M_PROCDADDKEY { IDN = procdaddOk.IDN, KPROC = procdaddOk.KPROC, DKEY = procdaddOk.DKEY, DTR = procdaddOk.DTR }, uow);
                    procdaddOld = M_PROCDADDDB.Load(new M_PROCDADDKEY { IDN = procdaddOld.IDN, KPROC = procdaddOld.KPROC, DKEY = procdaddOld.DKEY, DTR = procdaddOld.DTR }, uow);

                    Assert.True(procdaddOk.PTAG == okPtag);
                    Assert.True(procdaddOld.PTAG == oldPtag);

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    procdaddOk = M_PROCDADDDB.Load(new M_PROCDADDKEY { IDN = procdaddOk.IDN, KPROC = procdaddOk.KPROC, DKEY = procdaddOk.DKEY, DTR = procdaddOk.DTR }, uow);
                    procdaddOld = M_PROCDADDDB.Load(new M_PROCDADDKEY { IDN = procdaddOld.IDN, KPROC = procdaddOld.KPROC, DKEY = procdaddOld.DKEY, DTR = procdaddOld.DTR }, uow);

                    Assert.False(procdaddOk.PTAG.IsNullOrEmpty());
                    Assert.True(procdaddOk.PTAG == okPtag);
                    Assert.True(procdaddOld.PTAG.IsNullOrEmpty());

                    //M_PROCACT//
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into M_PROCACT(TYPA,IDN,UCD,PTAG) values ('HESUNPRES','OKVA','20231201181800',{okPtagLong}),('HESUNPRES','OLDV','20231201181800',{oldPtagLong})");
                    qb.Execute();

                    qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_PROCACT>();
                    var acts = qb.Search<M_PROCACT>();

                    var okLong = acts.Where(x => x.IDN == "OKVA").First().PTAG.Value;
                    var oldLong = acts.Where(x => x.IDN == "OLDV").First().PTAG.Value;
                    Assert.True($"{okLong}" == $"{okPtagLong}");
                    Assert.True($"{oldLong}" == $"{oldPtagLong}");

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_PROCACT>();
                    acts = qb.Search<M_PROCACT>();

                    okLong = acts.Where(x => x.IDN == "OKVA").First().PTAG.Value;
                    Assert.True($"{okLong}" == $"{okPtagLong}");
                    Assert.True(!acts.Where(x => x.IDN == "OLDV").First().PTAG.HasValue);


                    //M_EPROCD//
                    var GuidOk = Guid.NewGuid();
                    var GuidOld = Guid.NewGuid();
                    qb = uow.CreateQueryBuilder();
                    qb.Append($"insert into M_EPROCD(HESTKT,DTOR,DATOR,PTAG) values ('{GuidOk}','20231201181800','#',{okPtagLong}),('{GuidOld}','20231201181800','#',{oldPtagLong})");
                    qb.Execute();

                    qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_EPROCD>();
                    var eprocds = qb.Search<M_EPROCD>();

                    okLong = eprocds.Where(x => x.HESTKT == GuidOk).First().PTAG.Value;
                    oldLong = eprocds.Where(x => x.HESTKT == GuidOld).First().PTAG.Value;
                    Assert.True($"{okLong}" == $"{okPtagLong}");
                    Assert.True($"{oldLong}" == $"{oldPtagLong}");

                    await uow.Telemanagement.UnmarkAllWorkOrderDataForCleanupAsync(cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.AppendSelectQuery<M_EPROCD>();
                    eprocds = qb.Search<M_EPROCD>();

                    okLong = eprocds.Where(x => x.HESTKT == GuidOk).First().PTAG.Value;
                    Assert.True($"{okLong}" == $"{okPtagLong}");
                    Assert.True(!eprocds.Where(x => x.HESTKT == GuidOld).First().PTAG.HasValue);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact]
        public void WorkOrderV1Service_SearchForReport()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var service = BuildWorkOrderService(uow, null, null, null, null);

                    var filters = new WorkOrderV1Filters();
                    var searchSettings = new TrnSearchSettingsV1();
                    var webWorkOrders = service.SearchForWebApi(filters, searchSettings).Data.ConvertTo<List<WebWorkOrderV1>>();
                    Assert.NotEmpty(webWorkOrders);
                    Assert.True(webWorkOrders.Count > 1);

                    var reportSettings = new TrnReportSettingsV1();
                    var webWorkOrderReports = service.SearchForReport(filters, reportSettings).ToList();
                    Assert.NotEmpty(webWorkOrderReports);
                    Assert.True(webWorkOrderReports.Count == webWorkOrders.Count);

                    foreach (var webWorkOrderReport in webWorkOrderReports)
                    {
                        var webWorkOrder = webWorkOrders.Find(x => x.Id == webWorkOrderReport.Id);

                        Assert.True(webWorkOrder.RequestId == webWorkOrderReport.RequestId);
                        Assert.True(webWorkOrder.ExternalId == webWorkOrderReport.ExternalId);
                        Assert.True(webWorkOrder.MassiveWorkOrderId == webWorkOrderReport.MassiveWorkOrderId);
                        Assert.True(webWorkOrder.LinkedId == webWorkOrderReport.LinkedId);
                        Assert.True(webWorkOrder.ExternalActivityCode == webWorkOrderReport.ExternalActivityCode);
                        Assert.True(webWorkOrder.Code == webWorkOrderReport.Code);
                        Assert.True(webWorkOrder.Description == webWorkOrderReport.Description);
                        Assert.True(webWorkOrder.SupplyPointId == webWorkOrderReport.SupplyPointId);
                        Assert.True(webWorkOrder.SupplyPointCode == webWorkOrderReport.SupplyPointCode);
                        Assert.True(webWorkOrder.DeviceId == webWorkOrderReport.DeviceId);
                        Assert.True(webWorkOrder.DeviceSerialNumber == webWorkOrderReport.DeviceSerialNumber);
                        Assert.True(webWorkOrder.OperatorDescription == webWorkOrderReport.OperatorDescription);
                        Assert.True(webWorkOrder.ExternalCompanyCode == webWorkOrderReport.ExternalCompanyCode);
                        Assert.True(webWorkOrder.ErpCode == webWorkOrderReport.ErpCode);
                        Assert.True(webWorkOrder.ErpDescription == webWorkOrderReport.ErpDescription);
                        Assert.True(webWorkOrder.CreationDate == webWorkOrderReport.CreationDate);
                        Assert.True(webWorkOrder.RequestedStartDate == webWorkOrderReport.RequestedStartDate);
                        Assert.True(webWorkOrder.EndDate == webWorkOrderReport.EndDate);
                        Assert.True(webWorkOrder.StartDate == webWorkOrderReport.StartDate);
                        Assert.True(webWorkOrder.DueDate == webWorkOrderReport.DueDate);
                        Assert.True(webWorkOrder.Duration == webWorkOrderReport.Duration);
                        Assert.True(webWorkOrder.Status.HasDefinedValue() == webWorkOrderReport.Status.HasDefinedValue());
                        Assert.True(webWorkOrder.Status.Value == webWorkOrderReport.Status.Value);
                        Assert.True(webWorkOrder.Status.Description == webWorkOrderReport.Status.Description);
                        Assert.True(webWorkOrder.ExecutionMode.HasDefinedValue() == webWorkOrderReport.ExecutionMode.HasDefinedValue());
                        Assert.True(webWorkOrder.ExecutionMode.Value == webWorkOrderReport.ExecutionMode.Value);
                        Assert.True(webWorkOrder.ExecutionMode.Description == webWorkOrderReport.ExecutionMode.Description);
                        Assert.True(webWorkOrder.Service.HasDefinedValue() == webWorkOrderReport.Service.HasDefinedValue());
                        Assert.True(webWorkOrder.Service.Value == webWorkOrderReport.Service.Value);
                        Assert.True(webWorkOrder.Service.Description == webWorkOrderReport.Service.Description);
                        Assert.True(webWorkOrder.FailureInfo.Code == webWorkOrderReport.FailureInfo.Code);
                        Assert.True(webWorkOrder.Company.Id == webWorkOrderReport.Company.Id);
                        Assert.True(webWorkOrder.LastWorkOrderLog.Id == webWorkOrderReport.LastWorkOrderLog.Id);

                        var macroPhasesStringItems = webWorkOrder.MacroPhases.Select(x => $"{x.Kind.Description}:{x.Status.Description}").ToList();
                        var macroPhasesToString = string.Join("|", macroPhasesStringItems);

                        Assert.True(macroPhasesToString == webWorkOrderReport.MacroPhasesDescription);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact]
        public void GetCompaniesWithRetiEnergiaInterface()
        {
            string[] modulesToSearch = {
            MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem,
            MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem,
            };

            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                Func<IMdmUnitOfWork, List<string>> getCompaniesIdItemsMethod1 = uow => uow.Framework.SearchForCompanyIdsWithModulesEnabled(modulesToSearch, new TrnSearchSettingsV1());

                Func<IMdmUnitOfWork, List<string>> getCompaniesIdItemsMethod2 = uow =>
                {
                    var companiesIdItemsMethod2 = new List<string>();
                    foreach (var module in modulesToSearch)
                    {
                        List<CompanyMainInfoV1> companiesWithModuleEnabled = uow.Framework.SearchForCompaniesWithModuleEnabled(module, new TrnSearchSettingsV1());
                        if (companiesWithModuleEnabled != null && companiesWithModuleEnabled.Count > 0)
                        {
                            companiesIdItemsMethod2.AddRange(companiesWithModuleEnabled.Select(x => x.Id));
                        }
                    }
                    companiesIdItemsMethod2 = companiesIdItemsMethod2.DistinctBy(item => item).ToList();

                    return companiesIdItemsMethod2;
                };

                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "CFGNEG");

                    var idn1 = "0001";
                    var idn2 = "0002";
                    var idn3 = "0003";
                    var idn4 = "0004";
                    var sinfo1 = SampleDto.CreateSampleCompany(idn1, uow);
                    var sinfo2 = SampleDto.CreateSampleCompany(idn2, uow);
                    var sinfo3 = SampleDto.CreateSampleCompany(idn3, uow);
                    var sinfo4 = SampleDto.CreateSampleCompany(idn4, uow);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn1);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForEnelTwoBeat2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    int affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn1);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn1);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn1);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    var res1 = getCompaniesIdItemsMethod1(uow);
                    var res2 = getCompaniesIdItemsMethod2(uow);
                    Assert.Single(res1.Where(item => item == sinfo1.Id));
                    Assert.Equal(res1.Count, res2.Count);
                    foreach (var companyId in res1)
                        Assert.Contains(companyId, res2);

                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn2);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlanticaFieldOrderManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn2);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn2);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn2);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForZeccaLVNRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn2);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForIBMLVNRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    res1 = getCompaniesIdItemsMethod1(uow);
                    res2 = getCompaniesIdItemsMethod2(uow);
                    Assert.Single(res1.Where(item => item == sinfo1.Id));
                    Assert.Single(res1);
                    Assert.Equal(res1.Count, res2.Count);
                    foreach (var companyId in res1)
                        Assert.Contains(companyId, res2);

                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn3);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn3);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn3);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    res1 = getCompaniesIdItemsMethod1(uow);
                    res2 = getCompaniesIdItemsMethod2(uow);
                    Assert.Single(res1.Where(item => item == sinfo1.Id));
                    Assert.Single(res1.Where(item => item == sinfo3.Id));
                    Assert.Equal(2, res1.Count);
                    Assert.Equal(res1.Count, res2.Count);
                    foreach (var companyId in res1)
                        Assert.Contains(companyId, res2);

                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn4);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForAtlantica2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn4);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForZecca2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);
                    qb.Append("INSERT INTO CFGNEG(IDN, PARAM, VALPARAM) VALUES(@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn4);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ModuleCodeForIBM2GMeterRemoteManagementSystem);
                    qb.AddParam("VALPARAM", "X");
                    affectedRows = qb.Execute();
                    Assert.Equal(1, affectedRows);

                    res1 = getCompaniesIdItemsMethod1(uow);
                    res2 = getCompaniesIdItemsMethod2(uow);
                    Assert.Single(res1.Where(item => item == sinfo1.Id));
                    Assert.Single(res1.Where(item => item == sinfo3.Id));
                    Assert.Single(res1.Where(item => item == sinfo4.Id));
                    Assert.Equal(3, res1.Count);
                    Assert.Equal(res1.Count, res2.Count);
                    foreach (var companyId in res1)
                        Assert.Contains(companyId, res2);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task CMOEmptyCustomMessagesTestAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_CMD", "CFGNEG");

                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };

                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);
                    var mplg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append("select * from mse where idn=@IDN");
                    qb.AddParam("IDN", idn);
                    var mse = qb.Search<MSE>().Single();
                    SampleORM.CreateSampleM_PLGMSE(mplg, uow, kse: mse.KSE);

                    var msg1 = "MESS1";
                    var msg2 = "defMsg2";
                    var msg4 = "CUSTMSG4";
                    string msg5 = null;

                    qb.Append("insert into cfgneg (idn, param, valparam) values (@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2);
                    qb.AddParam("VALPARAM", msg2);
                    Assert.Equal(1, qb.Execute());

                    qb.Append("insert into cfgneg (idn, param, valparam) values (@IDN, @PARAM, @VALPARAM)");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("PARAM", MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5);
                    qb.AddParam("VALPARAM", msg5);
                    Assert.Equal(1, qb.Execute());

                    var customMessages = new List<string>() { msg1, null, "", msg4, null };
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .DeviceReprogrammingWithDeviceDisplayReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false, customMessages: customMessages);

                    var result = workOrderService.EnqueueForExternalApi(sampleRequest, true);

                    string workOrderId = result.Data.Id;

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    workOrderService.EnqueueForHes();

                    var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                    var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.DeviceDisplayReprogramming).First().Id);

                    string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                    var workOrderRequest = xmlRequest.DeserializeXml<WorkOrderActivityExecutionRequest>();
                    var display = workOrderRequest.Payload[0].MeterConfiguration.Display;
                    
                    var requestedCustomMessages = display.DisplayMessage.Where(item => item.Key.StartsWith("MESSAGE_")).Select(item => item.Value);

                    Assert.Equal(3, requestedCustomMessages.Count());
                    Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_1" && x.Value == msg1));
                    Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_2" && x.Value == msg2));
                    Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_4" && x.Value == msg4));

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task CMOEmptyCustomMessagesTestWithJsonFromRetiAsync(bool noMsg)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                var cancellationToken = CancellationToken.None;
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCD", "M_CMD", "CFGNEG");

                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };

                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);
                    var mplg = SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);

                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.Append("select * from mse where idn=@IDN");
                    qb.AddParam("IDN", idn);
                    var mse = qb.Search<MSE>().Single();
                    SampleORM.CreateSampleM_PLGMSE(mplg, uow, kse: mse.KSE);

                    string displayReprogrammingRawContent;
                    if (noMsg)
                        displayReprogrammingRawContent = "{\"engagedPowerT1\":3000,\"engagedPowerT2\":3000,\"engagedPowerT3\":3000,\"engagedPowerT4\":3000,\"engagedPowerT5\":3000,\"engagedPowerT6\":3000,\"availablePowerT1\":3300,\"availablePowerT2\":3300,\"availablePowerT3\":3300,\"availablePowerT4\":3300,\"availablePowerT5\":3300,\"availablePowerT6\":3300,\"maximumProducedPower\":30000,\"disconnectableSupply\":true,\"tariffCode\":\"\",\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_cal\",\"bidirectionalSupply\":true,\"reductionFactor\":100,\"supplyStatus\":\"Activated\",\"billingStartDate\":\"2021-12-01T00:00:00+01:00\",\"billingPeriodicity\":1,\"pegiCode\":\"\",\"deviceDisplayCode\":\"EDY2GB_2\",\"deviceDisplayCustomMessages\":[\"\",\"\",\"\",\"\",\"\"],\"deviceDisplayTraderDescription\":\"Engie\",\"deviceDisplayTraderPhoneNumber\":\"800800800\",\"deviceDisplayCustomerCode\":\"123456ABCD\",\"deviceDisplaySupplyContractStartDate\":\"1900-01-01T00:00:00+01:00\",\"deviceDisplayMessageMode\":\"Visualization\",\"tsen\":1,\"executionStrategyCode\":\"SecondGenerationElectricDevice\",\"currentBidirectionalSupply\":true,\"currentSupplyStatus\":\"Activated\",\"tariffConfigurations\":[{\"day\":\"Monday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Tuesday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Wednesday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Thursday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Friday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Saturday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Sunday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Holiday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"23:59:59\"}]}]}";
                    else
                        displayReprogrammingRawContent = "{\"engagedPowerT1\":3000,\"engagedPowerT2\":3000,\"engagedPowerT3\":3000,\"engagedPowerT4\":3000,\"engagedPowerT5\":3000,\"engagedPowerT6\":3000,\"availablePowerT1\":3300,\"availablePowerT2\":3300,\"availablePowerT3\":3300,\"availablePowerT4\":3300,\"availablePowerT5\":3300,\"availablePowerT6\":3300,\"maximumProducedPower\":30000,\"disconnectableSupply\":true,\"tariffCode\":\"\",\"loadProfileSamplingFrequency\":15,\"calendarCode\":\"it_cal\",\"bidirectionalSupply\":true,\"reductionFactor\":100,\"supplyStatus\":\"Activated\",\"billingStartDate\":\"2021-12-01T00:00:00+01:00\",\"billingPeriodicity\":1,\"pegiCode\":\"\",\"deviceDisplayCode\":\"EDY2GB_2\",\"deviceDisplayCustomMessages\":[\"MESSAGGIOPROMO01\",\"\",\"MESSAGGIOPROMO03\",\"\",\"MESSAGGIOPROMO05\"],\"deviceDisplayTraderDescription\":\"Engie\",\"deviceDisplayTraderPhoneNumber\":\"800800800\",\"deviceDisplayCustomerCode\":\"123456ABCD\",\"deviceDisplaySupplyContractStartDate\":\"1900-01-01T00:00:00+01:00\",\"deviceDisplayMessageMode\":\"Visualization\",\"tsen\":1,\"executionStrategyCode\":\"SecondGenerationElectricDevice\",\"currentBidirectionalSupply\":true,\"currentSupplyStatus\":\"Activated\",\"tariffConfigurations\":[{\"day\":\"Monday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Tuesday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Wednesday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Thursday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Friday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"08:00:00\"},{\"code\":\"1\",\"endTime\":\"19:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Saturday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"07:00:00\"},{\"code\":\"2\",\"endTime\":\"23:00:00\"},{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Sunday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"23:59:59\"}]},{\"day\":\"Holiday\",\"configurations\":[{\"code\":\"3\",\"endTime\":\"23:59:59\"}]}]}";

                    var customMessages = new List<string>();
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .DeviceReprogrammingWithDeviceDisplayReprogrammingCommandForSecondGenerationDeviceOfElectricService(false, false, customMessages: customMessages, jsonRawContent: displayReprogrammingRawContent);

                    var result = workOrderService.EnqueueForExternalApi(sampleRequest, true);

                    string workOrderId = result.Data.Id;

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    workOrderService.EnqueueForHes();

                    var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                    var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.DeviceDisplayReprogramming).First().Id);

                    string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                    var workOrderRequest = xmlRequest.DeserializeXml<WorkOrderActivityExecutionRequest>();
                    var display = workOrderRequest.Payload[0].MeterConfiguration.Display;

                    var requestedCustomMessages = display.DisplayMessage.Where(item => item.Key.StartsWith("MESSAGE_")).Select(item => item.Value);

                    if (noMsg)
                    {
                        Assert.Empty(requestedCustomMessages);
                    }
                    else
                    {
                        Assert.Equal(3, requestedCustomMessages.Count());
                        Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_1" && x.Value == "MESSAGGIOPROMO01"));
                        Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_3" && x.Value == "MESSAGGIOPROMO03"));
                        Assert.Single(display.DisplayMessage.Where(x => x.Key == "MESSAGE_5" && x.Value == "MESSAGGIOPROMO05"));
                    }

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        #region Skip

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_CreateSecondGenerationWorkOrderAndEnqueueForHesAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };

                    string idn = SampleORM.SampleIDN;
                    SampleDto.CreateSampleCompany(idn, uow);
                    SampleORM.CreateSampleM_PLG(MdmHesPluginKind.EnelTwoBeat, SampleEnelTwoBeat.SERVER_URL_2BUR, SampleORM.SampleUrlWsSecurityKeysInternalFake, uow, idn);
                    var spm = SampleDto.CreateSampleSupplyPointMeter(MdmServiceKind.Electric, uow);

                    //Enqueue

                    //ATT
                    //WorkOrderRequestV1 sampleRequest = WorkOrders
                    //                                    .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                    //                                    .SupplyActivationForSecondGenerationDeviceOfElectricService();

                    ////VOL
                    //WorkOrderRequestV1 sampleRequest = WorkOrders
                    //                                    .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                    //                                    .AccountTransferForSecondGenerationDeviceOfElectricService();

                    //DIS
                    WorkOrderRequestV1 sampleRequest = WorkOrders
                                                        .Request(MdmServiceKind.Electric, spm.SupplyPoint.Code, spm.Meter.SerialNumber, uow.Context.Data.Settings.Dto)
                                                        .SupplyDisconnectionForSecondGenerationDeviceOfElectricService();

                    var result = workOrderService.EnqueueForExternalApi(sampleRequest, true);

                    string workOrderId = result.Data.Id;

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    workOrderService.EnqueueForHes();

                    var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                    var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.SupplyDisconnection).First().Id);

                    string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> GetEnqueueForHesForExistingSecondGenerationWorkOrderData()
        {
            yield return new object[] { "7411b7b0-7862-5496-dac9-53c2663cabe9", CancellationToken.None };
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetEnqueueForHesForExistingSecondGenerationWorkOrderData))]
        public async Task WorkOrderService_EnqueueForHesForExistingSecondGenerationWorkOrderAsync(string requestId, CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };

                    var workOrderFilter = new WorkOrderV1Filters()
                    {
                        RequestId = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() { requestId } }
                    };

                    var result = workOrderService.SearchForWebApi(workOrderFilter, new TrnSearchSettingsV1());

                    var foundItems = result.Data.ConvertTo<List<WebWorkOrderV1>>();

                    var workOrderId = foundItems.FirstOrDefault().Id;

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    workOrderService.EnqueueForHes();

                    var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                    var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.First().Id);

                    string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Fact(Skip = "For debug use only")]
        public void WorkOrderService_EnqueueHesUpdateAddDeviceInHes()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);
                    SampleORM.CreateSampleUTEMMUMSE(MdmServiceKind.Electric, uow);

                    //Enqueue
                    WorkOrderRequestV1 sampleRequest = SampleDto.BuildSampleHesUpdateAddDeviceWorkOrderRequest(uow.Context.Data.Settings.Dto);

                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    var resultEnqueue = workOrderService.EnqueueForExternalApi(sampleRequest, false) as TrnDataOutcome<WorkOrderV1>;

                    /*WorkOrderV1 enqueuedItem = resultEnqueue.Data;

                    var resultSearch = workOrderService.LoadForApi(enqueuedItem.Id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;

                    WorkOrderV1 searchItem = resultSearch.Data.ConvertTo<WorkOrderV1>();*/

                    AssertTrue(resultEnqueue.Info.Status == TrnDataOutcomeStatus.Success);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_WorkFlowManagerAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                await workOrderService.WorkFlowManagerAsync(1000, 3, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_ValidateAndProcessIncomingRequestsWithoutTransactionsAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(0, 0, cancellationToken)
                       .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeDeviceReprogrammingMDMWWorkForceOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string rawCommand = new DiagnosticsResetElectricCommandContentV1() { }.SerializeAsJson(uow.Context);
                List<CommandContentV1> commands = new List<CommandContentV1>();
                commands.Add(new CommandContentV1() { Code = MdmCommandCode.DiagnosticsReset, Raw = rawCommand });
                string raw = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = commands

                }.SerializeAsJson(uow.Context);
                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.DeviceReprogramming,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DeviceSerialNumber = "08T4E5A7414012829",
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Spostamento semplice",
                    ExternalCompanyCode = "0025",
                    ExternalId = "Spostamento",
                    RequestId = "TESTDIAG",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",

                };

                var result = workOrderService.EnqueueForExternalApi(request, true);

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileActivityOutcome.ActivityCode = commands.FirstOrDefault()?.Code;
                tammMobileActivityOutcome.ExecutionTimestamp = DateTime.Now;

                tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileOutcome.Add(tammMobileActivityOutcome);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                };
                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(result.Data.Id, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.UpdateDeviceToHes).First().Id);

                string xml = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                var cancel = new WorkOrderUpdateStatusActionContentV1()
                {
                    Status = MdmWorkOrderRequestedStatus.Cancel
                };
                string rawCancel = cancel.SerializeAsJson(uow.Context);
                var cancelRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.UpdateStatus,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDCANCEL",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawCancel }
                };
                workOrderService.UpdateForExternalApi(cancelRequest);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndProcessDeviceReprogrammingMDMWRemoteWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                /*
                string rawCommand = new DeviceReprogrammingElectricCommandContentV1() {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    SupplyStatus = MdmSupplyStatus.Activated,     
                }.SerializeAsJson();
                List<CommandContentV1> commands = new List<CommandContentV1>();
                commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = rawCommand });
                string raw = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = commands

                }.SerializeAsJson();
                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.DeviceReprogramming,
                    Content = new WorkOrderContentV1() { Format = WebApi.Dto.TrnStringRawContentFormat.Json, Raw = raw },
                    DeviceSerialNumber = "08T4E5A7414012829",
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    ExternalActivityCode = "Riprogrammazione dispositivo",
                    ExternalCompanyCode = "0025",
                    ExternalId = "Riprogrammazione",
                    RequestId = "TESTRIPR",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",

                };*/


                string rawCommand = new FirmwareUpdateGasCommandContentV1()
                {
                    ActivationDate = DateTime.Now.AddDays(2),
                    DeviceFirmwareFileName = "test.bin"
                }.SerializeAsJson(uow.Context);
                List<CommandContentV1> commands = new List<CommandContentV1>();
                commands.Add(new CommandContentV1() { Code = MdmCommandCode.FirmwareUpdate, Raw = rawCommand });
                string raw = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = commands

                }.SerializeAsJson(uow.Context);
                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.DeviceReprogramming,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DeviceSerialNumber = "00450243",
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    ExternalActivityCode = "Riprogrammazione dispositivo",
                    ExternalCompanyCode = "0025",
                    ExternalId = "Riprogrammazione",
                    RequestId = "TESTRIPR",
                    Service = MdmServiceKind.Gas,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "00004100006461",

                };

                var result = workOrderService.EnqueueForExternalApi(request, false);

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var cancel = new WorkOrderUpdateStatusActionContentV1()
                {
                    Status = MdmWorkOrderRequestedStatus.Cancel
                };
                string rawCancel = cancel.SerializeAsJson(uow.Context);
                var cancelRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.UpdateStatus,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDCANCEL",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawCancel }
                };
                workOrderService.UpdateForExternalApi(cancelRequest);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndProcessDeviceDisplayLanguageReprogrammingTAMMRemoteWebWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = BuildIEnelTwoBeatV1Service(uowTB);

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string rawCommand = new DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1()
                {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    SupplyStatus = MdmSupplyStatus.Activated,
                    DeviceDisplayLanguage = MdmDeviceLanguage.de_DE,

                }.SerializeAsJson(uow.Context);
                List<CommandContentV1> commands = new List<CommandContentV1>();
                commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayLanguageReprogramming, Raw = rawCommand });
                string raw = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = commands

                }.SerializeAsJson(uow.Context);

                WebWorkOrderRequestV1 request = new WebWorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.DeviceReprogramming,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.Tamm,
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    ExternalActivityCode = "Cambio lingua",
                    ExternalCompanyCode = "0025",
                    ExternalId = "CambioLingua",
                    RequestId = "TESTRCL",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    DeviceSerialNumber = "18B4E5MA800002352",
                };
                var company = repoCompanies.Search(new CompanyV1Filters() { ExternalId = new TrnStringArrayFilter(request.ExternalCompanyCode) }, new TrnSearchSettingsV1() { MaxItems = 1 });

                request.CompanyId = company.First().Id;

                var supplyPointMeter = repoSupplyPointMeters.Search(new SupplyPointMeterV1Constraints() { Service = request.Service.Value }, new SupplyPointMeterV1Filters() { SerialNumber = new TrnStringFilter(request.DeviceSerialNumber), SupplyPointCode = new TrnStringFilter(request.SupplyPointCode) }, new TrnSearchSettingsV1() { MaxItems = 1 });

                request.SupplyPointId = supplyPointMeter.First().SupplyPoint.Id;
                request.DeviceId = supplyPointMeter.First().Meter.Id;

                var result = workOrderService.EnqueueForWebApi(request, true);

                string workOrderId = result.Data.Id;

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.First().Id);

                string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                Assert.Contains($"languageCode=\"{MdmDeviceLanguage.de_DE.GetDbValue()}\"", xmlRequest);

                Guid tkt = Guid.NewGuid();

                hesCommand.HesTicket = tkt;
                hesCommand.Status = MdmCommandStatus.Pending;
                hesCommand.RequestSentDate = DateTime.Now;
                hesCommand.RequestContent = new CommandRequestContentV1() { Address = "url test", Raw = "raw test", Target = MdmCommandRequestTarget.EnelTwoBeatEnterCMORequest };

                repoCommands.Update(hesCommand);

                string guid = tkt.ToString();
                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><ns2:enterCmoResponseList xmlns:ns2=\"http://twobeat.enel.com/entercmo/types/1.1\" ns2:requestListIdentifier=\"a52a5250-6ed7-417b-be0d-9ef3082dd9da\" ns2:responseStatus=\"OK\"><ns2:enterCmoResponse ns2:replyId=\"{guid}\" ns2:itemId=\"0\" ns2:result=\"OK\"/></ns2:enterCmoResponseList>";

                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterCmoResponseQueueName, Value = xmlResponse });

                hesCommand = repoCommands.LoadForInternalCommandHes(hesCommand.Id);

                AssertTrue(hesCommand.Status == MdmCommandStatus.Pending);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeInstallationMDMWWorkForceOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository();
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository();
                var repoCompanies = new CompanyV1DbRepository();
                IWorkOrderLogV1Service workOrderLogService = BuildWorkOrderLogService(uow);

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string raw = new WorkOrderInstallationElectricContentV1()
                {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    NumberOfTokenValidityDays = 33,
                }.SerializeAsJson(uow.Context);

                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.Installation,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Installazione",
                    ExternalCompanyCode = "0025",
                    ExternalId = "INS",
                    RequestId = "TESTINS",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    CreationStrategy = MdmWorkOrderCreationStrategy.Default
                };

                var result = workOrderService.EnqueueForExternalApi(request, false);
                string workOrderId = result.Data.Id;

                var logs = workOrderLogService.SearchForApi(new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileActivityOutcome.ActivityCode = request.Code;
                tammMobileActivityOutcome.ExecutionTimestamp = DateTime.Now;

                tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
                tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
                {
                    RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                    {
                        Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                        Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                    },
                    ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                    {
                        Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                        Value = "Bundle[mParcelledData.dataSize=532]",
                    }
                });
                tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
                {
                    Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                    DeviceCommunications = tammMobileDeviceCommunications,
                };
                tammMobileOutcome.Add(tammMobileActivityOutcome);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    InstalledDeviceSerialNumber = "08T4E5A7414012829",
                    Note = "Erp note",
                    WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                };

                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = workOrderId,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.AddDeviceToHes).First().Id);

                string xml = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                var queueCommands = workOrderService.EnqueueForHes();

                var searchResult = workOrderService.SearchForWebApi(new WorkOrderV1Filters() { Id = new TrnStringFilter(workOrderId) }, new TrnSearchSettingsV1());
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeRemovalMDMWWorkForceOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository();
                var repoSupplyPoints = new SupplyPointV1DbRepository();
                var repoCompanies = new CompanyV1DbRepository();
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin) { UnitOfWork = uowTB };

                IWorkOrderLogV1Service workOrderLogService = BuildWorkOrderLogService(uow);

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string raw = new WorkOrderRemovalElectricContentV1()
                {
                    NumberOfTokenValidityDays = 33,
                }.SerializeAsJson(uow.Context);

                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.Removal,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Rimozione",
                    ExternalCompanyCode = "0025",
                    ExternalId = "INS",
                    RequestId = "TESTRIM",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    DeviceSerialNumber = "18B4E5MA800002352",

                };

                var result = workOrderService.EnqueueForExternalApi(request, false);

                string workOrderId = result.Data.Id;

                var logs = workOrderLogService.SearchForApi(new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId }, new WorkOrderLogV1Filters(), new TrnSearchSettingsV1());

                var extendedWorkOrder = workOrderService.LoadForExtendedWebApi(workOrderId, new TrnSearchSettingsV1());
                var searchResult = workOrderService.SearchForWebApi(new WorkOrderV1Filters() { Id = new TrnStringFilter(workOrderId) }, new TrnSearchSettingsV1());

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                var tammMobileActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileActivityOutcome.ActivityCode = request.Code;
                tammMobileActivityOutcome.ExecutionTimestamp = DateTime.Now;

                tammMobileActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                tammMobileActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                tammMobileActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                var tammMobileDeviceCommunications = new List<TammMobileDeviceCommunicationV1>();
                tammMobileDeviceCommunications.Add(new TammMobileDeviceCommunicationV1()
                {
                    RequestRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                    {
                        Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                        Value = "Bundle[{K2_BUNDLE=Bundle[{FIELD_K2=MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==}], JWT_TOKEN=eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg4NDE1MDA1LCJpYXQiOjE1ODQwOTUwMDV9.Q09bucnivqQBnr-kVuqj-a1gVsf9E0RjbJrAdKjjQegfF3bbkqLBBWhKYl-VMhD4U9q_eKtdC8WesQ-0fzW1glp-npSyTGNNcKa4Hi-GwAIzSiB4ItCo48gt5-fEtGW0F9UOWPxptMjVy9kpUBlBbrGlmBQaWysn4lxsoNbvjvufmZHTjo3sAYb6dKS_Bsyg9wHhWOaanBKlu09Rjpvi_lbmWeDKRnMwSjSP3542w27ZFKxtIrWK8xOe_WvJs0yBzO5WjHlh1mGn_McEman_yuCBav3MMxcm-8Djk7XGERHlNtQCL1B1ZkuXdDJDg7iQeWmrLGqahqtf_yUl9Rp8HLvogsK0vuB49UucmhjfVBw9B8E-sOV8lPcIFVX4U5JsSTEfdNyxxG07hVxBvfTM1tFSkl_9TMwZEnpkvh_ulocjwe1RdhELDxbANMeRr38-IcOomq1A6WGLRMThmIgQJOhTDZVja1P-eUBp0M504S2cvJD4ymR2ie7MHys1UGYdlaIuPtgBab2CUi_rvw525b2n78YZA5KwgT_A9GCM94dLrlhEQ_MdLPCNSMxMak2sxV4UdXEiTloSIA5iwrRh1tUKLJV5I-OWewVsfrxLf4SDj6SNcxDtiPF5rfIhipEP8-stE89o4BK5xTV1zEfWkUclWhx_aOn4dWpv0olQqnA, COMMAND=RIM, METER_EXT=Bundle[{METER_SERIAL_NUMBER=14091854, METER_CODE=08T4E5A24}], SEND_DATA_TO=eu.terranovasoftware.tammmobile.enel.smpr.receiver}]",
                    },
                    ResponseRawContent = new TammMobileDeviceCommunicationStringRawContentV1()
                    {
                        Format = TammMobileDeviceCommunicationStringRawContentFormat.Wide,
                        Value = "Bundle[mParcelledData.dataSize=532]",
                    }
                });
                tammMobileActivityOutcome.DeviceCommunicationSession = new TammMobileDeviceCommunicationSessionV1()
                {
                    Protocol = TammMobileDeviceProtocolKind.EnelSmpr,
                    DeviceCommunications = tammMobileDeviceCommunications,
                };
                tammMobileOutcome.Add(tammMobileActivityOutcome);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    RemovedDeviceSerialNumber = "08T4E5A7414012829",
                    Note = "Erp note",
                    WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                };

                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = workOrderId,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes).First().Id);

                string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                Guid tkt = Guid.NewGuid();

                hesCommand.HesTicket = tkt;
                hesCommand.Status = MdmCommandStatus.Pending;
                hesCommand.RequestSentDate = DateTime.Now;
                hesCommand.RequestContent = new CommandRequestContentV1() { Address = "url test", Raw = "raw test", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest };

                repoCommands.Update(hesCommand);

                string guid = tkt.ToString();
                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:result=\"FAILED\" d1p1:errorCode=\"GE08\" d1p1:errorReason=\"Meter removed   \" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterMeterResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var wo = workOrderService.LoadForApi(workOrderId, new TrnSearchSettingsV1());
                workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());
                logs = workOrderLogService.SearchForApi(new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId }, new WorkOrderLogV1Filters() { }, new TrnSearchSettingsV1());
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndProcessDataReadingMDMMRemoteMassiveWorkOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string raw = new WorkOrderDataReadingElectricContentV1()
                {
                    Code = MdmDataReadingCode.Totalizers,
                    Criteria = MdmDataReadingFilterMode.Billing,
                    BillingPeriod = MdmDataReadingBillingPeriod.Last,
                }.SerializeAsJson(uow.Context);

                var woRequest = new List<WorkOrderRequestMainInfoV1>();
                woRequest.Add(new WorkOrderRequestMainInfoV1() { /*DeviceSerialNumber = "08T4E5A7414012829"*/DeviceSerialNumber = "18B4E5MA800002352", SupplyPointCode = "IT017E90000054", RequestId = "MASSIVEID" });

                MassiveWorkOrderRequestV1 request = new MassiveWorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.DataReading,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaReadings,
                    ExecutionMode = MdmWorkOrderExecutionMode.Remote,
                    ExternalCompanyCode = "0025",
                    ExternalId = "RRO odl",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    WorkOrderRequests = woRequest,
                };

                var result = workOrderService.EnqueueForMassiveExternalApi(request);

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                workOrderService.EnqueueForHes();

                var workOrderCommands = repoCommands.SearchForWorkOrder(result.Data.FirstOrDefault().DataItem.Id, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.TotalizersReading).First().Id);

                string xml = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterRRORequest_1_0, uow.Context);

                var cancel = new WorkOrderUpdateStatusActionContentV1()
                {
                    Status = MdmWorkOrderRequestedStatus.Cancel
                };

                string rawCancel = cancel.SerializeAsJson(uow.Context);
                var cancelRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.UpdateStatus,
                    ErpCode = request.ErpCode,
                    Id = result.Data.FirstOrDefault().DataItem.Id,
                    RequestId = "IDCANCEL",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawCancel }
                };
                workOrderService.UpdateForExternalApi(cancelRequest);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeUnplannedSubstitutionMDMWWorkForceOrderAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository();
                var repoSupplyPoints = new SupplyPointV1DbRepository();
                var repoCompanies = new CompanyV1DbRepository();
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin) { UnitOfWork = uowTB };

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string raw = new WorkOrderUnplannedSubstitutionElectricContentV1()
                {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    NumberOfTokenValidityDays = 33,

                }.SerializeAsJson(uow.Context);

                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.UnplannedSubstitution,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Sostituzione opp.",
                    ExternalCompanyCode = "0025",
                    ExternalId = "SOSTOPP",
                    RequestId = "TESTSOSTOPP",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    DeviceSerialNumber = "18B4E5MA800002352",
                };

                var result = workOrderService.EnqueueForExternalApi(request, false);

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                List<TammMobileActivityOutcomeV1> tammMobileOutcome = new List<TammMobileActivityOutcomeV1>();
                var tammMobileRemovalActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileRemovalActivityOutcome.ActivityCode = MdmWorkOrderCode.Removal;
                tammMobileRemovalActivityOutcome.ExecutionTimestamp = DateTime.Now;

                tammMobileRemovalActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                tammMobileRemovalActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                tammMobileRemovalActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileRemovalActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileOutcome.Add(tammMobileRemovalActivityOutcome);

                var tammMobileInstallationActivityOutcome = new TammMobileActivityOutcomeV1();
                tammMobileInstallationActivityOutcome.ActivityCode = MdmWorkOrderCode.Installation;
                tammMobileInstallationActivityOutcome.ExecutionTimestamp = DateTime.Now;

                tammMobileInstallationActivityOutcome.DeviceData = new TammMobileActivityDeviceDataV1();
                tammMobileInstallationActivityOutcome.DeviceData.Parameters = new TammMobileDeviceParametersV1();

                tammMobileInstallationActivityOutcome.DeviceData.Parameters.ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileInstallationActivityOutcome.DeviceData.Parameters.StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = TammMobileStatusWordStringRawContentFormat.Enel,
                    Value = "000000000",
                };
                tammMobileOutcome.Add(tammMobileInstallationActivityOutcome);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    RemovedDeviceSerialNumber = "18B4E5MA800002352",
                    InstalledDeviceSerialNumber = "08T4E5A7414012829",
                    Note = "Erp note",
                    WorkForceResult = ASCIIEncoding.UTF8.GetBytes(tammMobileOutcome.SerializeAsJson(uow.Context)),
                };

                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(result.Data.Id, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes).First().Id);

                string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterMeterRequest_1_0, uow.Context);
                string guid = "";
                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:result=\"OK\" d1p1:errorCode=\"GE08\" d1p1:errorReason=\"Meter removed\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterMeterResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                workOrderCommands = repoCommands.SearchForWorkOrder(result.Data.Id, new TrnSearchSettingsV1());
                hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.AddDeviceToHes).First().Id);

                string xml = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterMeterRequest_1_0, uow.Context);
                guid = "";
                xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:result=\"OK\" d1p1:errorCode=\"GE08\" d1p1:errorReason=\"Meter removed\" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterMeterResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                workOrderCommands = repoCommands.SearchForWorkOrder(result.Data.Id, new TrnSearchSettingsV1());
                hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.MeasurementReprogramming).First().Id);

                xml = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.EnterLPRequest_1_0, uow.Context);
                guid = "";
                xmlResponse = $"<? xml version =\"1.0\" encoding=\"utf-8\"?>\r\n<enterLpResponseListEnterLpResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:itemId=\"0\" d1p1:result=\"OK\" xmlns:d1p1=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterLpResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeUnplannedSubstitutionMDMWWorkForceOrderWithoutTammMobileOutcomeAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository();
                var repoSupplyPoints = new SupplyPointV1DbRepository();
                var repoCompanies = new CompanyV1DbRepository();
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin) { UnitOfWork = uowTB };

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                IWorkOrderLogV1Service workOrderLogService = BuildWorkOrderLogService(uow);

                string raw = new WorkOrderUnplannedSubstitutionElectricContentV1()
                {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    NumberOfTokenValidityDays = 33,

                }.SerializeAsJson(uow.Context);
                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.UnplannedSubstitution,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Sostituzione opp.",
                    ExternalCompanyCode = "0025",
                    ExternalId = "SOSTOPP",
                    RequestId = "TESTSOSTOPP",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    DeviceSerialNumber = "18B4E5MA800002352",

                };

                var result = workOrderService.EnqueueForExternalApi(request, false);

                string workOrderId = result.Data.Id;

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    RemovedDeviceSerialNumber = "18B4E5MA800002352",
                    InstalledDeviceSerialNumber = "08T4E5A7414012829",
                    Note = "Erp note",
                    WorkForceResult = null,
                };
                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes).First().Id);

                string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                Guid tkt = Guid.NewGuid();

                hesCommand.HesTicket = tkt;
                hesCommand.Status = MdmCommandStatus.Pending;
                hesCommand.RequestSentDate = DateTime.Now;
                hesCommand.RequestContent = new CommandRequestContentV1() { Address = "url test", Raw = "raw test", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest };

                repoCommands.Update(hesCommand);

                string guid = tkt.ToString();
                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:result=\"OK\" d1p1:errorCode=\"GE08\" d1p1:errorReason=\"Meter removed   \" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterMeterResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var wo = workOrderService.LoadForApi(workOrderId, new TrnSearchSettingsV1());
                workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());
                var logs = workOrderLogService.SearchForApi(new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId }, new WorkOrderLogV1Filters() { }, new TrnSearchSettingsV1());
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_EnqueueAndFinalizeExpiredUnplannedSubstitutionMDMWWorkForceOrderWithoutTammMobileOutcomeAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository();
                var repoSupplyPoints = new SupplyPointV1DbRepository();
                var repoCompanies = new CompanyV1DbRepository();
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin) { UnitOfWork = uowTB };

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                IWorkOrderLogV1Service workOrderLogService = BuildWorkOrderLogService(uow);

                string raw = new WorkOrderUnplannedSubstitutionElectricContentV1()
                {
                    AvailablePowerT1 = 5000,
                    AvailablePowerT2 = 5000,
                    AvailablePowerT3 = 5000,
                    AvailablePowerT4 = 5000,
                    AvailablePowerT5 = 5000,
                    AvailablePowerT6 = 5000,
                    BidirectionalSupply = false,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 5000,
                    EngagedPowerT2 = 5000,
                    EngagedPowerT3 = 5000,
                    EngagedPowerT4 = 5000,
                    EngagedPowerT5 = 5000,
                    EngagedPowerT6 = 5000,
                    ReductionFactor = 100,
                    NumberOfTokenValidityDays = 33,

                }.SerializeAsJson(uow.Context);
                WorkOrderRequestV1 request = new WorkOrderRequestV1()
                {
                    //10.0.0.59 twsUraGelsia
                    Code = MdmWorkOrderCode.UnplannedSubstitution,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = raw },
                    DueDate = DateTime.Now.AddDays(2),
                    ErpCode = MdmErpCode.TerranovaWorkForce,
                    ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                    ExternalActivityCode = "Sostituzione opp.",
                    ExternalCompanyCode = "0025",
                    ExternalId = "SOSTOPP",
                    RequestId = "TESTSOSTOPP",
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    SupplyPointCode = "IT017E90000054",
                    DeviceSerialNumber = "18B4E5MA800002352",
                };

                var result = workOrderService.EnqueueForExternalApi(request, false);

                string workOrderId = result.Data.Id;

                await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var wo = repoWorkOrders.Load(workOrderId);
                wo.DueDate = DateTime.Now.AddDays(-1);
                repoWorkOrders.Update(wo);

                await workOrderService.ApplyStrategyForExpiredWorkOrdersAsync(100, 1, cancellationToken)
                    .ConfigureAwait(false);

                var finalize = new WorkOrderFinalizeActionContentV1()
                {
                    FinalizeDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    Outcome = true,
                    RemovedDeviceSerialNumber = "18B4E5MA800002352",
                    InstalledDeviceSerialNumber = "08T4E5A7414012829",
                    Note = "Erp note",
                    WorkForceResult = null,
                };
                string rawFinalize = finalize.SerializeAsJson(uow.Context);
                var finalizeRequest = new WorkOrderActionRequestV1()
                {
                    Action = MdmWorkOrderActionKind.Finalize,
                    ErpCode = request.ErpCode,
                    Id = result.Data.Id,
                    RequestId = "IDFINALIZE",
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawFinalize }
                };
                workOrderService.UpdateForExternalApi(finalizeRequest);

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                var workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());

                var hesCommand = repoCommands.LoadForInternalCommandHes(workOrderCommands.Where(x => x.Code == MdmCommandCode.RemoveDeviceFromHes).First().Id);

                string xmlRequest = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageElectric(hesCommand, EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequest2009_01_01, uow.Context);

                Guid tkt = Guid.NewGuid();

                hesCommand.HesTicket = tkt;
                hesCommand.Status = MdmCommandStatus.Pending;
                hesCommand.RequestSentDate = DateTime.Now;
                hesCommand.RequestContent = new CommandRequestContentV1() { Address = "url test", Raw = "raw test", Target = MdmCommandRequestTarget.EnelTwoBeatEnterMeterRequest };

                repoCommands.Update(hesCommand);

                string guid = tkt.ToString();
                string xmlResponse = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<enterMeterResponse xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:replyId=\"{guid}\" d1p1:result=\"OK\" d1p1:errorCode=\"GE08\" d1p1:errorReason=\"Meter removed   \" xmlns:d1p1=\"http://twobeat.enel.com/entermeter/types/1.0\" xmlns=\"http://twobeat.enel.com/entermeter/types/1.0\" />";
                svcEnelTwoBeat.ParseEnterResponse(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.EnterMeterResponseQueueName, Value = xmlResponse });

                await workOrderService.WorkFlowManagerAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);

                wo = repoWorkOrders.Load(workOrderId);
                workOrderCommands = repoCommands.SearchForWorkOrder(workOrderId, new TrnSearchSettingsV1());
                var logs = workOrderLogService.SearchForApi(new WorkOrderLogV1Constraints() { WorkOrderId = workOrderId }, new WorkOrderLogV1Filters() { }, new TrnSearchSettingsV1());
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_CheckForExpiredAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                await workOrderService.ApplyStrategyForExpiredWorkOrdersAsync(100, 1, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "With no transaction, skipped to avoid creating rows on database")]
        [InlineData("0025", "IT250E30025941", "19B4E5LA800002183", MdmWorkOrderCode.SupplyActivation)]
        [InlineData("0025", "IT250E32462302", "04E1E5A2111283676", MdmWorkOrderCode.AccountTransfer)]
        [InlineData("0025", "0000017E06000123", "08T4E5A7414012829", MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.MeasurementReprogramming)]
        [InlineData("0025", "0000017E06000123", "08T4E5A7414012829", MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.LoadProfileReprogramming)]
        public void WorkOrderService_EnqueueWorkOrder(string externalCompanyCode, string supplyPointCode, string meterSerialNumber, string workOrderCode, string mdmCommandCode = null)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                string requestId = Guid.NewGuid().ToString();

                string jsonRawContent = null;

                MdmWorkOrderExecutionMode executionMode = MdmWorkOrderExecutionMode.WorkForce;

                switch (workOrderCode)
                {
                    case MdmWorkOrderCode.ContractDataVariations:
                        var vdc = SampleEnelTwoBeat.BuildWorkOrder_ContractDataVariationsElectric();
                        jsonRawContent = vdc.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.AccountTransfer:
                        var vol = SampleEnelTwoBeat.BuildWorkOrder_AccountTransferElectric();
                        jsonRawContent = vol.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.DeviceReprogramming:
                        if (mdmCommandCode.IsNullOrWhiteSpace())
                        {
                            mdmCommandCode = MdmCommandCode.DeviceReprogramming;
                        }

                        switch (mdmCommandCode)
                        {
                            case MdmCommandCode.DeviceReprogramming:
                                var rip = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_Generic(uow.Context);
                                jsonRawContent = rip.SerializeAsJson(uow.Context);
                                break;

                            case MdmCommandCode.LoadProfileReprogramming:
                                var loadProfiles = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_LoadProfiles(uow.Context);
                                jsonRawContent = loadProfiles.SerializeAsJson(uow.Context);
                                executionMode = MdmWorkOrderExecutionMode.Remote;
                                break;
                            case MdmCommandCode.MeasurementReprogramming:
                                var measures = SampleEnelTwoBeat.BuildWorkOrder_DeviceReprogrammingElectric_Measurements(uow.Context);
                                jsonRawContent = measures.SerializeAsJson(uow.Context);
                                executionMode = MdmWorkOrderExecutionMode.Remote;
                                break;
                        }

                        break;
                    case MdmWorkOrderCode.SupplyActivation:
                        var att = SampleEnelTwoBeat.BuildWorkOrder_SupplyActivationElectric();
                        jsonRawContent = att.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.SupplyDisconnection:
                        var dis = SampleEnelTwoBeat.BuildWorkOrder_SupplyDisconnectionElectric();
                        jsonRawContent = dis.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.SupplyReductionForArrearage:
                        var rpm = SampleEnelTwoBeat.BuildWorkOrder_SupplyReductionForArrearageElectric();
                        jsonRawContent = rpm.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                        var dpm = SampleEnelTwoBeat.BuildWorkOrder_SupplyDisconnectionForArrearageElectric();
                        jsonRawContent = dpm.SerializeAsJson(uow.Context);
                        break;
                    case MdmWorkOrderCode.SupplyActivationPostArrearage:
                        var apm = SampleEnelTwoBeat.BuildWorkOrder_SupplyActivationPostArrearageElectric();
                        jsonRawContent = apm.SerializeAsJson(uow.Context);
                        break;
                    default:
                        AssertTrue(false, $"MdmWorkOrderCode {workOrderCode} cannot be tested yet!");
                        break;
                }

                WorkOrderRequestV1 woReq = SampleEnelTwoBeat.BuildWorkOrderRequest(requestId, MdmErpCode.TerranovaWorkForce, supplyPointCode, meterSerialNumber, externalCompanyCode, workOrderCode, jsonRawContent, executionMode);

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                var resultEnqueue = workOrderService.EnqueueForExternalApi(woReq, false) as TrnDataOutcome<WorkOrderV1>;

                WorkOrderV1 enqueuedItem = resultEnqueue.Data;

                var resultSearch = workOrderService.LoadForApi(enqueuedItem.Id, new TrnSearchSettingsV1()) as TrnDataOutcome<TrnDto>;

                WorkOrderV1 searchItem = resultSearch.Data.ConvertTo<WorkOrderV1>();

                AssertTrue(searchItem != null && searchItem.RequestId == requestId);
            }
        }

        public static IEnumerable<object[]> GetEnqueueWorkOrdersForHesData()
        {
            yield return new object[] { "00D4", CancellationToken.None };
        }

        [Theory(Skip = "With no transaction, skipped to avoid creating rows on DataBase"), MemberData(nameof(GetEnqueueWorkOrdersForHesData))]
        public async Task WorkOrderService_EnqueueWorkOrdersForHesAsync(string companyInternalId)
        {
            CancellationToken cancellationToken = CancellationToken.None;

            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                //uow.Transactional(inTransaction =>
                //{
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                SampleEnelTwoBeat.BuildCommandV1HesEnelTwoBeatRepository(new CompanyV1() { InternalId = companyInternalId }, uow);

                var commands = workOrderService.EnqueueForHes();

                ConcurrentQueue<QueueCommandV1> sendQueue = new ConcurrentQueue<QueueCommandV1>();
                using (EnelTwoBeatQueuesV1UnitOfWork uowQueues = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, sendQueue))
                {
                    uowQueues.StartSending(true);

                    commands.Each(x => sendQueue.Enqueue(x));

                    while (!sendQueue.IsEmpty)
                    {
                        await Task.Delay(5000, CancellationToken.None)
                            .ConfigureAwait(false);
                    }

                    uowQueues.StopAll();
                }
                //inTransaction.Cancel = true;
                //});
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_NotifyWorkOrdersForErpAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    await workOrderService.NotifyOutcomeToRetiEnergiaAsync(10, 5, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_NotifyWorkOrdersToTerranovaWorkForceAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);
                string token = uow.Framework.GetEipAuthToken();
                List<InternalWorkOrderV1> workOrders = repoWorkOrders.Search(new InternalWorkOrderV1Filters() { RequestId = new TrnStringArrayFilter("00D4,000025") }, new TrnSearchSettingsV1() { MaxItems = 2 });
                await workOrderService.NotifyOutcomeToTerranovaWorkForceAsync(token, workOrders, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_ValidateIncomingRequestsAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(1000, 1, cancellationToken)
                        .ConfigureAwait(false);

                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        private class ByteArrayClass
        {
            public byte[] bVal { get; set; }
        }

        [Fact(Skip = "For debug use only")]
        public void WorkOrderService_DecodeWorkForceResult()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                string finalize = "W3siYWN0aXZpdHlDb2RlIjoiRGV2aWNlUmVwcm9ncmFtbWluZyIsImV4ZWN1dGlvblRpbWVzdGFtcCI6IjIwMjEtMDEtMThUMTY6MzI6MDArMDE6MDAiLCJ3b3JrT3JkZXIiOnsiY29tcGFueUlkIjoiZlVrT1RCRS1NQWtxSUNra05RIiwiZXh0ZXJuYWxJZCI6IjAwSjkwMDAwOTYiLCJjb2RlIjoiRGV2aWNlUmVwcm9ncmFtbWluZyIsInN1cHBseVBvaW50Q29kZSI6IklUMjUyRTMwMTc1ODY1Iiwic2VydmljZSI6IkVsZWN0cmljIn0sInJlc3VsdCI6MSwiZGV2aWNlRGF0YSI6eyJtb2RlbENvZGUiOiJFTkVMXzJHX0dFVElTIiwiaGVzUHJvdG9jb2xDb2RlIjoiRW5lbEdldGlzIiwibWFudWZhY3R1cmVyIjoiRU5FTCIsInBhcmFtZXRlcnMiOnsic2VyaWFsTnVtYmVyIjoiMjBCNEU1TUE4MDAwMDcwOTMiLCJkZXZpY2VJZCI6ImQwNDIyODAwMWJiNSIsInN0YXR1c1dvcmQiOnsiZm9ybWF0IjoiRW5lbCIsInZhbHVlIjoiMTAwMDAxMDAxMTAwMDAwMCJ9LCJleHRlbmRlZFN0YXR1c1dvcmQiOnsiZm9ybWF0IjoiRW5lbCIsInZhbHVlIjoiMDAwMDAwMDAwMDAwMDAwMCJ9LCJod1ZlcnNpb24iOiJtQTEwNzciLCJzd1ZlcnNpb24iOiIwNSIsImZpeGVkU3dWZXJzaW9uIjoiMTIifSwiZGF0YSI6eyJjdXJyZW50UmVhZGluZ3MiOnsidGltZXN0YW1wIjoiMjAyMS0wMS0xOFQxNjozMjowMCswMTowMCIsImFjdGl2ZUVuZXJneVQxIjoxODc5MDEuMCwicmVhY3RpdmVFbmVyZ3lUMSI6NDYyNzguMCwiYWN0aXZlUGVha1Bvd2VyVDEiOjM4OTIuMCwiYWN0aXZlRW5lcmd5VDIiOjE1MjczOS4wLCJyZWFjdGl2ZUVuZXJneVQyIjo0ODI2NS4wLCJhY3RpdmVQZWFrUG93ZXJUMiI6MzI0NC4wLCJhY3RpdmVFbmVyZ3lUMyI6MjcyMjU4LjAsInJlYWN0aXZlRW5lcmd5VDMiOjg4OTk4LjAsImFjdGl2ZVBlYWtQb3dlclQzIjozMTkyLjAsImFjdGl2ZUVuZXJneVQ0IjowLjAsInJlYWN0aXZlRW5lcmd5VDQiOjAuMCwiYWN0aXZlUGVha1Bvd2VyVDQiOjAuMCwiYWN0aXZlRW5lcmd5VDUiOjAuMCwicmVhY3RpdmVFbmVyZ3lUNSI6MC4wLCJhY3RpdmVQZWFrUG93ZXJUNSI6MC4wLCJhY3RpdmVFbmVyZ3lUNiI6MC4wLCJyZWFjdGl2ZUVuZXJneVQ2IjowLjAsImFjdGl2ZVBlYWtQb3dlclQ2IjowLjAsImFjdGl2ZUVuZXJneSI6NjEyODk4LjAsInJlYWN0aXZlRW5lcmd5IjoxODM1NDEuMCwiYWN0aXZlUGVha1Bvd2VyIjozODkyLjB9LCJsYXN0QmlsbGluZ1JlYWRpbmdzIjp7fX19LCJwcm9ncmFtbWluZ1BhcmFtZXRlcnMiOnsic3VwcGx5UG9pbnRDb2RlIjoiSVQyNTJFMzAxNzU4NjUiLCJhdmFpbGFibGVQb3dlclQxIjo2NjAwLCJhdmFpbGFibGVQb3dlclQyIjo2NjAwLCJhdmFpbGFibGVQb3dlclQzIjo2NjAwLCJhdmFpbGFibGVQb3dlclQ0Ijo2NjAwLCJhdmFpbGFibGVQb3dlclQ1Ijo2NjAwLCJhdmFpbGFibGVQb3dlclQ2Ijo2NjAwLCJlbmdhZ2VkUG93ZXJUMSI6NjAwMCwiZW5nYWdlZFBvd2VyVDIiOjYwMDAsImVuZ2FnZWRQb3dlclQzIjo2MDAwLCJlbmdhZ2VkUG93ZXJUNCI6NjAwMCwiZW5nYWdlZFBvd2VyVDUiOjYwMDAsImVuZ2FnZWRQb3dlclQ2Ijo2MDAwLCJyZWR1Y3Rpb25GYWN0b3IiOjEwMCwiYXV0b21hdGljU3VwcGx5QnJlYWsiOnRydWUsInRhcmlmZkNvZGUiOiJFRFlNM0ZNIiwiYmlkaXJlY3Rpb25hbFN1cHBseSI6ZmFsc2V9LCJkZXZpY2VDb21tdW5pY2F0aW9uU2Vzc2lvbiI6eyJkZXZpY2VDb21tdW5pY2F0aW9ucyI6W3sicmVxdWVzdFJhd0NvbnRlbnQiOnsiZm9ybWF0IjoiV2lkZSIsInZhbHVlIjoiQnVuZGxlW3tNRUFTVVJFTUVOVF9QT0lOVF9SRVE9QnVuZGxlW3tTVVBQTFlfUE9JTlRfSUQ9SVQyNTJFMzAxNzU4NjUsIFBPV0VSX0FWQUlMQUJMRV8xPTY2MDAuMCwgUE9XRVJfQVZBSUxBQkxFXzI9NjYwMC4wLCBQT1dFUl9BVkFJTEFCTEVfMz02NjAwLjAsIFBPV0VSX0FWQUlMQUJMRV80PTY2MDAuMCwgUE9XRVJfQVZBSUxBQkxFXzU9NjYwMC4wLCBQT1dFUl9BVkFJTEFCTEVfNj02NjAwLjAsIFBPV0VSX0NPTlRSQUNUVUFMXzE9NjAwMC4wLCBQT1dFUl9DT05UUkFDVFVBTF8yPTYwMDAuMCwgUE9XRVJfQ09OVFJBQ1RVQUxfMz02MDAwLjAsIFBPV0VSX0NPTlRSQUNUVUFMXzQ9NjAwMC4wLCBQT1dFUl9DT05UUkFDVFVBTF81PTYwMDAuMCwgUE9XRVJfQ09OVFJBQ1RVQUxfNj02MDAwLjB9XSwgVEFSSUZGPUJ1bmRsZVt7VEFSSUZGX0NPREU9RURZTTNGTSwgU1VQUExZX0RJUj1NfV0sIFRSQURFUj1CdW5kbGVbe31dLCBLMl9CVU5ETEU9QnVuZGxlW3tGSUVMRF9LMj1aUVZ6R0svWFJObnZLK1FDcy9CSFRTcVNVQWYwUWpHYk1SM1gwTUVHWFR4bmRsWEhhRGdRUDVXMTQ4aTd3UzNpcWo5OHpyMmNRSDViU0R2MlptUVVwWDljeGs0c0wxTXVpV2ZPTUoxUC93dG1SNWMzM2R2N3RoeHcwREh1UEdEZGZMYitTdStBaFpoVC9wQWNMeXV4L0pmVVBlL2MvTkhXeXZyMTRiSTVtWHQrWWhod1ZHYSthbk1rSTEzU2hkODZJSElMa1M2TU42QWI4RlJqK1l3ak1PVlRVL0FVZWRKYmQyYkJwVkxuamxVdDB2anpQR3g1N2NGdkNYRzFVcnZmZnJaVWkzeVRZZ0drWXh2NUFwNml3dlZoaEI4eHVlTnhGZUJudEVZWWVLL2hhUlh3L1RkWlZNZ1ZLTXIyZHMyajNicTk0S3cza1I1d0lHY0RLWTZ1SkE9PX1dLCBTVVBQTFlfUkVRPUJ1bmRsZVt7UkVEVUNUSU9OX0ZBQ1RPUj0xMDAsIEZMR19CUkVBS0VSPTB9XSwgRVhUUkE9QnVuZGxlW3tQRUdJX0NPREU9NiwgQUNUSVZBVElPTl9EQVRFPTAxLzAxLzAxLCBTVEFUVVM9MSwgRU5BQkxFX0RFVEVDVF9QTENfVEVDSD0xLCBERUFDVElWQVRJT05fREFURT0zMS8xMi85OSwgRElTUExBWV9DT0RFPUVEWTJHTV8xLCBUU0VOPTEsIFNBTVBMRV9GUkVRVUVOQ1k9MTUsIENBTEVOREFSX0NPREU9aXRfY2FsLCBQRVJJT0RJQ0lUWT0xLCBJTklUSUFMX0RBVEU9MDEvMDEvMjF9XSwgSldUX1RPS0VOPWV5SmhiR2NpT2lKU1V6STFOaUlzSW5SNWNDSTZJa3BYVkNKOS5leUp6ZFdJaU9qRXNJbTVoYldVaU9pSlVaWE4wSWl3aVpYaHdJam94TmpFME5ETTNORGd6TENKcFlYUWlPakUyTVRBNU9ERTBPRE45Lkp5X210UXRMb29pdExTVmFQUnViTU5WUXRQMnUwRUhTTXR4bVVxZERHMU05NDBibS12S21sNnNZc1ZPUzhqQlUwVVMxZGtzaW9sY1VDaW5aaEwzSmRkQklxYXV1TGI1U0paN2JoT1l5LTk5aXBQVERSX19DZTNPQ2VScURmSFZqNmlyNHRXOVJLU1NxM3JKTTMzcDVvS2RnTTdlS2RHY1l3SGxBd1UwR0RqM2Z3eEdvaDJERmdlaHJEeDFVamhLWEkyZEsyaUVEaE5KRjhwRjRpanRXX21UV292VVJXLUI0YjhqalFwdUJUUkVJWU5GVE1oYnhyTGRRbUNUa2pZaTJqRWNsN1plQk1HOFhJSUJSUkZVQUd2ZkJUSE9xbnh0X1A0a1ZfV19VZEdUMGdxbzJ5UllwSmVEQzd5cFV5Y1pWazF5MVFRcVFHVk11TmZFNkZ3clV3NVF2TU5adXlrY19KWnY3SVpvVlBBbjBEdExNdDZDMjQyVy1mQWotZko2aWtleldQN0k2d1dmWjlHb3FLcU9YWDJRaHF0M3QxVjdPZkVxODFlaDdVZWtFaGlGUHlTRi1mUWZyelFnQXQ5VGhCSk1KNEh3VXZZQ1NiZ3NManY2alJGYkpOd2h4LXFyeHVPQjlTY1BXMWRqU0FIbW95ZVhDOUVmUjZ6OXhPSzVQREVRZW1fZW9VQl9CYkd5MGk4OEdIZ0RiNjFfOFhTcGVjdGs5am1mZzNUU2ZmaWpWYVRkRS1nTjV2cmFydURzUGxRQWZoV29qOVlEU0lWMXpRcUN1WFZydUo2ZURXVWVzaVdjOVE2WEUzc3VCaGJEMGRNMUJLdDBuZ1ZMcDVFYTNjTmUwT2RGXzdaXzZybWtJZWhia3IxenctUGZkb0JJSC0takpxRzc0cU1RLCBDT01NQU5EPVJJUCwgTUVURVJfRVhUPUJ1bmRsZVt7TUVURVJfU0VSSUFMX05VTUJFUj0wMDAwNzA5MywgTUVURVJfQ09ERT0yMEI0RTVNQTh9XSwgU0VORF9EQVRBX1RPPWV1LnRlcnJhbm92YXNvZnR3YXJlLnRhbW1tb2JpbGUuZW5lbC5zbXByLnJlY2VpdmVyfV0ifSwicmVzcG9uc2VSYXdDb250ZW50Ijp7ImZvcm1hdCI6IldpZGUiLCJ2YWx1ZSI6IkJ1bmRsZVt7TVRfUEFDS0FHRV9WRVJTSU9OPTAyLjAwLjA0LWVkeW5hLCBNVF9QQUNLQUdFX05BTUU9d2ZtLmluLmVuZWwuY29tLmRwciwgTUVURVI9e0ZWUD0xLCBBTEw9MCwgQklESVI9MiwgR1JPVVBfVFlQRT04LCBEVF9XNl9DVVJSRU5UPTAwLzAwLzAwIDAwOjAwOjAwLCBFWFRFTkRFRF9TVEFUVVNfV09SRF8yPTAwMDAwMDAwMDAwMDAwMDAsIEVYVEVOREVEX1NUQVRVU19XT1JEXzM9MDAwMDAwMDAwMDAwMDAwMCwgVzJfQ1VSUkVOVD0zMjQ0LCBFVF9DVVJSRU5UPTYxMjg5OCwgRVQ1X1BSRVZJT1VTPTAsIFJBVDJfQ1VSUkVOVD00ODI2NSwgU1RBVFVTPTEsIFJBVDRfQ1VSUkVOVD0wLCBFVDNfQ1VSUkVOVD0yNzIyNTgsIE1FVEVSX1RZUEU9TSwgT0xVPTAsIERSQU09MCwgUkFUNl9QUkVWSU9VUz0wLCBDQVBBQ0lUWT1FLCBFVDFfQ1VSUkVOVD0xODc5MDEsIFNFUklBTF9OVU1fQ0U9MDAwMDcwOTMsIE5BTUVQTEFURV9WT0xUQUdFPTUsIERaQ1I9MCwgUkFUNV9DVVJSRU5UPTAsIEVNUj0wLCBIQVJEV0FSRV9WRVJTSU9OPW1BMTA3NywgVFNQPTE1LCBEQVRFPTE4LzAxLzIxLCBNQUc9MCwgVzZfQ1VSUkVOVD0wLCBFVDZfQ1VSUkVOVD0wLCBEVF9XMl9DVVJSRU5UPTE2LzAxLzIxIDEwOjMwOjAwLCBXNF9DVVJSRU5UPTAsIFdfQ1VSUkVOVD0zODkyLCBJRF9ERVZJQ0U9MTMsIEVYVEVOREVEX1NUQVRVU19XT1JEPTAwMDAwMDAwMDAwMDAwMDAsIEFGQz0wLCBEVF9XNF9DVVJSRU5UPTAwLzAwLzAwIDAwOjAwOjAwLCBPUkQ9MCwgUkVWSVNJT049QiwgQkFTSUNfQ1VSUkVOVD00LCBXMV9DVVJSRU5UPTM4OTIsIE1FVEVSX0NPREU9MjBCNEU1TUE4LCBERFNQPTAsIENQRjQ9MCwgQ1BGMz0wLCBDUEYyPTAsIERUX1dfQ1VSUkVOVD0wNC8wMS8yMSAwOTo0NTowMCwgTUVURVJfU0VSSUFMX05VTUJFUj0wMDAwNzA5MywgQ1BGMT0wLCBFVDZfUFJFVklPVVM9MCwgVzNfQ1VSUkVOVD0zMTkyLCBNQU5VRkFDVFVSSU5HX1lFQVI9MjAsIEVfUExVUz0wLCBOT1RJRklDQVRJT05fU1RBVFVTX1dPUkRfMj0wMDAwMDAwMDAwMDAwMDAwLCBDQVBFPTAsIFNXVlJGSVhFRD0xMiwgRU5FTFRFTF9JTkZPUkNFPUlUMjUyRTMwMTc1ODY1ICAsIFRTRU49MSwgT05TST0wLCBSQVQzX0NVUlJFTlQ9ODg5OTgsIERNSVM9MCwgRVQ0X0NVUlJFTlQ9MCwgUkFUMV9DVVJSRU5UPTQ2Mjc4LCBBRENFPWQwNDIyODAwMWJiNSwgRVQyX0NVUlJFTlQ9MTUyNzM5LCBUSVBPX0NFPU0sIERGTEE9MCwgRFRfVzFfQ1VSUkVOVD0wNC8wMS8yMSAwOTo0NTowMCwgUFVQPTAsIFRJTUU9MTY6MzI6MDcsIFBJQz0wLCBNQU5VRkFDVFVSRVI9QSwgUkFUNl9DVVJSRU5UPTAsIE5PUk1BTF9TVEFUVVNfV09SRD0xMDAwMDEwMDExMDAwMDAwLCBXT0c9MCwgRVQ1X0NVUlJFTlQ9MCwgSU5UQT0wLCBEVF9XM19DVVJSRU5UPTA2LzAxLzIxIDEzOjQ1OjAwLCBQQUQ9MSwgREVFUD0wLCBSQVQ1X1BSRVZJT1VTPTAsIFNDRTE9MSwgRFRfVzVfQ1VSUkVOVD0wMC8wMC8wMCAwMDowMDowMCwgU0NFMj0xLCBTT0ZUV0FSRV9WRVJTSU9OPTA1LCBSQVRfQ1VSUkVOVD0xODM1NDEsIE5PVElGSUNBVElPTl9TVEFUVVNfV09SRD0wMTAwMDAwMTAwMDAwMDAwLCBWUlNXX01PREVNPTM4MzgsIFNHUj0wLCBXNV9DVVJSRU5UPTB9LCBlc2l0bz1PSywgTVRfQlVORExFX0RBVEFfVFlQRT1CRCwgRVhFQ1VUSU9OX0RBVEU9MTgvMDEvMjAyMSAxNjozMiwgQ09NTUFORD1SSVAsIE1UX1JFU1VMVF9DT0RFPTB9XSJ9fV0sInByb3RvY29sIjoiRW5lbFNtcHIifSwiZXhlY3V0aW9uU3RyYXRlZ3lDb2RlIjoiU2Vjb25kR2VuZXJhdGlvbkVsZWN0cmljRGV2aWNlIn1d";
                string jsonWfmResult = "{\"bVal\":\"" + finalize + "\" }";

                var baClass = jsonWfmResult.DeserializeJson<ByteArrayClass>(uow.Context);

                //string convert = baClass.SerializeAsJson(uow.Context);

                string jsonTammMobile = Encoding.UTF8.GetString(baClass.bVal);

                var outcome = jsonTammMobile.DeserializeJson<List<TammMobileActivityOutcomeV1>>(uow.Context);
            }
        }

        [Fact(Skip = "For debug use only")]
        public void WorkOrderService_TariffReprogrammingRemoteWorkOrder()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository();
                var repoCompanySettings = new CompanySettingV1DbRepository();
                var repoBufferedReadings = new ReadingRawDataV1DBRepository();
                var repoBufferedQuarterHourLoadProfiles = new QuarterHourLoadProfileRawDataV1DbRepository();
                var repoBufferedCommands = new CommandRawDataV1DbRepository();
                var repoDeviceRawData = new DeviceRawDataV1DbRepository();
                var repoWorkOrders = new WorkOrderV1DbRepository();
                var repoHesPlugin = new HesPluginV1DbRepository();

                var uowTB = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>());
                var svcEnelTwoBeat = new EnelTwoBeatV1Service(repoEnelTwoBeatXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoBufferedReadings, repoBufferedQuarterHourLoadProfiles, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin) { UnitOfWork = uowTB };

                IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                var mondayConfigurations = new List<TariffConfigurationV1>();
                mondayConfigurations.Add(new TariffConfigurationV1
                {
                    Code = "Tariffa 0-6",
                    EndTime = new TimeSpan(6, 0, 0), //->orario di termine tariffa (la tariffa inizia con il termine della precedente)
                });
                mondayConfigurations.Add(new TariffConfigurationV1
                {
                    Code = "Tariffa 6-12",
                    EndTime = new TimeSpan(12, 0, 0), //->orario di termine tariffa (la tariffa inizia con il termine della precedente)
                });
                mondayConfigurations.Add(new TariffConfigurationV1
                {
                    Code = "Tariffa 12-fine gg",
                    EndTime = new TimeSpan(23, 59, 59), //->orario di termine tariffa (l'ultima tariffa deve concludere alle 23:59:59)                    
                });

                //NOTA: per fare una mono-tariffa basta creare una sola configurazione con orario finale 23:59:59 (cioè tariffa dalle 00:00 alle 23:59:59) -> new TariffConfigurationV1{ Code = "Tariffa unica", EndTime = new TimeSpan(23, 59, 59)});

                var tariffConfigurations = new List<DayTariffConfigurationV1>();
                //aggiungere le varie configurazioni giornaliere/pre-festive/festive, sotto ad esempio quella del lunedì
                tariffConfigurations.Add(new DayTariffConfigurationV1
                {
                    Day = MdmTariffDay.Monday, // -> inserire qui il gg di riferimento
                    Configurations = mondayConfigurations, //->inserire qui la configurazione del gg inserito
                });

                string rawCommandContent = new TariffReprogrammingElectricCommandContentV1()
                {
                    TariffCode = "Codice tariffa",
                    TariffConfigurations = tariffConfigurations,
                    //Inserire i parametri classici del comando
                }.SerializeAsJson(uow.Context);

                var commands = new List<CommandContentV1>();
                commands.Add(new CommandContentV1() { Code = MdmCommandCode.DeviceDisplayLanguageReprogramming, Raw = rawCommandContent });

                string rawContent = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = commands,

                }.SerializeAsJson(uow.Context);

                var request = new WebWorkOrderRequestV1()
                {
                    Code = MdmWorkOrderCode.DeviceReprogramming,
                    Content = new WorkOrderContentV1() { Format = TrnStringRawContentFormat.Json, Raw = rawContent },
                    //Inserire i parametri classici della richiesta
                };
            }
        }

        [Theory(Skip = "For debug use only"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task WorkOrderService_ValidateAndProcessAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "MSE", "UTE", "MMU", "M_PROC", "M_PROCD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    MdmServiceKind service = MdmServiceKind.Electric;

                    string codute = "00007E06004135";

                    MSE mse = SampleORM.BuildSampleMSE(service, uow.Context);
                    mse.CODMSE = "08I4E5Q2104204952";
                    mse.KSE = null;
                    mse.TYP = null; //MSE.TYP := Meter
                    mse.PRT = "0F"; // protocol ENEL_2G_GEMIS
                    mse.KS = service;
                    mse = MSEDB.Create(mse, uow);

                    UTE ute = SampleORM.BuildSampleUTE(service, uow.Context);
                    ute.CODUTE = codute;
                    ute.KUT = null;
                    ute = UTEDB.Create(ute, uow);

                    MMU mmu = SampleORM.BuildSampleMMU(uow.Context);
                    mmu.IDN = ute.IDN;
                    mmu.KMU = null;
                    mmu.KUT = ute.KUT;
                    mmu.KSE = mse.KSE;
                    mmu.DMON = DateTime.Now;
                    mmu.DMOF = DateTime.MaxValue;
                    mmu.PRT = mse.PRT;
                    MMUDB.Create(mmu, uow);

                    M_PROC m_proc = new M_PROC()
                    {
                        IDN = ute.IDN,
                        KS = service
                    };

                    //need to create take XSEQUENCES in order to generate every time a random KPROC
                    SampleORM.CreateSampleXSEQUENCES(m_proc.IDN, "M_PROC", TrnRandom.Next(1, 16777210), uow);

                    m_proc = SampleORM.BuildSampleM_PROC(m_proc);
                    m_proc = SampleORM.CreateSampleM_PROC(m_proc, uow);

                    m_proc.FST = MdmWorkOrderStatus.New;
                    m_proc.FSTP1 = MdmWorkOrderMacroPhaseStatus.New;
                    m_proc.KUT = null;
                    m_proc.KSE = mse.KSE;
                    m_proc.ACTC = MdmInternalWorkOrderCode.Installation;
                    m_proc.CODUTE = codute;
                    M_PROCDB.Update(m_proc, uow);

                    M_PROCD m_procd = new M_PROCD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        KSE = m_proc.KSE,
                        FPY = true,
                        FST = MdmCommandStatus.New,
                        DTEX = DateTime.Now.AddMinutes(15)
                    };
                    SampleORM.CreateSampleM_PROCD(m_procd, uow);

                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    await workOrderService.ValidateAndProcessIncomingRequestsAsync(10, 5, cancellationToken);

                    inTransaction.Cancel = true;
                });
            }
        }

        #endregion
    }
}
