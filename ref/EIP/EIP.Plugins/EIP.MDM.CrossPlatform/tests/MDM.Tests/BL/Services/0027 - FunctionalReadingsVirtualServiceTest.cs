using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IREE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.WebApi.Query.V1;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalReadingsVirtualServiceTest : MdmNonParallelTester
    {
        [Theory(DisplayName = "0027 - #1: Non existing reading => row in M_EREAR"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Reading1Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH", "M_MDMCFG");

                        var service = uow.ReadingV1Service;
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                        measurementAlarmSettings.LoadIfNecessary(alarmService);

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1);

                        var companyMode = "M001";
                        var companyId = (new SINFOKEY() { IDN = SampleORM.SampleIDN }).GetId(uow.Encryptor);
                        uow.Framework.CreateOrUpdateCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForMetricsEipMode, companyMode);
                        uow.Framework.SaveMetricsSettings(new Abstractions.Diagnostics.MdmMetricsSettings()
                        {
                            MetricsDefaultIDN = SampleORM.SampleIDN
                        }, "ALL");

                        var readingWithUnknowMSE = dataSet[0];
                        readingWithUnknowMSE.DeviceSerialNumber = "Fake1";
                        readingWithUnknowMSE.RemoteReadingId = "Fake";

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == 1, "Error on insert M_EREA");

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREA (expected: 0)");

                        qb.Append($@"select count(*) from M_EREAR");
                        Assert.True(qb.QuerySingle<int>() == 1, $"Unexpected number of rows in M_EREAR (expected: 1)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAPH");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAPH (expected: 0)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }

        }

        [Theory(DisplayName = "0027 - #2a: Reading from existing device (only MSE) => row in M_IREA, 3 rows M_IREAPH"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Reading2Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");

                        var service = uow.ReadingV1Service;
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                        measurementAlarmSettings.LoadIfNecessary(alarmService);

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1);

                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);

                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREA (expected: 0)");

                        qb.Append($@"select count(*) from M_EREAR");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREAR (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREAPH");
                        var mIreaphItems = qb.Search<M_IREAPH>();
                        Assert.True(mIreaphItems.Count == 4, $"Unexpected number of rows in M_IREAPH (expected: 4)");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 1, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 1, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREA");
                        var mireaItems = qb.Search<M_IREA>();
                        Assert.True(mireaItems.Count == 1, $"Unexpected number of rows in M_IREA (expected: 1)");
                        var mirea = mireaItems[0];
                        var originalItem = dataSet[0];
                        Assert.Equal(SampleORM.SampleIDN, mirea.IDN);
                        Assert.Equal(SampleORM.SampleKSE, mirea.KSE);
                        Assert.Equal(originalItem.Timestamp, mirea.DTCL);
                        Assert.Equal(originalItem.Timestamp, mirea.DTCL);
                        Assert.Equal(originalItem.Origin, mirea.TSRC);
                        Assert.Equal(originalItem.PhysicalQuantity.Value, mirea.TYPL);
                        Assert.Equal(originalItem.ReadingType, mirea.TLE);
                        Assert.Equal(originalItem.Source, mirea.RSRC);
                        Assert.Equal(originalItem.ValidationDetail, mirea.FVALD);
                        Assert.Equal(originalItem.ValidationStatus, mirea.FVAL);
                        Assert.Equal(originalItem.Value, mirea.VTOT);
                        Assert.Equal(originalItem.ValueRate1, mirea.VR1);
                        Assert.Equal(originalItem.ValueRate2, mirea.VR2);
                        Assert.Equal(originalItem.ValueRate3, mirea.VR3);
                        Assert.Equal(originalItem.ValueRate4, mirea.VR4);
                        Assert.Equal(originalItem.ValueRate5, mirea.VR5);
                        Assert.Equal(originalItem.ValueRate6, mirea.VR6);
                        Assert.True(Convert.ToInt64(mirea.DTIM.Value.ToString("yyyyMMddHHmmss")) >= Convert.ToInt64(checkDatetimeNow), $@"DTIM non valid: {mirea.DTIM} and {checkDatetimeNow}");


                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }

        [Theory(DisplayName = "0027 - #2b: Reading with configured validity from existing device (only MSE) => row in M_IREA, 3 rows M_IREAPH")]
        [InlineData(false, false, false, true)]
        [InlineData(false, false, true, false)]
        [InlineData(true, false, false, true)]
        [InlineData(true, false, true, false)]
        [InlineData(true, true, false, true)]
        [InlineData(true, true, true, true)]
        public async Task ReadingWithConfiguredValidityAsync(bool configuredValidity, bool invalidConfigured, bool invalidReading, bool expectedExported)
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        var checkDatetimeNow = DateTime.Now.ToString("yyyyMMddHHmmss");
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");

                        var service = uow.ReadingV1Service;
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                        measurementAlarmSettings.LoadIfNecessary(alarmService);

                        var readingValidity = invalidReading ? MdmReadingValidity.Invalid : MdmReadingValidity.Ok;
                        var idn1 = "ZZZ1";
                        var dataSet1 = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1, idn: idn1, validity: readingValidity);
                        var idn2 = "ABC1";
                        var dataSet2 = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1, idn: idn2, validity: readingValidity, codmse: "11130222", idtlt: "11130222");
                        foreach (var dt2 in dataSet2)
                        {
                            dt2.Value += 100;
                            dt2.ValueRate1 += 70;
                            dt2.ValueRate2 += 20;
                            dt2.ValueRate3 += 10;
                        }

                        var qb = uow.CreateQueryBuilder();
                        qb.Append("delete M_SCFG where param='MVALCFG'");
                        qb.Execute();
                        if (configuredValidity)
                        {
                            var config = new MeasurementValidityConfigurationV1()
                            {
                                TotalizersConfiguration = new TotalizerValidityConfigurationV1()
                                {
                                    SendInvalidTotalizersToCDM = invalidConfigured
                                },
                                LoadProfilesConfiguration = new LoadProfileValidityConfigurationV1()
                                {
                                    SendInvalidLoadProfileSamplesToCDM = true,
                                    SendOutOfRangeLoadProfileSamplesToCDM = true
                                }
                            };
                            qb.Append($"insert into M_SCFG (IDN, PARAM, VALPARAM) VALUES ('{idn1}', 'MVALCFG', '{config.SerializeAsJson(uow.Context)}')");
                            qb.Execute();
                        }

                        service.CreateForDataSet(dataSet1, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
                        service.CreateForDataSet(dataSet2, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);
                        await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);

                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREA (expected: 0)");

                        qb.Append($@"select count(*) from M_EREAR");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREAR (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREAPH");
                        var mIreaphItems = qb.Search<M_IREAPH>();
                        List<M_IREA> mireaItems;
                        M_IREA mirea;
                        InternalReadingRawDataV1 originalItem;
                        Assert.True(mIreaphItems.Count == 8, $"Unexpected number of rows in M_IREAPH");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn1 && x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 1, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn1 && x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn1 && x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 1, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn1 && x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREA where IDN='{idn1}'");
                        mireaItems = qb.Search<M_IREA>();
                        Assert.True(mireaItems.Count == 1, $"Unexpected number of rows in M_IREA (expected: 1)");
                        mirea = mireaItems[0];
                        originalItem = dataSet1[0];
                        Assert.Equal(idn1, mirea.IDN);
                        Assert.Equal(SampleORM.SampleKSE, mirea.KSE);
                        Assert.Equal(originalItem.Timestamp, mirea.DTCL);
                        Assert.Equal(originalItem.Origin, mirea.TSRC);
                        Assert.Equal(originalItem.PhysicalQuantity.Value, mirea.TYPL);
                        Assert.Equal(originalItem.ReadingType, mirea.TLE);
                        Assert.Equal(originalItem.Source, mirea.RSRC);
                        Assert.Equal(originalItem.ValidationDetail, mirea.FVALD);
                        Assert.Equal(originalItem.ValidationStatus, mirea.FVAL);
                        Assert.Equal(originalItem.Value, mirea.VTOT);
                        Assert.Equal(originalItem.ValueRate1, mirea.VR1);
                        Assert.Equal(originalItem.ValueRate2, mirea.VR2);
                        Assert.Equal(originalItem.ValueRate3, mirea.VR3);
                        Assert.Equal(originalItem.ValueRate4, mirea.VR4);
                        Assert.Equal(originalItem.ValueRate5, mirea.VR5);
                        Assert.Equal(originalItem.ValueRate6, mirea.VR6);
                        Assert.True(Convert.ToInt64(mirea.DTIM.Value.ToString("yyyyMMddHHmmss")) >= Convert.ToInt64(checkDatetimeNow), $@"DTIM non valid: {mirea.DTIM} and {checkDatetimeNow}");

                        Assert.True(mIreaphItems.Where(x => x.IDN == idn2 && x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 1, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn2 && x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn2 && x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 1, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                        Assert.True(mIreaphItems.Where(x => x.IDN == idn2 && x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREA where IDN='{idn2}'");
                        mireaItems = qb.Search<M_IREA>();
                        Assert.True(mireaItems.Count == 1, $"Unexpected number of rows in M_IREA");
                        mirea = mireaItems[0];
                        originalItem = dataSet2[0];
                        Assert.Equal(idn2, mirea.IDN);
                        Assert.Equal(SampleORM.SampleKSE, mirea.KSE);
                        Assert.Equal(originalItem.Timestamp, mirea.DTCL);
                        Assert.Equal(originalItem.Origin, mirea.TSRC);
                        Assert.Equal(originalItem.PhysicalQuantity.Value, mirea.TYPL);
                        Assert.Equal(originalItem.ReadingType, mirea.TLE);
                        Assert.Equal(originalItem.Source, mirea.RSRC);
                        Assert.Equal(originalItem.ValidationDetail, mirea.FVALD);
                        Assert.Equal(originalItem.ValidationStatus, mirea.FVAL);
                        Assert.Equal(originalItem.Value, mirea.VTOT);
                        Assert.Equal(originalItem.ValueRate1, mirea.VR1);
                        Assert.Equal(originalItem.ValueRate2, mirea.VR2);
                        Assert.Equal(originalItem.ValueRate3, mirea.VR3);
                        Assert.Equal(originalItem.ValueRate4, mirea.VR4);
                        Assert.Equal(originalItem.ValueRate5, mirea.VR5);
                        Assert.Equal(originalItem.ValueRate6, mirea.VR6);
                        Assert.True(Convert.ToInt64(mirea.DTIM.Value.ToString("yyyyMMddHHmmss")) >= Convert.ToInt64(checkDatetimeNow), $@"DTIM non valid: {mirea.DTIM} and {checkDatetimeNow}");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREE where IDN = '{idn1}'");
                        var mireeItems = qb.Search<M_IREE>();
                        if (expectedExported)
                        {
                            Assert.True(mireeItems.Count == 1, $"Unexpected number of rows in M_IREE");
                            var miree = mireeItems[0];
                            originalItem = dataSet1[0];
                            Assert.Equal(idn1, miree.IDN);
                            Assert.Equal(SampleORM.SampleKSE, miree.KSE);
                            Assert.Equal(originalItem.Timestamp.Value.ToString("yyyyMMdd"), miree.DTL.ToString("yyyyMMdd"));
                            Assert.Equal(originalItem.Timestamp.Value.ToString("HHmm"), miree.HML);
                            Assert.Equal(originalItem.Origin, miree.TSRC);
                            Assert.Equal(originalItem.PhysicalQuantity.Value, miree.TYPL);
                            Assert.Equal(originalItem.ReadingType, miree.TLE);
                            Assert.Equal(originalItem.Source, miree.RSRC);
                            Assert.Equal(originalItem.ValidationDetail, miree.FVALD);
                            Assert.Equal(originalItem.ValidationStatus, miree.FVAL);
                            Assert.Equal(originalItem.Value, miree.VTOT * 1000);
                            Assert.Equal(originalItem.ValueRate1, miree.VR1 * 1000);
                            Assert.Equal(originalItem.ValueRate2, miree.VR2 * 1000);
                            Assert.Equal(originalItem.ValueRate3, miree.VR3 * 1000);
                            Assert.Equal(originalItem.ValueRate4, miree.VR4 * 1000);
                            Assert.Equal(originalItem.ValueRate5, miree.VR5 * 1000);
                            Assert.Equal(originalItem.ValueRate6, miree.VR6 * 1000);
                        }
                        else
                        {
                            Assert.Empty(mireeItems);
                        }

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREE where IDN = '{idn2}'");
                        mireeItems = qb.Search<M_IREE>();
                        if (!invalidReading)
                        {
                            Assert.True(mireeItems.Count == 1, $"Unexpected number of rows in M_IREE");
                            var miree = mireeItems[0];
                            originalItem = dataSet2[0];
                            Assert.Equal(idn2, miree.IDN);
                            Assert.Equal(SampleORM.SampleKSE, miree.KSE);
                            Assert.Equal(originalItem.Timestamp.Value.ToString("yyyyMMdd"), miree.DTL.ToString("yyyyMMdd"));
                            Assert.Equal(originalItem.Timestamp.Value.ToString("HHmm"), miree.HML);
                            Assert.Equal(originalItem.Origin, miree.TSRC);
                            Assert.Equal(originalItem.PhysicalQuantity.Value, miree.TYPL);
                            Assert.Equal(originalItem.ReadingType, miree.TLE);
                            Assert.Equal(originalItem.Source, miree.RSRC);
                            Assert.Equal(originalItem.ValidationDetail, miree.FVALD);
                            Assert.Equal(originalItem.ValidationStatus, miree.FVAL);
                            Assert.Equal(originalItem.Value, miree.VTOT * 1000);
                            Assert.Equal(originalItem.ValueRate1, miree.VR1 * 1000);
                            Assert.Equal(originalItem.ValueRate2, miree.VR2 * 1000);
                            Assert.Equal(originalItem.ValueRate3, miree.VR3 * 1000);
                            Assert.Equal(originalItem.ValueRate4, miree.VR4 * 1000);
                            Assert.Equal(originalItem.ValueRate5, miree.VR5 * 1000);
                            Assert.Equal(originalItem.ValueRate6, miree.VR6 * 1000);
                        }
                        else
                        {
                            Assert.Empty(mireeItems);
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



        [Theory(DisplayName = "0027 - #3: Reading from existing device, The sample is already in M_IREA => no new rows in M_IREA, 6 rows M_IREAPH"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Reading3Async(CancellationToken cancellationToken)
        {
            using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");
                    var service = uow.ReadingV1Service;
                    var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                    var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                    measurementAlarmSettings.LoadIfNecessary(alarmService);

                    var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 1);


                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                    await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);


                    var qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_EREA");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREA (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_EREAR");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREAR (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select count(*) from M_IREAP");
                    Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 0)");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREAPH");
                    var mIreaphItems = qb.Search<M_IREAPH>();
                    Assert.True(mIreaphItems.Count == 4, $"Unexpected number of rows in M_IREAPH (expected: 4)");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 1, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 1, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREA");
                    var irea = qb.Search<M_IREA>();
                    Assert.True(irea.Count == 1, $"Unexpected number of rows in M_IREA (expected: 1)");
                    var importTimestamp = irea[0].DTIM;




                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });


                    await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);




                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREA");
                    irea = qb.Search<M_IREA>();
                    Assert.True(irea[0].DTIM == importTimestamp, $"M_IREA.DTIM is wrong (expected: {importTimestamp})");

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREAPH");
                    mIreaphItems = qb.Search<M_IREAPH>();

                    qb.Append($@"select * from M_IREAR");
                    var mIrearItems = qb.Search<M_IREAR>();
                    Assert.True(mIrearItems.Count == 1, $"Unexpected number of rows in M_IREAR (expected: 1)");


                    Assert.True(mIreaphItems.Count == 6, $"Unexpected number of rows in M_IREAPH (expected: 4)");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 2, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 1, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");
                    Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 1, "No row in M_IREAPH with FSTO == Validated and FSTN == FinalStatus");



                    service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });



                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"delete from  M_IREAPH");
                    qb.Execute();

                    await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                    await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);

                    qb = uow.CreateQueryBuilder();
                    qb.Append($@"select * from M_IREAPH");
                    mIreaphItems = qb.Search<M_IREAPH>();
                    Assert.True(mIreaphItems.Count == 2);
                    inTransaction.Cancel = true;
                });
            }
        }

        [Theory(DisplayName = "0027 - #4: Test 2 meter x 2 reading"), MemberData(nameof(GetCancellationTokenNone))]
        public async Task Reading4Async(CancellationToken cancellationToken)
        {
            try
            {
                using (var uow = DependencyResolverV1.GetReadingsV1UnitOfWork(TestContext))
                {
                    await uow.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uow, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");

                        var service = uow.ReadingV1Service;
                        var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow };

                        var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                        measurementAlarmSettings.LoadIfNecessary(alarmService);

                        var dataSet = SampleDto.BuildSampleInternalReadingRawDataSet(uow, 2);

                        var sampleMse1 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse1.CODMSE = "56210532";
                        sampleMse1.IDTLT = "56210532";
                        var mse = MSEDB.Create(sampleMse1, uow);
                        foreach (var item in dataSet)
                        {
                            item.DeviceSerialNumber = sampleMse1.CODMSE;
                            item.RemoteReadingId = sampleMse1.IDTLT;
                        }
                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });


                        var sampleMse2 = SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uow.Context);
                        sampleMse2.CODMSE = "85214707";
                        sampleMse2.IDTLT = "85214707";
                        var mse2 = MSEDB.Create(sampleMse2, uow);
                        foreach (var item in dataSet)
                        {
                            item.DeviceSerialNumber = sampleMse2.CODMSE;
                            item.RemoteReadingId = sampleMse2.IDTLT;
                        }
                        service.CreateForDataSet(dataSet, MdmExternalDataSource.Hes, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });

                        await service.ImportNewItemsAsync(1000, 100, cancellationToken).ConfigureAwait(false);

                        await service.WorkFlowElaboratedManagerAsync(1000, 100, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);


                        var qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_EREA");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREA (expected: 0)");

                        qb.Append($@"select count(*) from M_EREAR");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_EREAR (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select count(*) from M_IREAP");
                        Assert.True(qb.QuerySingle<int>() == 0, $"Unexpected number of rows in M_IREAP (expected: 0)");

                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREAPH");
                        var mIreaphItems = qb.Search<M_IREAPH>();
                        Assert.True(mIreaphItems.Count == 16, $"Unexpected total number of rows in M_IREAPH (expected: 10)");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.New && x.FSTN == MdmReadingStatus.Validated).Count() == 4, "No row in M_IREAPH with FSTO == New and FSTN == Validated");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Validated && x.FSTN == MdmReadingStatus.Imported).Count() == 4, "No row in M_IREAPH with FSTO == Validated and FSTN == Imported");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Imported && x.FSTN == MdmReadingStatus.Exported).Count() == 4, "No row in M_IREAPH with FSTO == Imported and FSTN == Exported");
                        Assert.True(mIreaphItems.Where(x => x.FSTO == MdmReadingStatus.Exported && x.FSTN == MdmReadingStatus.FinalStatus).Count() == 4, "No row in M_IREAPH with FSTO == Exported and FSTN == FinalStatus");


                        qb = uow.CreateQueryBuilder();
                        qb.Append($@"select * from M_IREA");
                        var mireaItems = qb.Search<M_IREA>();
                        Assert.True(mireaItems.Count == 4, $"Unexpected number of rows in M_IREA (expected: 2)");

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message);
            }
        }


        [Theory(DisplayName = "0027 - #5: Arrivo di letture per misuratori presenti ma con seriale e IDTLT contenuti o contenenti quello arrivato")]
        [InlineData("MTSB0001234", null, "1234", null, true)]
        [InlineData("MTSB0001234", "ZZZ", "1234", null, true)]
        [InlineData("MTSB0001234", null, "1234", "ZZZ", true)]
        [InlineData("1234", null, "MTSB0001234e", null, true)]
        [InlineData("00000000001", "MTSB*0001234", null, "1234", true)]
        [InlineData("00000000002", "1234", null, "1234XXXXXX", true)]
        [InlineData("00000000003", null, "abcd1234hilm", null, false)]
        [InlineData("00000000004", "abcdef", "abcd1234hilm", null, false)]
        [InlineData("00000000004", null, "abcd1234hilm", "abcdef", false)]
        [InlineData("00000000004", "abcdef", "abcd1234hilm", "uvxywz", false)]
        public async Task Reading5Async(string warehouseCodmse, string warehouseIdtlt, string readingCodmse, string readingIdtlt, bool expectedImported)
        {
            try
            {
                int nHesReadings = 3;
                int nMobileReadings = 5;
                CancellationToken cancellationToken = CancellationToken.None;

                using (var uowProfiles = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
                using (var uowReadings = DependencyResolverV1.GetReadingsV1UnitOfWork(uowProfiles))
                {
                    await uowReadings.TransactionalAsync(async inTransaction =>
                    {
                        CleanUpDbTables(uowReadings, "SINFO", "MSE", "MMU", "UTE", "M_EREAR", "M_EREA", "M_IREA", "M_IREAR", "M_IREAP", "M_IREAPH", "M_IREA", "M_IREAT", "M_IREATH");

                        var readingService = uowReadings.ReadingV1Service;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowReadings) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowReadings);

                        var ute = UTEDB.Load(new UTEKEY() { IDN = SampleORM.SampleIDN, KUT = SampleORM.SampleKUT }, uowReadings) ?? Create(SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowReadings.Context, sinfo.IDN), uowReadings);
                        var mse = Create(SampleORM.BuildSampleMSE(MdmServiceKind.Electric, uowReadings.Context, codmse: warehouseCodmse, idtlt: warehouseIdtlt), uowReadings);

                        CreateSampleReadings(readingCodmse, readingIdtlt, nHesReadings, readingService, MdmExternalDataSource.Hes);
                        CreateSampleReadings(readingCodmse, readingIdtlt, nMobileReadings, readingService, MdmExternalDataSource.Mobile);

                        await readingService.ImportNewItemsAsync(10, 100, cancellationToken).ConfigureAwait(false);
                        await readingService.VerifyRejectedForImportAsync(10, 100, cancellationToken).ConfigureAwait(false);
                        await readingService.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(10, 100, cancellationToken);
                        await readingService.WorkFlowElaboratedManager_PerformImportReadingElaboratedAsync(10, 100, cancellationToken);

                        var qbMerea = uowReadings.CreateQueryBuilder();
                        qbMerea.Append($@"select * from M_EREA");
                        var mereas = qbMerea.Search<M_EREA>();
                        Assert.Empty(mereas);

                        var qbMirea = uowReadings.CreateQueryBuilder();
                        qbMirea.Append($@"select * from M_IREA");
                        var mireas = qbMirea.Search<M_IREA>();

                        var qbMerear = uowReadings.CreateQueryBuilder();
                        qbMerear.Append($@"select * from M_EREAR");
                        var merears = qbMerear.Search<M_EREAR>();
                        if (expectedImported)
                        {
                            Assert.Equal(nMobileReadings, mireas.Count);
                            Assert.Equal(nMobileReadings, mireas.Where(item => item.IDN == mse.IDN && item.KSE == mse.KSE).Count());

                            Assert.Equal(nHesReadings, merears.Count);
                            Assert.Equal(nHesReadings, merears.Where(item => item.CODMSE == readingCodmse || item.IDTLT == readingIdtlt).Count());
                        }
                        else
                        {
                            Assert.Empty(mireas);

                            Assert.Equal(nMobileReadings + nHesReadings, merears.Count);
                            Assert.Equal(nMobileReadings + nHesReadings, merears.Where(item => item.CODMSE == readingCodmse || item.IDTLT == readingIdtlt).Count());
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

        private static void CreateSampleReadings(string readingCodmse, string readingIdtlt, int nReadings, IReadingV1Service readingService, MdmExternalDataSource source)
        {
            var rawDataList = new List<InternalReadingRawDataV1>();

            for (int dataIdx = 0; dataIdx < nReadings; dataIdx++)
            {
                var rawData = new InternalReadingRawDataV1()
                {
                    DeviceSerialNumber = readingCodmse,
                    RemoteReadingId = readingIdtlt,
                    Origin = MdmReadingOrigin.Spontaneous,
                    PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                    ReadingType = MdmReadingType.Daily,
                    Source = source,
                    Timestamp = DateTime.Today.AddDays(-1 - dataIdx),
                    ValidationStatus = MdmReadingValidity.Ok,
                    Value = dataIdx + 10,
                    ValueRate1 = 2,
                    ValueRate2 = 3,
                    ValueRate3 = 4,
                    ValueRate4 = 5,
                    ValueRate5 = 6,
                    ValueRate6 = 7,
                    OrderIndex = 8,
                    ValidationDetail = $"test",
                    RequestId = Guid.NewGuid()
                };

                rawDataList.Add(rawData);
            }

            readingService.CreateForDataSet(rawDataList, source, new WebApi.Query.TrnUploadDataSettings() { RequestId = null });
        }

        private static MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(IMdmUnitOfWork uow)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
            return result;
        }


    }
}