using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices
{
    public class FiorentiniRsvNBIoTDeviceModel : DeviceModel
    {
        public FiorentiniRsvNBIoTDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniRsvNBIoT,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.NBIoT,
                  new TammDeviceFieldModelParam[]
                  {
                      // General
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.GAS_HOD,
                      TammDeviceFieldModelParam.FW_M,
                      TammDeviceFieldModelParam.FW_NM,
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // Battery
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_1,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,

                      // Valve
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                      TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

                      // Measures
                      TammDeviceFieldModelParam.VB_TOTALIZER_AS_VM_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER_AS_VME_TOTALIZER,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS_WITH_VBVE_AS_VMVME,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,

                      // Communication
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                      TammDeviceFieldModelParam.NBIOT_STATUS_FIORENTINI,
                      TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM,
                      TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      TammDeviceFieldModelParam.LTE_QOS_MONITORING,
                      TammDeviceFieldModelParam.LTE_ECL_MONITORING,
                      TammDeviceFieldModelParam.PP4_NETWORK_STATUS,
                      TammDeviceFieldModelParam.PLMN,
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.APN_USN_PWD_NBIOT,

                      // Events 
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                      
                      // Firmware
                      TammDeviceFieldModelParam.FW_UPDATE,

                      // Security
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                  },
                  new UIModelParamInfo[]
                  {
                      // General
                      new(UIModelParam.SN),
                      new(UIModelParam.PDR),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.TIMEZONE),
                      new(UIModelParam.AUTO_DLS),
                      new(UIModelParam.GAS_HOD),
                      new(UIModelParam.UNITS_STATUS),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new(UIModelParam.IM_SETUP),

                      // Battery
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new (UIModelParam.BATTERY_1_CHANGE),
                      new (UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                      new (UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new (UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Valve
                      new(UIModelParam.VALVE_STATE),
                      new(UIModelParam.VALVE_REMOTE_CONTROL),
                      new(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),

                      // Measures
                      new(UIModelParam.VM),
                      new(UIModelParam.VME),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),

                      // Communication
                      new(UIModelParam.LTE_RSRP),
                      new(UIModelParam.LTE_RSRQ),
                      new(UIModelParam.LTE_ECL),
                      new(UIModelParam.PIN),
                      new(UIModelParam.PLMN),
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      new(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                      new(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                      new(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),
                      new(UIModelParam.PP4_MODEM_STATUS),
                      new(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),
                      new(UIModelParam.NETWORK_STATUS_STRATEGY),
                      new(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                      new(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                      new(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                      new(UIModelParam.MONITORING_COMMUNICATION_DATA),
                      new(UIModelParam.RESULT_DETAIL_MESSAGE),

                      // Events
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                      // Firmware
                      new(UIModelParam.FW_METROLOGICAL),
                      new(UIModelParam.FW_NON_METROLOGICAL),
                      new(UIModelParam.FW_UPDATE_FILENAME),
                      new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      new(UIModelParam.FW_UPDATE_HASHTAG),
                      new(UIModelParam.FW_UPDATE_KDL),
                      new(UIModelParam.FW_UPDATE_UNITS_MG),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_NBIOT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_NBIOT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DAILY_TOTALIZERS_DOWNLOAD_VBVE_AS_VMVME_DLMS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.FirmwareUpdate,
                  },
                  TMSwFeatureCodes.Model_FiorentiniRsvNBIoT_X020,
                  new Calibro[]
                  {
                      Calibro.G4,
                  },
                  new string[] { KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniNBIoTDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseMetrologicalLogbookMaxEntriesPerRequest(5)
            .UseEventLogbookMaxEntriesPerRequest(5)
            .UseDailyLoadProfileMaxEntriesPerRequest(5)
            .UseWakeUpDurationMinutes(3); // to be checked

            SupportsVersioning = false;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}