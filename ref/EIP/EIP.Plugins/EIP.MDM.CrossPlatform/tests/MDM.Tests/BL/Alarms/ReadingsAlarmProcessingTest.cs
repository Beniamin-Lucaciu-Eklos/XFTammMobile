using NPOI.SS.Formula.Functions;
using NPOI.XWPF.UserModel;
using Org.BouncyCastle.Utilities.Zlib;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Alarms;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Alarms
{
    [Collection(NonParallelCollection)]
    public class ReadingsAlarmProcessingTest : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task ReadingAlarmsHistoryCleanupTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        var nReadings = 50;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var ireaaItems = new List<M_IREAA>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var ireaa = new M_IREAA()
                            {
                                DTS = dtNow.AddDays(-readingIdx).AddMinutes(-1),
                                IDN = mseItems[0].IDN,
                                KSE = mseItems[0].KSE,
                                DTCL = dtNow.AddDays(-readingIdx - 1),
                                TYPL = MdmReadingMeasureType.MinFlow_Corrected,
                                TLE = MdmReadingType.Instantaneous,
                                TSRC = MdmReadingOrigin.Spontaneous,
                                DTE = dtNow.AddDays(-readingIdx),
                                FVAL = readingIdx % 2 == 0 ? MdmReadingValidity.Ok : MdmReadingValidity.Invalid,
                                RSRC = MdmExternalDataSource.Hes,
                                VTOT = 10,
                                VR1 = 1,
                                VR2 = 2,
                                VR3 = 3,
                                VR4 = 4,
                                VR5 = 5,
                                VR6 = 6,
                                FSTPV = MdmReadingPrevalidationResult.Ok,
                                UCD = dtNow.AddDays(-1 - readingIdx)
                            };
                            ireaaItems.Add(ireaa);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, cancellationToken);

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);

                        uint thresholdDays = 5;

                        // FORCE CLEANUP BY SETTING THE DTP
                        qb.Append("update M_IREAAH set DTP = DTE");
                        int affectedItems = qb.Execute();
                        Assert.Equal(nReadings, affectedItems);

                        await uowAlarm.AlarmV1Service.ReadingAlarmsCleanupAsync(10, 10, thresholdDays, cancellationToken);

                        qb.Append("select count(1) from M_IREAAH");
                        readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal((int)thresholdDays, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task InvalidTotalizerReadingOkNoAlarmTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH");

                        var dtNow = DateTime.Now;
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateInvalidReadingAlarmSettings(sinfo, true, true, severity, uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var nReadings = 20;
                        var ireaaItems = new List<M_IREAA>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx).AddMinutes(-1);
                            var readType = (readingIdx % 3) switch
                            {
                                0 => MdmReadingMeasureType.Tot_EnActive_Exc,
                                1 => MdmReadingMeasureType.Tot_EnActive_Wit,
                                2 => MdmReadingMeasureType.PeakPower_IndReactive_Wit,
                                _ => MdmReadingMeasureType.Tot_CapReactiveEn_Exc
                            };
                            var validity = readingIdx % 2 == 0 ? MdmReadingValidity.Ok : MdmReadingValidity.Null;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, readingIdx * 10);
                            
                            ireaaItems.Add(ireaa);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, cancellationToken);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        Assert.Empty(almps);

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory()]
        [InlineData(true, true)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        public async Task InvalidTotalizerReadingOkWithAlarmTestAsync(bool okReadingsAboveThreshold, bool readingTypeToProcess)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH");

                        var dtNow = DateTime.Now;
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateInvalidReadingAlarmSettings(sinfo, false, true, severity, uowAlarm);
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        CreateInvalidTotalizerAlarm(mseItems[0], dtNow.AddDays(-25), 12, MdmAlarmType.ActiveEnergyImport, uowAlarm);

                        var nReadings = okReadingsAboveThreshold ? 20 : 2;
                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx);
                            var readType = readingTypeToProcess ? MdmReadingMeasureType.Tot_EnActive_Wit : MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                            var validity = MdmReadingValidity.Ok;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, readingIdx * 10);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity);

                            ireaphItems.Add(ireaph);
                        }

                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();
                        if (readingTypeToProcess && okReadingsAboveThreshold)
                        {
                            Assert.Empty(almps);
                            Assert.Single(alms);
                            Assert.Single(alms.Where(item => item.FST == MdmAlarmStatus.Solved));
                        }
                        else
                        {
                            Assert.Single(almps);
                            Assert.Single(alms);
                            Assert.Single(alms.Where(item => item.FST == MdmAlarmStatus.ToBeSolved));
                        }

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact()]
        public async Task InvalidTotalizerReadingInvalidNoAlarmTestAsync()
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateInvalidReadingAlarmSettings(sinfo, false, true, severity, uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        // invalid below threshold
                        var nReadings = 6;
                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-30);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Invalid;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, readingIdx * 10);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity);

                            ireaphItems.Add(ireaph);
                        }
                        // additional history data
                        for (var readingIdx = nReadings; readingIdx < nReadings + 2; readingIdx++)
                        {
                            var deviceIdx = readingIdx % 2;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-30);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Invalid;

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity);

                            ireaphItems.Add(ireaph);
                        }
                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        Assert.Empty(almps);

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);

                        // invalid that summed with history data are below/above depending on meter
                        var nReadings2 = 10;
                        var ireaaItems2 = new List<M_IREAA>();
                        var ireaphItems2 = new List<M_IREAPH>();
                        DateTime? expectedInvalidAlarm = null;
                        for (var readingIdx = 0; readingIdx < nReadings2; readingIdx++)
                        {
                            var deviceIdx = readingIdx < 8 ? 0 : 1;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-20);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Invalid;
                            if (deviceIdx == 0 && expectedInvalidAlarm == null)
                                expectedInvalidAlarm = refDate;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, readingIdx * 10);

                            ireaaItems2.Add(ireaa); 
                            
                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity);

                            ireaphItems2.Add(ireaph);
                        }
                        qb.BulkInsert(ireaaItems2, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems2, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(100, 1, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        almps = qb.Search<M_ALMP>();
                        var almp = almps.Single();
                        Assert.Equal(10, almp.ALMN);
                        Assert.Equal(expectedInvalidAlarm, almp.DTN);

                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();
                        var alm = alms.Single();
                        Assert.Equal(MdmAlarmStatus.ToBeSolved, alm.FST);

                        // further invalid readings to update the alarm
                        var nReadings3 = 5;
                        var ireaaItems3 = new List<M_IREAA>();
                        var ireaphItems3 = new List<M_IREAPH>();
                        for (var readingIdx = 0; readingIdx < nReadings3; readingIdx++)
                        {
                            var deviceIdx = 0;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-10);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = readingIdx > 0 ? MdmReadingValidity.Invalid : MdmReadingValidity.Ok;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, readingIdx * 100);

                            ireaaItems3.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity);

                            ireaphItems3.Add(ireaph);
                        }
                        qb.BulkInsert(ireaaItems3, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems3, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(100, 1, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        almps = qb.Search<M_ALMP>();
                        var almp2 = almps.Single();
                        Assert.Equal(almp.ALMN + nReadings3 - 1, almp2.ALMN);

                        qb.AppendSelectQuery<M_ALM>();
                        alms = qb.Search<M_ALM>();
                        alm = alms.Single();
                        Assert.Equal(MdmAlarmStatus.ToBeSolved, alm.FST);
                        Assert.Equal(alm.ID, almp2.KALM);

                        qb.AppendSelectQuery<M_ALMO>();
                        var almo = qb.Search<M_ALMO>().Where(item => item.KID == alms.Single().LOKID).Single();
                        var finfo = almo.FINFO.DeserializeJson<InternalInvalidTotalizerAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(almp2.ALMN, finfo.InvalidReadingsCount);

                        qb.Append("select count(1) from M_IREAAH");
                        readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count + ireaaItems2.Count + ireaaItems3.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact()]
        public async Task DaysWithoutConsumptionReadingNonZeroConsumptionNoAlarmTestAsync()
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "UTE", "MMU", "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH", "MTM", "KMTE", "PPR");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateZeroConsumptionAlarmSettings(sinfo, true, true, true, true, severity, uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm, installationDaysAgo: 360);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        qb.Append("update ute set kpp = 'JH'");
                        int affectedRows = qb.Execute();
                        Assert.Equal(2, affectedRows);

                        qb.Append("update mse set ktm = 'JH'");
                        affectedRows = qb.Execute();
                        Assert.Equal(2, affectedRows);

                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "JH");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "H");
                        qb.AddParam("kte", "20");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                        qb.AddParam("kte", "20");
                        qb.AddParam("codmte", "GEMIS");
                        qb.AddParam("ks", "E");
                        qb.AddParam("fase", "X");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("kpp", "JH");
                        qb.AddParam("fcat", "E");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // non zero consumption
                        var nReadings = 6;
                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-30);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var readingType = readingIdx % 2 == 0 ? MdmReadingType.Daily : MdmReadingType.Instantaneous;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, (nReadings - readingIdx) * 10, readingType: readingType);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity, false);

                            ireaphItems.Add(ireaph);
                        }
                        // additional history data
                        for (var readingIdx = nReadings; readingIdx < nReadings + 2; readingIdx++)
                        {
                            var deviceIdx = readingIdx % 2;
                            var refDate = dtNow.AddDays(-readingIdx).AddDays(-30);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Invalid;

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity, false);

                            ireaphItems.Add(ireaph);
                        }
                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(100, 1, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        Assert.Empty(almps);

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact()]
        public async Task DaysWithoutReadingNonZeroWithAlarmTestAsync()
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "UTE", "MMU", "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH", "MTM", "KMTE", "PPR");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateZeroConsumptionAlarmSettings(sinfo, true, false, false, false, severity, uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm, installationDaysAgo: 360);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        CreateDaysWithoutConsumptionAlarm(mseItems[0], dtNow.AddDays(-25), 12, MdmAlarmType.MonoPhaseDevice, uowAlarm);

                        // device to test alarm autosolving
                        CreateDaysWithoutConsumptionAlarm(mseItems[1], dtNow.AddDays(-25), 12, MdmAlarmType.GMEDevice, uowAlarm);

                        // set roles
                        qb.Append("update ute set kpp = 'JH'");
                        int affectedRows = qb.Execute();
                        Assert.Equal(2, affectedRows);

                        qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("kpp", "JH");
                        qb.AddParam("fcat", "E");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // set size classes
                        qb.Append("update mse set ktm = 'J0' where kse=@kse");
                        qb.AddParam("kse", mseItems[0].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("update mse set ktm = 'J1' where kse=@kse");
                        qb.AddParam("kse", mseItems[1].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J0");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "H");
                        qb.AddParam("kte", "00");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // GME
                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm) values (@idn, @ktm, @ks, @dtm, @ttm)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J1");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "C");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                        qb.AddParam("kte", "00");
                        qb.AddParam("codmte", "GEMIS");
                        qb.AddParam("ks", "E");
                        qb.AddParam("fase", "X");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        var nReadings = 6;
                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx);
                            var readType = readingIdx < 4 ? MdmReadingMeasureType.Tot_EnActive_Wit : MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                            var validity = MdmReadingValidity.Ok;
                            var readingType = readingIdx % 2 == 0 ? MdmReadingType.Daily : MdmReadingType.Instantaneous;
                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, (nReadings - readingIdx) * 10, readingType: readingType);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity, vtot: ireaa.VTOT);

                            ireaphItems.Add(ireaph);
                        }

                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();

                        Assert.Single(almps.Where(item => item.KSE == mseItems[0].KSE));

                        Assert.Equal(2, alms.Count);
                        Assert.Single(alms.Where(item => item.KSE == mseItems[0].KSE && item.FST == MdmAlarmStatus.ToBeSolved));
                        Assert.Single(alms.Where(item => item.KSE == mseItems[1].KSE && item.FST == MdmAlarmStatus.Solved));

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Fact()]
        public async Task DaysWithoutReadingZeroWithAlarmTestAsync()
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "UTE", "MMU", "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH", "MTM", "KMTE", "PPR");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateZeroConsumptionAlarmSettings(sinfo, false, true, false, false, severity, uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm, installationDaysAgo: 360);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var startingAlarmCounter = 10;
                        var alarmAgeDays = 20;
                        var nReadings = 6;

                        CreateDaysWithoutConsumptionAlarm(mseItems[0], dtNow.AddDays(-alarmAgeDays), startingAlarmCounter, MdmAlarmType.MonoPhaseDevice, uowAlarm);

                        CreateDaysWithoutConsumptionAlarm(mseItems[1], dtNow.AddDays(-alarmAgeDays), startingAlarmCounter, MdmAlarmType.GMEDevice, uowAlarm);

                        // set roles
                        qb.Append("update ute set kpp = 'JH'");
                        int affectedRows = qb.Execute();
                        Assert.Equal(2, affectedRows);

                        qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("kpp", "JH");
                        qb.AddParam("fcat", "E");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // set size classes
                        qb.Append("update mse set ktm = 'J0' where kse=@kse");
                        qb.AddParam("kse", mseItems[0].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("update mse set ktm = 'J1' where kse=@kse");
                        qb.AddParam("kse", mseItems[1].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // GEMIS
                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J0");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "H");
                        qb.AddParam("kte", "00");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm) values (@idn, @ktm, @ks, @dtm, @ttm)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J1");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "C");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                        qb.AddParam("kte", "00");
                        qb.AddParam("codmte", "GEMIS");
                        qb.AddParam("ks", "E");
                        qb.AddParam("fase", "X");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (int oldReadingIdx = 0; oldReadingIdx < startingAlarmCounter; oldReadingIdx++)
                        {
                            var refDate = dtNow.AddDays(-alarmAgeDays - oldReadingIdx);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var ireaph = BuildReadingImportedData(mseItems[0], refDate, readType, validity, constReading: true);
                            ireaphItems.Add(ireaph);
                            ireaph = BuildReadingImportedData(mseItems[1], refDate, readType, validity, constReading: true);
                            ireaphItems.Add(ireaph);
                        }

                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var readingType = readingIdx % 2 == 0 ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous;

                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, (nReadings - readingIdx) * 10, constReading: true);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity, constReading: true);

                            ireaphItems.Add(ireaph);
                        }

                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();
                        qb.AppendSelectQuery<M_ALMO>();
                        var almos = qb.Search<M_ALMO>();

                        Assert.Single(almps.Where(item => item.KSE == mseItems[0].KSE));

                        Assert.Equal(2, alms.Count);
                        var updatedAlarm = alms.Where(item => item.KSE == mseItems[0].KSE && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                        Assert.Single(alms.Where(item => item.KSE == mseItems[1].KSE && item.FST == MdmAlarmStatus.ToBeSolved));

                        var updatedAlmo = almos.Where(item => item.ID == updatedAlarm.ID).Single();
                        var finfo = updatedAlmo.FINFO.DeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(startingAlarmCounter + alarmAgeDays, finfo.ZeroConsumptionReadingsDaysCount);

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory()]
        [InlineData(3, 0, false)]
        [InlineData(3, 1, false)]
        [InlineData(3, 3, true)]
        public async Task DaysWithoutReadingZeroWithoutAlarmTestAsync(int nReadings, int nOldZeroIncrements, bool expectAlarmCreation)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "UTE", "MMU", "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH", "MTM", "KMTE", "PPR");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateZeroConsumptionAlarmSettings(sinfo, false, true, false, false, severity, uowAlarm);

                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uowAlarm, installationDaysAgo: 360);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        // set roles
                        qb.Append("update ute set kpp = 'JH'");
                        int affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("kpp", "JH");
                        qb.AddParam("fcat", "E");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // set size classes
                        qb.Append("update mse set ktm = 'J0' where kse=@kse");
                        qb.AddParam("kse", mseItems[0].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // GEMIS
                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J0");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "H");
                        qb.AddParam("kte", "00");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                        qb.AddParam("kte", "00");
                        qb.AddParam("codmte", "GEMIS");
                        qb.AddParam("ks", "E");
                        qb.AddParam("fase", "X");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        DateTime? firstZeroIncrement = null;
                        double constantConsume = 100;
                        for (int oldReadingIdx = 0; oldReadingIdx < nOldZeroIncrements + 1; oldReadingIdx++)
                        {
                            var refDate = dtNow.AddDays(-nReadings - oldReadingIdx);
                            if (firstZeroIncrement == null || refDate < firstZeroIncrement)
                                firstZeroIncrement = refDate;
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var ireaph = BuildReadingImportedData(mseItems[0], refDate, readType, validity, vtot: constantConsume);
                            ireaphItems.Add(ireaph);
                        }
                        firstZeroIncrement = firstZeroIncrement.Value.AddDays(1);
                        var previousRefDate = dtNow.AddDays(-nReadings - nOldZeroIncrements - 1);
                        var previousReadType = MdmReadingMeasureType.Tot_EnActive_Wit;
                        var previousValidity = MdmReadingValidity.Ok;
                        var previousIreaph = BuildReadingImportedData(mseItems[0], previousRefDate, previousReadType, previousValidity, vtot: 50);
                        ireaphItems.Add(previousIreaph);

                        DateTime? lastZeroIncrement = null;
                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var refDate = dtNow.AddDays(-readingIdx);
                            if (lastZeroIncrement == null || refDate > lastZeroIncrement)
                                lastZeroIncrement = refDate;
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var readingType = readingIdx % 2 == 0 ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous;

                            var ireaa = BuildReadingData(mseItems[0], refDate, readType, validity, (nReadings - readingIdx) * 10, vtot: constantConsume);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[0], refDate, readType, validity, vtot: constantConsume);

                            ireaphItems.Add(ireaph);
                        }

                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(100, 1, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();
                        qb.AppendSelectQuery<M_ALMO>();
                        var almos = qb.Search<M_ALMO>();

                        if (expectAlarmCreation)
                        {
                            Assert.Single(almps.Where(item => item.KSE == mseItems[0].KSE));

                            Assert.Single(alms);
                            var updatedAlarm = alms.Where(item => item.KSE == mseItems[0].KSE && item.FST == MdmAlarmStatus.ToBeSolved).Single();

                            var updatedAlmo = almos.Where(item => item.ID == updatedAlarm.ID).Single();
                            var finfo = updatedAlmo.FINFO.DeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(uowAlarm.Context);
                            var zeroIncrementPeriod = lastZeroIncrement - firstZeroIncrement;
                            Assert.Equal(zeroIncrementPeriod.Value.TotalDays, finfo.ZeroConsumptionReadingsDaysCount);
                        }
                        else
                        {
                            Assert.Empty(almps);
                            Assert.Empty(alms);
                            Assert.Empty(almos);
                        }

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory()]
        [InlineData("E", null, true)]
        [InlineData("E", "A", true)]
        [InlineData("C", null, false)]
        public async Task DaysWithoutReadingZeroWithAlarmPointCategoriesTestAsync(string fcat1, string fcat2, bool expectProcessing)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "UTE", "MMU", "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IREAA", "M_IREAAH", "MTM", "KMTE", "PPR");
                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

                        DateTime dtNow = DateTime.ParseExact(DateTime.Now.ToString("yyyyMMddHHmm"), "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);
                        var severity = MdmAlarmSeverity.High;
                        var deviceAlarmSettings = CreateZeroConsumptionAlarmSettings(sinfo, false, true, false, false, severity, uowAlarm);

                        int installationDays = 360;
                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm, installationDaysAgo: installationDays);
                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var startingAlarmCounter = 10;
                        var alarmAgeDays = 20;
                        var nReadings = 6;

                        CreateDaysWithoutConsumptionAlarm(mseItems[0], dtNow.AddDays(-alarmAgeDays), startingAlarmCounter, MdmAlarmType.MonoPhaseDevice, uowAlarm);

                        CreateDaysWithoutConsumptionAlarm(mseItems[1], dtNow.AddDays(-alarmAgeDays), startingAlarmCounter, MdmAlarmType.GMEDevice, uowAlarm);

                        // set roles
                        qb.Append("update ute set kpp = '11'");
                        int affectedRows = qb.Execute();
                        Assert.Equal(2, affectedRows);

                        qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("kpp", "11");
                        qb.AddParam("fcat", fcat1);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        if (fcat2 != null)
                        {
                            UTE ute = SampleORM.BuildSampleUTE(MdmServiceKind.Electric, uowAlarm.Context);
                            ute.KUT = null;
                            ute.CODUTE = TrnRandom.Next().ToString("0000000000000000").Substring(0, 16);
                            ute.KPP = "22";
                            ute = UTEDB.Create(ute, uowAlarm);

                            qb.Append("insert into ppr (idn, kpp, fcat) values (@idn, @kpp, @fcat)");
                            qb.AddParam("idn", SampleORM.SampleIDN);
                            qb.AddParam("kpp", "22");
                            qb.AddParam("fcat", fcat2);
                            affectedRows = qb.Execute();
                            Assert.Equal(1, affectedRows);

                            MMU mmu = SampleORM.BuildSampleMMU(uowAlarm.Context);
                            mmu.IDN = ute.IDN;
                            mmu.KMU = null;
                            mmu.KUT = ute.KUT;
                            mmu.KSE = mseItems[0].KSE;
                            mmu.CODMSE = mseItems[0].CODMSE;
                            mmu.DMON = DateTime.Now.AddDays(-installationDays);
                            mmu.DMOF = DateTime.MaxValue;
                            mmu.PRT = mseItems[0].PRT;
                            mmu = MMUDB.Create(mmu, uowAlarm);
                        }

                        // set size classes
                        qb.Append("update mse set ktm = 'J0' where kse=@kse");
                        qb.AddParam("kse", mseItems[0].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("update mse set ktm = 'J1' where kse=@kse");
                        qb.AddParam("kse", mseItems[1].KSE);
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        // GEMIS
                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm, kte) values (@idn, @ktm, @ks, @dtm, @ttm, @kte)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J0");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "H");
                        qb.AddParam("kte", "00");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into mtm (idn, ktm, ks, dtm, ttm) values (@idn, @ktm, @ks, @dtm, @ttm)");
                        qb.AddParam("idn", SampleORM.SampleIDN);
                        qb.AddParam("ktm", "J1");
                        qb.AddParam("ks", "E");
                        qb.AddParam("dtm", "test DTM");
                        qb.AddParam("ttm", "C");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        qb.Append("insert into kmte (kte, codmte, ks, fase) values (@kte, @codmte, @ks, @fase)");
                        qb.AddParam("kte", "00");
                        qb.AddParam("codmte", "GEMIS");
                        qb.AddParam("ks", "E");
                        qb.AddParam("fase", "X");
                        affectedRows = qb.Execute();
                        Assert.Equal(1, affectedRows);

                        var ireaaItems = new List<M_IREAA>();
                        var ireaphItems = new List<M_IREAPH>();
                        for (int oldReadingIdx = 0; oldReadingIdx < startingAlarmCounter; oldReadingIdx++)
                        {
                            var refDate = dtNow.AddDays(-alarmAgeDays - oldReadingIdx);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var ireaph = BuildReadingImportedData(mseItems[0], refDate, readType, validity, constReading: true);
                            ireaphItems.Add(ireaph);
                            ireaph = BuildReadingImportedData(mseItems[1], refDate, readType, validity, constReading: true);
                            ireaphItems.Add(ireaph);
                        }

                        for (var readingIdx = 0; readingIdx < nReadings; readingIdx++)
                        {
                            var deviceIdx = readingIdx % nDevices;
                            var refDate = dtNow.AddDays(-readingIdx);
                            var readType = MdmReadingMeasureType.Tot_EnActive_Wit;
                            var validity = MdmReadingValidity.Ok;
                            var readingType = readingIdx % 2 == 0 ? MdmReadingType.BillingPeriod : MdmReadingType.Instantaneous;

                            var ireaa = BuildReadingData(mseItems[deviceIdx], refDate, readType, validity, (nReadings - readingIdx) * 10, constReading: true);

                            ireaaItems.Add(ireaa);

                            var ireaph = BuildReadingImportedData(mseItems[deviceIdx], refDate, readType, validity, constReading: true);

                            ireaphItems.Add(ireaph);
                        }

                        qb.BulkInsert(ireaaItems, b => b.TargetTable("M_IREAA"));
                        qb.BulkInsert(ireaphItems, b => b.TargetTable("M_IREAPH"));

                        await uowAlarm.ReadingAlarmsProcessAsync(10, 20, CancellationToken.None);

                        qb.AppendSelectQuery<M_ALMP>();
                        var almps = qb.Search<M_ALMP>();
                        qb.AppendSelectQuery<M_ALM>();
                        var alms = qb.Search<M_ALM>();
                        qb.AppendSelectQuery<M_ALMO>();
                        var almos = qb.Search<M_ALMO>();

                        Assert.Single(almps.Where(item => item.KSE == mseItems[0].KSE));

                        Assert.Equal(2, alms.Count);
                        var updatedAlarm = alms.Where(item => item.KSE == mseItems[0].KSE && item.FST == MdmAlarmStatus.ToBeSolved).Single();
                        Assert.Single(alms.Where(item => item.KSE == mseItems[1].KSE && item.FST == MdmAlarmStatus.ToBeSolved));

                        var updatedAlmo = almos.Where(item => item.ID == updatedAlarm.ID).Single();
                        var finfo = updatedAlmo.FINFO.DeserializeJson<InternalDaysWithoutConsumptionAlarmFurtherInfoV1>(uowAlarm.Context);

                        if (expectProcessing)
                        {
                            Assert.Equal(startingAlarmCounter + alarmAgeDays, finfo.ZeroConsumptionReadingsDaysCount);
                        }
                        else
                        {
                            Assert.Equal(startingAlarmCounter, finfo.ZeroConsumptionReadingsDaysCount);
                        }

                        qb.Append("select count(1) from M_IREAAH");
                        int readingAlmHistoryCount = qb.ExecuteScalar<int>();
                        Assert.Equal(ireaaItems.Count, readingAlmHistoryCount);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private void CreateInvalidTotalizerAlarm(MSE mse, DateTime refDate, int almn, MdmAlarmType alarmType, AlarmV1UnitOfWork uowAlarm)
        {
            ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

            var malm = M_ALMDB.Create(new M_ALM()
            {
                KSE = mse.KSE,
                VAL = MdmAlarmValue.InvalidTotalizers,
                TYP = alarmType,
                IDN = mse.IDN,
                SRC = MdmAlarmSource.Device,
                CAT = MdmAlarmCategory.Consumption,
                SEV = MdmAlarmSeverity.Medium,
                DTS = refDate,
                UCD = refDate,
                UPD = null,
                OCCN = 1
            }, uowAlarm);

            var mAlms = M_ALMSDB.Create(new M_ALMS()
            {
                ID = malm.ID,
                DTS = refDate,
                FST = MdmAlarmStatus.ToBeSolved
            }, uowAlarm);

            var mAlmo = M_ALMODB.Create(new M_ALMO()
            {
                ID = malm.ID,
                DTD = refDate,
                DTO = refDate,
            }, uowAlarm);

            qb.Append("update M_ALM set LOKID = @LOKID, LSKID = @LSKID ");
            qb.AddParam("LOKID", mAlmo.KID);
            qb.AddParam("LSKID", mAlms.KID);
            var affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);

            var almp = new M_ALMP()
            {
                IDN = mse.IDN,
                KSE = mse.KSE,
                KALM = malm.ID,
                VAL = MdmAlarmValue.InvalidTotalizers,
                SRC = MdmAlarmSource.Device,
                CAT = MdmAlarmCategory.Communications,
                TYP = alarmType,
                SEV = MdmAlarmSeverity.Medium,
                DTS = refDate,
                UCD = refDate,
                UPD = refDate,
                ALMN = almn,
                DTN = refDate,
            };
            M_ALMPDB.Create(almp, uowAlarm);
        }

        private DeviceAlarmSettingsHelperV1 CreateInvalidReadingAlarmSettings(SINFO sinfo, bool energyExportEnabled, bool energyImportEnabled, MdmAlarmSeverity severity, AlarmV1UnitOfWork uow)
        {
            MeasurementAlarmElectricSettingsV1 alarmSettingsToSave = new()
            {
                Consumption = new ConsumptionAlarmElectricSettingsV1()
                {
                    InvalidTotalizer = new InvalidConsumptionAlarmElectricSettingsV1()
                    {
                        ActiveEnergyExport = new InvalidSampleAlarmSettingsV1()
                        {
                            IsEnabled = energyExportEnabled,
                            CounterThreshold = 5,
                            Severity = severity,
                            ValidSamplesCounterThresholdForAutoResolution = 2
                        },
                        ActiveEnergyImport = new InvalidSampleAlarmSettingsV1()
                        {
                            IsEnabled = energyImportEnabled,
                            CounterThreshold = 10,
                            Severity = severity,
                            ValidSamplesCounterThresholdForAutoResolution = 5
                        }
                    }
                }
            };
            uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfo.GetId(uow.Encryptor), alarmSettingsToSave);
            var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

            return deviceAlarmSettings;
        }

        private void CreateDaysWithoutConsumptionAlarm(MSE mse, DateTime refDate, int almn, MdmAlarmType alarmType, AlarmV1UnitOfWork uowAlarm)
        {
            ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();

            var malm = M_ALMDB.Create(new M_ALM()
            {
                KSE = mse.KSE,
                VAL = MdmAlarmValue.DaysWithoutConsumption,
                TYP = alarmType,
                IDN = mse.IDN,
                SRC = MdmAlarmSource.Device,
                CAT = MdmAlarmCategory.Consumption,
                SEV = MdmAlarmSeverity.Medium,
                DTS = refDate,
                UCD = refDate,
                UPD = null,
                OCCN = 1
            }, uowAlarm);

            var mAlms = M_ALMSDB.Create(new M_ALMS()
            {
                ID = malm.ID,
                DTS = refDate,
                FST = MdmAlarmStatus.ToBeSolved
            }, uowAlarm);

            var mAlmo = M_ALMODB.Create(new M_ALMO()
            {
                ID = malm.ID,
                DTD = refDate,
                DTO = refDate,
                FINFO = (new InternalDaysWithoutConsumptionAlarmFurtherInfoV1() { ZeroConsumptionReadingsDaysCount = almn }).SerializeAsJson(uowAlarm.Context)
            }, uowAlarm);

            qb.Append("update M_ALM set LOKID = @LOKID, LSKID = @LSKID where KSE = @KSE");
            qb.AddParam("LOKID", mAlmo.KID);
            qb.AddParam("LSKID", mAlms.KID);
            qb.AddParam("KSE", mse.KSE);
            var affectedRows = qb.Execute();
            Assert.Equal(1, affectedRows);

            var almp = new M_ALMP()
            {
                IDN = mse.IDN,
                KSE = mse.KSE,
                KALM = malm.ID,
                VAL = MdmAlarmValue.DaysWithoutConsumption,
                SRC = MdmAlarmSource.Device,
                CAT = MdmAlarmCategory.Communications,
                TYP = alarmType,
                SEV = MdmAlarmSeverity.Medium,
                DTS = refDate,
                UCD = refDate,
                UPD = refDate,
                ALMN = almn,
                DTN = refDate,
            };
            M_ALMPDB.Create(almp, uowAlarm);
        }

        private DeviceAlarmSettingsHelperV1 CreateZeroConsumptionAlarmSettings(SINFO sinfo, bool gmeEnabled, bool monoEnabled, bool threeEnabled, bool semiEnabled, MdmAlarmSeverity severity, AlarmV1UnitOfWork uow)
        {
            MeasurementAlarmElectricSettingsV1 alarmSettingsToSave = new()
            {
                Consumption = new ConsumptionAlarmElectricSettingsV1()
                {
                    DaysWithoutConsumption = new DaysWithoutConsumptionAlarmElectricSettingsV1() {
                        GmeDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                        {
                            IsEnabled = gmeEnabled,
                            Severity = severity,
                            DaysThreshold = 5
                        },
                        MonoPhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                        {
                            IsEnabled = monoEnabled,
                            Severity = severity,
                            DaysThreshold = 5
                        },
                        ThreePhaseDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                        {
                            IsEnabled = threeEnabled,
                            Severity = severity,
                            DaysThreshold = 5
                        },
                        SemiDirectDevice = new DaysWithoutConsumptionAlarmSettingsV1()
                        {
                            IsEnabled = semiEnabled,
                            Severity = severity,
                            DaysThreshold = 5
                        }
                    }
                }
            };
            uow.AlarmSettingsV1Service.UpdateMeasurementAlarmElectricSettingsForApi(sinfo.GetId(uow.Encryptor), alarmSettingsToSave);
            var deviceAlarmSettings = uow.GetDeviceAlarmSettings(false);

            return deviceAlarmSettings;
        }

        private M_IREAA BuildReadingData(MSE mse, DateTime refDate, MdmReadingMeasureType readType, MdmReadingValidity validity, int valueOffset, bool constReading = false, MdmReadingType readingType = MdmReadingType.Daily, double? vtot = null)
        {
            var ireaa = new M_IREAA()
            {
                DTS = refDate.AddMonths(-1),
                IDN = mse.IDN,
                KSE = mse.KSE,
                DTCL = refDate,
                TYPL = readType,
                TLE = readingType,
                TSRC = MdmReadingOrigin.Spontaneous,
                DTE = refDate.AddSeconds(-30),
                FVAL = validity,
                RSRC = MdmExternalDataSource.Hes,
                VTOT = constReading ? 80 : (vtot != null ? vtot.Value : valueOffset + 21),
                VR1 = constReading ? 80 : valueOffset + 1,
                VR2 = constReading ? 80 : valueOffset + 2,
                VR3 = constReading ? 80 : valueOffset + 3,
                VR4 = constReading ? 80 : valueOffset + 4,
                VR5 = constReading ? 80 : valueOffset + 5,
                VR6 = constReading ? 80 : valueOffset + 6,
                FSTPV = MdmReadingPrevalidationResult.Ok,
                UCD = refDate.AddSeconds(-30),
            };

            return ireaa;
        }

        private M_IREAPH BuildReadingImportedData(MSE mse, DateTime refDate, MdmReadingMeasureType readType, MdmReadingValidity validity, bool constReading = false, double? vtot = null)
        {
            var ireaa = new M_IREAPH()
            {
                IDN = mse.IDN,
                KSE = mse.KSE,
                DTP = refDate,
                FSTO = MdmReadingStatus.Validated,
                FSTN = MdmReadingStatus.Imported,
                DTCL = refDate,
                TYPL = readType,
                TLE = MdmReadingType.Daily,
                FVAL = validity,
                VTOT = constReading ? 80 : (vtot.HasValue ? vtot.Value : 123)
            };

            return ireaa;
        }
    }
}
