using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.BL.Services.CommandServiceTest;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class ErpNotificationServiceTest : MdmNonParallelTester
    {

        public static IEnumerable<object[]> GetReachabilityStatusNotificationFromEnelTBCompletedWorkFlowData()
        {
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, false, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, true, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKo, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, false, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKo, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, true, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, true, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, false, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, false, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise, true, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.UrlNotFound, TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, CancellationToken.None };
            yield return new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.UrlNotFound, TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, true, CancellationToken.None };
        }

        [Theory, MemberData(nameof(GetReachabilityStatusNotificationFromEnelTBCompletedWorkFlowData))]
        public async Task ErpNotificationServiceTest_ReachabilityStatusNotificationFromEnelTBCompletedWorkFlowAsync(TerranovaReadingsV1WebApiClientMockExecutionResult pluginReadingResult, TerranovaWorkForceV1WebApiClientMockExecutionResult pluginWorkForceResult, bool useXmlV1_1, CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_IDEDT", "M_IDEDTH", "M_IDED", "M_IDEDC");

                        string setupIdn = SampleORM.SampleIDN;
                        string setupIdnex = SampleORM.SampleIDN;
                        MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService = MdmServiceKind.Electric;
                        string codmse = "08T4E5A7414012801";
                        string codute = "00007E06004135";

                        var notSetup1 = new ErpNotificationEnvironmentSetup();
                        notSetup1.Create(uow, setupService, setupIdn, setupIdnex, codmse, codute, DateTime.Today.AddYears(-10), null, setupPlugin, null, null);

                        SINFO setupSinfo = notSetup1.Sinfo;
                        M_PLG setupMplg = notSetup1.Mplg;
                        CompanyMainInfoV1 setupCompany = notSetup1.Company;
                        MMU setupMMU = notSetup1.Mmu;
                        MSE setupMSE = notSetup1.Mse;

                        var wacMDMM = new TerranovaReadingsV1WebApiClientMock();
                        wacMDMM.ExecutionResult = pluginReadingResult;
                        var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                        wacMDMW.ExecutionResult = pluginWorkForceResult;

                        var deviceDataService = BuildDeviceDataService(uow, wacMDMM, wacMDMW);
                        var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                        ActivateModule(uow, setupIdn, MdmSwSettingConstants.ModuleCodeForRetiEnergiaCommandsAndOtherDataInterface);

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm");

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");

                        var dt1 = new DateTime(2021, 7, 13, 18, 11, 33);
                        var dt2 = new DateTime(2021, 7, 14, 19, 12, 33);
                        var dt3 = new DateTime(2021, 7, 15, 20, 13, 33);
                        var dt4 = new DateTime(2021, 7, 16, 21, 14, 33);
                        var dtStatus1 = new DateTime(2021, 7, 13, 10, 11, 33);
                        var dtStatus2 = new DateTime(2021, 7, 14, 11, 12, 33);
                        var dtStatus3 = new DateTime(2021, 7, 15, 12, 13, 33);
                        var dtStatus4 = new DateTime(2021, 7, 16, 13, 14, 33);
                        string status1 = "RAG";
                        string status2 = "IRR";
                        string status3 = "INS";
                        string status4 = "RIM";

                        var expectedRaw1 = new ErpNotificationReachabilityStatusContentV1()
                        {
                            DeviceSerialNumber = codmse,
                            ReachabilityStatusCode = status1,
                            SupplyPointCode = codute,
                            Timestamp = dtStatus1
                        };

                        var expectedRaw2 = new ErpNotificationReachabilityStatusContentV1()
                        {
                            DeviceSerialNumber = codmse,
                            ReachabilityStatusCode = status2,
                            SupplyPointCode = codute,
                            Timestamp = dtStatus2
                        };

                        var expectedRaw3 = new ErpNotificationInstallationStatusContentV1()
                        {
                            DeviceSerialNumber = codmse,
                            InstallationStatusCode = status3,
                            SupplyPointCode = codute,
                            Timestamp = dtStatus3
                        };

                        var expectedRaw4 = new ErpNotificationInstallationStatusContentV1()
                        {
                            DeviceSerialNumber = codmse,
                            InstallationStatusCode = status4,
                            SupplyPointCode = codute,
                            Timestamp = dtStatus4
                        };

                        string dtFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz";

                        var lineOfCommunication = "S";
                        var v1_1Data1 = string.Empty;
                        var v1_1Data2 = string.Empty;
                        string xmlNs;
                        if (useXmlV1_1)
                        {
                            v1_1Data1 = $"ns2:lineOfCommunication=\"{lineOfCommunication}\" ns2:invertedPhaseFlag=\"false\" ns2:sourceOfCommissioning=\"PLC\" ";
                            v1_1Data2 = $"ns2:lineOfCommunication=\"{lineOfCommunication}\" ns2:invertedPhaseFlag=\"false\" ns2:sourceOfCommissioning=\"RF\" ";
                            xmlNs = "\"http://twobeat.enel.com/publishcommissioning/types/1.1\"";
                        }
                        else
                        {
                            xmlNs = "\"http://twobeat.enel.com/publishcommissioning/types/1.0\"";
                        }
                        string xmlMessage1 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2={xmlNs} ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"1\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus1.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status1}\" {v1_1Data1} ns2:result=\"OK\" ns2:timestamp=\"{dt1.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                        serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage1 });

                        string xmlMessage2 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2={xmlNs} ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus2.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status2}\" {v1_1Data1} ns2:result=\"OK\" ns2:timestamp=\"{dt2.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                        serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage2 });

                        string xmlMessage3 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2={xmlNs} ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus3.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status3}\" {v1_1Data2} ns2:result=\"OK\" ns2:timestamp=\"{dt3.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                        serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage3 });

                        string xmlMessage4 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2={xmlNs} ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus4.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status4}\" {v1_1Data2} ns2:result=\"OK\" ns2:timestamp=\"{dt4.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                        serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage4 });

                        var now = DateTime.Now;
                        var qb = uow.CreateQueryBuilder();
                        qb.Append("select * from M_EDED");
                        var mededs = qb.Search<M_EDED>();
                        AssertTrue(mededs.Count() == 4);
                        AssertTrue(mededs.Where(x => x.CODE == MdmDeviceDataCode.ReachabilityStatus).Count() == 2);
                        AssertTrue(mededs.Where(x => x.CODE == MdmDeviceDataCode.InstallationStatus).Count() == 2);

                        var mededReac = mededs.Where(x => x.VAL.Contains("REAC")).FirstOrDefault();
                        Assert.NotNull(mededReac);
                        Assert.Equal(expectedRaw1.DeviceSerialNumber, mededReac.CODMSE);
                        Assert.Equal("######", mededReac.IDTLT);
                        Assert.Equal(dtStatus1, mededReac.DTA);
                        Assert.Equal(dt1, mededReac.DTC);
                        Assert.Equal(MdmDeviceDataStorageKind.Changes, mededReac.TSTORE);
                        Assert.True(mededReac.DTE > now.AddMinutes(-1));
                        Assert.Equal(MdmExternalDataSource.Hes, mededReac.RSRC);
                        Assert.Equal(MdmDataSourceKind.Read, mededReac.TSRC);
                        Assert.Equal(MdmDeviceDataCategory.DeviceDiagnostics, mededReac.CAT);
                        Assert.Equal(string.Empty, mededReac.UOM);
                        Assert.Null(mededReac.PTAG);
                        var valParams = mededReac.VAL.Split(',');
                        Assert.Equal(5, valParams.Length);
                        Assert.Equal("REAC", valParams[0]);
                        Assert.Equal(dtStatus1.ToString("yyyyMMddHHmmss"), valParams[1]);

                        var mededUnreac = mededs.Where(x => x.VAL.Contains("UNREAC")).FirstOrDefault();
                        Assert.NotNull(mededUnreac);
                        Assert.Equal(expectedRaw2.DeviceSerialNumber, mededUnreac.CODMSE);
                        Assert.Equal("######", mededUnreac.IDTLT);
                        Assert.Equal(dtStatus2, mededUnreac.DTA);
                        Assert.True(mededUnreac.DTE > now.AddMinutes(-1));
                        Assert.Equal(MdmDeviceDataStorageKind.Changes, mededUnreac.TSTORE);
                        Assert.Equal(dt2, mededUnreac.DTC);
                        Assert.Equal(MdmExternalDataSource.Hes, mededUnreac.RSRC);
                        Assert.Equal(MdmDataSourceKind.Read, mededUnreac.TSRC);
                        Assert.Equal(MdmDeviceDataCategory.DeviceDiagnostics, mededUnreac.CAT);
                        Assert.Equal(string.Empty, mededUnreac.UOM);
                        Assert.Null(mededUnreac.PTAG);
                        valParams = mededUnreac.VAL.Split(',');
                        Assert.Equal(5, valParams.Length);
                        Assert.Equal("UNREAC", valParams[0]);
                        Assert.Equal(dtStatus2.ToString("yyyyMMddHHmmss"), valParams[1]);

                        var mededInst = mededs.Where(x => x.VAL.Contains("INST")).FirstOrDefault();
                        Assert.NotNull(mededInst);
                        Assert.Equal(expectedRaw3.DeviceSerialNumber, mededInst.CODMSE);
                        Assert.Equal("######", mededInst.IDTLT);
                        Assert.Equal(dtStatus3, mededInst.DTA);
                        Assert.Equal(dt3, mededInst.DTC);
                        Assert.Equal(MdmDeviceDataStorageKind.Changes, mededInst.TSTORE);
                        Assert.True(mededInst.DTE > now.AddMinutes(-1));
                        Assert.Equal(MdmExternalDataSource.Hes, mededInst.RSRC);
                        Assert.Equal(MdmDataSourceKind.Read, mededInst.TSRC);
                        Assert.Equal(MdmDeviceDataCategory.OtherInfo, mededInst.CAT);
                        Assert.Equal(string.Empty, mededInst.UOM);
                        Assert.Null(mededInst.PTAG);
                        valParams = mededInst.VAL.Split(',');
                        Assert.Equal(5, valParams.Length);
                        Assert.Equal("INST", valParams[0]);
                        Assert.Equal(dtStatus3.ToString("yyyyMMddHHmmss"), valParams[1]);

                        var mededRem = mededs.Where(x => x.VAL.Contains("REM")).FirstOrDefault();
                        Assert.NotNull(mededRem);
                        Assert.Equal(expectedRaw4.DeviceSerialNumber, mededRem.CODMSE);
                        Assert.Equal("######", mededRem.IDTLT);
                        Assert.Equal(dtStatus4, mededRem.DTA);
                        Assert.Equal(dt4, mededRem.DTC);
                        Assert.Equal(MdmDeviceDataStorageKind.Changes, mededRem.TSTORE);
                        Assert.True(mededRem.DTE > now.AddMinutes(-1));
                        Assert.Equal(MdmExternalDataSource.Hes, mededRem.RSRC);
                        Assert.Equal(MdmDataSourceKind.Read, mededRem.TSRC);
                        Assert.Equal(MdmDeviceDataCategory.OtherInfo, mededRem.CAT);
                        Assert.Equal(string.Empty, mededRem.UOM);
                        Assert.Null(mededRem.PTAG);
                        valParams = mededRem.VAL.Split(',');
                        Assert.Equal(5, valParams.Length);
                        Assert.Equal("REM", valParams[0]);
                        Assert.Equal(dtStatus4.ToString("yyyyMMddHHmmss"), valParams[1]);

                        // RUN THE DEVICE DATA WORKFLOW
                        DeviceAlarmSettingsHelperV1 companiesDeviceAlarmSettingsV1 = GetCompaniesDeviceAlarmSettings(uow, uow.Context.Encryptor);
                        var alarmSettingsService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                        companiesDeviceAlarmSettingsV1.LoadIfNecessary(alarmSettingsService);

                        await deviceDataService.ImportNewItemsAsync(100, 1, cancellationToken);
                        await deviceDataService.ImportForReportingAsync(100, 1, cancellationToken);
                        await deviceDataService.PrepareExportAsync(100, 1, cancellationToken);
                        await deviceDataService.ProcessForAlarmGenerationAsync(100, 1, companiesDeviceAlarmSettingsV1, cancellationToken);
                        await deviceDataService.CleanProcessedDataAsync(100, 1, 30, 30, cancellationToken);

                        // RUN THE SERVICE THAT ACTUALLY EXPORT DEVICE DATA
                        await deviceDataService.SendDeviceDataToRetiEnergiaV1Async(100, 1, cancellationToken);

                        // Check device data tables
                        qb.Append("select * from M_EDED");
                        mededs = qb.Search<M_EDED>();
                        qb.Append("select * from M_IDEDP");
                        var midedps = qb.Search<M_IDEDP>();
                        qb.Append("select * from M_IDEDC");
                        var midedcs = qb.Search<M_IDEDC>();

                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };

                        // NOTE: items with same data codes overwrite the old ones then only 2 of 4 are imported and exported
                        Assert.Empty(mededs);
                        Assert.Empty(midedps);
                        Assert.Equal(2, midedcs.Count);
                        Assert.Single(midedcs.Where(x => x.CODE == MdmDeviceDataCode.ReachabilityStatus));
                        Assert.Single(midedcs.Where(x => x.CODE == MdmDeviceDataCode.InstallationStatus));

                        foreach (var dest in dests)
                        {
                            qb.Append("select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var midedts = qb.Search<M_IDEDT>();
                            qb.Append("select * from M_IDEDTH where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var midedths = qb.Search<M_IDEDTH>();

                            if (pluginReadingResult == TerranovaReadingsV1WebApiClientMockExecutionResult.UrlNotFound)
                            {
                                Assert.Equal(2, midedts.Count);
                                Assert.Single(midedts.Where(x => x.CODE == MdmDeviceDataCode.ReachabilityStatus));
                                Assert.Single(midedts.Where(x => x.CODE == MdmDeviceDataCode.InstallationStatus));
                                Assert.Empty(midedths);
                            }
                            else
                            {
                                Assert.Empty(midedts);
                                Assert.Equal(2, midedths.Count);
                                Assert.Single(midedths.Where(x => x.CODE == MdmDeviceDataCode.ReachabilityStatus));
                                Assert.Single(midedths.Where(x => x.CODE == MdmDeviceDataCode.InstallationStatus));

                                var midedth = midedths.Where(x => x.CODE == MdmDeviceDataCode.ReachabilityStatus).First();
                                var reachInfo = midedth.DATRS.DeserializeJson<AdditionalDataArgs>(uow.Context);
                                if (useXmlV1_1 && dest == MdmDeviceDataDestinationType.MDMW)
                                {
                                    Assert.Equal(SourceOfCommunicationEnum.PLC, reachInfo.SourceOfCommunication);
                                    Assert.Equal(lineOfCommunication, reachInfo.LineOfCommunication.Line);
                                }

                                midedth = midedths.Where(x => x.CODE == MdmDeviceDataCode.InstallationStatus).First();
                                reachInfo = midedth.DATRS.DeserializeJson<AdditionalDataArgs>(uow.Context);
                                if (useXmlV1_1 && dest == MdmDeviceDataDestinationType.MDMW)
                                {
                                    Assert.Equal(SourceOfCommunicationEnum.RF, reachInfo.SourceOfCommunication);
                                    Assert.Equal(lineOfCommunication, reachInfo.LineOfCommunication.Line);
                                }

                                switch (pluginReadingResult)
                                {
                                    case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk:
                                        Assert.Equal(2, (midedths.Where(x => x.DATOR.Contains("Success")).Count()));
                                        break;
                                    case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKo:
                                        Assert.Equal(2, (midedths.Where(x => x.DATOR.Contains("Error")).Count()));
                                        break;
                                    case TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKoAtFirstElementOkOtherwise:
                                        Assert.Single(midedths.Where(x => x.DATOR.Contains("Error")));
                                        Assert.Single(midedths.Where(x => x.DATOR.Contains("Success")));
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                })
                .ConfigureAwait(false);
            }
        }

        public static IEnumerable<object[]> ExportByDTSData =>
            new List<object[]>
            {
                new object[] { -10, true, CancellationToken.None },
                new object[] { 10, false, CancellationToken.None },
            };

        [Theory, MemberData(nameof(ExportByDTSData))]
        public async Task ErpNotificationServiceTest_ExportByDTSAsync(int dtsDeltaMinutes, bool expectedSent, CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_IDEDT", "M_IDEDTH", "M_IDED", "M_IDEDC");

                        var qb = uow.CreateQueryBuilder();

                        string setupIdn = SampleORM.SampleIDN;
                        string setupIdnex = SampleORM.SampleIDN;
                        MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService = MdmServiceKind.Electric;
                        string codmse = "08T4E5A7414012801";
                        string codute = "00007E06004135";
                        var notifSetup1 = new ErpNotificationEnvironmentSetup();
                        notifSetup1.Create(uow, setupService, setupIdn, setupIdnex, codmse, codute, DateTime.Today.AddYears(-10), null, setupPlugin, null, null);

                        SINFO setupSinfo = notifSetup1.Sinfo;
                        M_PLG setupMplg = notifSetup1.Mplg;
                        CompanyMainInfoV1 setupCompany = notifSetup1.Company;
                        MMU setupMMU = notifSetup1.Mmu;
                        MSE setupMSE = notifSetup1.Mse;

                        var wacMDMM = new TerranovaReadingsV1WebApiClientMock();
                        wacMDMM.ExecutionResult = TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk;
                        var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                        wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                        var deviceDataService = BuildDeviceDataService(uow, wacMDMM, wacMDMW);
                        var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm");

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");

                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, dtsDeltaMinutes, uow, destination: MdmDeviceDataDestinationType.MDMM);
                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, dtsDeltaMinutes, uow, destination: MdmDeviceDataDestinationType.MDMW);

                        // RUN THE SERVICE THAT ACTUALLY EXPORT DEVICE DATA
                        await deviceDataService.SendDeviceDataToRetiEnergiaV1Async(100, 1, cancellationToken);

                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };

                        foreach (var dest in dests)
                        {

                            qb.Append("select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedts = qb.Search<M_IDEDT>();
                            qb.Append("select * from M_IDEDTH where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedths = qb.Search<M_IDEDTH>();

                            if (expectedSent)
                            {
                                Assert.Empty(dbMidedts);
                                Assert.Single(dbMidedths);
                                Assert.Equal(setupMSE.IDN, dbMidedths.ElementAt(0).IDN);
                                Assert.Equal(setupMSE.KSE, dbMidedths.ElementAt(0).KSE);
                            }
                            else
                            {
                                Assert.Single(dbMidedts);
                                Assert.Empty(dbMidedths);
                                Assert.Equal(setupMSE.KSE, dbMidedts.ElementAt(0).KSE);
                                Assert.Equal(setupMSE.IDN, dbMidedts.ElementAt(0).IDN);
                            }
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        public static IEnumerable<object[]> CheckByResultData =>
            new List<object[]>
        {
                new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.UrlNotFound, TerranovaWorkForceV1WebApiClientMockExecutionResult.UrlNotFound, false, null, CancellationToken.None },
                new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk, true, "Success", CancellationToken.None },
                new object[] { TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnKo, TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnKo, true, "Error", CancellationToken.None },
            };

        [Theory, MemberData(nameof(CheckByResultData))]
        public async Task ErpNotificationServiceTest_CheckByResultAsync(TerranovaReadingsV1WebApiClientMockExecutionResult pluginReadingResult, TerranovaWorkForceV1WebApiClientMockExecutionResult pluginWorkForceResult, bool expectedHistory, string expectedInResultMessage, CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_IDEDT", "M_IDEDTH", "M_IDED", "M_IDEDC");

                        var qb = uow.CreateQueryBuilder();

                        string setupIdn = SampleORM.SampleIDN;
                        string setupIdnex = SampleORM.SampleIDN;
                        MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService = MdmServiceKind.Electric;
                        string codmse = "08T4E5A7414012801";
                        string codute = "00007E06004135";
                        var notifSetup1 = new ErpNotificationEnvironmentSetup();
                        notifSetup1.Create(uow, setupService, setupIdn, setupIdnex, codmse, codute, DateTime.Today.AddYears(-10), null, setupPlugin, null, null);

                        SINFO setupSinfo = notifSetup1.Sinfo;
                        M_PLG setupMplg = notifSetup1.Mplg;
                        CompanyMainInfoV1 setupCompany = notifSetup1.Company;
                        MMU setupMMU = notifSetup1.Mmu;
                        MSE setupMSE = notifSetup1.Mse;

                        var wacMDMM = new TerranovaReadingsV1WebApiClientMock();
                        wacMDMM.ExecutionResult = pluginReadingResult;
                        var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                        wacMDMW.ExecutionResult = pluginWorkForceResult;

                        var deviceDataService = BuildDeviceDataService(uow, wacMDMM, wacMDMW);
                        var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm");

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");

                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMM);
                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMW);

                        // RUN THE SERVICE THAT ACTUALLY EXPORT DEVICE DATA
                        await deviceDataService.SendDeviceDataToRetiEnergiaV1Async(100, 1, cancellationToken);

                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };

                        foreach (var dest in dests)
                        {
                            qb.Append("select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedts = qb.Search<M_IDEDT>();
                            qb.Append("select * from M_IDEDTH where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedths = qb.Search<M_IDEDTH>();

                            if (expectedHistory)
                            {
                                Assert.Empty(dbMidedts);
                                Assert.Single(dbMidedths);
                                var midedth = dbMidedths.ElementAt(0);
                                Assert.Equal(setupMSE.IDN, midedth.IDN);
                                Assert.Equal(setupMSE.KSE, midedth.KSE);
                                Assert.Equal(setupMSE.KSE, midedth.KSE);
                                Assert.Equal(setupMSE.IDN, midedth.IDN);
                                if (expectedInResultMessage != null)
                                {
                                    Assert.NotNull(midedth.DATOR);
                                    Assert.Contains(expectedInResultMessage, midedth.DATOR);
                                }
                            }
                            else
                            {
                                Assert.Empty(dbMidedths);
                                Assert.Single(dbMidedts);
                                var midedt = dbMidedts.ElementAt(0);
                                Assert.Equal(setupMSE.KSE, midedt.KSE);
                                Assert.Equal(setupMSE.IDN, midedt.IDN);
                            }
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task ErpNotificationServiceTest_MultipleIDNsAsync(CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_IDEDT", "M_IDEDTH", "M_IDED", "M_IDEDC");

                        var qb = uow.CreateQueryBuilder();

                        string setupIdn = SampleORM.SampleIDN;
                        string setupIdnex = SampleORM.SampleIDN;
                        MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService = MdmServiceKind.Electric;
                        string codmse = "08T4E5A7414012801";
                        string codute = "00007E06004135";
                        var notifSetup1 = new ErpNotificationEnvironmentSetup();
                        notifSetup1.Create(uow, setupService, setupIdn, setupIdnex, codmse, codute, DateTime.Today.AddYears(-10), null, setupPlugin, null, null);

                        SINFO setupSinfo = notifSetup1.Sinfo;
                        M_PLG setupMplg = notifSetup1.Mplg;
                        CompanyMainInfoV1 setupCompany = notifSetup1.Company;
                        MMU setupMMU = notifSetup1.Mmu;
                        MSE setupMSE = notifSetup1.Mse;

                        string setupIdn2 = "ABCD";
                        string setupIdnex2 = setupIdn2;
                        MdmHesPluginKind setupPlugin2 = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService2 = MdmServiceKind.Electric;
                        string codmse2 = "08T4E5A7414012999";
                        string codute2 = "00007E06004999";
                        var notifSetup2 = new ErpNotificationEnvironmentSetup();
                        notifSetup2.Create(uow, setupService2, setupIdn2, setupIdnex2, codmse2, codute2, DateTime.Today.AddYears(-10), null, setupPlugin2, null, null);

                        SINFO setupSinfo2 = notifSetup2.Sinfo;
                        M_PLG setupMplg2 = notifSetup2.Mplg;
                        CompanyMainInfoV1 setupCompany2 = notifSetup2.Company;
                        MMU setupMMU2 = notifSetup2.Mmu;
                        MSE setupMSE2 = notifSetup2.Mse;

                        var wacMDMM = new TerranovaReadingsV1WebApiClientMock();
                        wacMDMM.ExecutionResult = TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk;
                        var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                        wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                        var deviceDataService = BuildDeviceDataService(uow, wacMDMM, wacMDMW);
                        var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm");

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");

                        InsertParam(uow, setupIdn2, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm2");
                        InsertParam(uow, setupIdn2, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm2");

                        InsertParam(uow, setupIdn2, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw2");
                        InsertParam(uow, setupIdn2, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw2");

                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMM);
                        InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMW);
                        InsertSampleMIDEDT(setupMSE2.IDN, setupMSE2.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMM);
                        InsertSampleMIDEDT(setupMSE2.IDN, setupMSE2.KSE, -10, uow, destination: MdmDeviceDataDestinationType.MDMW);

                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };

                        // RUN THE SERVICE THAT ACTUALLY EXPORT DEVICE DATA
                        await deviceDataService.SendDeviceDataToRetiEnergiaV1Async(100, 1, cancellationToken);

                        foreach (var dest in dests)
                        {

                            qb.Append("select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedts = qb.Search<M_IDEDT>();
                            qb.Append("select * from M_IDEDTH where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            var dbMidedths = qb.Search<M_IDEDTH>();

                            Assert.Empty(dbMidedts);
                            Assert.Equal(2, dbMidedths.Count);

                            var dbMidedth = dbMidedths.Where(x => x.IDN == setupMSE.IDN && x.KSE == setupMSE.KSE).FirstOrDefault();
                            Assert.NotNull(dbMidedth);
                            Assert.NotNull(dbMidedth.DATOR);
                            Assert.Contains("Success", dbMidedth.DATOR);

                            dbMidedth = dbMidedths.Where(x => x.IDN == setupMSE2.IDN && x.KSE == setupMSE2.KSE).FirstOrDefault();
                            Assert.NotNull(dbMidedth);
                            Assert.NotNull(dbMidedth.DATOR);
                            Assert.Contains("Success", dbMidedth.DATOR);
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task ErpNotificationServiceTest_CleanupHistoryAsync(CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uow, "M_EDED", "M_IDEDP", "M_IDEDT", "M_IDEDTH", "M_IDED", "M_IDEDC");

                        var qb = uow.CreateQueryBuilder();

                        string setupIdn = SampleORM.SampleIDN;
                        string setupIdnex = SampleORM.SampleIDN;
                        MdmHesPluginKind setupPlugin = MdmHesPluginKind.EnelTwoBeat;
                        MdmServiceKind setupService = MdmServiceKind.Electric;
                        string codmse = "08T4E5A7414012801";
                        string codute = "00007E06004135";
                        var notifSetup1 = new ErpNotificationEnvironmentSetup();
                        notifSetup1.Create(uow, setupService, setupIdn, setupIdnex, codmse, codute, DateTime.Today.AddYears(-10), null, setupPlugin, null, null);

                        SINFO setupSinfo = notifSetup1.Sinfo;
                        M_PLG setupMplg = notifSetup1.Mplg;
                        CompanyMainInfoV1 setupCompany = notifSetup1.Company;
                        MMU setupMMU = notifSetup1.Mmu;
                        MSE setupMSE = notifSetup1.Mse;

                        var wacMDMM = new TerranovaReadingsV1WebApiClientMock();
                        wacMDMM.ExecutionResult = TerranovaReadingsV1WebApiClientMockExecutionResult.PluginReturnOk;
                        var wacMDMW = new TerranovaWorkForceV1WebApiClientMock();
                        wacMDMW.ExecutionResult = TerranovaWorkForceV1WebApiClientMockExecutionResult.PluginReturnOk;

                        var deviceDataService = BuildDeviceDataService(uow, wacMDMM, wacMDMW);
                        var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl, "urlmdmm");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode, "modemdmm");

                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl, "urlmdmw");
                        InsertParam(uow, setupIdn, MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode, "modemdmw");

                        var dests = new List<MdmDeviceDataDestinationType>() {
                            MdmDeviceDataDestinationType.MDMM,
                            MdmDeviceDataDestinationType.MDMW
                        };

                        var nData = 60;
                        var exportCleanupDays = 30u;
                        var dtaGap = 7;
                        int deltaDtaDays = 0;
                        for (var dataIdx = 0; dataIdx < nData; dataIdx++)
                        {
                            deltaDtaDays += dtaGap;
                            InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, -deltaDtaDays, destination: MdmDeviceDataDestinationType.MDMM);
                            InsertSampleMIDEDT(setupMSE.IDN, setupMSE.KSE, -10, uow, -deltaDtaDays, destination: MdmDeviceDataDestinationType.MDMW);
                        }
                        // RUN THE SERVICE THAT ACTUALLY EXPORT DEVICE DATA
                        await deviceDataService.SendDeviceDataToRetiEnergiaV1Async(100, 2, cancellationToken);

                        qb.Append("select * from M_IDEDT");
                        var dbMidedts = qb.Search<M_IDEDT>();
                        qb.Append("select * from M_IDEDTH");
                        var dbMidedths = qb.Search<M_IDEDTH>();

                        Assert.Empty(dbMidedts);
                        Assert.Equal(nData * dests.Count, dbMidedths.Count);

                        // RUN THE SERVICE THAT CLEANUP THE EXPORT HISTORY
                        await deviceDataService.CleanProcessedDataAsync(200, 1, 0, exportCleanupDays, cancellationToken);

                        foreach (var dest in dests)
                        {

                            qb.Append("select * from M_IDEDT where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            dbMidedts = qb.Search<M_IDEDT>();
                            qb.Append("select * from M_IDEDTH where 1=1");
                            qb.AddFilterContainsClause(new TrnStringArrayFilter(dest.GetDbValue()), "TDEST");
                            dbMidedths = qb.Search<M_IDEDTH>();

                            Assert.Empty(dbMidedts);
                            Assert.Equal(exportCleanupDays / dtaGap, dbMidedths.Count);
                            Assert.Equal(dbMidedths.Count, dbMidedths.Where(x => x.DTA >= DateTime.Now.AddDays(-exportCleanupDays)).Count());
                        }
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private void InsertSampleMIDEDT(string idn, string kse, int dtsDeltaMinutes, EnelTwoBeatQueuesV1UnitOfWork uow, int dtaDeltaDays = 0, MdmDeviceDataDestinationType destination = MdmDeviceDataDestinationType.MDMM)
        {
            var qb = uow.CreateQueryBuilder();
            var now = DateTime.Now;
            var midedtToBeSent1 = new M_IDEDT()
            {
                TDEST = destination,
                DTS = now.AddMinutes(dtsDeltaMinutes),
                IDN = idn,
                KSE = kse,
                CODE = MdmDeviceDataCode.ReachabilityStatus,
                DTA = now.AddDays(dtaDeltaDays),
                DTE = now,
                DTC = now.AddMinutes(-1),
                RSRC = MdmExternalDataSource.Hes,
                TSRC = MdmDataSourceKind.Assumed,
                CAT = MdmDeviceDataCategory.DeviceDiagnostics,
                VAL = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue("REAC", now.AddMinutes(-10), null, null, null),
                UOM = null,
            };

            qb.Append($@"insert into M_IDEDT (TDEST, DTS, IDN, KSE, CODE, DTA, DTE, DTC, RSRC, TSRC, CAT, VAL, UOM, UCD)
                            values (@TDEST, @DTS, @IDN, @KSE, @CODE, @DTA, @DTE, @DTC, @RSRC, @TSRC, @CAT, @VAL, @UOM, @UCD)");
            qb.AddParams(midedtToBeSent1);
            var affectedItems = qb.Execute();
            Assert.Equal(1, affectedItems);
        }

        public enum TerranovaReadingsV1WebApiClientMockExecutionResult
        {
            PluginReturnOk,
            PluginReturnKo,
            UrlNotFound,
            PluginReturnKoAtFirstElementOkOtherwise
        }

        #region Skip

        [Theory(Skip = "For debug use only, NO TRANSACTION"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ErpNotificationServiceTest_TestForDebugMDMMWorkflowAsync(CancellationToken cancellationToken)
        {
            using (var uow = new EnelTwoBeatQueuesV1UnitOfWork(TestContext, new ConcurrentQueue<QueueCommandV1>()))
            {
                string codmse = "04E1E5A2111283676";
                string codute = "IT250E32462302";

                var deviceDataService = BuildDeviceDataService(uow);
                var serviceEnelTB = BuildIEnelTwoBeatV1Service(uow);

                DateTime dt1 = new DateTime(2021, 7, 13, 18, 11, 33);
                DateTime dt2 = new DateTime(2021, 7, 14, 19, 12, 33);
                DateTime dt3 = new DateTime(2021, 7, 15, 20, 13, 33);
                DateTime dt4 = new DateTime(2021, 7, 16, 21, 14, 33);

                DateTime dtStatus1 = new DateTime(2021, 7, 13, 10, 11, 33);
                DateTime dtStatus2 = new DateTime(2021, 7, 14, 11, 12, 33);
                DateTime dtStatus3 = new DateTime(2021, 7, 15, 12, 13, 33);
                DateTime dtStatus4 = new DateTime(2021, 7, 16, 13, 14, 33);

                string status1 = "RAG";
                string status2 = "IRR";
                string status3 = "INS";
                string status4 = "RIM";
                string dtFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz";

                string xmlMessage1 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus1.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status1}\" ns2:result=\"OK\" ns2:timestamp=\"{dt1.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage1 });

                string xmlMessage2 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus2.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status2}\" ns2:result=\"OK\" ns2:timestamp=\"{dt2.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage2 });

                string xmlMessage3 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus3.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status3}\" ns2:result=\"OK\" ns2:timestamp=\"{dt3.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage3 });

                string xmlMessage4 = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCommissioningList xmlns:ns2=\"http://twobeat.enel.com/publishcommissioning/types/1.0\" ns2:responseListIdentifier=\"1202666197190860\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"2019-08-19T08:46:30.859+02:00\"><ns2:publishCommissioning ns2:replyId=\"10f3edca-d77c-47e5-aea9-9bb9cf7a540c\" ns2:itemId=\"1\" ns2:meterSerialNumber=\"{codmse}\" ns2:supplyPointId=\"{codute}\" ns2:commissioningDate=\"{dtStatus4.ToString(dtFormat, CultureInfo.InvariantCulture)}\" ns2:meterStatus=\"{status4}\" ns2:result=\"OK\" ns2:timestamp=\"{dt4.ToString(dtFormat, CultureInfo.InvariantCulture)}\"/></ns2:publishCommissioningList>";
                serviceEnelTB.ParsePublishEvent(new QueueTextMessageV1() { QueueName = JMSEnelTwoBeatContants.PublishCommissioningEventQueueName, Value = xmlMessage4 });

                await deviceDataService.PrepareExportAsync(1000, 1, cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        #endregion

        private DeviceAlarmSettingsHelperV1 GetCompaniesDeviceAlarmSettings(IMdmUnitOfWork uow, ITrnTextEncryptor encryptor)
        {
            var result = new DeviceAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadDeviceAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, encryptor).IDN);
            return result;
        }
    }
}
