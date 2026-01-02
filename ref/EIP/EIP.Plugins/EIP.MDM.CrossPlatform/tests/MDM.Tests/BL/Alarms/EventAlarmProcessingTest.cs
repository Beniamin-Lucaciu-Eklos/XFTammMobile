using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.Tests.Performances;
using Terranova.Tamm.Abstractions;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Alarms
{
    [Collection(NonParallelCollection)]
    public class EventAlarmProcessingTest : MdmNonParallelTester
    {
        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task EventAlarmsGenerationTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IEVEA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 2;
                        var nEvents = 10;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        DeviceEventAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            Settings = new List<DeviceEventAlarmSettingsV1>()
                            {
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Clock,
                                    IsEnabled = true,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.InvalidClock }
                                },
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Power,
                                    IsEnabled = true,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.ExternalPowerSupplyMissing, MdmDeviceEvent.BatteryAboveCriticalLevel }
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        var ieveaItems = new List<M_IEVEA>();
                        for (var evIdx = 0; evIdx < nEvents; evIdx++)
                        {
                            var ievea = new M_IEVEA();
                            ievea.DTS = dtNow.AddHours(-1);
                            ievea.DTE = dtNow.AddSeconds(-60 - evIdx);
                            ievea.IDN = mseItems[evIdx % 2].IDN;
                            ievea.KSE = mseItems[evIdx % 2].KSE;
                            ievea.EGID = (evIdx % 2) switch
                            {
                                0 => MdmDeviceEvent.InvalidClock,
                                _ => MdmDeviceEvent.ExternalPowerSupplyMissing
                            };
                            ievea.MCODE = $"RawCode_{evIdx}";
                            ievea.EQUE = MdmDeviceEventQueue.Metrological;
                            ievea.MDES = $"RawDescription_{evIdx}";
                            ievea.TMG = MdmDeviceEventTiming.SnapshotDate;
                            ievea.DTR = dtNow.AddSeconds(-30 - evIdx);
                            ievea.RSRC = evIdx % 2 == 0 ? MdmExternalDataSource.Hes : MdmExternalDataSource.Mobile;
                            ievea.DTC = dtNow.AddSeconds(-35 - evIdx);
                            ievea.FINFO = $"FurtherInfo_{evIdx}";
                            ievea.UCD = dtNow.AddSeconds(-29 - evIdx);
                            ieveaItems.Add(ievea);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(ieveaItems, b => b.TargetTable("M_IEVEA"));

                        await uowAlarm.DeviceEventAlarmsProcessAsync(10, 1, cancellationToken);

                        var alarmSettings = uowAlarm.GetDeviceEventAlarmSettings(false);

                        qb.AppendSelectQuery<M_ALM>();
                        var alarms = qb.Search<M_ALM>();
                        Assert.Equal(2, alarms.Count);
                        var alarm1 = alarms.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        var alarm2 = alarms.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);

                        qb.AppendSelectQuery<M_ALMP>();
                        var alarmsProc = qb.Search<M_ALMP>();
                        Assert.Equal(2, alarmsProc.Count);
                        var alarmProc1 = alarmsProc.First(item => item.IDN == mseItems[0].IDN && item.KSE == mseItems[0].KSE);
                        var alarmProc2 = alarmsProc.First(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE);

                        qb.AppendSelectQuery<M_ALMO>();
                        var alarmsOccorrence = qb.Search<M_ALMO>();
                        Assert.Equal(nEvents, alarmsOccorrence.Count);
                        var alarmOccorrences1 = alarmsOccorrence.Where(item => item.ID == alarm1.ID);
                        var alarmOccorrences2 = alarmsOccorrence.Where(item => item.ID == alarm2.ID);

                        qb.AppendSelectQuery<M_ALMS>();
                        var alarmsStatus = qb.Search<M_ALMS>();
                        Assert.Equal(2, alarmsStatus.Count);
                        var alarmStatus1 = alarmsStatus.First(item => item.ID == alarm1.ID);
                        var alarmStatus2 = alarmsStatus.First(item => item.ID == alarm2.ID);

                        foreach (var ievea in ieveaItems)
                        {
                            M_ALM malm;
                            MSE mse;
                            IEnumerable<M_ALMO> malmos;
                            M_ALMS malms;
                            M_ALMP malmp;
                            if (ievea.IDN == mseItems[0].IDN && ievea.KSE == mseItems[0].KSE)
                            {
                                malm = alarm1;
                                mse = mseItems[0];
                                malmos = alarmOccorrences1;
                                malms = alarmStatus1;
                                malmp = alarmProc1;
                            }
                            else
                            {
                                malm = alarm2;
                                mse = mseItems[1];
                                malmos = alarmOccorrences2;
                                malms = alarmStatus2;
                                malmp = alarmProc2;
                            }

                            CheckAlarm(malm, alarmSettings, mse, ievea.EGID, malmos, malms, nEvents, nDevices, uowAlarm);
                            var occurrence = malmos.Where(item => item.DTO.PackDateTimeSec() == ievea.DTE.PackDateTimeSec());
                            Assert.Single(occurrence);

                            //Assert.True(malms.DTS <= malmos.Min(item => item.DTO));
                            Assert.True(malmos.Count(item => item.DTO.PackDateTimeSec() == malms.DTS.PackDateTimeSec()) == 1);

                            CheckAlarmProcessing(malm, malmp, alarmSettings, ievea, malms, uowAlarm, mse);
                        }

                        qb.AppendSelectQuery<M_IEVEA>();
                        var eventsToProcess = qb.Search<M_IEVEA>();
                        Assert.Empty(eventsToProcess);

                        qb.AppendSelectQuery<M_IEVEAH>();
                        var eventsHistory = qb.Search<M_IEVEAH>();
                        Assert.Equal(ieveaItems.Count, eventsHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task EventAlarmToleranceTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "MMU", "M_IEVEA", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nEvents = 10;
                        int installationDaysAgoWithinTolerance = 10;
                        int installationDaysAgoOutOfTolerance = 12;
                        uint daysOfTolerance = 11;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uowAlarm, installationDaysAgoWithinTolerance);
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, 1, uowAlarm, installationDaysAgoOutOfTolerance);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        DeviceEventAlarmElectricSettingsV1 settingsToSave = new()
                        {
                            DaysOfToleranceAfterInstallation = daysOfTolerance,
                            Settings = new List<DeviceEventAlarmSettingsV1>()
                            {
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Clock,
                                    IsEnabled = true,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.InvalidClock }
                                },
                                new DeviceEventAlarmSettingsV1() {
                                    Category = MdmAlarmCategory.Power,
                                    IsEnabled = true,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.PrimaryPowerSupplyMissing }
                                }
                            }
                        };
                        uowAlarmSettings.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo.GetId(uowAlarmSettings.Encryptor), settingsToSave);

                        // Generate events for both devices with event timestamp equal to installation date
                        var ieveaItems = new List<M_IEVEA>();
                        for (var evIdx = nEvents - 1; evIdx >= 0; evIdx--)
                        {
                            var ievea = new M_IEVEA();
                            ievea.DTS = dtNow.AddHours(-1);
                            ievea.DTE = evIdx % 2 == 0 ? dtNow.AddDays(-installationDaysAgoWithinTolerance) : dtNow.AddDays(-installationDaysAgoOutOfTolerance);
                            ievea.IDN = mseItems[evIdx % 2].IDN;
                            ievea.KSE = mseItems[evIdx % 2].KSE;
                            ievea.EGID = (evIdx % 3) switch
                            {
                                0 => MdmDeviceEvent.InvalidClock,
                                1 => MdmDeviceEvent.InvalidClock,
                                _ => MdmDeviceEvent.PrimaryPowerSupplyMissing
                            };
                            ievea.MCODE = $"RawCode_{evIdx}";
                            ievea.EQUE = MdmDeviceEventQueue.Metrological;
                            ievea.MDES = $"RawDescription_{evIdx}";
                            ievea.TMG = MdmDeviceEventTiming.SnapshotDate;
                            ievea.DTR = dtNow.AddSeconds(-30 - evIdx);
                            ievea.RSRC = evIdx % 2 == 0 ? MdmExternalDataSource.Hes : MdmExternalDataSource.Mobile;
                            ievea.DTC = dtNow.AddSeconds(-35 - evIdx);
                            ievea.FINFO = $"FurtherInfo_{evIdx}";
                            ievea.UCD = dtNow.AddSeconds(-29 - evIdx);
                            ieveaItems.Add(ievea);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(ieveaItems, b => b.TargetTable("M_IEVEA"));

                        await uowAlarm.DeviceEventAlarmsProcessAsync(10, 1, cancellationToken);

                        var alarmSettings = uowAlarm.GetDeviceEventAlarmSettings(false);

                        qb.AppendSelectQuery<M_ALM>();
                        var alarms = qb.Search<M_ALM>();
                        Assert.Equal(2, alarms.Count);
                        Assert.Equal(2, alarms.Where(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE).Count());
                        Assert.Single(alarms.Where(item => item.VAL == (int)MdmDeviceEvent.InvalidClock));
                        Assert.Single(alarms.Where(item => item.VAL == (int)MdmDeviceEvent.PrimaryPowerSupplyMissing));
                        Assert.Single(alarms.Where(item => item.OCCN == 1));
                        Assert.Single(alarms.Where(item => item.OCCN == 4));

                        qb.AppendSelectQuery<M_ALMP>();
                        var alarmsProc = qb.Search<M_ALMP>();
                        Assert.Equal(2, alarmsProc.Count);
                        Assert.Equal(2, alarmsProc.Where(item => item.IDN == mseItems[1].IDN && item.KSE == mseItems[1].KSE).Count());
                        Assert.Single(alarmsProc.Where(item => item.VAL == (int)MdmDeviceEvent.InvalidClock));
                        Assert.Single(alarmsProc.Where(item => item.VAL == (int)MdmDeviceEvent.PrimaryPowerSupplyMissing));

                        qb.AppendSelectQuery<M_ALMO>();
                        var alarmsOccorrence = qb.Search<M_ALMO>();
                        Assert.Equal(nEvents / 2, alarmsOccorrence.Count);
                        var occRefs = alarmsOccorrence.DistinctBy(item => item.ID);

                        qb.AppendSelectQuery<M_ALMS>();
                        var alarmsStatus = qb.Search<M_ALMS>();
                        Assert.Equal(2, alarmsStatus.Count);

                        qb.AppendSelectQuery<M_IEVEA>();
                        var eventsToProcess = qb.Search<M_IEVEA>();
                        Assert.Empty(eventsToProcess);

                        qb.AppendSelectQuery<M_IEVEAH>();
                        var eventsHistory = qb.Search<M_IEVEAH>();
                        Assert.Equal(ieveaItems.Count, eventsHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        [Theory(), MemberData(nameof(GetCancellationTokenNone))]
        public async Task EventAlarmsHistoryCleanupTestAsync(CancellationToken cancellationToken)
        {
            using (var uowAlarm = DependencyResolverV1.GetAlarmV1UnitOfWork(TestContext))
            using (var uowAlarmSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(uowAlarm))
            {
                await uowAlarm.TransactionalAsync(async inTransaction =>
                {
                    try
                    {
                        CleanUpDbTables(uowAlarm, "MSE", "M_IEVEA", "M_IEVEAH", "M_SCFG", "M_ALM", "M_ALMO", "M_ALMS", "M_ALMP");

                        var dtNow = DateTime.Now;

                        var sinfo = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowAlarm) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowAlarm);

                        var nDevices = 1;
                        var nEvents = 50;
                        StressTestsHelper.FillDbWithMeterData(MdmServiceKind.Electric, nDevices, uowAlarm);

                        var mseItems = MSEDB.Search(null, null, null, 0, uowAlarm);

                        var ieveaItems = new List<M_IEVEA>();
                        for (var evIdx = 0; evIdx < nEvents; evIdx++)
                        {
                            var ievea = new M_IEVEA();
                            ievea.DTS = dtNow.AddDays(-evIdx).AddMinutes(-1);
                            ievea.DTE = dtNow.AddDays(-evIdx).AddMinutes(-1);
                            ievea.IDN = mseItems[0].IDN;
                            ievea.KSE = mseItems[0].KSE;
                            ievea.EGID = MdmDeviceEvent.InvalidClock;
                            ievea.MCODE = $"RawCode_{evIdx}";
                            ievea.EQUE = MdmDeviceEventQueue.Metrological;
                            ievea.MDES = $"RawDescription_{evIdx}";
                            ievea.TMG = MdmDeviceEventTiming.SnapshotDate;
                            ievea.DTR = dtNow.AddDays(-2 - evIdx);
                            ievea.RSRC = MdmExternalDataSource.Hes;
                            ievea.DTC = dtNow.AddDays(-3 - evIdx);
                            ievea.FINFO = $"FurtherInfo_{evIdx}";
                            ievea.UCD = dtNow.AddDays(-1 - evIdx);
                            ieveaItems.Add(ievea);
                        }

                        ITrnQueryBuilder qb = uowAlarm.CreateQueryBuilder();
                        qb.BulkInsert(ieveaItems, b => b.TargetTable("M_IEVEA"));

                        await uowAlarm.DeviceEventAlarmsProcessAsync(10, 20, cancellationToken);

                        qb.AppendSelectQuery<M_IEVEAH>();
                        var eventsHistory = qb.Search<M_IEVEAH>();
                        Assert.Equal(ieveaItems.Count, eventsHistory.Count);

                        uint thresholdDays = 5;

                        // FORCE CLEANUP BY SETTING THE DTP
                        qb.Append("update M_IEVEAH set DTP = DTE");
                        int affectedItems = qb.Execute();
                        Assert.Equal(nEvents, affectedItems);

                        await uowAlarm.AlarmV1Service.DeviceEventAlarmsCleanupAsync(10, 10, thresholdDays, cancellationToken);

                        qb.AppendSelectQuery<M_IEVEAH>();
                        eventsHistory = qb.Search<M_IEVEAH>();
                        Assert.Equal((int)thresholdDays, eventsHistory.Count);
                    }
                    finally
                    {
                        inTransaction.Cancel = true;
                    }
                });
            }
        }

        private void CheckAlarm(M_ALM alarm, DeviceEventAlarmSettingsHelperV1 alarmSettings, MSE mse, MdmDeviceEvent egid, IEnumerable<M_ALMO> alarmOccorrences, M_ALMS alarmStatus, int nEvents, int nDevices, IMdmUnitOfWork uowAlarm)
        {
            var companyId = (new SINFOKEY() { IDN = mse.IDN }).GetId(uowAlarm.Encryptor);
            Assert.Equal(MdmAlarmSource.Event, alarm.SRC);
            var severityInfo = alarmSettings.GetCategoryAndSeverity(companyId, mse.KS, (int)egid);
            Assert.Equal(severityInfo.Category, alarm.CAT);
            Assert.Equal(severityInfo.Severity, alarm.SEV);
            Assert.Null(alarm.DTE);
            Assert.Equal(MdmAlarmStatus.ToBeSolved, alarm.FST);

            var occurences = alarmOccorrences.Where(item => item.ID == alarm.ID);

            M_ALMO lastOccurrence = null;
            foreach (var item in alarmOccorrences)
                if (lastOccurrence == null || item.DTO > lastOccurrence.DTO)
                    lastOccurrence = item;

            Assert.Equal(lastOccurrence.KID, alarm.LOKID);

            Assert.Equal(alarmStatus.KID, alarm.LSKID);
            Assert.Equal(nEvents / nDevices, alarm.OCCN);
            Assert.NotEqual(DateTime.MinValue, alarm.UCD);
            string expSettings = null;
            if (mse.KS == MdmServiceKind.Electric)
                expSettings = alarmSettings.SettingsForElectricityService.SerializeAsJson(uowAlarm.Context);
            else Assert.True(false, "Other services to be added here");
            Assert.Equal(expSettings, alarm.ACFG);
        }

        private void CheckAlarmProcessing(M_ALM alarm, M_ALMP alarmProc, DeviceEventAlarmSettingsHelperV1 alarmSettings, M_IEVEA ievea, M_ALMS alarmStatus, IMdmUnitOfWork uowAlarm, MSE mse)
        {
            var companyId = (new SINFOKEY() { IDN = mse.IDN }).GetId(uowAlarm.Encryptor);
            Assert.Equal(alarm.ID, alarmProc.KALM);
            Assert.Equal(MdmAlarmSource.Event, alarmProc.SRC);
            var severityInfo = alarmSettings.GetCategoryAndSeverity(companyId, mse.KS, (int)ievea.EGID);
            Assert.Equal(severityInfo.Category, alarmProc.CAT);
            Assert.Equal(severityInfo.Severity, alarmProc.SEV);
            Assert.Equal(MdmAlarmType.NotDefined, alarmProc.TYP);
            Assert.Equal((int)ievea.EGID, alarmProc.VAL);
            Assert.Equal(alarmStatus.DTS, alarmProc.DTS);
            Assert.Null(alarmProc.DTM);
            string expSettings = null;
            if (mse.KS == MdmServiceKind.Electric)
                expSettings = alarmSettings.SettingsForElectricityService.SerializeAsJson(uowAlarm.Context);
            else Assert.True(false, "Other services to be added here");
            Assert.Equal(expSettings, alarmProc.ACFG);
            Assert.NotEqual(DateTime.MinValue, alarmProc.UCD);
            Assert.NotEqual(DateTime.MinValue, alarmProc.UPD);
        }
    }
}
