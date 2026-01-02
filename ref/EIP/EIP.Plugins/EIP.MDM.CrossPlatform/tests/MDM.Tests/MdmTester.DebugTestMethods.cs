using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public abstract partial class MdmTester
    {
        public static async Task ExecuteTestMethodsAsync(CancellationToken cancellationToken, OnLogMessage logMessage = null)
        {

            //new M_PROCDBTest().TestM_PROCCreateLoadSearchUpdateDelete();
            //var unitsOrWorkTester = new UnitsOrWorkTest();
            //unitsOrWorkTester.TestConcurrentTransaction();

            //var repoQueuesTester = new QueuesFileStorageV1RepositoryTest();
            //repoQueuesTester.TestCreateConsume();

            //var commandTester = new CommandsRepositoryTest();

            //commandTester.TestBulkUpdateForSentItemsIfAllowed();

            //var testAuth = new AuthV1ControllerTest();
            //testAuth.AuthV1Controller_LoginMDM();
            //var test = new QuarterHourLoadProfileV1ServiceTest();
            //test.QuarterHourLoadProfileV1Service_DebugImportNewItems();

            //var test = new M_IREADBTest();
            //test.TestBulkCreateM_IREA();

            //var test2 = new M_PROCDDBTest();
            //test2.Test_CreateUpdateCustom();

            //var test = new WorkOrderServiceTest();
            //test.WorkOrderService_CreateTammMobileWorkForceDeviceLanguageReprogrammingOrder();
            //test.WorkOrderService_CreateTammMobileWorkForceDeviceDisplayReprogrammingOrder();
            //test.WorkOrderService_CreateTammMobileWorkForceTariffReprogrammingOrder();
            //test.WorkOrderService_DecodeWorkForceResult();

            //test.WorkOrderService_NotifyWorkOrdersForErp();
            //test.WorkOrderService_EnqueueAndProcessDeviceDisplayLanguageReprogrammingTAMMRemoteWebWorkOrder();
            //test.WorkOrderService_EnqueueAndFinalizeExpiredUnplannedSubstitutionMDMWWorkForceOrderWithoutTammMObileOutcome();
            //test.WorkOrderService_EnqueueAndFinalizeUnplannedSubstitutionMDMWWorkForceOrderWithoutTammMObileOutcome();
            //test.WorkOrderService_EnqueueWorkOrder(MdmErpCode.Tamm, "0025", "0000017E06000123", "08T4E5A7414012829", MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.MeasurementReprogramming);
            //test.WorkOrderService_ValidateIncomingRequests();
            //test.WorkOrderService_EnqueueWorkOrdersForHes("0025");
            //test.WorkOrderService_EnqueueAndProcessDataReadingMDMMRemoteMassiveWorkOrder();
            //test.WorkOrderService_EnqueueAndFinalizeRemovalMDMWWorkForceOrder();
            //test.WorkOrderService_EnqueueAndFinalizeInstallationMDMWWorkForceOrder();
            //test.WorkOrderService_EnqueueAndProcessDeviceReprogrammingTAMMRemoteWebWorkOrder();
            //test.WorkOrderService_EnqueueAndProcessDeviceReprogrammingMDMWRemoteWorkOrder();
            //test.WorkOrderService_EnqueueAndFinalizeDeviceReprogrammingMDMWWorkForceOrder();
            //test.WorkOrderService_NotifyWorkOrdersToTerranovaWorkForce();
            //test.WorkOrderService_WorkFlowManager();
            //test.WorkOrderService_ValidateAndProcessIncomingRequestsWithoutTransactions();
            //var twoBeatTester = new EnelTwoBeatQueuesUnitOfWorkTester();
            //twoBeatTester.TestDefaultQueues();

            //var twoBeatTester2 = new CommandV1HesEnelTwoBeatRepositoryTest();
            //twoBeatTester2.TestRequestAndResponse(
            //    SampleORM.SampleIDN, 
            //    JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName, 
            //    "<?xml version=\"1.0\" encoding=\"utf-8\"?><enterRroRequestList xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" d1p1:requestListIdentifier=\"83b1a1ed-d3e0-40be-915e-cb36665216cf\" xmlns:d1p1=\"http://twobeat.enel.com/enterrro/types/1.0\" xmlns=\"http://twobeat.enel.com/enterrro/types/1.0\"><d1p1:enterRroRequest d1p1:requestId=\"4a58ceb8-f92c-4ab7-bc55-9aac6626bb50\" d1p1:itemId=\"0\" d1p1:supplyPointId=\"00007E06026558\" d1p1:meterSerialNumber=\"08I9M5N2102805591\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"cc6498ff-d672-449f-a1ee-b711f2c037af\" d1p1:itemId=\"1\" d1p1:supplyPointId=\"00007E06026452\" d1p1:meterSerialNumber=\"08I4E5Q2104204228\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" />\t<d1p1:enterRroRequest d1p1:requestId=\"3d258033-166c-462f-b45d-037b0fa72771\" d1p1:itemId=\"2\" d1p1:supplyPointId=\"00007E06026473\" d1p1:meterSerialNumber=\"08I4E5Q2104201922\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"52fdc8e5-4ce9-4b83-bc97-b6f4be1ec0bf\" d1p1:itemId=\"3\" d1p1:supplyPointId=\"00007E06027036\" d1p1:meterSerialNumber=\"08I4E5Q2104203657\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"38e9626e-53f0-4f28-9f09-03e28c367417\" d1p1:itemId=\"4\" d1p1:supplyPointId=\"00007E06026254\" d1p1:meterSerialNumber=\"08I4E5Q2104480382\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"f2b0bc8a-9322-49d5-aff8-61dad4ef506e\" d1p1:itemId=\"5\" d1p1:supplyPointId=\"00007E06026951\" d1p1:meterSerialNumber=\"08I4E5Q2104259222\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"63f643fc-3471-4774-9dee-392d72988856\" d1p1:itemId=\"6\" d1p1:supplyPointId=\"00007E06026936\" d1p1:meterSerialNumber=\"08I4E5Q2104259461\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /><d1p1:enterRroRequest d1p1:requestId=\"9ef32531-9c24-4c94-8540-7cea4a439d1a\" d1p1:itemId=\"7\" d1p1:supplyPointId=\"00007E06026755\" d1p1:meterSerialNumber=\"08I4E5Q2104482559\" d1p1:readingPeriod=\"1\" d1p1:bidirectionalFlag=\"true\" d1p1:endDate=\"2019-10-13T00:00:00\" d1p1:startDate=\"2019-10-11T19:08:58.9486+02:00\" /></enterRroRequestList>", 
            //    JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName
            //    );
            //twoBeatTester.CommandV1HesEnelTwoBeatRepository_RRO_EnterRequestAndResponse(
            //    MdmErpCode.Tamm, "00D4", "IT005E00053283", "08T9M5C2416604029");


            //WebReadingV1ControllerTest test = new WebReadingV1ControllerTest();
            //test.WebReadingV1Controller_ElectricSearch();
            //WfmDevicesSecurityKeysV1ControllerTest test = new WfmDevicesSecurityKeysV1ControllerTest();
            //test.WfmDevicesSecurityKeysV1Controller_Load();
            //ErpWorkOrderV1ControllerTest test = new ErpWorkOrderV1ControllerTest();
            //test.ErpWorkOrderController_Cancel();
            //test.ErpWorkOrderController_CreateForWfmSupplyActivationCore(logMessage);
            //test.ErpWorkOrderController_EnqueueWorkForceOrder();
            //test.WorkOrderService_CheckForExpired();

            //new EnelTwoBeatV1XmlRepositoryTest().EnelTwoBeatXml_RecognizeResponse((XmlExtensionsTesterDataItem)new XmlExtensionsTesterData().First()[0]);
            //new EnelTwoBeatV1XmlRepositoryTest().EnelTwoBeatXml_RecognizeResponse((XmlExtensionsTesterDataItem)new XmlExtensionsTesterData().Skip(1).First()[0]);
            //new EnelTwoBeatV1XmlRepositoryTest().EnelTwoBeatXml_RecognizeResponse((XmlExtensionsTesterDataItem)new XmlExtensionsTesterData().Skip(2).First()[0]);
            //EnelTwoBeatV1XmlRepositoryTest t = new EnelTwoBeatV1XmlRepositoryTest();
            //t.EnelTwoBeatXml_ParseEnterResponse(JMSEnelTwoBeatContants.EnterLpResponseQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:enterLpResponseList xmlns:ns2=\"http://twobeat.enel.com/enterloadprofile/types/1.0\" ns2:requestListIdentifier=\"bdb2c7c2-9ead-476f-bae9-11f55e74de84\" ns2:responseStatus=\"OK\" ns2:informationAboutTheError=\"\"><ns2:enterLpResponse ns2:replyId=\"0\" ns2:itemId=\"0\" ns2:result=\"OK\"/></ns2:enterLpResponseList>");
            //EnelTwoBeatV1ServiceTest t = new EnelTwoBeatV1ServiceTest();
            //t.ParsePublishEvent(JMSEnelTwoBeatContants.PublishLpEventQueueName, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishLpList xmlns:ns2=\"http://twobeat.enel.com/publishloadprofile/types/1.0\" ns2:responseListIdentifier=\"772\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-09-03T15:18:04.030+02:00\"><ns2:publishLp ns2:replyId=\"772\" ns2:itemId=\"0\" ns2:result=\"OK\" ns2:timestamp=\"2019-09-03T14:50:40.000+02:00\" ns2:meterSerialNumber=\"08T9M5C2416604029\" ns2:supplyPointId=\"IT005E00053283\" ns2:readDate=\"2019-09-03T14:50:40.000+02:00\" ns2:energyType=\"R1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2019-08-18T00:00:00.000+02:00\" ns2:sampleValues=\"55|0$56|0$55|0$54|0$55|0$55|0$55|0$55|0$57|0$56|0$57|0$56|0$54|0$56|0$56|0$57|0$54|0$54|0$53|0$54|0$53|0$54|0$54|0$53|0$54|0$57|0$61|0$62|0$61|0$42|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$7|0$0|0$0|0$0|0$0|0$0|0$0|0$7|0$0|0$51|0$55|0$56|0$56|0$58|0$51|0$49|0$50|0$49|0$48|0$50|0$48|0$51|0$53|0$54|0$51|0$53|0$52|0$54|0$54|0\"/></ns2:publishLp><ns2:publishLp ns2:replyId=\"772\" ns2:itemId=\"1\" ns2:result=\"OK\" ns2:timestamp=\"2019-09-03T14:50:40.000+02:00\" ns2:meterSerialNumber=\"08T9M5C2416604029\" ns2:supplyPointId=\"IT005E00053283\" ns2:readDate=\"2019-09-03T14:50:40.000+02:00\" ns2:energyType=\"R1\" ns2:dataValidation=\"A\" ns2:sampleFrequency=\"15\"><ns2:publishLpSamples ns2:sampleDate=\"2019-08-22T00:00:00.000+02:00\" ns2:sampleValues=\"49|0$49|0$49|0$49|0$49|0$51|0$50|0$50|0$51|0$50|0$50|0$49|0$47|0$48|0$43|0$49|0$50|0$49|0$45|0$50|0$49|0$49|0$47|0$47|0$46|0$45|0$47|0$51|0$51|0$41|0$36|0$71|0$44|0$48|0$51|0$53|0$53|0$51|0$8|0$18|0$0|0$24|0$29|0$5|0$0|0$23|0$12|0$3|0$6|0$0|0$0|0$0|0$0|0$0|0$0|0$4|0$0|0$0|0$0|0$2|0$0|0$7|0$33|0$9|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$0|0$21|0$56|0$56|0$56|0$55|0$53|0$49|0$49|0$49|0$50|0$50|0$50|0$50|0$49|0$50|0$52|0$50|0$50|0$49|0$51|0$51|0\" /></ns2:publishLp ></ns2:publishLpList>");

            //WebWorkOrderV1ControllerTest wtest = new WebWorkOrderV1ControllerTest();
            //wtest.WebWorkOrderController_Enqueue();
            //ErpWorkOrderV1ControllerTest erptest = new ErpWorkOrderV1ControllerTest();
            //erptest.ErpWorkOrderController_CreateSecondGenerationWorkForceOrders();
            //erptest.ErpWorkOrderController_Enqueue();
            //PluginV1RepositoryTest pluginV1RepositoryTest = new PluginV1RepositoryTest();
            //pluginV1RepositoryTest.PluginV1DbRepository_LoadPlugin();


            //var ecDataProviderTester = new ECDataProviderTester();
            //ecDataProviderTester.TestConnections();

            //var massiveOperationsTester = new WebFrameworkSwMassiveOperationV1ControllerTest();
            //massiveOperationsTester.TestSearch();

            //var companyTester = new CompanyServiceTest();
            //companyTester.TestEnqueueExcelReport();
            //companyTester.TestEnqueuePdfReport();
            //companyTester.TestEnqueueXmlReport();
            //companyTester.TestEnqueueCsvReport();

            //var securityTester = new SecurityTest();
            //securityTester.TestMdmDBUserCapabilities();

            //var enelTwoBeatHesTester = new EnelTwoBeatV1HesRepositoryTest();
            //enelTwoBeatHesTester.TestEnelTwoBeatV1HesRepository();

            //var customReportControllerTester = new SwCustomReportV1ControllerTest();
            //customReportControllerTester.TestCustomReport();

            //var reportTester = new ReportsTest();
            //reportTester.DoIt();

            //var operatorTester = new OperatorServiceTest();
            //operatorTester.TestEnqueueExcelReport();

            //var companyProfileTester = new CompanyProfileServiceTest();
            //companyProfileTester.TestSearchForApiV1();
            //companyProfileTester.TestEnqueueReport();

            /*var test = (new DeviceDataServiceTest());
            test.DeviceDataService_PopolateDBDataChanges();
            test.DeviceDataService_PopolateDBHistorical();
            test.DeviceDataService_TestMultiCore();*/

            //var testComm = (new DeviceCommunicationSessionStatisticsServiceTest());
            //testComm.DeviceCommunicationSessionStatisticsService_PopolateDB();
            //testComm.DeviceCommunicationSessionStatisticsService_TestMultiCore();
            //testComm.DeviceCommunicationSessionStatisticsServiceTest_Search();

            var testTammMobileSettings = new TammMobileSettingV1ServiceTest();
            testTammMobileSettings.TammMobileSettingV1ServiceTest_LoadAndUpdate();

            //var testTammMobileLicense = new TammMobileLicenseV1ServiceTest();
            //testTammMobileLicense.TammMobileSettingV1ServiceTest_LoadAndUpdate();
            //testTammMobileLicense.TammMobileLicenseV1ServiceTest_CreateForWfm();

            //var testCurrentDeviceDataService = new CurrentDeviceDataServiceTest();
            //testCurrentDeviceDataService.CurrentDeviceDataServiceTest_SearchForExtended();

            //var testTammResource = new WebTammResourceV1ControllerTest();
            //testTammResource.WebTammResourceV1Controller_SearchForGeneralResource();

            //var commandTest = new CommandServiceTest();
            //commandTest.Load();
            //commandTest.Search();

            //var workOrderV1RepositoryTest = new WorkOrderV1RepositoryTest();
            //workOrderV1RepositoryTest.WorkOrderV1RepositoryTest_FailureInfo();

            //var testUteDB = new UTEDBTest();
            //testUteDB.TestUTESearch();

            //var supplyPointTest = new WebSupplyPointV1ControllerTest();
            //supplyPointTest.WebSupplyPointV1ControllerTest_Search();

            //var opeDbTest = new OPEDBTest();
            //opeDbTest.OPEDB_CreateUpdateLoadSearchDelete();

            //var opeTest = new FrameworkOperatorsV1ControllerTest();
            //opeTest.FrameworkOperatorsV1Controller_CreateUpdatePatch();

            //var testServiceAuth = new AuthServiceTest();
            //testServiceAuth.TestChangePassword();

            //var testWebTammWorkOrderV1ControllerTest = new WebTammWorkOrderV1ControllerTest();
            //testWebTammWorkOrderV1ControllerTest.WebTammWorkOrderController_SearchCommandContents();

            //var user = new UserServiceTest();
            //user.UserWorkFlow();

            //var erpNotificationTest = new ErpNotificationServiceTest();
            //await erpNotificationTest.ErpNotificationServiceTest_TestForDebugMDMMWorkflowAsync(cancellationToken);

            //new SchedulerTester().TestWorkOrdersNotifyOutcomeToErpV2_CMO();
            //new SchedulerTester().TestWorkOrdersNotifyOutcomeToErpV2_RRO();
            //new SchedulerTester().TestSupplyPointMeters_Apply2GEnablingAlghorithmAndNotifyToErpV1();
            //new SchedulerTester().TestComputePerformanceCMOAndNotifyForRetiEnergia();
            //new SchedulerTester().TestSupplyPointMeters_ApplyCommissioningAlghorithmAndNotifyToErpV1();
            //new SchedulerTester().TestDataExport_SendQuarterHourLoadProfileToErpV1();
            //new SchedulerTester().TestDataExport_QuarterHourLoadProfileToMCDM();
            //new SchedulerTester().TestDataExport_SendGeneralPurposeNotificationsToErpV1();
            //new SchedulerTester().TestCommands_NotifyStandAloneCommandsOutcomeToErpV1();

            await Task.CompletedTask;
        }
    }
}
