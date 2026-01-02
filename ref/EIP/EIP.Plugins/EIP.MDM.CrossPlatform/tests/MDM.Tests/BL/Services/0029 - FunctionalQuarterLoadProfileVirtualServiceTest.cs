using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;
using Terranova.CrossPlatform.Core.Abstractions.Data;
namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalQuarterLoadProfileVirtualServiceTest : MdmNonParallelTester
    {
        [Theory(DisplayName = "0029 - #1: Non existing Quarter load profile => row in M_ELPQR"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test1Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE", "M_ILPQR", "M_MDMCFG");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                        uow.Framework.CreateOrUpdateCompanySwSetting(sinfo.GetId(uow.Encryptor), MdmSwSettingConstants.ParamCodeForMetricsEipMode, "M001");
                        uow.Framework.SaveMetricsSettings(new Abstractions.Diagnostics.MdmMetricsSettings()
                        {
                            MetricsDefaultIDN = sinfo.IDN
                        }, "ALL");

                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        var unknowMSE = dataSet[0];
                        unknowMSE.DeviceSerialNumber = "Fake1";
                        unknowMSE.RemoteReadingId = "Fake";

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 5, "Error on insert M_ELPQ");

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                        qb.Append($@"select count(*) from M_ELPQR");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_ELPQR (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQPH");
                        Assert.True(qb.QuerySingle<int>() == 16, $"Unexpected number of rows in M_ILPQPH (expected: 16)");

                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQT set DTS = {DateTime.Now.AddDays(-1).ToString("yyyyMMddHHmmss")}");
                        qb.Execute();


                        var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow);
                        await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQT (expected: 0)");

                        qb.Append($@"select count(*) from M_ILPQTH");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQTH (expected: 4)");

                        qb.Append($@"select top 1 * from M_ILPQTH");
                        M_ILPQTH item = qb.Load<M_ILPQTH>();
                        Assert.NotNull(item.KMU);

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        public static IEnumerable<object[]> Test2DataSet()
        {
            yield return new object[] { "GME senza Kapi, Kasi", "0C", "GME", null, null, null, null, CancellationToken.None };
            yield return new object[] { "GME Kapi = 125, Kasi = 5", "0C", "GME", 125u, 5u, null, null, CancellationToken.None };
            yield return new object[] { "GME Kapi = 5, Kasi = 50", "0C", "GME", 5u, 50u, null, null, CancellationToken.None };
            yield return new object[] { "GISM senza Kapi, Kasi", "01", "GISM", null, null, null, null, CancellationToken.None };
            yield return new object[] { "GESIS senza Kapi, Kasi", "2C", "GESIS", null, null, null, null, CancellationToken.None };
            yield return new object[] { "GESIS Kapi = 125, Kasi = 5", "2C", "GESIS", 125u, 5u, null, null, CancellationToken.None };
            yield return new object[] { "GESIS Kapi = 5, Kasi = 50", "2C", "GESIS", 5u, 50u, null, null, CancellationToken.None };
            yield return new object[] { "GME Kapi = 5, Kasi = 50, Kvpi=100, Kvsi=25", "0C", "GME", 5u, 50u, 100u, 25u, CancellationToken.None };
            yield return new object[] { "GESIS Kapi = 125, Kasi = 5, Kvpi=100, Kvsi=25", "2C", "GESIS", 125u, 5u, 100u, 25u, CancellationToken.None };
        }

        [Theory(DisplayName = "0029 - #2a: Quarter load profile from existing device (only MSE) => row in M_ILPQ, 20 rows M_ILPQPH"), MemberData(nameof(Test2DataSet))]
        public async Task Test2Async(string testName, string ktm, string codmtm, uint? kapi, uint? kasi, uint? kvpi, uint? kvsi, CancellationToken cancellationToken)
        {
            Debug.WriteLine(testName);

            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var service = uow.QuarterHourLoadProfileV1Service;

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, ktm, codmtm, uow);
                    SampleStorage.ConfigureMMU(uow, sampleMMU.IDN, sampleMMU.KMU, kapi, kasi, ktm, kvpi, kvsi);

                    if (codmtm != "GME")
                        kvpi = kvsi = null;

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ELPQ");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                    qb.Append($@"select count(*) from M_ELPQR");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQR (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ILPQP");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQPH");
                    var mIlphphItems = qb.Search<M_ILPQPH>();
                    Assert.True(mIlphphItems.Count == 20, $"Unexpected number of rows in M_ILPQPH (expected: 20)");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.New && x.FSTN == MdmLoadProfileStatus.Validated).Count() == 5, "No row in M_ILPQPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.Validated && x.FSTN == MdmLoadProfileStatus.ImportedIntoReportingTable).Count() == 5, "No row in M_ILPQPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoReportingTable && x.FSTN == MdmLoadProfileStatus.ImportedIntoExportTable).Count() == 5, "No row in M_ILPQPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoExportTable && x.FSTN == MdmLoadProfileStatus.FinalStatus).Count() == 5, "No row in M_ILPQPH with FSTO == Exported and FSTN == FinalStatus");

                    await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPDE");
                    var itemsExported = qb.Search<M_ILPDE>();

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQ");
                    var itemsImported = qb.Search<M_ILPQ>();
                    Assert.True(itemsExported.Count == 5, $"Unexpected number of rows in M_ILPDE (expected: 5)");
                    foreach (var itemImported in itemsImported)
                    {
                        var externalData = dataSet.FirstOrDefault(tt => tt.Timestamp.Equals(itemImported.DTQ)
                           && tt.PhysicalQuantity == itemImported.TYPQ);
                        AssertTrue(externalData != null, $@"Not imported row DTQ: {itemImported.DTQ}, TYPQ: {itemImported.TYPQ} ");
                        var itemExported = itemsExported.First(tt => tt.IDN == itemImported.IDN && tt.DTQ.Equals(itemImported.DTQ)
                                    && tt.TYPQ == itemImported.TYPQ);
                        #region quarterloadprofile

                        Assert.Equal(itemExported.DTIM, itemImported.DTIM);
                        Assert.Equal(itemExported.DTQ, itemImported.DTQ);

                        Assert.Equal(SafeNull(itemExported.H0015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0015), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0030), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0045), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0100), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0115), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0130), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0145), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0200), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0215), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0230), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0245), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0300), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0315), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0330), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0345), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0400), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0415), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0430), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0445), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0500), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0515), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0515), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0530), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0530), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0545), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0545), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0600), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0600), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0615), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0615), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0630), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0630), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0645), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0645), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0700), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0700), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0715), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0715), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0730), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0730), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0745), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0745), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0800), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0800), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0815), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0815), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0830), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0830), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0845), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0845), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0900), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0900), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0915), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0915), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0930), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0930), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H0945), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0945), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1000), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1000), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1015), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1030), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1045), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1100), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1115), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1130), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1145), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1200), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1215), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1230), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1245), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1300), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1315), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1330), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1345), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1400), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1415), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1430), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1445), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1500), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1515), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1515), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1530), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1530), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1545), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1545), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1600), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1600), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1615), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1615), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1630), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1630), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1645), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1645), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1700), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1700), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1715), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1715), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1730), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1730), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1745), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1745), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1800), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1800), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1815), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1815), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1830), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1830), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1845), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1845), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1900), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1900), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1915), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1915), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1930), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1930), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H1945), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1945), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2000), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2000), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2015), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2030), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2045), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2100), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2115), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2130), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2145), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2200), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2215), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2230), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2245), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2300), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2315), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2330), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2345), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2400), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2415), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2430), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2445), kapi, kasi), kvpi, kvsi));
                        Assert.Equal(SafeNull(itemExported.H2500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2500), kapi, kasi), kvpi, kvsi));

                        AssertEqualWithTolerance(SafeNull(itemExported.AVOL), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.AVOL), kapi, kasi), kvpi, kvsi));

                        Assert.Equal(itemExported.C0015, itemImported.C0015);
                        Assert.Equal(itemExported.C0030, itemImported.C0030);
                        Assert.Equal(itemExported.C0045, itemImported.C0045);
                        Assert.Equal(itemExported.C0100, itemImported.C0100);
                        Assert.Equal(itemExported.C0115, itemImported.C0115);
                        Assert.Equal(itemExported.C0130, itemImported.C0130);
                        Assert.Equal(itemExported.C0145, itemImported.C0145);
                        Assert.Equal(itemExported.C0200, itemImported.C0200);
                        Assert.Equal(itemExported.C0215, itemImported.C0215);
                        Assert.Equal(itemExported.C0230, itemImported.C0230);
                        Assert.Equal(itemExported.C0245, itemImported.C0245);
                        Assert.Equal(itemExported.C0300, itemImported.C0300);
                        Assert.Equal(itemExported.C0315, itemImported.C0315);
                        Assert.Equal(itemExported.C0330, itemImported.C0330);
                        Assert.Equal(itemExported.C0345, itemImported.C0345);
                        Assert.Equal(itemExported.C0400, itemImported.C0400);
                        Assert.Equal(itemExported.C0415, itemImported.C0415);
                        Assert.Equal(itemExported.C0430, itemImported.C0430);
                        Assert.Equal(itemExported.C0445, itemImported.C0445);
                        Assert.Equal(itemExported.C0500, itemImported.C0500);
                        Assert.Equal(itemExported.C0515, itemImported.C0515);
                        Assert.Equal(itemExported.C0530, itemImported.C0530);
                        Assert.Equal(itemExported.C0545, itemImported.C0545);
                        Assert.Equal(itemExported.C0600, itemImported.C0600);
                        Assert.Equal(itemExported.C0615, itemImported.C0615);
                        Assert.Equal(itemExported.C0630, itemImported.C0630);
                        Assert.Equal(itemExported.C0645, itemImported.C0645);
                        Assert.Equal(itemExported.C0700, itemImported.C0700);
                        Assert.Equal(itemExported.C0715, itemImported.C0715);
                        Assert.Equal(itemExported.C0730, itemImported.C0730);
                        Assert.Equal(itemExported.C0745, itemImported.C0745);
                        Assert.Equal(itemExported.C0800, itemImported.C0800);
                        Assert.Equal(itemExported.C0815, itemImported.C0815);
                        Assert.Equal(itemExported.C0830, itemImported.C0830);
                        Assert.Equal(itemExported.C0845, itemImported.C0845);
                        Assert.Equal(itemExported.C0900, itemImported.C0900);
                        Assert.Equal(itemExported.C0915, itemImported.C0915);
                        Assert.Equal(itemExported.C0930, itemImported.C0930);
                        Assert.Equal(itemExported.C0945, itemImported.C0945);
                        Assert.Equal(itemExported.C1000, itemImported.C1000);
                        Assert.Equal(itemExported.C1015, itemImported.C1015);
                        Assert.Equal(itemExported.C1030, itemImported.C1030);
                        Assert.Equal(itemExported.C1045, itemImported.C1045);
                        Assert.Equal(itemExported.C1100, itemImported.C1100);
                        Assert.Equal(itemExported.C1115, itemImported.C1115);
                        Assert.Equal(itemExported.C1130, itemImported.C1130);
                        Assert.Equal(itemExported.C1145, itemImported.C1145);
                        Assert.Equal(itemExported.C1200, itemImported.C1200);
                        Assert.Equal(itemExported.C1215, itemImported.C1215);
                        Assert.Equal(itemExported.C1230, itemImported.C1230);
                        Assert.Equal(itemExported.C1245, itemImported.C1245);
                        Assert.Equal(itemExported.C1300, itemImported.C1300);
                        Assert.Equal(itemExported.C1315, itemImported.C1315);
                        Assert.Equal(itemExported.C1330, itemImported.C1330);
                        Assert.Equal(itemExported.C1345, itemImported.C1345);
                        Assert.Equal(itemExported.C1400, itemImported.C1400);
                        Assert.Equal(itemExported.C1415, itemImported.C1415);
                        Assert.Equal(itemExported.C1430, itemImported.C1430);
                        Assert.Equal(itemExported.C1445, itemImported.C1445);
                        Assert.Equal(itemExported.C1500, itemImported.C1500);
                        Assert.Equal(itemExported.C1515, itemImported.C1515);
                        Assert.Equal(itemExported.C1530, itemImported.C1530);
                        Assert.Equal(itemExported.C1545, itemImported.C1545);
                        Assert.Equal(itemExported.C1600, itemImported.C1600);
                        Assert.Equal(itemExported.C1615, itemImported.C1615);
                        Assert.Equal(itemExported.C1630, itemImported.C1630);
                        Assert.Equal(itemExported.C1645, itemImported.C1645);
                        Assert.Equal(itemExported.C1700, itemImported.C1700);
                        Assert.Equal(itemExported.C1715, itemImported.C1715);
                        Assert.Equal(itemExported.C1730, itemImported.C1730);
                        Assert.Equal(itemExported.C1745, itemImported.C1745);
                        Assert.Equal(itemExported.C1800, itemImported.C1800);
                        Assert.Equal(itemExported.C1815, itemImported.C1815);
                        Assert.Equal(itemExported.C1830, itemImported.C1830);
                        Assert.Equal(itemExported.C1845, itemImported.C1845);
                        Assert.Equal(itemExported.C1900, itemImported.C1900);
                        Assert.Equal(itemExported.C1915, itemImported.C1915);
                        Assert.Equal(itemExported.C1930, itemImported.C1930);
                        Assert.Equal(itemExported.C1945, itemImported.C1945);
                        Assert.Equal(itemExported.C2000, itemImported.C2000);
                        Assert.Equal(itemExported.C2015, itemImported.C2015);
                        Assert.Equal(itemExported.C2030, itemImported.C2030);
                        Assert.Equal(itemExported.C2045, itemImported.C2045);
                        Assert.Equal(itemExported.C2100, itemImported.C2100);
                        Assert.Equal(itemExported.C2115, itemImported.C2115);
                        Assert.Equal(itemExported.C2130, itemImported.C2130);
                        Assert.Equal(itemExported.C2145, itemImported.C2145);
                        Assert.Equal(itemExported.C2200, itemImported.C2200);
                        Assert.Equal(itemExported.C2215, itemImported.C2215);
                        Assert.Equal(itemExported.C2230, itemImported.C2230);
                        Assert.Equal(itemExported.C2245, itemImported.C2245);
                        Assert.Equal(itemExported.C2300, itemImported.C2300);
                        Assert.Equal(itemExported.C2315, itemImported.C2315);
                        Assert.Equal(itemExported.C2330, itemImported.C2330);
                        Assert.Equal(itemExported.C2345, itemImported.C2345);
                        Assert.Equal(itemExported.C2400, itemImported.C2400);
                        Assert.Equal(itemExported.C2415, itemImported.C2415);
                        Assert.Equal(itemExported.C2430, itemImported.C2430);
                        Assert.Equal(itemExported.C2445, itemImported.C2445);
                        Assert.Equal(itemExported.C2500, itemImported.C2500);
                        #endregion
                    }


                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> Test2bDataSet()
        {
            yield return new object[] { false, false, false, CancellationToken.None };
            yield return new object[] { true, false, false, CancellationToken.None };
            yield return new object[] { true, true, false, CancellationToken.None };
            yield return new object[] { true, false, true, CancellationToken.None };
            yield return new object[] { true, true, true, CancellationToken.None };
        }

        private void AssertEqualWithTolerance(double val1, double val2, int precision = 5)
        {
            double fact = Math.Pow(10, precision);
            Assert.Equal((int)(fact * val1) / fact, (int)(fact * val2) / fact);
        }

        [Theory(DisplayName = "0029 - #2b: Quarter load profile with Invalid/OutOfRange samples from existing device (only MSE) => row in M_ILPQ, 20 rows M_ILPQPH"), MemberData(nameof(Test2bDataSet))]
        public async Task TestValidityConfigAsync(bool configuredValidity, bool invalidEnabled, bool outOfRangeEnabled, CancellationToken cancellationToken)
        {
            var ktm = "0C";
            var codmtm = "GME";
            var kapi = 125u;
            var kasi = 5u;
            var kvpi = 15000u;
            var kvsi = 100u;
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var qb = uow.CreateQueryBuilder();

                    qb.Append("delete M_SCFG where param='MVALCFG'");
                    qb.Execute();
                    if (configuredValidity)
                    {
                        var config = new MeasurementValidityConfigurationV1()
                        {
                            LoadProfilesConfiguration = new LoadProfileValidityConfigurationV1()
                            {
                                SendInvalidLoadProfileSamplesToCDM = invalidEnabled,
                                SendOutOfRangeLoadProfileSamplesToCDM = outOfRangeEnabled
                            }
                        };
                        qb.Append($"insert into M_SCFG (IDN, PARAM, VALPARAM) VALUES ('{SampleORM.SampleIDN}', 'MVALCFG', '{config.SerializeAsJson(uow.Context)}')");
                        qb.Execute();
                    }

                    var service = uow.QuarterHourLoadProfileV1Service;

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                    var idn2 = "ABCD";
                    var sinfo2 = SINFODB.Load(new SINFOKEY { IDN = idn2 }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: idn2), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, ktm, codmtm, uow);
                    SampleStorage.ConfigureMMU(uow, sampleMMU.IDN, sampleMMU.KMU, kapi, kasi, ktm, kvpi, kvsi);

                    var ute2 = UTEDB.Load(new UTEKEY() { IDN = idn2, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, idn2), uow);
                    var codmse2 = "9999999988888888";
                    var mse2 = MSEDB.Load(new MSEKEY() { IDN = ute2.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, idn: idn2, codmse: codmse2), uow);
                    MMU sampleMMU2 = SampleORM.CreateSampleMMU(ute2, mse2, uow);
                    ConfigureDB(idn2, ute2.KUT, ute2.KPP, ktm, codmtm, uow);
                    SampleStorage.ConfigureMMU(uow, sampleMMU2.IDN, sampleMMU2.KMU, kapi, kasi, ktm, kvpi, kvsi);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow, generateInvalidSamples: true, generateOutOfRangeSamples: true);
                    var dataSet2 = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse2.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow, generateInvalidSamples: true, generateOutOfRangeSamples: true);

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    service.CreateForDataSet(dataSet2, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ELPQ");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                    qb.Append($@"select count(*) from M_ELPQR");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQR (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ILPQP");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQPH");
                    var mIlphphItems = qb.Search<M_ILPQPH>();
                    Assert.True(mIlphphItems.Count == 40, $"Unexpected number of rows in M_ILPQPH (expected: 40)");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.New && x.FSTN == MdmLoadProfileStatus.Validated).Count() == 10, "No row in M_ILPQPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.Validated && x.FSTN == MdmLoadProfileStatus.ImportedIntoReportingTable).Count() == 10, "No row in M_ILPQPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoReportingTable && x.FSTN == MdmLoadProfileStatus.ImportedIntoExportTable).Count() == 10, "No row in M_ILPQPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIlphphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoExportTable && x.FSTN == MdmLoadProfileStatus.FinalStatus).Count() == 10, "No row in M_ILPQPH with FSTO == Exported and FSTN == FinalStatus");

                    await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPDE");
                    var itemsExported = qb.Search<M_ILPDE>();

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQ");
                    var itemsImported = qb.Search<M_ILPQ>();
                    Assert.True(itemsExported.Count == 10, $"Unexpected number of rows in M_ILPDE (expected: 10)");
                    foreach (var itemImported in itemsImported)
                    {
                        var externalData = dataSet.FirstOrDefault(tt => tt.Timestamp.Equals(itemImported.DTQ)
                           && tt.PhysicalQuantity == itemImported.TYPQ);
                        AssertTrue(externalData != null, $@"Not imported row DTQ: {itemImported.DTQ}, TYPQ: {itemImported.TYPQ} ");
                        var itemExported = itemsExported.First(tt => tt.IDN == itemImported.IDN && tt.DTQ.Equals(itemImported.DTQ)
                                    && tt.TYPQ == itemImported.TYPQ);
                        #region quarterloadprofile

                        Assert.Equal(itemExported.DTIM, itemImported.DTIM);
                        Assert.Equal(itemExported.DTQ, itemImported.DTQ);

                        AssertEqualWithTolerance(SafeNull(itemExported.H0015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0015), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0030), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0045), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0100), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0115), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0130), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0145), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0200), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0215), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0230), kapi, kasi), kvpi, kvsi));
                        if (itemImported.IDN == SampleORM.SampleIDN && invalidEnabled)
                        {
                            AssertEqualWithTolerance(SafeNull(itemExported.H0245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0245), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0300), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0315), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0330), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0345), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0400), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0415), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0430), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0445), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0500), kapi, kasi), kvpi, kvsi));
                        }
                        else
                        {
                            Assert.Null(itemExported.H0245);
                            Assert.Null(itemExported.H0300);
                            Assert.Null(itemExported.H0315);
                            Assert.Null(itemExported.H0330);
                            Assert.Null(itemExported.H0345);
                            Assert.Null(itemExported.H0400);
                            Assert.Null(itemExported.H0415);
                            Assert.Null(itemExported.H0430);
                            Assert.Null(itemExported.H0445);
                            Assert.Null(itemExported.H0500);
                        }
                        if (itemImported.IDN == SampleORM.SampleIDN && outOfRangeEnabled)
                        {
                            AssertEqualWithTolerance(SafeNull(itemExported.H0515), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0515), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0530), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0530), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0545), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0545), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0600), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0600), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0615), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0615), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0630), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0630), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0645), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0645), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0700), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0700), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0715), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0715), kapi, kasi), kvpi, kvsi));
                            AssertEqualWithTolerance(SafeNull(itemExported.H0730), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0730), kapi, kasi), kvpi, kvsi));
                        }
                        else
                        {
                            Assert.Null(itemExported.H0515);
                            Assert.Null(itemExported.H0530);
                            Assert.Null(itemExported.H0545);
                            Assert.Null(itemExported.H0600);
                            Assert.Null(itemExported.H0615);
                            Assert.Null(itemExported.H0630);
                            Assert.Null(itemExported.H0645);
                            Assert.Null(itemExported.H0700);
                            Assert.Null(itemExported.H0715);
                            Assert.Null(itemExported.H0730);
                        }
                        AssertEqualWithTolerance(SafeNull(itemExported.H0745), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0745), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0800), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0800), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0815), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0815), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0830), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0830), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0845), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0845), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0900), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0900), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0915), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0915), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0930), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0930), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H0945), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H0945), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1000), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1000), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1015), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1030), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1045), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1100), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1115), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1130), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1145), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1200), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1215), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1230), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1245), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1300), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1315), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1330), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1345), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1400), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1415), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1430), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1445), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1500), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1515), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1515), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1530), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1530), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1545), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1545), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1600), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1600), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1615), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1615), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1630), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1630), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1645), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1645), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1700), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1700), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1715), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1715), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1730), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1730), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1745), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1745), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1800), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1800), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1815), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1815), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1830), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1830), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1845), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1845), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1900), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1900), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1915), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1915), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1930), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1930), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H1945), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H1945), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2000), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2000), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2015), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2015), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2030), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2030), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2045), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2045), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2100), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2100), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2115), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2115), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2130), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2130), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2145), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2145), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2200), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2200), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2215), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2215), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2230), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2230), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2245), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2245), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2300), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2300), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2315), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2315), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2330), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2330), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2345), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2345), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2400), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2400), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2415), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2415), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2430), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2430), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2445), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2445), kapi, kasi), kvpi, kvsi));
                        AssertEqualWithTolerance(SafeNull(itemExported.H2500), SafeMutiplyRatio(SafeMutiplyRatio(SafeNullDivide1000(itemImported.H2500), kapi, kasi), kvpi, kvsi));

                        Assert.Equal(itemExported.C0015, itemImported.C0015);
                        Assert.Equal(itemExported.C0030, itemImported.C0030);
                        Assert.Equal(itemExported.C0045, itemImported.C0045);
                        Assert.Equal(itemExported.C0100, itemImported.C0100);
                        Assert.Equal(itemExported.C0115, itemImported.C0115);
                        Assert.Equal(itemExported.C0130, itemImported.C0130);
                        Assert.Equal(itemExported.C0145, itemImported.C0145);
                        Assert.Equal(itemExported.C0200, itemImported.C0200);
                        Assert.Equal(itemExported.C0215, itemImported.C0215);
                        Assert.Equal(itemExported.C0230, itemImported.C0230);
                        Assert.Equal(itemExported.C0245, itemImported.C0245);
                        Assert.Equal(itemExported.C0300, itemImported.C0300);
                        Assert.Equal(itemExported.C0315, itemImported.C0315);
                        Assert.Equal(itemExported.C0330, itemImported.C0330);
                        Assert.Equal(itemExported.C0345, itemImported.C0345);
                        Assert.Equal(itemExported.C0400, itemImported.C0400);
                        Assert.Equal(itemExported.C0415, itemImported.C0415);
                        Assert.Equal(itemExported.C0430, itemImported.C0430);
                        Assert.Equal(itemExported.C0445, itemImported.C0445);
                        Assert.Equal(itemExported.C0500, itemImported.C0500);
                        Assert.Equal(itemExported.C0515, itemImported.C0515);
                        Assert.Equal(itemExported.C0530, itemImported.C0530);
                        Assert.Equal(itemExported.C0545, itemImported.C0545);
                        Assert.Equal(itemExported.C0600, itemImported.C0600);
                        Assert.Equal(itemExported.C0615, itemImported.C0615);
                        Assert.Equal(itemExported.C0630, itemImported.C0630);
                        Assert.Equal(itemExported.C0645, itemImported.C0645);
                        Assert.Equal(itemExported.C0700, itemImported.C0700);
                        Assert.Equal(itemExported.C0715, itemImported.C0715);
                        Assert.Equal(itemExported.C0730, itemImported.C0730);
                        Assert.Equal(itemExported.C0745, itemImported.C0745);
                        Assert.Equal(itemExported.C0800, itemImported.C0800);
                        Assert.Equal(itemExported.C0815, itemImported.C0815);
                        Assert.Equal(itemExported.C0830, itemImported.C0830);
                        Assert.Equal(itemExported.C0845, itemImported.C0845);
                        Assert.Equal(itemExported.C0900, itemImported.C0900);
                        Assert.Equal(itemExported.C0915, itemImported.C0915);
                        Assert.Equal(itemExported.C0930, itemImported.C0930);
                        Assert.Equal(itemExported.C0945, itemImported.C0945);
                        Assert.Equal(itemExported.C1000, itemImported.C1000);
                        Assert.Equal(itemExported.C1015, itemImported.C1015);
                        Assert.Equal(itemExported.C1030, itemImported.C1030);
                        Assert.Equal(itemExported.C1045, itemImported.C1045);
                        Assert.Equal(itemExported.C1100, itemImported.C1100);
                        Assert.Equal(itemExported.C1115, itemImported.C1115);
                        Assert.Equal(itemExported.C1130, itemImported.C1130);
                        Assert.Equal(itemExported.C1145, itemImported.C1145);
                        Assert.Equal(itemExported.C1200, itemImported.C1200);
                        Assert.Equal(itemExported.C1215, itemImported.C1215);
                        Assert.Equal(itemExported.C1230, itemImported.C1230);
                        Assert.Equal(itemExported.C1245, itemImported.C1245);
                        Assert.Equal(itemExported.C1300, itemImported.C1300);
                        Assert.Equal(itemExported.C1315, itemImported.C1315);
                        Assert.Equal(itemExported.C1330, itemImported.C1330);
                        Assert.Equal(itemExported.C1345, itemImported.C1345);
                        Assert.Equal(itemExported.C1400, itemImported.C1400);
                        Assert.Equal(itemExported.C1415, itemImported.C1415);
                        Assert.Equal(itemExported.C1430, itemImported.C1430);
                        Assert.Equal(itemExported.C1445, itemImported.C1445);
                        Assert.Equal(itemExported.C1500, itemImported.C1500);
                        Assert.Equal(itemExported.C1515, itemImported.C1515);
                        Assert.Equal(itemExported.C1530, itemImported.C1530);
                        Assert.Equal(itemExported.C1545, itemImported.C1545);
                        Assert.Equal(itemExported.C1600, itemImported.C1600);
                        Assert.Equal(itemExported.C1615, itemImported.C1615);
                        Assert.Equal(itemExported.C1630, itemImported.C1630);
                        Assert.Equal(itemExported.C1645, itemImported.C1645);
                        Assert.Equal(itemExported.C1700, itemImported.C1700);
                        Assert.Equal(itemExported.C1715, itemImported.C1715);
                        Assert.Equal(itemExported.C1730, itemImported.C1730);
                        Assert.Equal(itemExported.C1745, itemImported.C1745);
                        Assert.Equal(itemExported.C1800, itemImported.C1800);
                        Assert.Equal(itemExported.C1815, itemImported.C1815);
                        Assert.Equal(itemExported.C1830, itemImported.C1830);
                        Assert.Equal(itemExported.C1845, itemImported.C1845);
                        Assert.Equal(itemExported.C1900, itemImported.C1900);
                        Assert.Equal(itemExported.C1915, itemImported.C1915);
                        Assert.Equal(itemExported.C1930, itemImported.C1930);
                        Assert.Equal(itemExported.C1945, itemImported.C1945);
                        Assert.Equal(itemExported.C2000, itemImported.C2000);
                        Assert.Equal(itemExported.C2015, itemImported.C2015);
                        Assert.Equal(itemExported.C2030, itemImported.C2030);
                        Assert.Equal(itemExported.C2045, itemImported.C2045);
                        Assert.Equal(itemExported.C2100, itemImported.C2100);
                        Assert.Equal(itemExported.C2115, itemImported.C2115);
                        Assert.Equal(itemExported.C2130, itemImported.C2130);
                        Assert.Equal(itemExported.C2145, itemImported.C2145);
                        Assert.Equal(itemExported.C2200, itemImported.C2200);
                        Assert.Equal(itemExported.C2215, itemImported.C2215);
                        Assert.Equal(itemExported.C2230, itemImported.C2230);
                        Assert.Equal(itemExported.C2245, itemImported.C2245);
                        Assert.Equal(itemExported.C2300, itemImported.C2300);
                        Assert.Equal(itemExported.C2315, itemImported.C2315);
                        Assert.Equal(itemExported.C2330, itemImported.C2330);
                        Assert.Equal(itemExported.C2345, itemImported.C2345);
                        Assert.Equal(itemExported.C2400, itemImported.C2400);
                        Assert.Equal(itemExported.C2415, itemImported.C2415);
                        Assert.Equal(itemExported.C2430, itemImported.C2430);
                        Assert.Equal(itemExported.C2445, itemImported.C2445);
                        Assert.Equal(itemExported.C2500, itemImported.C2500);
                        #endregion
                    }


                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0029 - #3: Quarter load profile from existing device, The sample is already in M_ILPQ => no new rows in M_ILPQ, 40 rows M_ILPQPH"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test3Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var service = uow.QuarterHourLoadProfileV1Service;

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);



                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ELPQ");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ELPQR");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQR (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ILPQP");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQPH");
                    var mIlpqphItems = qb.Search<M_ILPQPH>();
                    Assert.True(mIlpqphItems.Count == 20, $"Unexpected number of rows in M_ILPQPH (expected: 20)");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.New && x.FSTN == MdmLoadProfileStatus.Validated).Count() == 5, "No row in M_ILPQPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.Validated && x.FSTN == MdmLoadProfileStatus.ImportedIntoReportingTable).Count() == 5, "No row in M_ILPQPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoReportingTable && x.FSTN == MdmLoadProfileStatus.ImportedIntoExportTable).Count() == 5, "No row in M_ILPQPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoExportTable && x.FSTN == MdmLoadProfileStatus.FinalStatus).Count() == 5, "No row in M_ILPQPH with FSTO == Exported and FSTN == FinalStatus");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update M_ILPQ set DTIM = '{DateTime.Now.AddSeconds(-1).ToString("yyyyMMddHHmmss")}'; select * from M_ILPQ");
                    var ilpq = qb.Search<M_ILPQ>();

                    Assert.True(ilpq.Count == 5, $"Unexpected number of rows in M_ILPQ (expected: 5)");
                    var importTimestamp = ilpq[0].DTIM;

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQ");
                    ilpq = qb.Search<M_ILPQ>();
                    Assert.True(ilpq[0].DTIM > importTimestamp, $"M_ILPQ.DTIM is wrong (expected: {importTimestamp})");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQPH");
                    mIlpqphItems = qb.Search<M_ILPQPH>();
                    Assert.True(mIlpqphItems.Count == 40, $"Unexpected number of rows in M_ILPQPH (expected: 40)");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.New && x.FSTN == MdmLoadProfileStatus.Validated).Count() == 10, "No row in M_ILPQPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.Validated && x.FSTN == MdmLoadProfileStatus.ImportedIntoReportingTable).Count() == 10, "No row in M_ILPQPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoReportingTable && x.FSTN == MdmLoadProfileStatus.ImportedIntoExportTable).Count() == 10, "No row in M_ILPQPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIlpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoExportTable && x.FSTN == MdmLoadProfileStatus.FinalStatus).Count() == 10, "No row in M_ILPQPH with FSTO == Exported and FSTN == FinalStatus");

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0029 - #3bis: Quarter load profile from existing device, The sample is already in M_ILPQ => no new rows in M_ILPQ, 40 rows M_ILPQPH"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestReplacedRowInExport_Table_NoGME_M_ILPQTAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var service = uow.QuarterHourLoadProfileV1Service;

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);
                    dataSet[0].Checks[0] = MdmLoadProfileValidityRawData.Null;

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQT");
                    var mIlpqphItems = qb.Search<M_ILPQT>();
                    Assert.Equal(4, mIlpqphItems.Count);
                    var maxID = mIlpqphItems.Max(t => t.ID);

                    dataSet[0].Checks[0] = MdmLoadProfileValidityRawData.Ok;

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQT");
                    mIlpqphItems = qb.Search<M_ILPQT>();
                    Assert.Equal(4, mIlpqphItems.Count);
                    Assert.True(mIlpqphItems.Min(t => t.ID) > maxID);

                    inTransaction.Cancel = true;
                });
            }

        }

        [Theory(DisplayName = "0029 - #4: Test 2 meter x 4 Quarter load profile"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test4Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        //

                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, "100000001", "100000001");
                        var mse = MSEDB.Create(sampleMse1, uow);

                        var sampleUte1 = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, "00000001", "KEY");
                        var ute = UTEDB.Create(sampleUte1, uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);

                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });


                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, "200000002", "200000002");
                        var mse2 = MSEDB.Create(sampleMse2, uow);

                        var sampleUte2 = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN, "00000002", "KEY");
                        var ute2 = UTEDB.Create(sampleUte2, uow);
                        MMU sampleMMU2 = SampleORM.CreateSampleMMU(ute2, mse2, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute2.KUT, ute2.KPP, sampleMMU2.KTM, null, uow);
                        var dataSet2 = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse2.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        service.CreateForDataSet(dataSet2, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });


                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, cancellationToken).ConfigureAwait(false);


                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                        qb.Append($@"select count(*) from M_ELPQR");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQR (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_ILPQPH");
                        var milpqphItems = qb.Search<M_ILPQPH>();
                        Assert.True(milpqphItems.Count == 40, $"Unexpected total number of rows in M_ILPQPH (expected: 10)");
                        Assert.True(milpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.New && x.FSTN == MdmLoadProfileStatus.Validated).Count() == 10, "No row in M_ILPQPH with FSTO == New and FSTN == Validated");
                        Assert.True(milpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.Validated && x.FSTN == MdmLoadProfileStatus.ImportedIntoReportingTable).Count() == 10, "No row in M_ILPQPH with FSTO == Validated and FSTN == Imported");
                        Assert.True(milpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoReportingTable && x.FSTN == MdmLoadProfileStatus.ImportedIntoExportTable).Count() == 10, "No row in M_ILPQPH with FSTO == Imported and FSTN == Exported");
                        Assert.True(milpqphItems.Where(x => x.FSTO == MdmLoadProfileStatus.ImportedIntoExportTable && x.FSTN == MdmLoadProfileStatus.FinalStatus).Count() == 10, "No row in M_ILPQPH with FSTO == Exported and FSTN == FinalStatus");

                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_ILPQ");
                        var milpqItems = qb.Search<M_ILPQ>();
                        Assert.True(milpqItems.Count == 10, $"Unexpected number of rows in M_ILPQ (expected: 2)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0029 - #5: Test 2 meter x 4 Quarter load profile"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test5Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU mmu = SampleORM.CreateSampleMMU(ute, mse, uow);
                        mmu.DMON = mmu.DMON.AddDays(-200);
                        MMUDB.Update(mmu, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, mmu.KTM, "gme", uow);

                        double?[] fakeValues = new double?[100];
                        MdmLoadProfileValidityRawData?[] fakeChecks = new MdmLoadProfileValidityRawData?[100];

                        for (int k = 0; k < 96; k++)
                        {
                            fakeChecks[k] = MdmLoadProfileValidityRawData.Ok;
                            fakeValues[k] = TrnRandom.NextDouble() * 100;
                        }

                        DateTime dtq = DateTime.Now.Date; // mse.DMON.AddDays(SampleRandom.Next(1, 100)).Date;

                        //Valid because MdmQuarterHourLoadProfileMeasureType in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ')
                        var melpqCPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqCPQ }, uow);
                        var melpqAPQ = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-1), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQ }, uow);

                        //Not valid one check is not valid therefore NCK > 0 
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Invalid;
                        var melpqAPQInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-2), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQInvalid }, uow);
                        //cutoff  --> NCE > 0 it is Wait cut off
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                        var melpqAPQWaitForCutoff = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQWaitForCutoff }, uow);
                        //cutoff  --> NCE > 0 but already in ReadyTobeSend
                        fakeChecks[0] = MdmLoadProfileValidityRawData.Null;
                        DateTime dtqCutOff = dtq.AddDays(-45);
                        var melpqReadyTobeSend = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtqCutOff, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqReadyTobeSend }, uow);



                        //Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0
                        for (int i = 0; i < fakeChecks.Length; i++)
                        {
                            fakeChecks[i] = MdmLoadProfileValidityRawData.Invalid;
                        }
                        var melpqAPQAllInvalid = SampleORM.BuildSampleM_ELPQ(mse.CODMSE, mse.IDTLT, dtq.AddDays(-3), MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, fakeValues, fakeChecks, MdmExternalDataSource.Hes, dtq.AddDays(TrnRandom.Next(1, 50)));
                        M_ELPQDB.BulkInsert(new List<M_ELPQ>() { melpqAPQAllInvalid }, uow);

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow);
                        await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        //Valid because MdmQuarterHourLoadProfileMeasureType in ('APQ', 'ASQ', 'IPQ', 'ISQ', 'CPQ', 'CSQ')
                        var milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqCPQ.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqCPQ.TYPQ }, uow);
                        var milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqCPQ.DTQ, melpqCPQ.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck != null, "Check MdmQuarterHourLoadProfileMeasureType is CPQ but item is not imported ");

                        milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQ.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQ.TYPQ }, uow);
                        milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQ.DTQ, melpqAPQ.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck != null && milpqCheck.NCE == 0, "Check MdmQuarterHourLoadProfileMeasureType is not ('APQ', 'ASQ', 'IPQ', 'ISQ') ");
                        Assert.True(milpqCheck.H0015 / 1000 == milpdeCheck.H0015, "The value is not divided by 1000");
                        Assert.True(milpqCheck.DTPV.HasValue, "DTPV has not a value");

                        //cutoff  --> NCE <> 0 and DTQ > (datetime.now - cutOffMinutesThresholdForExport) it is Wait cut off 
                        milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQWaitForCutoff.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQWaitForCutoff.TYPQ }, uow);
                        milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQWaitForCutoff.DTQ, melpqAPQWaitForCutoff.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck == null, "Check item is not in WaitingForCutOff");
                        //Assert.True(milpqCheck.FST == MdmLoadProfileStatus.WaitingForCutOff, "Check item is not in WaitingForCutOff");
                        Assert.True(milpqCheck.NCE != 0 && milpqCheck.DTQ > DateTime.Now.AddMinutes(MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport * -1), "Check item is not in WaitingForCutOff");

                        //cutoff  --> NCE <> 0 and DTQ <= (datetime.now - cutOffMinutesThresholdForExport) but already in ReadyTobeSend
                        milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqReadyTobeSend.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqReadyTobeSend.TYPQ }, uow);
                        milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqReadyTobeSend.DTQ, melpqReadyTobeSend.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck != null, "Check item in WaitingForCutOff");
                        Assert.True(milpqCheck.NCE != 0 && milpqCheck.DTQ <= DateTime.Now.AddMinutes(MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport * -1), "Check item in WaitingForCutOff");

                        //Valid:  one check is not valid therefore NCK > 0 
                        milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQInvalid.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQInvalid.TYPQ }, uow);
                        milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQInvalid.DTQ, melpqAPQInvalid.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck != null, "Check fakeChecks[i] == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 ");
                        Assert.True(milpqCheck.NCK > 0 && milpqCheck.NCO > 0 && milpqCheck.FSTPV == MdmLoadProfilePrevalidationResult.Partial, "Check fakeChecks[i] == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0");

                        //Valid:  all checks are not valid therefore NCK > 0 and NCO = 0 thefore FSTPV == MdmLoadProfilePrevalidationResult.Ko
                        milpqCheck = M_ILPQDB.Load(new M_ILPQKEY() { DTQ = melpqAPQAllInvalid.DTQ, IDN = mse.IDN, KSE = mse.KSE, TYPQ = melpqAPQAllInvalid.TYPQ }, uow);
                        milpdeCheck = M_ILPDEDB.Load(sinfo.IDN, mmu.KMU, melpqAPQAllInvalid.DTQ, melpqAPQAllInvalid.TYPQ, 0, uow);
                        Assert.True(milpqCheck != null && milpdeCheck != null, "Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0 ");
                        Assert.True(milpqCheck.NCO == 0 && milpqCheck.NCK > 0 && milpqCheck.FSTPV == MdmLoadProfilePrevalidationResult.Ko, "Check all fakeChecks == MdmInternalLoadProfileValidity.Invalid therefore NCK > 0 and NCO = 0");
                        inTransaction.Cancel = true;
                    });

                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0029 - #6: Test rejected => row in M_ILPQR"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestRejectedAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_ILPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);


                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Mobile, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });



                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQ set DTPV = '19990101000000' ");
                        qb.Execute();

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Mobile, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);



                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_ILPQ");
                        var milpqs = qb.Search<M_ILPQ>();

                        Assert.True(milpqs.Count == 5, $"Unexpected number of rows in M_ILPQ (expected: 5)");

                        Assert.True(milpqs.Where(tt => tt.DTPV?.Year == 1999).Count() == 5, $"Unexpected updated rows in M_ILPQ ");


                        qb.Append($@"select count(*) from M_ILPQR");
                        Assert.True(qb.QuerySingle<int>() == 5, $"Unexpected number of rows in M_ILPQR (expected: 5)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQPH");
                        Assert.True(qb.QuerySingle<int>() == 20, $"Unexpected number of rows in M_ILPQPH (expected: 20)");

                        // DELETION OF M_ILPQR rows with DTIM older than DefaultQuarterHourLoadProfileHistoryCleanupDays
                        // Test deletetion of only the rows with DTQ older than DefaultQuarterHourLoadProfileHistoryCleanupDays.
                        // Must not delete rows with older DTQ
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update top(2) M_ILPQR set DTIM = @OLDDT;
                                    update M_ILPQR set DTQ = @OLDEST");
                        qb.AddParam("@OLDDT", DateTime.Now.AddDays(-(MeasurementsVirtualServiceConfiguration.DefaultQuarterHourLoadProfileHistoryCleanupDays + 1)), StringDateMode.yyyyMMddHHmm);
                        qb.AddParam("@OLDEST", DateTime.Now.AddDays(-(365 + 1)), StringDateMode.yyyyMMddHHmm);
                        qb.Execute();

                        await service.WorkFlowElaboratedManager_CleanupQuarterHourLoadProfileHistoryAsync(2, 100, MeasurementsVirtualServiceConfiguration.DefaultQuarterHourLoadProfileHistoryCleanupDays, cancellationToken);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQR");
                        Assert.True(qb.QuerySingle<int>() == 3, $"Unexpected number of rows in M_ILPQR (expected: 3)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        [Theory(DisplayName = "0029 - #7: Test not send load profile to MDMM because DTQ > Datetime.now.addmonths(-2)"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestOldestMDMMAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        M_SCFGDB.Create(new M_SCFG() { IDN = SampleORM.SampleIDN, PARAM = MdmSwSettingConstants.ParamCodeForMCDM, VALPARAM = "X" }, uow);
                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        sampleMMU.DMON = sampleMMU.DMON.AddMonths(-20);
                        MMUDB.Update(sampleMMU, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                        var dataSetValid = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);
                        var dataSetInvalidValid = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        foreach (var item in dataSetInvalidValid)
                        {
                            item.Timestamp = item.Timestamp.Value.AddMonths(-2);
                        }

                        List<QuarterHourLoadProfileRawDataV1> dataSet = new();
                        dataSet.AddRange(dataSetValid);
                        dataSet.AddRange(dataSetInvalidValid);
                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 10, "Error on insert M_ELPQ");

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                        qb.Append($@"select count(*) from M_ELPQR");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQR (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 0)");

                        //NB 0 rows for MCDM and 4 rows for MDMM, in the test we use 5 typq (APQ, IPQ,ASQ,ISQ,CPQ) to MDMM we don't send CPQ
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQT (expected: 4)");

                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQT set DTS = {DateTime.Now.AddDays(-1).ToString("yyyyMMddHHmmss")}");
                        qb.Execute();

                        var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow);
                        await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT");

                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQT (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQTH");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQTH (expected: 4)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        [Theory(DisplayName = "0029 - #8 Load Profile Export preparation"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task TestReplacedRowInExport_Table_M_ILPQTAsync(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var service = uow.QuarterHourLoadProfileV1Service;

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);
                    dataSet[0].Checks[0] = MdmLoadProfileValidityRawData.Null;

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQT");
                    var mIlpqphItems = qb.Search<M_ILPQT>();
                    Assert.Equal(5, mIlpqphItems.Count);
                    var maxID = mIlpqphItems.Max(t => t.ID);

                    dataSet[0].Checks[0] = MdmLoadProfileValidityRawData.Ok;

                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQT");
                    mIlpqphItems = qb.Search<M_ILPQT>();
                    Assert.Equal(5, mIlpqphItems.Count);
                    Assert.True(mIlpqphItems.Min(t => t.ID) > maxID);

                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0029 - #9: Quarter load profile from Mobile for existing device but with CODMSE or IDTLT contained or containing those of the load profile => load profile is imported after a verification on the external reject table")]
        [InlineData("MTSB0001234", null, "1234", null, true)]
        [InlineData("MTSB0001234", "ZZZ", "1234", null, true)]
        [InlineData("MTSB0001234", null, "1234", "ZZZ", true)]
        [InlineData("1234", null, "MTSB0001234", null, true)]
        [InlineData("00000000001", "MTSB*0001234", null, "1234", true)]
        [InlineData("00000000002", "1234", null, "1234XXXXXX", true)]
        [InlineData("00000000003", null, "abcd1234hilm", null, false)]
        [InlineData("00000000004", "abcdef", "abcd1234hilm", null, false)]
        [InlineData("00000000004", null, "abcd1234hilm", "abcdef", false)]
        [InlineData("00000000004", "abcdef", "abcd1234hilm", "uvxywz", false)]
        public async Task Test9Async(string warehouseCodmse, string warehouseIdtlt, string profileCodmse, string profileIdtlt, bool expectedImported)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context, codmse: warehouseCodmse, idtlt: warehouseIdtlt), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                        var dataSetHes = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(profileCodmse, DateTime.Now.Date, DateTime.Now.Date, uow, remoteReadingId: profileIdtlt, setNullIdtlt: profileIdtlt == null);
                        service.CreateForDataSet(dataSetHes, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var dataSetMobile = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(profileCodmse, DateTime.Now.Date, DateTime.Now.Date, uow, remoteReadingId: profileIdtlt, setNullIdtlt: profileIdtlt == null);
                        service.CreateForDataSet(dataSetMobile, MdmExternalDataSource.Mobile, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        await service.VerifyRejectedForImportAsync(10, 100, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ELPQ (expected: 0)");

                        qb.Append($@"select * from M_ELPQR where RSRC = @RSRC");
                        qb.AddParam("RSRC", MdmExternalDataSource.Hes);
                        Assert.Equal(dataSetHes.Count, qb.Search<M_ELPQR>().Count());

                        if (expectedImported)
                        {
                            qb.Append($@"select * from M_ELPQR where RSRC = @RSRC");
                            qb.AddParam("RSRC", MdmExternalDataSource.Mobile);
                            Assert.Empty(qb.Search<M_ELPQR>());

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select * from M_ILPQ");
                            var itemsImported = qb.Search<M_ILPQ>();
                            Assert.Equal(dataSetMobile.Count, itemsImported.Count());
                            Assert.Equal(dataSetMobile.Count, itemsImported.Where(item => item.RSRC == MdmExternalDataSource.Mobile).Count());
                        }
                        else
                        {
                            qb.Append($@"select * from M_ELPQR where RSRC = @RSRC");
                            qb.AddParam("RSRC", MdmExternalDataSource.Mobile);
                            Assert.Equal(dataSetMobile.Count, qb.Search<M_ELPQR>().Count());

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select * from M_ILPQ");
                            var itemsImported = qb.Search<M_ILPQ>();
                            Assert.Empty(itemsImported);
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



        [Theory(DisplayName = "0029 - #10: Quarter load profile: Test invertedPhase ")]
        [InlineData(true)]
        [InlineData(false)]
        public async Task InvertionPhysicalQuantityTestAsync(bool invertedPhase)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);

                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                        var qb = uow.CreateQueryBuilder();
                        var fxcVal = invertedPhase == true ? "'X'" : "NULL";
                        qb.Append($@"update MMU set fxc = {fxcVal} ");
                        qb.Execute();



                        var uteg = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, SampleORM.SampleIDN);
                        uteg.KUT = "000003";

                        uteg.CODUTE = "S_SCAMBIO";
                        var ute2 = Create(uteg, uow);



                        MMU sampleMMU2 = SampleORM.BuildSampleMMU(ute2, mse, uow.Context);
                        sampleMMU2.DMON = sampleMMU.DMON.AddYears(-1);
                        sampleMMU2 = SampleORM.CreateSampleMMU(uow, sampleMMU2);


                        Dictionary<MdmQuarterHourLoadProfileMeasureType, MdmQuarterHourLoadProfileMeasureType> physicalQuantitiesForInvertedPhase = new Dictionary<MdmQuarterHourLoadProfileMeasureType, MdmQuarterHourLoadProfileMeasureType>()
                        {
                            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export  },
                            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import  },

                            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export  },
                            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import  },


                            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export  },
                            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export  , MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import  },
                        };

                        foreach (var item in physicalQuantitiesForInvertedPhase)
                        {
                            CleanUpDbTables(uow, "M_ELPQ", "M_ELPQR", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");


                            var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);
                            dataSet = dataSet.Skip(dataSet.Count - 1).ToList();
                            dataSet[0].PhysicalQuantity = item.Key;



                            service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"insert into M_ILPDE (IDN, KMU, DTQ, TYPQ, VER,DTE, DTIM, AVOL, NCE, FXC) 
                                                select IDN, KMU, '{dataSet[0].Timestamp.Value.ToString("yyyyMMdd")}' DTQ,
                                                '{item.Key.GetDbValue()}' TYPQ, 0 VER, '{DateTime.MinValue.ToString("yyyyMMddHHmm")}' DTE, '{DateTime.MinValue.ToString("yyyyMMddHHmmss")}' DTIM, 999 AVOL, 99 NCE, MMU.FXC from MMU WHERE FXC is null 
                                                union
                                                select IDN, KMU, '{dataSet[0].Timestamp.Value.ToString("yyyyMMdd")}' DTQ,
                                                '{item.Value.GetDbValue()}' TYPQ, 0 VER, '{DateTime.MinValue.ToString("yyyyMMddHHmm")}' DTE, '{DateTime.MinValue.ToString("yyyyMMddHHmmss")}' DTIM, 999 AVOL, 99 NCE, MMU.FXC from MMU WHERE FXC = 'X' ");

                            qb.Execute();

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select M_ILPDE.* from M_ILPDE ");
                            var oldItemsExported = qb.Search<M_ILPDE>();
                            Assert.Equal(2, oldItemsExported.Count);

                            await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                            await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                            await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                            await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                                MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                            await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                            await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                            await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select M_ILPDE.* from M_ILPDE inner join MMU on M_ILPDE.IDN = MMU.IDN and M_ILPDE.KMU = MMU.KMU and ISNULL(M_ILPDE.FXC, 'O') = ISNULL(MMU.FXC, 'O') ");
                            var itemsExportedAll = qb.Search<M_ILPDE>();
                            Assert.Equal(2, itemsExportedAll.Count);
                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select M_ILPDE.* from M_ILPDE inner join MMU on M_ILPDE.IDN = MMU.IDN and M_ILPDE.KMU = MMU.KMU and ISNULL(M_ILPDE.FXC, 'O') = ISNULL(MMU.FXC, 'O') ");
                            var itemsExported = qb.Search<M_ILPDE>();
                            Assert.Equal(2, itemsExported.Count); //check if FXC is correct
                            if (invertedPhase)
                            {
                                Assert.Single(itemsExported.Where(t => (t.FXC ?? false) == true).ToArray());
                                Assert.Single(itemsExported.Where(t => (t.FXC ?? false) == false).ToArray());
                            }
                            else
                            {
                                Assert.Equal(2, itemsExported.Where(t => (t.FXC ?? false) == false).Count());
                            }

                            foreach (var exported in itemsExported)
                            {
                                MdmQuarterHourLoadProfileMeasureType remappedTo = (exported.FXC ?? false) == true ? item.Value : item.Key;
                                Assert.Equal(remappedTo, exported.TYPQ);

                                Assert.NotEqual(999, exported.AVOL);
                                Assert.NotEqual(DateTime.MinValue, exported.DTIM);
                            }

                            qb = uow.CreateQueryBuilder();
                            qb.Append($@"select * from M_ILPQTH");
                            var itemsToExport = qb.Search<M_ILPQTH>();
                            foreach (var exported in itemsToExport)
                            {
                                Assert.Equal(item.Key, exported.TYPQ);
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


        [Theory(DisplayName = "0029 - #11: Quarter load profile: send multiple load profile in FST = 'I' to M_ILPQT "), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DuplicateTestAsync(CancellationToken cancellationToken)
        {
            try
            {

                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);

                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);


                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        //Change DTE, so i can check the import engine export the correct load profile. i.e. the most recent ones
                        var dteTest = DateTime.Now.AddMinutes(-2);
                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQP set DTE = '{dteTest.ToString("yyyyMMddHHmm")}'");
                        qb.Execute();

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_ILPDE");
                        var itemsToExport = qb.Search<M_ILPDE>();
                        Assert.Equal(5, itemsToExport.Count);
                        foreach (var exported in itemsToExport)
                        {
                            Assert.NotEqual(exported.DTE, dteTest);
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

        [Theory(DisplayName = "0029 - #12: Test send incomplete Load Profile to MDMM "), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test12Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE");

                    var service = uow.QuarterHourLoadProfileV1Service;

                    int countTest = 0;
                    Func<List<DailyReadingData>, bool> callback = (list) =>
                    {

                        Assert.True(countTest == list.Count, "Load profile sended to MDMM does not match the expected one");
                        return true;
                    };

                    var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow, callback);

                    var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                    var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                    var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);

                    var mmu = SampleORM.BuildSampleMMU(ute, mse, uow.Context);
                    mmu.DMON = DateTime.Now.AddDays(-100);
                    MMU sampleMMU = SampleORM.CreateSampleMMU(uow, mmu);
                    ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, null, uow);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.AddDays(-2).Date, DateTime.Now.Date.AddDays(-2), uow);
                    var singleFirstLoadProfile = dataSet.Where(t => t.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import).First();
                    var singleSecondLoadProfile = dataSet.Where(t => t.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import).First();
                    var singleThirdLoadProfile = dataSet.Where(t => t.PhysicalQuantity == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export).First();


                    //FIRST TEST
                    service.CreateForDataSet(new List<QuarterHourLoadProfileRawDataV1>() { singleFirstLoadProfile }, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    await StartAllVirtualServicesAsync(service, cancellationToken).ConfigureAwait(false);
                    countTest = 24;
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(2, 100, cancellationToken).ConfigureAwait(false);


                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQTH");
                    var mIlpqthItems = qb.Search<M_ILPQTH>();
                    Assert.Single(mIlpqthItems);
                    Assert.True(mIlpqthItems[0].TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import);


                    //SECOND TEST
                    service.CreateForDataSet(new List<QuarterHourLoadProfileRawDataV1>() { singleSecondLoadProfile }, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    await StartAllVirtualServicesAsync(service, cancellationToken).ConfigureAwait(false);
                    countTest = 24;
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(2, 100, cancellationToken).ConfigureAwait(false);


                    //THIRD TEST
                    service.CreateForDataSet(new List<QuarterHourLoadProfileRawDataV1>() { singleThirdLoadProfile }, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    await StartAllVirtualServicesAsync(service, cancellationToken).ConfigureAwait(false);
                    countTest = 48;
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(2, 100, cancellationToken).ConfigureAwait(false);


                    //FOURTH TEST
                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    await StartAllVirtualServicesAsync(service, cancellationToken).ConfigureAwait(false);
                    countTest = 48;
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(2, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQTH");
                    mIlpqthItems = qb.Search<M_ILPQTH>();
                    Assert.Equal(10, mIlpqthItems.Count);

                    Assert.Equal(4, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import).Count());
                    Assert.Equal(3, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import).Count());
                    Assert.Equal(2, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export).Count());
                    Assert.Single(mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export));


                    //FIFTH TEST
                    service.CreateForDataSet(new List<QuarterHourLoadProfileRawDataV1>() { singleSecondLoadProfile }, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await StartAllVirtualServicesAsync(service, cancellationToken).ConfigureAwait(false);
                    countTest = 48;
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(2, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQTH");
                    mIlpqthItems = qb.Search<M_ILPQTH>();
                    Assert.Equal(14, mIlpqthItems.Count);

                    Assert.Equal(5, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import).Count());
                    Assert.Equal(4, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import).Count());
                    Assert.Equal(3, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export).Count());
                    Assert.Equal(2, mIlpqthItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export).Count());


                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_ILPQPH  where FSTN = 'E' ");
                    var mIlpqphItems = qb.Search<M_ILPQPH>();
                    Assert.Equal(9, mIlpqphItems.Count);
                    Assert.Equal(2, mIlpqphItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import).Count());
                    Assert.Equal(3, mIlpqphItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import).Count());
                    Assert.Equal(2, mIlpqphItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export).Count());
                    Assert.Single(mIlpqphItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import));
                    Assert.Single(mIlpqphItems.Where(t => t.TYPQ == MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export));
                    inTransaction.Cancel = true;
                });
            }

        }
        private async Task StartAllVirtualServicesAsync(IQuarterHourLoadProfileV1Service service, CancellationToken cancellationToken)
        {
            await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(1000, 100, cancellationToken).ConfigureAwait(false);
            await service.WorkFlowManager_PerformPrevalidationBaseAsync(1000, 100, cancellationToken).ConfigureAwait(false);
            await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(1000, 100, cancellationToken).ConfigureAwait(false);
            await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(1000, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
            await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(1000, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
            await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

        }

        [Theory(DisplayName = "0029 - #13: Test cleanup processing and exporting table"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test13Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE", "M_ILPQR");

                        var service = uow.QuarterHourLoadProfileV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, DateTime.Now.Date, DateTime.Now.Date, uow);

                        var unknowMSE = dataSet[0];
                        unknowMSE.DeviceSerialNumber = "Fake1";
                        unknowMSE.RemoteReadingId = "Fake";

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ELPQ");
                        Assert.True(qb.QuerySingle<int>() == 5, "Error on insert M_ELPQ");

                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQP set ptag  = 921025122233791");
                        qb.Execute();

                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQP where FST  = 'I'");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQP (expected: 4)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQP set ptag  = 121025122233791");
                        qb.Execute();

                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                       MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQP where FST  = 'I'");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQP (expected: 4)");

                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(2, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(2, 100, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT ");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQT (expected: 4)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQT set DTS = '{DateTime.Now.AddDays(-1).ToString("yyyyMMddHHmmss")}', ptag  = 921025122233791");
                        qb.Execute();


                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                    MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow);
                        await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT ");
                        Assert.True(qb.QuerySingle<int>() == 4, $"Unexpected number of rows in M_ILPQT (expected: 4)");


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"update M_ILPQT set DTS = '{DateTime.Now.AddDays(-1).ToString("yyyyMMddHHmmss")}', ptag  = 121025122233791");
                        qb.Execute();

                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                    MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_SendQuarterHourLoadProfileToMCDMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_ILPQT ");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_ILPQT (expected: 4)");
                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        [Theory(DisplayName = "0029 - #14: Test rows inserted into M_ILPTH in case of meter with energy import and export"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Test14Async(CancellationToken cancellationToken)
        {
            try
            {
                using var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext);

                await uow.TransactionalAsync(async inTransaction =>
                {
                    inTransaction.Cancel = true;

                    string codmse = "19E4E5LA100254443";
                    CreateTest14Scenario(uow);

                    var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(codmse, DateTime.Now.Date, DateTime.Now.Date, uow)
                        .Take(2)
                        .ToList();
                    dataSet[0].PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                    dataSet[1].PhysicalQuantity = MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import;

                    var service = uow.QuarterHourLoadProfileV1Service;
                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ELPQ");
                    Assert.True(qb.QuerySingle<int>() == 2, "Error on insert M_ELPQ");

                    await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                    await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(2, 100, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update M_ILPQP set ptag  = 121025122233791");
                    qb.Execute();
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(
                        2,
                        100,
                        MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification,
                        cancellationToken).ConfigureAwait(false);
                    qb = uow.CreateQueryBuilder();


                    var serviceMDMM = GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(uow);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"update M_ILPQT set DTS = '{DateTime.Now.AddDays(-1):yyyyMMddHHmmss}', ptag  = 121025122233791");
                    qb.Execute();
                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(
                        2,
                        100,
                        MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                        MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification,
                        cancellationToken).ConfigureAwait(false);
                    await serviceMDMM.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_ILPQTH");
                    Assert.True(qb.QuerySingle<int>() == 2, $"Unexpected number of rows in M_ILPQT (expected: 2)");
                });
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0029 - #15: Test Daylight Savings Transition Day")]


        [InlineData(SampleDto.TypeDayOfSamples.NormalDay, true)]
        [InlineData(SampleDto.TypeDayOfSamples.NormalDay, false)]
        [InlineData(SampleDto.TypeDayOfSamples.DaylightSavingsTransitionStartDay, true)]
        [InlineData(SampleDto.TypeDayOfSamples.DaylightSavingsTransitionStartDay, false)]
        [InlineData(SampleDto.TypeDayOfSamples.DaylightSavingsTransitionEndDay, true)]
        [InlineData(SampleDto.TypeDayOfSamples.DaylightSavingsTransitionEndDay, false)]
        public async Task TestDailyAsync(SampleDto.TypeDayOfSamples typeDay, bool isCompleteLoadProfile)
        {
            try
            {
                // Create a cancellation token
                var cancellationToken = CancellationToken.None;

                // Create a unit of work for the test context
                using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                {
                    // Start a transactional operation
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        // Clean up database tables before starting the test
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_ELPQ", "M_ELPQR", "M_IREA", "M_ILPQP", "M_ILPQPH", "M_ILPQ", "M_ILPQT", "M_ILPQTH", "M_ILPDE", "M_ILPQR");

                        // Get the quarter hour load profile service
                        var service = uow.QuarterHourLoadProfileV1Service;

                        // Load or create a sample SINFO record
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                        // Load or create a sample UTE record
                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uow) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uow.Context, sinfo.IDN), uow);

                        // Load or create a sample MSE record
                        var mse = MSEDB.Load(new MSEKEY() { IDN = ute.IDN, KSE = SampleORM.SampleKSE }, uow) ?? Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context), uow);

                        // Create a sample MMU record
                        MMU sampleMMU = SampleORM.CreateSampleMMU(ute, mse, uow);

                        // Configure the database with the sample data
                        ConfigureDB(SampleORM.SampleIDN, ute.KUT, ute.KPP, sampleMMU.KTM, "gme", uow);

                        // Initialize date range for testing
                        DateTime dateFrom = new DateTime(2024, 3, 30);
                        DateTime dateTo = new DateTime(2024, 4, 1);

                        // Adjust date range based on the type of day being tested
                        switch (typeDay)
                        {
                            case SampleDto.TypeDayOfSamples.NormalDay:
                                dateFrom = new DateTime(2024, 5, 30);
                                dateTo = new DateTime(2024, 6, 1);
                                break;
                            case SampleDto.TypeDayOfSamples.DaylightSavingsTransitionEndDay:
                                dateFrom = new DateTime(2024, 10, 26);
                                dateTo = new DateTime(2024, 10, 28);
                                break;
                        }

                        // Build a sample data set for the specified date range and number of samples
                        var dataSet = SampleDto.BuildSampleQuarterHourLoadProfileRawDataV1List(mse.CODMSE, dateFrom, dateTo, uow, typeDay: typeDay);
                        if (!isCompleteLoadProfile) {
                            foreach (var item in dataSet)
                            {
                                for (int i = 16; i < item.Checks.Length; i++)
                                {
                                    item.Checks[i] = MdmLoadProfileValidityRawData.Null;
                                    item.Values[i] = null;
                                }
                            }
                        }
                        // Create data set for the service
                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        ITrnQueryBuilder qb = null;

                        // Perform various workflow operations
                        await service.WorkFlowManager_PerformInsertIntoProcessingTableAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformPrevalidationBaseAsync(2, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformImportQuarterHourLoadProfileElaboratedAsync(100, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(100, 100, MdmConstants.DefaultLoadProfileCutOffMinutesThresholdForExport,
                            MdmConstants.DefaultMonthsBackwardSearchForQuarterHourLoadProfileErpNotification, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(100, 100, new MeasurementAlarmSettingsHelperV1(null, null, null), cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManager_PerfomDeleteProcessedItemsAsync(100, 100, cancellationToken).ConfigureAwait(false);

                        if (isCompleteLoadProfile)
                        {
                            // Validate the results based on the type of day and number of samples
                            switch (typeDay)
                            {
                                case SampleDto.TypeDayOfSamples.NormalDay:
                                    // I am going to test 3 normal days of the year with 96, 100, and 92 samples.
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 0 and NCO = 96 ");
                                    Assert.True(qb.QuerySingle<int>() == 15, $"Unexpected number of rows in M_ILPQP (expected: 15); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");

                                    break;
                                case SampleDto.TypeDayOfSamples.DaylightSavingsTransitionEndDay:
                                    // I am going to test the sending of curves during the period of time change from solar to legal with 96, 100, and 92 samples.
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 0  and NCO = 100 ");
                                    Assert.True(qb.QuerySingle<int>() == 15, $"Unexpected number of rows in M_ILPQP (expected: 15); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    break;
                                case SampleDto.TypeDayOfSamples.DaylightSavingsTransitionStartDay:
                                    // I am going to test the sending of curves during the period of time change from legal to solar with 96, 100, and 92 samples.
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 0 and NCO = 92 ");
                                    Assert.True(qb.QuerySingle<int>() == 5, $"Unexpected number of rows in M_ILPQP (expected: 5); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 4 and NCO = 92 ");
                                    Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_ILPQP (expected: 10); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    break;
                            }
                        }
                        else {
                            // Validate the results based on the type of day and number of samples
                            switch (typeDay)
                            {
                                case SampleDto.TypeDayOfSamples.NormalDay:
                                    
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 80 and NCO = 16 ");
                                    Assert.True(qb.QuerySingle<int>() == 15, $"Unexpected number of rows in M_ILPQP (expected: 15); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");

                                    break;
                                case SampleDto.TypeDayOfSamples.DaylightSavingsTransitionEndDay:
                                    
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 84  and NCO = 16 ");
                                    Assert.True(qb.QuerySingle<int>() == 5, $"Unexpected number of rows in M_ILPQP (expected: 15); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 80  and NCO = 16 ");
                                    Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_ILPQP (expected: 15); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    break;
                                case SampleDto.TypeDayOfSamples.DaylightSavingsTransitionStartDay:
                                    
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 80 and NCO = 12 ");
                                    Assert.True(qb.QuerySingle<int>() == 5, $"Unexpected number of rows in M_ILPQP (expected: 5); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    qb = uow.CreateQueryBuilder();
                                    qb.Append($@"select count(*) from M_ILPQ Where NCE = 84 and NCO = 12 ");
                                    Assert.True(qb.QuerySingle<int>() == 10, $"Unexpected number of rows in M_ILPQP (expected: 10); Type Day: {typeDay}; complete load profile: {isCompleteLoadProfile}");
                                    break;
                            }

                        }

                        // Cancel the transaction to avoid committing changes to the database
                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                // Assert failure if an exception occurs
                Assert.True(false, ex.Message);
            }
        }



        private static void CreateTest14Scenario(IMdmUnitOfWork uow)
        {
            try
            {
                CleanUpDbTables(uow, "SINFO", "M_ILPQT", "M_ILPQP", "M_ILPQ", "UTE", "CFGNEG", "UTPAR2G", "UTPAR", "KMTE", "MTM", "PPR", "MSE", "MMU", "UTE");

                var userCode = "IT************";

                var now = DateTime.Now;
                var yearMonth = now.AddMonths(-1).ToString("yyyyMM");

                var sinfo = SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);

                var qb = uow.CreateQueryBuilder();
                qb.Append($@"
                        insert into UTE (IDN, KUT, KS, CODUTE, CODUTE2, DUT, KUTP, KCOM, KPP, KTV, PWM, PWD, PRP, EMT, TEN, TTR, IND, CAP, CIT, PRO, TEL, FAX, KST, NCN, DTON, KOBETR, XMB, UBM, FAC, KAC, TELF, UNS, USP, NTE, DTMS, UPS, UPD, TGPS, POSX, POSY, DTVEP, DTPMS, DTMR) values ('{SampleORM.SampleIDN}', '068E68', 'E', '{userCode}', null, 'F***** R*******', null, '023091', '029', '002', 4.95, 4.95, null, 'M', '230', '**', 'V** ****, **', '37139', '*******', 'VR', null, null, '00153D', '35', '20211001', '0006E9', 'B', '*******', 'A', '01', '3358224586', 'abitazione', 'ee - domestico', 'Tipo Utenza: BT domestici', '20211220', 'QRY-MV', '202306161533', 'W', 10.9381, 45.4435, '20220613', '20211220', '20230801');
                        insert into UTE (IDN, KUT, KS, CODUTE, CODUTE2, DUT, KUTP, KCOM, KPP, KTV, PWM, PWD, PRP, EMT, TEN, TTR, IND, CAP, CIT, PRO, TEL, FAX, KST, NCN, DTON, KOBETR, XMB, UBM, FAC, KAC, TELF, UNS, USP, NTE, DTMS, UPS, UPD, TGPS, POSX, POSY, DTVEP, DTPMS, DTMR) values ('{SampleORM.SampleIDN}', '09DACD', 'E', 'S_{userCode}', null, null, '068E68', '023091', '02B', '002', 4.95, 4.95, null, 'M', '230', '**', 'V** ****, **, 35', '37139', '*******', 'VR', null, null, '00153D', '35', null, '0006E9', 'B', null, null, null, null, 'abitazione', 'ee - domestico', 'Tipo Utenza: ', '20211220', 'QRY-MV', '202306161533', 'W', 10.9381, 45.4435, null, null, '20230801');

                        insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, CODMSE2, KTM, MOM, MAM, AAM, POM, NCM, LIM, FMS, DTL, PTL, UPS, UPD, NDM, PRT, KAPI, KASI, DTPL2G) values ('{SampleORM.SampleIDN}', '14FD5B', '068E68', '076DB8', '20211001', '99999999', '19E4E5LA100254443', '00254443', '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'I', '20211220', 'P', 'SchATEA', '202110011158', null, '0F', '1', '1', '20221002');
                        insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, CODMSE2, KTM, MOM, MAM, AAM, POM, NCM, LIM, FMS, DTL, PTL, UPS, UPD, NDM, PRT, KAPI, KASI, DTPL2G) values ('{SampleORM.SampleIDN}', '1C6DAC', '09DACD', '076DB8', '20211001', '99999999', '19E4E5LA100254443', '00254443', '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'I', '20211220', 'P', 'SchATEA', '202110011158', null, '0F', '1', '1', null);

                        insert into MSE (IDN, KSE, KS, CODMSE, FMS, KAR, KTM, MOM, MAM, AAM, POM, NCM, LIM, UPS, UPD, CODMSE2, PRT, XMID, FCLM) values ('{SampleORM.SampleIDN}', '076DB8', 'E', '19E4E5LA100254443', 'I', null, '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'SchATEA', '202110011158', '00254443', '0F', 'X', 'B');

                        insert into PPR (IDN, KPP, DPP, IPP, CODRE, FTYPR, FCAT, CODNS, TTL_TCON) values ('{SampleORM.SampleIDN}', '029', 'MEGA - Prelievo', 'Rete', '-', 'E', 'E', 'PROVA', 'B');
                        insert into PPR (IDN, KPP, DPP, IPP, CODRE, FTYPR, FCAT, CODNS, TTL_TCON) values ('{SampleORM.SampleIDN}', '02B', 'MEGA - Scambio', 'Rete', '-', 'E', 'C', '000000', 'B');

                        insert into MTM (IDN, KTM, KS, DTM, CODMTM, TTM, XRD, KTE) values ('{SampleORM.SampleIDN}', '11', 'E', 'GEMIS', 'GEMIS', 'E', 'X', '01');

                        insert into KMTE (KTE, CODMTE, KS, X2G, FASE, CODM) values ('01', 'GEMIS', 'E', 'X', 'M', 'LK');

                        insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS, UPS, UPD) values ('{SampleORM.SampleIDN}', 'TRT', '068E68', '20231001', '99999999', 'Orario', 'MCDM', '202309190000');
                        insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS, UPS, UPD) values ('{SampleORM.SampleIDN}', 'TRT', '09DACD', '20220601', '99999999', 'Orario', 'SchATEA', '202206131247');

                        insert into UTPAR2G (IDN, KUT, DTIN, DTEN, KOB, DDOF) values ('{SampleORM.SampleIDN}', '068E68', '20230101', '99999999', '000102', '20210728');
                        insert into UTPAR2G (IDN, KUT, DTIN, DTEN, KOB, DDOF) values ('{SampleORM.SampleIDN}', '09DACD', '20230101', '99999999', '000102', '20210728');

                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'CON1', 'X');
                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'DECO', '20221001');

                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'MMAU', 'X');
                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'MMMD', 'X');
                    ");
                qb.Execute();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static IQuarterHourLoadProfileV1Service GetQuarterHourLoadProfileV1ServiceClientMDMMMocked(IMdmUnitOfWork uow, Func<List<DailyReadingData>, bool> callback = null)
        {
            var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };
            var repositoryBuf = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClientMock(callback);
            var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repositoryExport = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var serviceMDMM = new QuarterHourLoadProfileV1Service(repository, repositoryBuf, repositoryMdmM, repositoryExport, repoCompanySettings)
            { UnitOfWork = uow };
            return serviceMDMM;
        }

        private static void ConfigureDB(string IDN, string KUT, string KPP, string KTM, string CODMTM, IMdmUnitOfWork uow)
        {
            foreach (var conn in new string[] { "CON1", "MMAU", "MMMD" })
            {
                var conf = new CFGNEG();
                conf.IDN = IDN;
                conf.PARAM = conn;
                conf.VALPARAM = "X";
                var mod = CFGNEGDB.Load(conf, uow);
                if (mod is null)
                {
                    CFGNEGDB.Create(conf, uow);
                }
            }

            //update UTPAR set IDN = 'ZZZZ', VAS = 'Orario',  PAR = 'TRT' where KUT = '{KUT}'
            //update PPR set IDN = '{IDN}', KPP = 'KEY' where IDN = '0010' and KPP = '441' 
            var qb = uow.CreateQueryBuilder();
            qb.Append($@"insert into UTPAR (IDN, PAR,KUT, DTIN, DTEN, VAS) values ('{IDN}', 'TRT', '{KUT}', '00000000','99999999', 'ORARIO'); 
                         
                         IF NOT EXISTS (SELECT * FROM PPR WHERE KPP='{KPP}' and IDN = '{IDN}') BEGIN  insert into PPR (IDN, KPP, DPP, KCOM, FTYPR, FCAT, TTL_TCON) values ('{IDN}', '{KPP}', 'TEST', '000121','E', 'E', 'B') END
                        
                         IF NOT EXISTS (SELECT * FROM MTM WHERE KTM='{KTM}' and IDN = '{IDN}') BEGIN   insert into MTM (IDN, KTM, KS, DTM, CODMTM, TTM, XRD,KTE) values ('{IDN}', '{KTM}', 'E', 'test','{CODMTM}', {(CODMTM?.ToLower() == "gme" ? "'C'" : "'E'")}, 'X', {GetKTE(CODMTM)}) END                    
            ");
            qb.Execute();

        }

        private static double SafeNull(double? value)
        {

            if (value.HasValue) return value.Value;
            return 0;
        }
        private static double SafeNullDivide1000(double? value)
        {

            if (value.HasValue) return value.Value / 1000;
            return 0;
        }

        private static double SafeMutiplyRatio(double? value, uint? numerator, uint? denominator)
        {
            if (value.HasValue && numerator.HasValue && denominator.HasValue)
                return value.Value * (numerator.Value * 1.0 / denominator.Value * 1.0);
            else if (value.HasValue)
                return value.Value;
            else
                return 0;
        }

        private static string GetKTE(string codmtm)
        {
            if (string.IsNullOrWhiteSpace(codmtm))
                return "null";

            switch (codmtm.ToLower())
            {
                case "gemis":
                    return "'01'";
                case "gesis":
                    return "'02'";
                case "getis":
                    return "'03'";
                case "gism":
                    return "'04'";
                case "giss":
                    return "'05'";
                case "gist":
                    return "'06'";
                default:
                    return "null";
            }
        }

    }
}