using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Alarms
{
    [Collection(NonParallelCollection)]
    public class DevDataAlarmProcessingTest : MdmNonParallelTester
    {

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceDataAlarmsHistoryCleanupTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP", "M_IDEDA", "M_IDEDAH");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        var nDeviceData = 50;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var idedaItems = new List<M_IDEDA>();
                        for (var devDataIdx = 0; devDataIdx < nDeviceData; devDataIdx++)
                        {
                            var ideda = new M_IDEDA();
                            ideda.DTS = dtNow.AddDays(-devDataIdx).AddMinutes(-1);
                            ideda.IDN = mseItems[0].IDN;
                            ideda.KSE = mseItems[0].KSE;
                            ideda.CODE = MdmDeviceDataCode.ClockMisalignment;
                            ideda.DTA = ideda.DTS;
                            ideda.DTE = ideda.DTS;
                            ideda.TSTORE = MdmDeviceDataStorageKind.Changes;
                            ideda.DTC = ideda.DTA.AddMilliseconds(-1000);
                            ideda.RSRC = MdmExternalDataSource.Hes;
                            ideda.TSRC = MdmDataSourceKind.Read;
                            ideda.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                            ideda.VAL = "-2";
                            ideda.UOM = "SEC";
                            ideda.UCD = dtNow.AddDays(-1 - devDataIdx);
                            idedaItems.Add(ideda);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(idedaItems, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 20, cancellationToken);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        var devDataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(idedaItems.Count, devDataHistory.Count);

                        uint thresholdDays = 5;

                        // FORCE CLEANUP BY SETTING THE DTP
                        qb.Append("update M_IDEDAH set DTP = DTE");
                        int affectedItems = qb.Execute();
                        Assert.Equal(nDeviceData, affectedItems);

                        await uowAlarm.AlarmV1Service.DeviceDataAlarmsCleanupAsync(10, 10, thresholdDays, cancellationToken);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        devDataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal((int)thresholdDays, devDataHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        public static IEnumerable<object[]> GetClockAlarmTestData1()
        {
            yield return new object[] { CancellationToken.None, true };
            yield return new object[] { CancellationToken.None, false };
        }

        [Theory(), MemberData(nameof(GetClockAlarmTestData1))]
        public async Task DeviceDataClockAlarmsGenerationTestAsync(CancellationToken cancellationToken, bool generateAlarm)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IDEDA", "M_IDEDAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 3;
                        var nDeviceData = 5;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        uint alarmThreshold = 2;
                        var severity = MdmAlarmSeverity.Medium;
                        DeviceAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Clock = new ClockAlarmElectricSettingsV1()
                            {
                                Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    SecThreshold = alarmThreshold
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        M_IDEDA ideda;
                        var idedaItems = new List<M_IDEDA>();
                        for (var devDataIdx = 0; devDataIdx < nDeviceData; devDataIdx++)
                        {
                            ideda = new M_IDEDA();
                            ideda.DTS = dtNow.AddDays(-devDataIdx).AddMinutes(-1);
                            ideda.IDN = mseItems[0].IDN;
                            ideda.KSE = mseItems[0].KSE;
                            ideda.CODE = MdmDeviceDataCode.ClockMisalignment;
                            ideda.DTA = ideda.DTS;
                            ideda.DTE = ideda.DTS;
                            ideda.TSTORE = MdmDeviceDataStorageKind.Changes;
                            ideda.DTC = ideda.DTA.AddMilliseconds(-1000);
                            ideda.RSRC = MdmExternalDataSource.Hes;
                            ideda.TSRC = MdmDataSourceKind.Read;
                            ideda.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                            ideda.VAL = generateAlarm ? $"{nDeviceData - devDataIdx}" : "0";
                            ideda.UOM = "SEC";
                            ideda.UCD = dtNow.AddDays(-1 - devDataIdx);
                            idedaItems.Add(ideda);

                            ideda = new M_IDEDA();
                            ideda.DTS = dtNow.AddDays(-devDataIdx).AddMinutes(-1);
                            ideda.IDN = mseItems[1].IDN;
                            ideda.KSE = mseItems[1].KSE;
                            ideda.CODE = generateAlarm ? MdmDeviceDataCode.ClockMisalignment : MdmDeviceDataCode.BatteryStatus;
                            ideda.DTA = ideda.DTS;
                            ideda.DTE = ideda.DTS;
                            ideda.TSTORE = MdmDeviceDataStorageKind.Changes;
                            ideda.DTC = ideda.DTA.AddMilliseconds(-1000);
                            ideda.RSRC = MdmExternalDataSource.Hes;
                            ideda.TSRC = MdmDataSourceKind.Read;
                            ideda.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                            ideda.VAL = generateAlarm ? $"{-nDeviceData + devDataIdx}" : "0";
                            ideda.UOM = "SEC";
                            ideda.UCD = dtNow.AddDays(-1 - devDataIdx);
                            idedaItems.Add(ideda);

                            ideda = new M_IDEDA();
                            ideda.DTS = dtNow.AddDays(-devDataIdx).AddMinutes(-1);
                            ideda.IDN = mseItems[2].IDN;
                            ideda.KSE = mseItems[2].KSE;
                            ideda.CODE = generateAlarm ? MdmDeviceDataCode.ClockMisalignment : MdmDeviceDataCode.BatteryStatus;
                            ideda.DTA = ideda.DTS;
                            ideda.DTE = ideda.DTS;
                            ideda.TSTORE = MdmDeviceDataStorageKind.Changes;
                            ideda.DTC = ideda.DTA.AddMilliseconds(-1000);
                            ideda.RSRC = MdmExternalDataSource.Hes;
                            ideda.TSRC = MdmDataSourceKind.Read;
                            ideda.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                            ideda.VAL = $"{(devDataIdx % alarmThreshold) - (alarmThreshold / 2)}";
                            ideda.UOM = "SEC";
                            ideda.UCD = dtNow.AddDays(-1 - devDataIdx);
                            idedaItems.Add(ideda);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(idedaItems, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        if (generateAlarm)
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var alarms = qb.Search<M_ALM>();
                            Assert.Equal(2, alarms.Count);
                            var alarm1 = alarms.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                            var alarm2 = alarms.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);

                            var maxDate = idedaItems.Where(ideda => ideda.KSE == mseItems[0].KSE).Max(item => item.DTA);
                            var lastIdeda = idedaItems.Where(ideda => ideda.KSE == mseItems[0].KSE && ideda.DTA == maxDate).Single();
                            CheckNewClockAlarm(alarm1, lastIdeda, severity);
                            maxDate = idedaItems.Where(ideda => ideda.KSE == mseItems[1].KSE).Max(item => item.DTA);
                            lastIdeda = idedaItems.Where(ideda => ideda.KSE == mseItems[1].KSE && ideda.DTA == maxDate).Single();
                            CheckNewClockAlarm(alarm2, lastIdeda, severity);

                            qb.AppendSelectQuery<M_ALMP>();
                            var alarmsProc = qb.Search<M_ALMP>();
                            Assert.Equal(2, alarmsProc.Count);
                            var alarmProc1 = alarmsProc.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                            var alarmProc2 = alarmsProc.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);

                            CheckNewProcessingAlarm(alarm1, alarmProc1);
                            CheckNewProcessingAlarm(alarm2, alarmProc2);

                            qb.AppendSelectQuery<M_ALMO>();
                            var alarmsOccorrence = qb.Search<M_ALMO>();
                            Assert.Equal(2, alarmsOccorrence.Count);
                            var alarmOccorrences1 = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();
                            var alarmOccorrences2 = alarmsOccorrence.Where(item => item.ID == alarm2.ID).Single();

                            Assert.Equal(alarm1.ID, alarmOccorrences1.ID);
                            Assert.Equal(alarm1.DTS, alarmOccorrences1.DTO);
                            Assert.True(alarmOccorrences1.DTD >= alarmOccorrences1.DTD);
                            var finfo = alarmOccorrences1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                            Assert.Equal(nDeviceData, finfo.LastClockMisalignmentSec);

                            Assert.Equal(alarm2.ID, alarmOccorrences2.ID);
                            Assert.Equal(alarm2.DTS, alarmOccorrences2.DTO);
                            Assert.True(alarmOccorrences2.DTD >= alarmOccorrences2.DTD);
                            finfo = alarmOccorrences2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                            Assert.Equal(-nDeviceData, finfo.LastClockMisalignmentSec);

                            qb.AppendSelectQuery<M_ALMS>();
                            var alarmsStatus = qb.Search<M_ALMS>();
                            Assert.Equal(2, alarmsStatus.Count);
                            var alarmStatus1 = alarmsStatus.Where(item => item.ID == alarm1.ID).Single();
                            var alarmStatus2 = alarmsStatus.Where(item => item.ID == alarm2.ID).Single();

                            Assert.Equal(alarm1.ID, alarmStatus1.ID);
                            Assert.Equal(alarm1.DTS, alarmStatus1.DTS);
                            Assert.Equal(MdmAlarmStatus.ToBeSolved, alarmStatus1.FST);
                            Assert.True(alarmStatus1.NTE.IsNullOrEmpty());

                            Assert.Equal(alarm2.ID, alarmStatus2.ID);
                            Assert.Equal(alarm2.DTS, alarmStatus2.DTS);
                            Assert.Equal(MdmAlarmStatus.ToBeSolved, alarmStatus2.FST);
                            Assert.True(alarmStatus2.NTE.IsNullOrEmpty());
                        }
                        else
                        {
                            qb.AppendSelectQuery<M_ALM>();
                            var alarms = qb.Search<M_ALM>();
                            Assert.Empty(alarms);

                            qb.AppendSelectQuery<M_ALMP>();
                            var alarmsProc = qb.Search<M_ALMP>();
                            Assert.Empty(alarmsProc);

                            qb.AppendSelectQuery<M_ALMO>();
                            var alarmsOccorrence = qb.Search<M_ALMO>();
                            Assert.Empty(alarmsOccorrence);

                            qb.AppendSelectQuery<M_ALMS>();
                            var alarmsStatus = qb.Search<M_ALMS>();
                            Assert.Empty(alarmsStatus);
                        }

                        qb.AppendSelectQuery<M_IDEDA>();
                        var dataToProcess = qb.Search<M_IDEDA>();
                        Assert.Empty(dataToProcess);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        var dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(idedaItems.Count, dataHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        public static IEnumerable<object[]> GetClockAlarmTestData2()
        {
            yield return new object[] { CancellationToken.None, true };
            yield return new object[] { CancellationToken.None, false };
        }

        [Theory(), MemberData(nameof(GetClockAlarmTestData2))]
        public async Task DeviceDataClockAlarmsWithExistingAlarmTestAsync(CancellationToken cancellationToken, bool isSecondDeviceDataNewer)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IDEDA", "M_IDEDAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        uint alarmThreshold = 5;
                        var severity = MdmAlarmSeverity.High;
                        DeviceAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Clock = new ClockAlarmElectricSettingsV1()
                            {
                                Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    SecThreshold = alarmThreshold
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        var ideda1 = new M_IDEDA();
                        ideda1.DTS = dtNow.AddDays(-5);
                        ideda1.IDN = mseItems[0].IDN;
                        ideda1.KSE = mseItems[0].KSE;
                        ideda1.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda1.DTA = ideda1.DTS;
                        ideda1.DTE = ideda1.DTS;
                        ideda1.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda1.DTC = ideda1.DTA.AddMilliseconds(-1000);
                        ideda1.RSRC = MdmExternalDataSource.Hes;
                        ideda1.TSRC = MdmDataSourceKind.Read;
                        ideda1.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda1.VAL = $"{alarmThreshold + 1}";
                        ideda1.UOM = "SEC";
                        ideda1.UCD = dtNow.AddDays(-3);

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(new List<M_IDEDA>() { ideda1 }, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        var alarms = qb.Search<M_ALM>();
                        Assert.Single(alarms);
                        var alarm1 = alarms.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        CheckNewClockAlarm(alarm1, ideda1, severity);

                        qb.AppendSelectQuery<M_ALMP>();
                        var alarmsProc = qb.Search<M_ALMP>();
                        Assert.Single(alarmsProc);
                        var alarmProc1 = alarmsProc.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        CheckNewProcessingAlarm(alarm1, alarmProc1);

                        qb.AppendSelectQuery<M_ALMO>();
                        var alarmsOccorrence = qb.Search<M_ALMO>();
                        Assert.Single(alarmsOccorrence);
                        var alarmOccorrence = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();

                        Assert.Equal(alarm1.ID, alarmOccorrence.ID);
                        Assert.Equal(alarm1.DTS, alarmOccorrence.DTO);
                        Assert.True(alarmOccorrence.DTD >= alarmOccorrence.DTD);
                        var finfo = alarmOccorrence.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal((int)alarmThreshold + 1, finfo.LastClockMisalignmentSec);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        var dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Single(dataHistory);

                        var ideda2 = new M_IDEDA();
                        ideda2.DTS = isSecondDeviceDataNewer ? ideda1.DTS.AddHours(1) : ideda1.DTS.AddHours(-1);
                        ideda2.IDN = mseItems[0].IDN;
                        ideda2.KSE = mseItems[0].KSE;
                        ideda2.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda2.DTA = ideda2.DTS;
                        ideda2.DTE = ideda2.DTS;
                        ideda2.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda2.DTC = ideda2.DTA.AddMilliseconds(-1000);
                        ideda2.RSRC = MdmExternalDataSource.Hes;
                        ideda2.TSRC = MdmDataSourceKind.Read;
                        ideda2.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda2.VAL = $"{alarmThreshold + 100}";
                        ideda2.UOM = "SEC";
                        ideda2.UCD = dtNow.AddDays(-3);

                        qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(new List<M_IDEDA>() { ideda2 }, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        alarms = qb.Search<M_ALM>();
                        var updatedAlarm = alarms.Where(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE).Single();

                        qb.AppendSelectQuery<M_ALMP>();
                        alarmsProc = qb.Search<M_ALMP>();
                        alarmProc1 = alarmsProc.Where(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE).Single();

                        qb.AppendSelectQuery<M_ALMO>();
                        alarmsOccorrence = qb.Search<M_ALMO>();
                        alarmOccorrence = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();

                        Assert.Equal(alarm1.ID, alarmOccorrence.ID);
                        Assert.Equal(updatedAlarm.ID, alarmOccorrence.ID);
                        Assert.True(alarmOccorrence.DTD >= alarmOccorrence.DTO);
                        finfo = alarmOccorrence.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        if (isSecondDeviceDataNewer)
                        {
                            Assert.Equal(ideda2.DTA.ToString("yyyyMMddHHmmss"), alarmOccorrence.DTO.ToString("yyyyMMddHHmmss"));
                            Assert.Equal(ideda2.VAL, $"{finfo.LastClockMisalignmentSec}");
                        }
                        else
                        {
                            Assert.Equal(ideda1.DTA.ToString("yyyyMMddHHmmss"), alarmOccorrence.DTO.ToString("yyyyMMddHHmmss"));
                            Assert.Equal(ideda1.VAL, $"{finfo.LastClockMisalignmentSec}");
                        }

                        qb.AppendSelectQuery<M_IDEDA>();
                        var dataToProcess = qb.Search<M_IDEDA>();
                        Assert.Empty(dataToProcess);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(2, dataHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceDataClockAlarmsWithExistingResolvedAlarmTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IDEDA", "M_IDEDAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        uint alarmThreshold = 5;
                        var severity = MdmAlarmSeverity.High;
                        DeviceAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Clock = new ClockAlarmElectricSettingsV1()
                            {
                                Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    SecThreshold = alarmThreshold
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        var ideda1 = new M_IDEDA();
                        ideda1.DTS = dtNow.AddDays(-5);
                        ideda1.IDN = mseItems[0].IDN;
                        ideda1.KSE = mseItems[0].KSE;
                        ideda1.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda1.DTA = ideda1.DTS;
                        ideda1.DTE = ideda1.DTS;
                        ideda1.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda1.DTC = ideda1.DTA.AddMilliseconds(-1000);
                        ideda1.RSRC = MdmExternalDataSource.Hes;
                        ideda1.TSRC = MdmDataSourceKind.Read;
                        ideda1.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda1.VAL = $"{alarmThreshold + 1}";
                        ideda1.UOM = "SEC";
                        ideda1.UCD = dtNow.AddDays(-3);

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(new List<M_IDEDA>() { ideda1 }, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        var alarms = qb.Search<M_ALM>();
                        Assert.Single(alarms);
                        var alarm1 = alarms.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        CheckNewClockAlarm(alarm1, ideda1, severity);

                        qb.AppendSelectQuery<M_ALMP>();
                        var alarmsProc = qb.Search<M_ALMP>();
                        Assert.Single(alarmsProc);
                        var alarmProc1 = alarmsProc.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        CheckNewProcessingAlarm(alarm1, alarmProc1);

                        qb.AppendSelectQuery<M_ALMO>();
                        var alarmsOccorrence = qb.Search<M_ALMO>();
                        Assert.Single(alarmsOccorrence);
                        var alarmOccorrence = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();

                        Assert.Equal(alarm1.ID, alarmOccorrence.ID);
                        Assert.Equal(alarm1.DTS, alarmOccorrence.DTO);
                        Assert.True(alarmOccorrence.DTD >= alarmOccorrence.DTD);
                        var finfo = alarmOccorrence.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal((int)alarmThreshold + 1, finfo.LastClockMisalignmentSec);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        var dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Single(dataHistory);

                        // Resolve manually the alarm
                        var mAlms = M_ALMSDB.Create(new M_ALMS() { ID = alarm1.ID, DTS = dtNow, FST = MdmAlarmStatus.Solved, NTE = "solved by UT" }, uowAlarm);
                        var affectedAlmRows = M_ALMDB.UpdateStatusInfo(alarm1, mAlms.FST, mAlms.KID, "operator", dtNow, uowAlarm, dtNow);
                        M_ALMPDB.ResetProcessingAlarmOnManualResolution(alarm1, dtNow, uowAlarm);

                        var ideda2 = new M_IDEDA();
                        ideda2.DTS = ideda1.DTS.AddHours(1);
                        ideda2.IDN = mseItems[0].IDN;
                        ideda2.KSE = mseItems[0].KSE;
                        ideda2.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda2.DTA = ideda2.DTS;
                        ideda2.DTE = ideda2.DTS;
                        ideda2.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda2.DTC = ideda2.DTA.AddMilliseconds(-1000);
                        ideda2.RSRC = MdmExternalDataSource.Hes;
                        ideda2.TSRC = MdmDataSourceKind.Read;
                        ideda2.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda2.VAL = $"{alarmThreshold + 100}";
                        ideda2.UOM = "SEC";
                        ideda2.UCD = dtNow.AddDays(-3);

                        qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(new List<M_IDEDA>() { ideda2 }, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        alarms = qb.Search<M_ALM>();
                        Assert.Equal(2, alarms.Count());
                        var deviceAlarms = alarms.Where(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        Assert.Equal(2, deviceAlarms.Count());
                        var solvedAlarm = deviceAlarms.Where(item => item.DTE.HasValue).Single();
                        var alarm2 = deviceAlarms.Where(item => !item.DTE.HasValue).Single();

                        qb.AppendSelectQuery<M_ALMP>();
                        alarmsProc = qb.Search<M_ALMP>();
                        alarmProc1 = alarmsProc.Where(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE && item.KALM == alarm2.ID).Single();

                        qb.AppendSelectQuery<M_ALMO>();
                        alarmsOccorrence = qb.Search<M_ALMO>();
                        var solvedAlarmOccorrence = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();
                        alarmOccorrence = alarmsOccorrence.Where(item => item.ID == alarm2.ID).Single();

                        Assert.Equal(alarm2.ID, alarmOccorrence.ID);
                        Assert.True(alarmOccorrence.DTD >= alarmOccorrence.DTO);
                        finfo = alarmOccorrence.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);

                        Assert.Equal(ideda2.DTA.ToString("yyyyMMddHHmmss"), alarmOccorrence.DTO.ToString("yyyyMMddHHmmss"));
                        Assert.Equal(ideda2.VAL, $"{finfo.LastClockMisalignmentSec}");

                        qb.AppendSelectQuery<M_IDEDA>();
                        var dataToProcess = qb.Search<M_IDEDA>();
                        Assert.Empty(dataToProcess);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(2, dataHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task DeviceDataClockAlarmsAutoresolutionTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IDEDA", "M_IDEDAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 2;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        uint alarmThreshold = 5;
                        var severity = MdmAlarmSeverity.High;
                        DeviceAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Clock = new ClockAlarmElectricSettingsV1()
                            {
                                Misalignment = new ClockMisalignmentAlarmSettingsV1()
                                {
                                    IsEnabled = true,
                                    Severity = severity,
                                    SecThreshold = alarmThreshold
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        var ideda1 = new M_IDEDA();
                        ideda1.DTS = dtNow.AddDays(-5);
                        ideda1.IDN = mseItems[0].IDN;
                        ideda1.KSE = mseItems[0].KSE;
                        ideda1.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda1.DTA = ideda1.DTS;
                        ideda1.DTE = ideda1.DTS;
                        ideda1.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda1.DTC = ideda1.DTA.AddMilliseconds(-1000);
                        ideda1.RSRC = MdmExternalDataSource.Hes;
                        ideda1.TSRC = MdmDataSourceKind.Read;
                        ideda1.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda1.VAL = $"{alarmThreshold + 1}";
                        ideda1.UOM = "SEC";
                        ideda1.UCD = dtNow.AddDays(-3);

                        var ideda2 = new M_IDEDA();
                        ideda2.DTS = dtNow.AddDays(-5);
                        ideda2.IDN = mseItems[1].IDN;
                        ideda2.KSE = mseItems[1].KSE;
                        ideda2.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda2.DTA = ideda2.DTS;
                        ideda2.DTE = ideda2.DTS;
                        ideda2.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda2.DTC = ideda2.DTA.AddMilliseconds(-1000);
                        ideda2.RSRC = MdmExternalDataSource.Hes;
                        ideda2.TSRC = MdmDataSourceKind.Read;
                        ideda2.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda2.VAL = $"{(int)alarmThreshold - 10}";
                        ideda2.UOM = "SEC";
                        ideda2.UCD = dtNow.AddDays(-3);

                        var idedas = new List<M_IDEDA>() { ideda1, ideda2 };

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(idedas, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        var alarms = qb.Search<M_ALM>();
                        Assert.Equal(2, alarms.Count);
                        var alarm1 = alarms.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        var alarm2 = alarms.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);
                        CheckNewClockAlarm(alarm1, ideda1, severity);
                        CheckNewClockAlarm(alarm2, ideda2, severity);

                        qb.AppendSelectQuery<M_ALMP>();
                        var alarmsProc = qb.Search<M_ALMP>();
                        Assert.Equal(2, alarmsProc.Count);
                        var alarmProc1 = alarmsProc.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        var alarmProc2 = alarmsProc.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);
                        CheckNewProcessingAlarm(alarm1, alarmProc1);
                        CheckNewProcessingAlarm(alarm2, alarmProc2);

                        qb.AppendSelectQuery<M_ALMO>();
                        var alarmsOccorrence = qb.Search<M_ALMO>();
                        Assert.Equal(2, alarmsOccorrence.Count);
                        var alarmOccorrence1 = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();
                        var alarmOccorrence2 = alarmsOccorrence.Where(item => item.ID == alarm2.ID).Single();

                        Assert.Equal(alarm1.ID, alarmOccorrence1.ID);
                        Assert.Equal(alarm1.DTS, alarmOccorrence1.DTO);
                        Assert.True(alarmOccorrence1.DTD >= alarmOccorrence1.DTD);
                        var finfo = alarmOccorrence1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(ideda1.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);

                        Assert.Equal(alarm2.ID, alarmOccorrence2.ID);
                        Assert.Equal(alarm2.DTS, alarmOccorrence2.DTO);
                        Assert.True(alarmOccorrence2.DTD >= alarmOccorrence2.DTD);
                        finfo = alarmOccorrence2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(ideda2.VAL.TryParseAsInt(), finfo.LastClockMisalignmentSec);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        var dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(2, dataHistory.Count);

                        var ideda1b = new M_IDEDA();
                        ideda1b.DTS = ideda1.DTS.AddHours(1);
                        ideda1b.IDN = mseItems[0].IDN;
                        ideda1b.KSE = mseItems[0].KSE;
                        ideda1b.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda1b.DTA = ideda1b.DTS;
                        ideda1b.DTE = ideda1b.DTS;
                        ideda1b.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda1b.DTC = ideda1b.DTA.AddMilliseconds(-1000);
                        ideda1b.RSRC = MdmExternalDataSource.Hes;
                        ideda1b.TSRC = MdmDataSourceKind.Read;
                        ideda1b.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda1b.VAL = $"{-alarmThreshold / 2}";
                        ideda1b.UOM = "SEC";
                        ideda1b.UCD = dtNow.AddDays(-3);

                        var ideda2b = new M_IDEDA();
                        ideda2b.DTS = ideda1.DTS.AddHours(1);
                        ideda2b.IDN = mseItems[1].IDN;
                        ideda2b.KSE = mseItems[1].KSE;
                        ideda2b.CODE = MdmDeviceDataCode.ClockMisalignment;
                        ideda2b.DTA = ideda2b.DTS;
                        ideda2b.DTE = ideda2b.DTS;
                        ideda2b.TSTORE = MdmDeviceDataStorageKind.Changes;
                        ideda2b.DTC = ideda2b.DTA.AddMilliseconds(-1000);
                        ideda2b.RSRC = MdmExternalDataSource.Hes;
                        ideda2b.TSRC = MdmDataSourceKind.Read;
                        ideda2b.CAT = MdmDeviceDataCategory.DeviceDiagnostics;
                        ideda2b.VAL = "0";
                        ideda2b.UOM = "SEC";
                        ideda2b.UCD = dtNow.AddDays(-3);

                        idedas = new List<M_IDEDA>() { ideda1b, ideda2b };

                        qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(idedas, b => b.TargetTable("M_IDEDA"));

                        await uowAlarm.DeviceDataAlarmsProcessAsync(10, 10, cancellationToken);

                        qb.AppendSelectQuery<M_ALM>();
                        alarms = qb.Search<M_ALM>();
                        var deviceAlarm1 = alarms.Where(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE).Single();
                        Assert.True(deviceAlarm1.DTE.HasValue);
                        Assert.Equal(MdmAlarmStatus.Solved, deviceAlarm1.FST);
                        var deviceAlarm2 = alarms.Where(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE).Single();
                        Assert.True(deviceAlarm2.DTE.HasValue);
                        Assert.Equal(MdmAlarmStatus.Solved, deviceAlarm2.FST);

                        qb.AppendSelectQuery<M_ALMP>();
                        alarmsProc = qb.Search<M_ALMP>();
                        Assert.Empty(alarmsProc);

                        qb.AppendSelectQuery<M_ALMO>();
                        alarmsOccorrence = qb.Search<M_ALMO>();
                        var solvedAlarmOccorrence1 = alarmsOccorrence.Where(item => item.ID == alarm1.ID).Single();
                        var solvedAlarmOccorrence2 = alarmsOccorrence.Where(item => item.ID == alarm2.ID).Single();

                        Assert.Equal(ideda1.DTA.ToString("yyyyMMddHHmmss"), alarmOccorrence1.DTO.ToString("yyyyMMddHHmmss"));
                        finfo = alarmOccorrence1.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(ideda1.VAL, $"{finfo.LastClockMisalignmentSec}");

                        Assert.Equal(ideda2.DTA.ToString("yyyyMMddHHmmss"), alarmOccorrence2.DTO.ToString("yyyyMMddHHmmss"));
                        finfo = alarmOccorrence2.FINFO.DeserializeJson<InternalClockMisalignmentAlarmFurtherInfoV1>(uowAlarm.Context);
                        Assert.Equal(ideda2.VAL, $"{finfo.LastClockMisalignmentSec}");

                        qb.AppendSelectQuery<M_IDEDA>();
                        var dataToProcess = qb.Search<M_IDEDA>();
                        Assert.Empty(dataToProcess);

                        qb.AppendSelectQuery<M_IDEDAH>();
                        dataHistory = qb.Search<M_IDEDAH>();
                        Assert.Equal(4, dataHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private void CheckNewProcessingAlarm(M_ALM alarm, M_ALMP alarmProc)
        {
            Assert.Equal(alarm.IDN, alarmProc.IDN);
            Assert.Equal(alarm.KSE, alarmProc.KSE);
            Assert.Equal(alarm.ID, alarmProc.KALM);
            Assert.Equal(alarm.SRC, alarmProc.SRC);
            Assert.Equal(alarm.CAT, alarmProc.CAT);
            Assert.Equal(alarm.TYP, alarmProc.TYP);
            Assert.Equal(alarm.VAL, alarmProc.VAL);
            Assert.Equal(alarm.SEV, alarmProc.SEV);
            Assert.Equal(alarm.DTS, alarmProc.DTS);
            Assert.Null(alarmProc.DTM);
            Assert.Equal(0, alarmProc.ALMN);
            Assert.NotNull(alarmProc.ACFG);
        }

        private void CheckNewClockAlarm(M_ALM alarm, M_IDEDA ideda, MdmAlarmSeverity severity)
        {
            Assert.Equal(ideda.IDN, alarm.IDN);
            Assert.Equal(ideda.KSE, alarm.KSE);
            Assert.Equal(MdmAlarmSource.Device, alarm.SRC);
            Assert.Equal(MdmAlarmCategory.Clock, alarm.CAT);
            Assert.Equal(MdmAlarmType.NotDefined, alarm.TYP);
            Assert.Equal(MdmAlarmValue.ClockMisalignment, alarm.VAL);
            Assert.Equal(severity, alarm.SEV);
            Assert.Equal(ideda.DTA.ToString("yyyyMMddHHmmss"), alarm.DTS.ToString("yyyyMMddHHmmss"));
            Assert.Null(alarm.DTE);
            Assert.Equal(MdmAlarmStatus.ToBeSolved, alarm.FST);
            Assert.Equal(1, alarm.OCCN);
            Assert.NotNull(alarm.ACFG);
        }
    }
}
