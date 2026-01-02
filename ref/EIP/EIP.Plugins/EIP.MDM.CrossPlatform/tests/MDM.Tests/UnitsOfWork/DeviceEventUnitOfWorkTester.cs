using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Abstractions;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class DeviceEventUnitOfWorkTester : MdmNonParallelTester
    {
        [Fact]
        public void LoadAlarmsConfigurationFromAlarmUow()
        {
            try
            {
                var testContext = TestContext;
                using (var uowSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(testContext))
                using (var uowAlarms = DependencyResolverV1.GetAlarmV1UnitOfWork(uowSettings))
                {
                    TestLoadConfiguration(uowSettings, () => uowAlarms.GetDeviceEventAlarmSettings(true));
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message + "; " + ex.InnerException.Message);
            }
        }

        [Fact]
        public void LoadAlarmsConfigurationFromDeviceEventUow()
        {
            try
            {
                var testContext = TestContext;
                using (var uowSettings = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(testContext))
                using (var uowDeviceEvents = DependencyResolverV1.GetDeviceEventV1UnitOfWork(uowSettings))
                {
                    TestLoadConfiguration(uowSettings, () => uowDeviceEvents.LoadDeviceEventAlarmSettings());
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message + "; " + ex.InnerException.Message);
            }
        }

        private void TestLoadConfiguration(AlarmSettingsV1UnitOfWork uowSettings, Func<DeviceEventAlarmSettingsHelperV1> loadAlarmSettings)
        {
            uowSettings.Transactional(inTransaction =>
            {
                CleanUpDbTables(uowSettings, "M_SCFG", "SINFO");

                var sinfo1 = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uowSettings) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uowSettings);
                var sinfo2 = SINFODB.Load(new SINFOKEY { IDN = "ABYZ" }, uowSettings) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: "ABYZ"), uowSettings);

                DeviceEventAlarmElectricSettingsV1 alarmSettingsIdn1 = new()
                {
                    Settings = new List<DeviceEventAlarmSettingsV1>()
                    {
                        new DeviceEventAlarmSettingsV1() {
                            Category = MdmAlarmCategory.Clock,
                            IsEnabled = true,
                            Severity= MdmAlarmSeverity.Low,
                            Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.InvalidClock, MdmDeviceEvent.ClockSynchroOK }
                        },
                        new DeviceEventAlarmSettingsV1() {
                            Category = MdmAlarmCategory.Power,
                            IsEnabled = true,
                            Severity= MdmAlarmSeverity.Low,
                            Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.ExternalPowerSupplyMissing, MdmDeviceEvent.BatteryAboveCriticalLevel }
                        },
                        new DeviceEventAlarmSettingsV1() {
                            Category = MdmAlarmCategory.Firmware,
                            IsEnabled = false,
                            Severity= MdmAlarmSeverity.Low,
                            Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.DownloadedFirmware, MdmDeviceEvent.FirmwaresUpdatingStart }
                        }
                    }
                };

                uowSettings.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo1.GetId(uowSettings.Encryptor), alarmSettingsIdn1);

                var dbSettings = loadAlarmSettings();

                Assert.True(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Electric));
                Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Gas));
                Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Water));

                var sinfo1Id = sinfo1.GetId(uowSettings.Encryptor);
                var sinfo2Id = sinfo2.GetId(uowSettings.Encryptor);

                Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.InvalidClock));
                Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClockSynchroOK));
                Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ExternalPowerSupplyMissing));
                Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.BatteryAboveCriticalLevel));
                Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.DownloadedFirmware));

                inTransaction.Cancel = true;
            });
        }
    }
}
