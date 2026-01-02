using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.Tamm.Abstractions;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class AlarmSettingsV1ServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void DeviceEventServiceLoadAndCheckAlarmsConfiguration()
        {
            var cancellationToken = CancellationToken.None;

            try
            {
                var testContext = TestContext;
                using (var uow = DependencyResolverV1.GetAlarmSettingsV1UnitOfWork(testContext))
                {
                    uow.Transactional(inTransaction =>
                    {
                        CleanUpDbTables(uow, "M_SCFG", "SINFO");

                        var sinfo1 = SINFODB.Load(new SINFOKEY { IDN = SampleORM.SampleIDN }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(), uow);
                        var sinfo2 = SINFODB.Load(new SINFOKEY { IDN = "ABYZ" }, uow) ?? SINFODB.Create(SampleORM.BuildSampleSINFO(idn: "ABYZ"), uow);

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

                        var sinfo1Id = sinfo1.GetId(uow.Encryptor);
                        var sinfo2Id = sinfo2.GetId(uow.Encryptor);
                        uow.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo1Id, alarmSettingsIdn1);

                        var loadedSettingsIdn1 = uow.AlarmSettingsV1Service.LoadDeviceEventAlarmElectricSettings(sinfo1.GetId(uow.Encryptor));

                        // Directly add settings in the dictionary, without reading it from services
                        var settingsForElectricity = new Dictionary<string, DeviceEventAlarmElectricSettingsV1>();
                        settingsForElectricity.Add(sinfo1.IDN, loadedSettingsIdn1);
                        DeviceEventAlarmSettingsHelperV1 dbSettings = new(() => new List<CompanyV1>(), (companyId, settingService) => new DeviceEventAlarmElectricSettingsV1(), (companyId) => uow.Framework.GetCompanyInternalIdFromId(companyId), settingsForElectricity);

                        Assert.True(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Electric));
                        Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Gas));
                        Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Water));

                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.InvalidClock));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClockSynchroOK));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ExternalPowerSupplyMissing));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.BatteryAboveCriticalLevel));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.DownloadedFirmware));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.FirmwaresUpdatingStart));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClosedValve));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClockSettingsChanged));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Water, sinfo1Id, (int)MdmDeviceEvent.ValveClosedBelowThreshold));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Gas, sinfo1Id, (int)MdmDeviceEvent.AtmosphericPressureSensorError));

                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo2Id, (int)MdmDeviceEvent.InvalidClock));

                        DeviceEventAlarmElectricSettingsV1 alarmSettingsIdn2 = new()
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
                                    IsEnabled = false,
                                    Severity= MdmAlarmSeverity.Low,
                                    Events = new List<MdmDeviceEvent>() { MdmDeviceEvent.BatteryBelowCriticalLevel }
                                }
                            }
                        };

                        uow.AlarmSettingsV1Service.UpdateDeviceEventAlarmElectricSettingsForApi(sinfo2.GetId(uow.Encryptor), alarmSettingsIdn2);

                        var loadedSettingsIdn2 = uow.AlarmSettingsV1Service.LoadDeviceEventAlarmElectricSettings(sinfo2.GetId(uow.Encryptor));

                        // Directly add settings in the dictionary, without reading it from services
                        settingsForElectricity = new Dictionary<string, DeviceEventAlarmElectricSettingsV1>();
                        settingsForElectricity.Add(sinfo1.IDN, loadedSettingsIdn1);
                        settingsForElectricity.Add(sinfo2.IDN, loadedSettingsIdn2);
                        dbSettings = new(() => new List<CompanyV1>(), (companyId, settingService) => new DeviceEventAlarmElectricSettingsV1(), (companyId) => uow.Framework.GetCompanyInternalIdFromId(companyId), settingsForElectricity);

                        Assert.True(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Electric));
                        Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Gas));
                        Assert.False(dbSettings.ExistsEnabledRuleForService(Abstractions.MdmServiceKind.Water));

                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.InvalidClock));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClockSynchroOK));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ExternalPowerSupplyMissing));
                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.BatteryAboveCriticalLevel));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.DownloadedFirmware));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.FirmwaresUpdatingStart));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClosedValve));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo1Id, (int)MdmDeviceEvent.ClockSettingsChanged));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Water, sinfo1Id, (int)MdmDeviceEvent.ValveClosedBelowThreshold));
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Gas, sinfo1Id, (int)MdmDeviceEvent.AtmosphericPressureSensorError));

                        Assert.True(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo2Id, (int)MdmDeviceEvent.InvalidClock)); 
                        Assert.False(dbSettings.ExistsEnabledRuleForAlarm(Abstractions.MdmServiceKind.Electric, sinfo2Id, (int)MdmDeviceEvent.BatteryBelowCriticalLevel)); 

                        inTransaction.Cancel = true;
                    });
                }
            }
            catch (Exception ex)
            {
                Assert.True(false, ex.Message + "; " + ex.InnerException.Message);
            }
        }
    }
}
