using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IREE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREAT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx.M_UREATH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.WebApi.Query.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class ReadingServiceTest : MdmNonParallelTester
    {
        public static IEnumerable<object[]> GetReadingImportTestData()
        {
            yield return new object[] { MdmReadingValidity.Ok };
            yield return new object[] { MdmReadingValidity.Invalid };
            yield return new object[] { MdmReadingValidity.Null };
        }

        [Theory, MemberData(nameof(GetReadingImportTestData))]
        public void ReadingV1Service_ImportReading(MdmReadingValidity readingValidity)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "UTE", "MSE", "MMU");
                    var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReading = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                    ReadingV1Service svcReading = new ReadingV1Service(repoReading, repoBufReading, repoExportReading, repoUnknownExportReading) { UnitOfWork = uow };
                    MdmServiceKind service = MdmServiceKind.Electric;

                    var sinfo = SampleORM.BuildSampleSINFO();
                    var createdSinfo = SINFODB.Create(sinfo, uow);

                    var mse = SampleORM.BuildSampleMSE(service, uow.Context, createdSinfo.IDN, "0123456789");
                    var createdMse = MSEDB.Create(mse, uow);

                    var ute = SampleORM.BuildSampleUTE(service, uow.Context, createdSinfo.IDN);
                    var createdUte = UTEDB.Create(ute, uow);

                    var mmu = SampleORM.BuildSampleMMU(createdUte, createdMse, uow.Context);
                    mmu.DMON = DateTime.Today.AddDays(-1);
                    var createdMmu = MMUDB.Create(mmu, uow);

                    string companyId = sinfo.GetId(uow.Encryptor);

                    var buffReading = new InternalReadingRawDataV1()
                    {
                        DeviceSerialNumber = mse.CODMSE,
                        RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
                        Origin = MdmReadingOrigin.Spontaneous,
                        PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                        ReadingType = MdmReadingType.Daily,
                        Source = MdmExternalDataSource.Hes,
                        Timestamp = DateTime.Today,
                        ValidationStatus = readingValidity,
                        Value = 10,
                        ValueRate1 = 2.1,
                        ValueRate2 = 2.2,
                        ValueRate3 = 2.3,
                        ValueRate4 = 2.4,
                        ValueRate5 = 1.5,
                        ValueRate6 = 1.6,
                        RequestId = Guid.NewGuid()
                    };
                    var createdReadings = repoBufReading.Create(buffReading);

                    svcReading.ImportNewItemsAsync(10, 1, new CancellationToken())
                        .Wait();

                    svcReading.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, new CancellationToken()).Wait();

                    svcReading.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, new CancellationToken()).Wait();

                    var m_ireaKey = new M_IREAKEY()
                    {
                        IDN = sinfo.IDN,
                        DTCL = buffReading.Timestamp.Value,
                        KSE = createdMse.KSE,
                        TLE = buffReading.ReadingType.Value,
                        TYPL = buffReading.PhysicalQuantity.Value
                    };
                    var m_irea = M_IREADB.Load(m_ireaKey, uow);

                    CheckEqual(m_irea, sinfo.IDN, mse.KSE, buffReading);

                    Assert.Equal(m_irea.FSTPV, readingValidity == MdmReadingValidity.Ok ? MdmReadingPrevalidationResult.Ok : MdmReadingPrevalidationResult.Ko);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory, MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_InternalReadingsElaborated_WorkFlowManagerV1Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MMU", "MSE", "M_IREA", "UTE");

                    var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReading = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                    ReadingV1Service svcReading = new ReadingV1Service(repoReading, repoBufReading, repoExportReading, repoUnknownExportReading) { UnitOfWork = uow };
                    var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                    var alarmSettings = GetCompaniesMeasurementAlarmSettings(uow);

                    var sinfo = SampleORM.BuildSampleSINFO();
                    SINFODB.Create(sinfo, uow);
                    string codmseE = "mse001E";
                    string coduteE = "ute001E";
                    string codmseG = "mse001G";
                    string coduteG = "ute001G";
                    MMU mmu = SampleORM.CreateSampleUTEMMUMSE(Abstractions.MdmServiceKind.Electric, uow, codmseE, coduteE).Item1;
                    MMU mmuG = SampleORM.CreateSampleUTEMMUMSE(Abstractions.MdmServiceKind.Gas, uow, codmseG, coduteG).Item1;

                    var validReading = SampleStorage.SampleDto.CreateBufferedSampleReading(codmseE, codmseE, MdmServiceKind.Electric, MdmReadingType.Daily, DateTime.Now.AddMinutes(1), uow, MdmReadingOrigin.Spontaneous, MdmReadingValidity.Ok);
                    var invalidReading = SampleStorage.SampleDto.CreateBufferedSampleReading(codmseE, codmseE, MdmServiceKind.Electric, MdmReadingType.Daily, DateTime.Now.AddMinutes(2), uow, MdmReadingOrigin.Spontaneous, MdmReadingValidity.Invalid);
                    var invalidReadingGas = SampleStorage.SampleDto.CreateBufferedSampleReading(codmseG, codmseG, MdmServiceKind.Gas, MdmReadingType.Daily, DateTime.Now.AddMinutes(2), uow, MdmReadingOrigin.Spontaneous, MdmReadingValidity.Ok);

                    await svcReading.ImportNewItemsAsync(10, 1, new CancellationToken());

                    await svcReading.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                    .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                      .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                      .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, alarmSettings, cancellationToken)
                        .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                        .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                    var m_ireaAll = M_IREADB.Search(MdmServiceKind.Electric, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow);
                    m_ireaAll.AddRange(M_IREADB.Search(MdmServiceKind.Gas, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow));

                    M_IREAKEY m_IREAKEYvalid = null;
                    M_IREAKEY m_IREAKEYInvalid = null;
                    M_IREAKEY m_IREAKEYInvalidGas = null;

                    foreach (var item in m_ireaAll)
                    {
                        if (mmu.KSE == item.KSE && item.FSTPV == MdmReadingPrevalidationResult.Ok)
                        {
                            m_IREAKEYvalid = item;
                        }

                        if (mmu.KSE == item.KSE && item.FSTPV == MdmReadingPrevalidationResult.Ko)
                        {
                            m_IREAKEYInvalid = item;
                        }

                        if (mmuG.KSE == item.KSE)
                        {
                            m_IREAKEYInvalidGas = item;
                        }
                    }





                    var test = M_IREADB.Search(Abstractions.MdmServiceKind.Electric, null, null, null, null, new CrossPlatform.Core.Abstractions.Data.TrnStringArrayFilter()
                    {
                        Value = new List<string>() { mmu.CODMSE }
                    }, null, null, null, null, null, null, null, null, null, null, null, 1000, uow);

                    if (test.Count != 2)
                    {
                        Assert.True(false, "WorkFlowElaboratedManager has elaborated too many readings");
                    }

                    var validReadingEx = M_IREADB.Search(MdmServiceKind.Electric, new TrnModelKeyArrayFilter<M_IREAKEY>(m_IREAKEYvalid.GetId(uow.Encryptor), uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow).FirstOrDefault();
                    Assert.True(validReadingEx.FSTPV == MdmReadingPrevalidationResult.Ok);

                    var invalidReadingEx = M_IREADB.Search(MdmServiceKind.Electric, new TrnModelKeyArrayFilter<M_IREAKEY>(m_IREAKEYInvalid.GetId(uow.Encryptor), uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow).FirstOrDefault();
                    Assert.True(invalidReadingEx.FSTPV == MdmReadingPrevalidationResult.Ko);

                    var invalidReadingGasEx = M_IREADB.Search(MdmServiceKind.Gas, new TrnModelKeyArrayFilter<M_IREAKEY>(m_IREAKEYInvalidGas.GetId(uow.Encryptor), uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 1000, uow).FirstOrDefault();

                    Assert.True(!invalidReadingGasEx.FSTPV.HasValue);


                    M_IREADB.Delete(m_IREAKEYvalid, uow);

                    validReading = SampleStorage.SampleDto.CreateBufferedSampleReading(codmseE, codmseE, MdmServiceKind.Electric, MdmReadingType.Daily, m_IREAKEYvalid.DTCL, uow, MdmReadingOrigin.Spontaneous, MdmReadingValidity.Ok);

                    await svcReading.ImportNewItemsAsync(10, 1, new CancellationToken());

                    await svcReading.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                     .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                      .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                      .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, alarmSettings, cancellationToken)
                        .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                        .ConfigureAwait(false);

                    await svcReading.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                    var validReadingExList = M_IREEDB.SearchForTestMethod(m_IREAKEYvalid.IDN, m_IREAKEYvalid.KSE, m_IREAKEYvalid.DTCL, m_IREAKEYvalid.DTCL.ToString("HHmm"), m_IREAKEYvalid.TYPL, m_IREAKEYvalid.TLE, 1000, uow);

                    Assert.True(validReadingExList.Count == 1 && validReadingExList.Count(dd => dd.FACT != null) == 1);


                    inTransaction.Cancel = true;
                })
                .ConfigureAwait(false);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestImportNewItemsAsync_OneItemDoesNotExistsOnDbAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA");

                        var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                        var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                        var repoExportReading = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                        var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                        var service = new ReadingV1Service(repoReading, repoBufReading, repoExportReading, repoUnknownExportReading) { UnitOfWork = uow };
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                        var alarmSettings = GetCompaniesMeasurementAlarmSettings(uow);

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow);

                        // add non existing serial
                        var fakeRaw = new InternalReadingRawDataV1()
                        {
                            DeviceSerialNumber = "FAKE",
                            Origin = MdmReadingOrigin.Spontaneous,
                            PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                            ReadingType = MdmReadingType.Daily,
                            Source = MdmExternalDataSource.Hes,
                            Timestamp = DateTime.Today,
                            ValidationStatus = MdmReadingValidity.Ok,
                            Value = 10,
                            ValueRate1 = 9,
                            ValueRate3 = 1,
                        };
                        dataSet.Add(fakeRaw);

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = Guid.Empty });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count, "Error on bulk insert");

                        await service.ImportNewItemsAsync(100, 1, new CancellationToken());

                        await service.WorkFlowElaboratedManagerAsync(1000, 100, alarmSettings, cancellationToken)
                            .ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREA");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count - 1, "Error on import new items");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestImportNewItemsAsync_OneDuplicatedItemAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "UTE", "MSE", "MMU");

                        var repoReading = new ReadingV1DbRepository() { UnitOfWork = uow };
                        var repoBufReading = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                        var repoExportReading = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                        var repoUnknownExportReading = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                        var service = new ReadingV1Service(repoReading, repoBufReading, repoExportReading, repoUnknownExportReading) { UnitOfWork = uow };
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };
                        var alarmSettings = GetCompaniesMeasurementAlarmSettings(uow);

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow);

                        //add duplicated item
                        dataSet.Add(dataSet[0]);

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = Guid.Empty });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count, "Error on bulk insert");

                        await service.ImportNewItemsAsync(100, 100, new CancellationToken());

                        await service.WorkFlowElaboratedManagerAsync(1000, 100, alarmSettings, cancellationToken)
                            .ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREA");
                        Assert.True(qb.QuerySingle<int>() == dataSet.Count - 1, "Error on import new items");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestImportReadingAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "M_EREAR", "M_IREAP", "M_IREAPH", "M_IREATH", "UTE", "MSE", "MMU");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, variableData: true);

                        var readingWithUnknowMSE = dataSet[0].SerializeAsJson(TestContext).DeserializeJson<InternalReadingRawDataV1>(TestContext);
                        readingWithUnknowMSE.DeviceSerialNumber = "Fake1";
                        readingWithUnknowMSE.RemoteReadingId = "Fake";
                        dataSet.Add(readingWithUnknowMSE);
                        //dataSet.Add(dataSet[0]);

                        int rowToProcess = dataSet.Count - 1;

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        qb.AppendSelectQuery<M_EREA>();
                        var fakeMerea = qb.Search<M_EREA>().Where(e => e.CODMSE == readingWithUnknowMSE.DeviceSerialNumber).First();

                        Assert.True(GetCountRow("M_EREA", uow) == dataSet.Count, "Error on bulk insert");

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);


                        Assert.Equal(rowToProcess, GetCountRow("M_IREAP", uow));
                        Assert.Equal(1, GetCountRow("M_EREAR", uow));
                        qb.AppendSelectQuery<M_IREAP>();
                        var mireaps = qb.Search<M_IREAP>();
                        Assert.True(mireaps.All(ir => CheckEqual(ir, SampleORM.SampleIDN, SampleORM.SampleKSE, dataSet.Where(er => er.Timestamp.TryPackDateTimeyyyyMMddHHmm() == ir.DTCL.AsFormattedDateTimeString("yyyyMMddHHmm")).First())));

                        qb.AppendSelectQuery<M_EREAR>();
                        var merear = qb.Search<M_EREAR>().First();
                        CheckEqual(merear, fakeMerea);

                        await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        Assert.Equal(rowToProcess, GetCountRow("M_IREA", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.Imported, uow));

                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(rowToProcess, GetCountRow("M_IREAT", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.Exported, uow));
                        qb.AppendSelectQuery<M_IREAT>();
                        var mireats = qb.Search<M_IREAT>();
                        Assert.True(mireats.All(it => CheckEqual(it, SampleORM.SampleIDN, SampleORM.SampleKSE, dataSet.Where(er => er.Timestamp.TryPackDateTimeyyyyMMddHHmm() == it.DTCL.AsFormattedDateTimeString("yyyyMMddHHmm")).First())));

                        await uow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAP", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.FinalStatus, uow));

                        await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAT", uow));

                        var nExportedRows = GetCountRow("M_IREATH", uow);

                        Assert.Equal(rowToProcess, nExportedRows);

                        //simulate duplicated Data
                        // i import again same reding
                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                        await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        Assert.Equal(2, GetCountRow("M_EREAR", uow));
                        //I prevalidate readings
                        await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        Assert.Equal(rowToProcess, GetCountRow("M_IREA", uow));
                        Assert.Equal(rowToProcess * 2, GetCountRowHistoricalTable(MdmReadingStatus.Validated, uow));

                        //I Import in reporting table
                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(rowToProcess, GetCountRow("M_IREA", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.Imported, uow));
                        Assert.Equal(rowToProcess * 2, GetCountRowHistoricalTable(MdmReadingStatus.FinalStatus, uow));

                        var nProcessingHistoryRows = GetCountRow("M_IREAPH", uow);

                        // Test deletetion of only the rows with DTP older than DefaultReadingHistoryCleanupDays.
                        // Must not delete rows with older DTCL
                        qb.Append($@"update top({nProcessingHistoryRows / 2}) M_IREAPH set DTP = @OLDDT;
                                     update M_IREAPH set DTCL = @OLDEST");
                        qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                        qb.AddParam("@OLDEST", DateTime.Now.AddDays(-(365 + 1)), StringDateMode.yyyyMMddHHmm);
                        var nRowsAffected = qb.Execute();

                        qb.Append($@"update top({nExportedRows / 3}) M_IREATH set DTP = @OLDDT");
                        qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                        nRowsAffected = qb.Execute();

                        await service.WorkFlowElaboratedManager_PerfomCleanupReadingHistoryItemsAsync(1000, 100, MeasurementsVirtualServiceConfiguration.DefaultReadingHistoryCleanupDays, cancellationToken);

                        Assert.Equal(nProcessingHistoryRows - (nProcessingHistoryRows / 2), GetCountRow("M_IREAPH", uow));
                        Assert.Equal(nExportedRows - (nExportedRows / 3), GetCountRow("M_IREATH", uow));

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        //[Theory(), MemberData(nameof(GetCancellationTokenNone))]
        [Theory(Skip = "Need real Terranova Tamm (MDMServiceEvents)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_WorkFlowManager_SendUnknownReadingsExportedToTammTestWithRealTerranovaTamm(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UREAT", "M_UREATH", "M_SCFG");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        SampleORM.CreateSampleM_UREAT(processingDate1, uow);

                        var ureatItems = M_UREATDB.Search(uow);
                        Assert.True(ureatItems.Count == 1);

                        var ureathItems = M_UREATHDB.Search(uow);
                        Assert.True(ureathItems.Count == 0);

                        var idnItems = ureatItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        await service.WorkFlowManager_SendUnknownReadingsExportedToTammAsync(1, 1, cancellationToken).ConfigureAwait(false);

                        ureatItems = M_UREATDB.Search(uow);
                        Assert.True(ureatItems.Count == 0);

                        ureathItems = M_UREATHDB.Search(uow);
                        Assert.True(ureathItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public static IEnumerable<object[]> SendUnknownReadingsExportedToTammTestWithMockedTerranovaTammDataTest()
        {
            yield return new object[] { "1 | all sent successfully", true, true, CancellationToken.None };
            yield return new object[] { "2 | all sent unsuccessfully", false, true, CancellationToken.None };
            yield return new object[] { "3 | some sent successfully #1", true, false, CancellationToken.None };
            yield return new object[] { "4 | Asome sent successfully #2", false, false, CancellationToken.None };
        }

        [Theory(), MemberData(nameof(SendUnknownReadingsExportedToTammTestWithMockedTerranovaTammDataTest))]
        public async Task ReadingV1Service_WorkFlowManager_SendUnknownReadingsExportedToTammTestWithMockedTerranovaTamm(string userDescription, bool outcomeSending, bool outcomeForAllData, CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UREAT", "M_UREATH", "M_SCFG");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-1);
                        var processingDate2 = dtNow.AddDays(-2);
                        var processingDate3 = dtNow.AddDays(-3);
                        SampleORM.CreateSampleM_UREAT(processingDate1, uow);
                        SampleORM.CreateSampleM_UREAT(processingDate2, uow);
                        SampleORM.CreateSampleM_UREAT(processingDate3, uow);

                        var ureatItems = M_UREATDB.Search(uow);
                        Assert.True(ureatItems.Count == 3);

                        var ureathItems = M_UREATHDB.Search(uow);
                        Assert.True(ureathItems.Count == 0);

                        var idnItems = ureatItems.Select(x => x.IDN).Distinct().ToList();

                        foreach (var idn in idnItems)
                        {
                            var proxySettings = new RetiAmmProxySettingsV1()
                            {
                                IsTammMobileGasKeyRequestProxyEnabled = true,
                                IsTammMobileWaterKeyRequestProxyEnabled = true,
                                IsTammMobileGasDataProxyEnabled = true,
                                IsTammMobileWaterDataProxyEnabled = true,
                                Url = "http://localhost:9949/MDMServiceEvents.svc"
                            };

                            var scfg = new M_SCFG(idn, MdmSwSettingConstants.ParamCodeFormTammProxySettings, JsonConvert.SerializeObject(proxySettings));
                            M_SCFGDB.Create(scfg, uow);
                        }

                        TerranovaRetiAMMV1HesResolver.SetRepository(MdmHesPluginKind.Terranova, (RetiAmmProxySettingsV1 proxySettings, ITrnUnitOfWork uow) =>
                        {
                            var channelIMDMServiceEvents = MockUtils.CreateChannelIMDMServiceEventsPushErpReadingsMock(outcomeSending, outcomeForAllData);

                            var mockHesTerranovaRepo = MockUtils.CreateTerranovaTammIntegrationV1RepositoryMock(proxySettings, uow, channelIMDMServiceEvents);
                            return mockHesTerranovaRepo.Object;
                        });

                        await service.WorkFlowManager_SendUnknownReadingsExportedToTammAsync(1000, 1000, cancellationToken).ConfigureAwait(false);

                        ureatItems = M_UREATDB.Search(uow);
                        ureathItems = M_UREATHDB.Search(uow);

                        if (outcomeSending && outcomeForAllData)
                        {
                            Assert.True(ureatItems.Count == 0);
                            Assert.True(ureathItems.Count == 3);
                        }

                        if (!outcomeSending && outcomeForAllData)
                        {
                            Assert.True(ureatItems.Count == 3);
                            Assert.True(ureathItems.Count == 0);
                        }

                        if (outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(ureatItems.Count == 2);
                            Assert.True(ureathItems.Count == 1);
                        }

                        if (!outcomeSending && !outcomeForAllData)
                        {
                            Assert.True(ureatItems.Count == 1);
                            Assert.True(ureathItems.Count == 2);
                        }

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                var errorMsg = $"{userDescription} - {ex.Message}";
                Assert.True(false, errorMsg);
            }
        }

        [Fact(Skip = "Only for debug")]
        public async void DebugSendReadingTest()
        {
            try
            {
                using (var internaluow = DependencyResolverV1.GetDeviceEventV1UnitOfWork(TestContext))
                {
                    
                    await internaluow.DeviceEventV1Service.WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                }

                using (IReadingV1UnitOfWork internaluow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await internaluow.ReadingV1Service.WorkFlowManager_SendUnknownReadingsExportedToTammAsync(10, 1, CancellationToken.None).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_CleanupUnknownHistoricalReadingsExportedTest(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_UREATH");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dtNow = DateTime.Now;
                        var processingDate1 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays);
                        var processingDate2 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 1);
                        var processingDate3 = dtNow.AddDays(-TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays - 2);
                        SampleORM.CreateSampleM_UREATH(processingDate1, processingDate1, uow);
                        SampleORM.CreateSampleM_UREATH(processingDate2, processingDate2, uow);
                        SampleORM.CreateSampleM_UREATH(processingDate3, processingDate3, uow);

                        var ureathItems = M_UREATHDB.Search(uow);
                        Assert.True(ureathItems.Count == 3);

                        await service.WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalReadingsExportedItemsAsync(1, TerranovaRetiAMMVirtualServiceConfiguration.DefaultHistoricalDataCleanUpDays, cancellationToken).ConfigureAwait(false);

                        ureathItems = M_UREATHDB.Search(uow);
                        Assert.True(ureathItems.Count == 1);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }
        
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestReadingProcessingForAlarmAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uow))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "M_IREAA", "M_EREAR", "M_IREAP", "M_IREAPH", "M_IREATH", "UTE", "MSE", "MMU");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, variableData: true);

                        MeasurementAlarmElectricSettingsV1 alarmSettingsToSave = new()
                        {
                            Consumption = new ConsumptionAlarmElectricSettingsV1()
                            {
                                InvalidTotalizer = new InvalidConsumptionAlarmElectricSettingsV1()
                                {
                                    ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                                    {
                                        IsEnabled = true,
                                        Severity = MdmAlarmSeverity.Medium,
                                        CounterThreshold = 4,
                                        ValidSamplesCounterThresholdForAutoResolution = 10
                                    }
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(new SINFOKEY { IDN = SampleORM.SampleIDN }.GetId(uow.Encryptor), alarmSettingsToSave);

                        var readingWithUnknowMSE = dataSet[0].SerializeAsJson(TestContext).DeserializeJson<InternalReadingRawDataV1>(TestContext);
                        readingWithUnknowMSE.DeviceSerialNumber = "Fake1";
                        readingWithUnknowMSE.RemoteReadingId = "Fake";
                        dataSet.Add(readingWithUnknowMSE);

                        int rowToProcess = dataSet.Count - 1;

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        qb.AppendSelectQuery<M_EREA>();
                        var fakeMerea = qb.Search<M_EREA>().Where(e => e.CODMSE == readingWithUnknowMSE.DeviceSerialNumber).First();

                        Assert.True(GetCountRow("M_EREA", uow) == dataSet.Count, "Error on bulk insert");

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);

                        Assert.Equal(rowToProcess, GetCountRow("M_IREAP", uow));
                        Assert.Equal(1, GetCountRow("M_EREAR", uow));
                        qb.AppendSelectQuery<M_IREAP>();
                        var mireaps = qb.Search<M_IREAP>();
                        Assert.True(mireaps.All(ir => CheckEqual(ir, SampleORM.SampleIDN, SampleORM.SampleKSE, dataSet.Where(er => er.Timestamp.TryPackDateTimeyyyyMMddHHmm() == ir.DTCL.AsFormattedDateTimeString("yyyyMMddHHmm")).First())));

                        qb.AppendSelectQuery<M_EREAR>();
                        var merear = qb.Search<M_EREAR>().First();
                        CheckEqual(merear, fakeMerea);

                        await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        Assert.Equal(rowToProcess, GetCountRow("M_IREA", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.Imported, uow));

                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(rowToProcess, GetCountRow("M_IREAT", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.Exported, uow));
                        qb.AppendSelectQuery<M_IREAT>();
                        var mireats = qb.Search<M_IREAT>();
                        Assert.True(mireats.All(it => CheckEqual(it, SampleORM.SampleIDN, SampleORM.SampleKSE, dataSet.Where(er => er.Timestamp.TryPackDateTimeyyyyMMddHHmm() == it.DTCL.AsFormattedDateTimeString("yyyyMMddHHmm")).First())));

                        qb.AppendSelectQuery<M_IREAP>();
                        var exportedMireap = qb.Search<M_IREAP>().Where(item => item.FST == MdmReadingStatus.Exported);

                        await uow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);

                        qb.AppendSelectQuery<M_IREAA>();
                        var mireaas = qb.Search<M_IREAA>();
                        Assert.Equal(exportedMireap.Count(), mireaas.Count);
                        foreach (var expItem in exportedMireap)
                        {
                            var mireaa = mireaas.Where(almItem => almItem.IDN == expItem.IDN && almItem.KSE == expItem.KSE && almItem.DTCL == expItem.DTCL).Single();
                            Assert.True(mireaa.DTS >= expItem.DTE);
                            Assert.Equal(expItem.TYPL, mireaa.TYPL);
                            Assert.Equal(expItem.TLE, mireaa.TLE);
                            Assert.Equal(expItem.TSRC, mireaa.TSRC);
                            Assert.Equal(expItem.DTE, mireaa.DTE);
                            Assert.Equal(expItem.FVAL, mireaa.FVAL);
                            Assert.Equal(expItem.FVALD, mireaa.FVALD);
                            Assert.Equal(expItem.RSRC, mireaa.RSRC);
                            Assert.Equal(expItem.VTOT, mireaa.VTOT);
                            Assert.Equal(expItem.VR1, mireaa.VR1);
                            Assert.Equal(expItem.VR2, mireaa.VR2);
                            Assert.Equal(expItem.VR3, mireaa.VR3);
                            Assert.Equal(expItem.VR4, mireaa.VR4);
                            Assert.Equal(expItem.VR5, mireaa.VR5);
                            Assert.Equal(expItem.VR6, mireaa.VR6);
                            Assert.Equal(expItem.FSTPV, mireaa.FSTPV);
                            Assert.Equal(expItem.DTPV, mireaa.DTPV);
                            Assert.Equal(expItem.REQID, mireaa.REQID);
                            Assert.Equal(expItem.ORDC, mireaa.ORDC);
                            Assert.Null(mireaa.PTAG);
                            Assert.True(mireaa.UCD > DateTime.MinValue);
                        }

                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAP", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.ProcessedForAlarmsGeneration, uow));

                        await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAT", uow));

                        var nExportedRows = GetCountRow("M_IREATH", uow);

                        Assert.Equal(rowToProcess, nExportedRows);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestDuplicateRowAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "UTE", "MSE", "MMU");

                        var service = uow.ReadingV1Service;

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow);

                        dataSet = dataSet.Where((row, index) => index < 3).ToList();
                        var readingDuplicated = dataSet[0].SerializeAsJson(TestContext).DeserializeJson<InternalReadingRawDataV1>(TestContext);
                        dataSet.Add(readingDuplicated);
                        //dataSet.Add(dataSet[0]);

                        int rowToProcess = dataSet.Count;

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        Assert.True(GetCountRow("M_EREA", uow) == dataSet.Count, "Error on bulk insert");

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);


                        Assert.Equal(rowToProcess, GetCountRow("M_IREAP", uow));



                        await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);

                        var rowToImported = rowToProcess - 1;

                        Assert.Equal(rowToImported, GetCountRow("M_IREA", uow));
                        Assert.Equal(rowToImported, GetCountRowHistoricalTable(MdmReadingStatus.Imported, uow));
                        Assert.Equal(1, GetCountRowHistoricalTable(MdmReadingStatus.FinalStatus, uow));


                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(rowToImported, GetCountRow("M_IREAT", uow));
                        Assert.Equal(rowToImported, GetCountRowHistoricalTable(MdmReadingStatus.Exported, uow));

                        await uow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAP", uow));
                        Assert.Equal(rowToProcess, GetCountRowHistoricalTable(MdmReadingStatus.FinalStatus, uow));

                        await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken)
                          .ConfigureAwait(false);
                        Assert.Equal(0, GetCountRow("M_IREAT", uow));
                        Assert.Equal(rowToImported, GetCountRow("M_IREATH", uow));


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }


        [Theory(DisplayName = "Reading: Test invertedPhase")]
        [InlineData(true, true)]
        [InlineData(false, false)]
        public async Task ReadingV1Service_InvertionPhysicalQuantityAsync(bool invertedPhase, bool testMetrics)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    MdmMetricsFactoryStub metricsFactory = (MdmMetricsFactoryStub)uow.Context.MetricsFactory;
                    if (testMetrics)
                    {
                        metricsFactory.Settings.ProcessingAndExportEnabled = true;
                        metricsFactory.Settings.McdmReadingProcessedItemsMetricEnabled = true;
                        metricsFactory.ForceReload();
                    }

                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        Dictionary<MdmReadingMeasureType, MdmReadingMeasureType> physicalQuantitiesForInvertedPhase = new Dictionary<MdmReadingMeasureType, MdmReadingMeasureType>()
                        {
                            { MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingMeasureType.Tot_EnActive_Exc  },
                            { MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingMeasureType.Tot_EnActive_Wit  },

                            { MdmReadingMeasureType.Tot_IndReactiveEn_Wit, MdmReadingMeasureType.Tot_IndReactiveEn_Exc  },
                            { MdmReadingMeasureType.Tot_IndReactiveEn_Exc, MdmReadingMeasureType.Tot_IndReactiveEn_Wit  },


                            { MdmReadingMeasureType.Tot_CapReactiveEn_Wit, MdmReadingMeasureType.Tot_CapReactiveEn_Exc  },
                            { MdmReadingMeasureType.Tot_CapReactiveEn_Exc  , MdmReadingMeasureType.Tot_CapReactiveEn_Wit  },

                            { MdmReadingMeasureType.PeakPower_Active_Wit, MdmReadingMeasureType.PeakPower_Active_Exc  },
                            { MdmReadingMeasureType.PeakPower_Active_Exc  , MdmReadingMeasureType.PeakPower_Active_Wit  },


                            { MdmReadingMeasureType.PeakPower_Average_Active_Wit  , MdmReadingMeasureType.PeakPower_Average_Active_Wit  },
                            { MdmReadingMeasureType.PeakPower_IndReactive_Wit  , MdmReadingMeasureType.PeakPower_IndReactive_Wit  },
                            { MdmReadingMeasureType.PeakPower_IndReactive_Exc  , MdmReadingMeasureType.PeakPower_IndReactive_Exc  },
                            { MdmReadingMeasureType.PeakPower_CapReactive_Exc  , MdmReadingMeasureType.PeakPower_CapReactive_Exc  },
                        };

                        var metricTested = false;
                        foreach (var item in physicalQuantitiesForInvertedPhase)
                        {



                            MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "M_EREAR", "M_IREAP", "M_IREAPH", "M_IREATH", "UTE", "MSE", "MMU", "M_IREE");

                            var qb = uow.CreateQueryBuilder();
                            var service = uow.ReadingV1Service;

                            var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1,false);
                            dataSet[0].PhysicalQuantity = item.Key;



                            service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                            qb = uow.CreateQueryBuilder();
                            var fxcVal = invertedPhase == true ? "'X'" : "NULL";
                            qb.Append($@"update MMU set fxc = {fxcVal} ");
                            qb.Execute();


                            var uteg = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN);
                            uteg.KUT = "000003";

                            uteg.CODUTE = "S_SCAMBIO"; 
                            var ute = Create(uteg, uow);

                            var mse = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                            
                            MMU sampleMMU = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                            sampleMMU.DMON = sampleMMU.DMON.AddYears(-1);
                            sampleMMU = SampleORM.CreateSampleMMU(uow, sampleMMU);



                            await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                                .ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken)
                              .ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken)
                              .ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken)
                              .ConfigureAwait(false);

                            await uow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, cancellationToken)
                                .ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken)
                                .ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken)
                              .ConfigureAwait(false);
                            Assert.Equal(0, GetCountRow("M_IREAT", uow));
                            var nExportedRows = GetCountRow("M_IREATH", uow);
                            Assert.Equal(1, nExportedRows);

                            MdmReadingMeasureType remappedTo = invertedPhase == true ? item.Value : item.Key;

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select * from M_IREE");
                            var itemsExported = qb.Search<M_IREE>();
                            foreach (var exported in itemsExported)
                            {
                                Assert.Equal(remappedTo, exported.TYPL);
                                if (item.Key.Equals(item.Value))
                                {
                                    Assert.False(exported.FXC ?? false); //if i don't not invert PhysicalQuantity M_IREE.FXC must be false  
                                }
                                else 
                                {
                                    Assert.Equal(invertedPhase, exported.FXC ?? false);
                                }                                
                            }

                            if (testMetrics && !metricTested)
                            {
                                uow.Metrics.ForceFlush();
                                foreach (var metricPoint in metricsFactory.InMemoryExportedItems[0].GetMetricPoints())
                                {
                                    Assert.Equal(1, metricPoint.GetSumLong());
                                }

                                metricTested = true;
                            }

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select * from M_IREATH");
                            var itemsToExport = qb.Search<M_IREATH>();
                            foreach (var exported in itemsToExport)
                            {
                                Assert.Equal(item.Key, exported.TYPL);
                            }
                        }


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingV1Service_TestCleanUpProcessingAndExportingAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        MdmTester.CleanUpDbTables(uow, "M_EREA", "M_IREA", "M_EREAR", "M_IREAP", "M_IREAPH", "M_IREAT", "M_IREATH", "UTE", "MSE", "MMU");

                        var qb = uow.CreateQueryBuilder();
                        var service = uow.ReadingV1Service;

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, variableData: true);

                        var readingWithUnknowMSE = dataSet[0].SerializeAsJson(TestContext).DeserializeJson<InternalReadingRawDataV1>(TestContext);
                        readingWithUnknowMSE.DeviceSerialNumber = "Fake1";
                        readingWithUnknowMSE.RemoteReadingId = "Fake";
                        dataSet.Add(readingWithUnknowMSE);
                        //dataSet.Add(dataSet[0]);

                        int rowToProcess = dataSet.Count - 1;

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken)
                            .ConfigureAwait(false);

                                               
                        await service.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP where FST = 'V' ");
                        Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_IREAP (expected: 10)");
                        
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_IREAP set ptag  = 921025122233791");
                        qb.Execute();

                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP where FST = 'V' ");
                        Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_IREAP (expected: 10)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_IREAP set ptag  = 121025122233791");
                        qb.Execute();

                        await service.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP where FST = 'V' ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 10)");





                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        await uow.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);




                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAT ");
                        Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_IREAT (expected: 10)");
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_IREAT set ptag  = 921025122233791");
                        qb.Execute();

                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAT ");
                        Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_IREAT (expected: 10)");
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_IREAT set ptag  = 121025122233791");
                        qb.Execute();



                        await service.WorkFlowElaboratedManager_PerformExportReadingElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAT ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAT (expected: 0)");


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        public int GetCountRow(string tableName, IReadingV1UnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"select count(*) from {tableName}");
            return qb.QuerySingle<int>();
        }
        public int GetCountRowHistoricalTable(MdmReadingStatus status, IReadingV1UnitOfWork uow)
        {
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"select count(*) from M_IREAPH where FSTN = '{status.GetDbValue()}'");
            return qb.QuerySingle<int>();
        }

        private void CheckEqual(M_IREA mirea, string idn, string kse, InternalReadingRawDataV1 rawData)
        {
            Assert.True(mirea != null &&
                        mirea.IDN == idn &&
                        mirea.KSE == kse &&
                        mirea.TSRC == rawData.Origin.Value &&
                        mirea.TYPL == rawData.PhysicalQuantity.Value &&
                        mirea.TLE == rawData.ReadingType.Value &&
                        mirea.RSRC == rawData.Source.Value &&
                        mirea.FVAL == rawData.ValidationStatus.Value &&
                        mirea.VTOT == rawData.Value &&
                        mirea.DTCL.Year == rawData.Timestamp.Value.Year &&
                        mirea.DTCL.Month == rawData.Timestamp.Value.Month &&
                        mirea.DTCL.Day == rawData.Timestamp.Value.Day &&
                        mirea.DTCL.Hour == rawData.Timestamp.Value.Hour &&
                        mirea.DTCL.Minute == rawData.Timestamp.Value.Minute &&
                        mirea.DTCL.Second == rawData.Timestamp.Value.Second &&
                        mirea.VR1 == rawData.ValueRate1 &&
                        mirea.VR2 == rawData.ValueRate2 &&
                        mirea.VR3 == rawData.ValueRate3 &&
                        mirea.VR4 == rawData.ValueRate4 &&
                        mirea.VR5 == rawData.ValueRate5 &&
                        mirea.VR6 == rawData.ValueRate6 &&
                        mirea.REQID == rawData.RequestId
                        );
        }

        private bool CheckEqual(M_IREAP mireap, string idn, string kse, InternalReadingRawDataV1 rawData)
        {
            Assert.True(mireap != null &&
                        mireap.IDN == idn &&
                        mireap.KSE == kse &&
                        mireap.TSRC == rawData.Origin.Value &&
                        mireap.TYPL == rawData.PhysicalQuantity.Value &&
                        mireap.TLE == rawData.ReadingType.Value &&
                        mireap.RSRC == rawData.Source.Value &&
                        mireap.FVAL == rawData.ValidationStatus.Value &&
                        mireap.VTOT == rawData.Value &&
                        mireap.DTCL.Year == rawData.Timestamp.Value.Year &&
                        mireap.DTCL.Month == rawData.Timestamp.Value.Month &&
                        mireap.DTCL.Day == rawData.Timestamp.Value.Day &&
                        mireap.DTCL.Hour == rawData.Timestamp.Value.Hour &&
                        mireap.DTCL.Minute == rawData.Timestamp.Value.Minute &&
                        mireap.DTCL.Second == rawData.Timestamp.Value.Second &&
                        mireap.VR1 == rawData.ValueRate1 &&
                        mireap.VR2 == rawData.ValueRate2 &&
                        mireap.VR3 == rawData.ValueRate3 &&
                        mireap.VR4 == rawData.ValueRate4 &&
                        mireap.VR5 == rawData.ValueRate5 &&
                        mireap.VR6 == rawData.ValueRate6
                        );
            return true;
        }

        private bool CheckEqual(M_IREAT mireat, string idn, string kse, InternalReadingRawDataV1 rawData)
        {
            Assert.True(mireat != null &&
                        mireat.IDN == idn &&
                        mireat.KSE == kse &&
                        mireat.TSRC == rawData.Origin.Value &&
                        mireat.TYPL == rawData.PhysicalQuantity.Value &&
                        mireat.TLE == rawData.ReadingType.Value &&
                        mireat.RSRC == rawData.Source.Value &&
                        mireat.FVAL == rawData.ValidationStatus.Value &&
                        mireat.VTOT == rawData.Value &&
                        mireat.DTCL.Year == rawData.Timestamp.Value.Year &&
                        mireat.DTCL.Month == rawData.Timestamp.Value.Month &&
                        mireat.DTCL.Day == rawData.Timestamp.Value.Day &&
                        mireat.DTCL.Hour == rawData.Timestamp.Value.Hour &&
                        mireat.DTCL.Minute == rawData.Timestamp.Value.Minute &&
                        mireat.DTCL.Second == rawData.Timestamp.Value.Second &&
                        mireat.VR1 == rawData.ValueRate1 &&
                        mireat.VR2 == rawData.ValueRate2 &&
                        mireat.VR3 == rawData.ValueRate3 &&
                        mireat.VR4 == rawData.ValueRate4 &&
                        mireat.VR5 == rawData.ValueRate5 &&
                        mireat.VR6 == rawData.ValueRate6
                        );
            return true;
        }

        private void CheckEqual(M_EREAR merear, M_EREA merea)
        {
            Assert.True(merear != null &&
                        merear.TSRC == merea.TSRC &&
                        merear.TYPL == merea.TYPL &&
                        merear.TLE == merea.TLE &&
                        merear.RSRC == merea.RSRC &&
                        merear.FVAL == merea.FVAL &&
                        merear.VTOT == merea.VTOT &&
                        merear.DTCL.Year == merea.DTCL.Year &&
                        merear.DTCL.Month == merea.DTCL.Month &&
                        merear.DTCL.Day == merea.DTCL.Day &&
                        merear.DTCL.Hour == merea.DTCL.Hour &&
                        merear.DTCL.Minute == merea.DTCL.Minute &&
                        merear.DTCL.Second == merea.DTCL.Second &&
                        merear.VR1 == merea.VR1 &&
                        merear.VR2 == merea.VR2 &&
                        merear.VR3 == merea.VR3 &&
                        merear.VR4 == merea.VR4 &&
                        merear.VR5 == merea.VR5 &&
                        merear.VR6 == merea.VR6 &&
                        merear.ORDC == merea.ORDC &&
                        merear.REQID == merea.REQID
                        );
        }

        private MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(IMdmUnitOfWork uow)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
            return result;
        }
    }
}
