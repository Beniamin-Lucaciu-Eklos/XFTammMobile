using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Siconia
{
    public class Siconia169DeviceModel : DeviceModel
    {
        public Siconia169DeviceModel()
            : base(MdmServiceKind.Gas,
                   TMManufacturer.SICONIA,
                   DeviceModelKind.Siconia169,
                   TammMobileDeviceKind.GdM,
                   TammMobileDeviceProtocolKind.Dlms,
                   ProtocolVersion.DLMS_UNITS_MG_SICONIA,
                   MdmSecurityKeyKind.Installer.EnvelopInArray(),
                   CommunicationProfile.RF,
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
                       TammDeviceFieldModelParam.DISCO,
                       TammDeviceFieldModelParam.FW_M_METERITALIA,
                       TammDeviceFieldModelParam.FW_NM_METERITALIA,
                       TammDeviceFieldModelParam.UNITS_STATUS,
                       TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                       TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                       TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                       TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                       TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                       TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                       TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                       TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                       TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                       TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                       TammDeviceFieldModelParam.IM_SETUP,

                       // Batteries
                       TammDeviceFieldModelParam.BATTERY_0,
                       TammDeviceFieldModelParam.BATTERY_CHANGE,
                       TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

                       // Valve management
                       TammDeviceFieldModelParam.VALVE_STATE,
                       TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                       TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                       TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                       TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                       TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                       TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME_SICONIA,
                       TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

                       // Measures
                       TammDeviceFieldModelParam.VB_TOTALIZER,
                       TammDeviceFieldModelParam.VE_TOTALIZER,
                       TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                       TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                       TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,

                       // Communication
                       TammDeviceFieldModelParam.RADIO_MODULE,
                       TammDeviceFieldModelParam.RF_WAKE_UP1_METERITALIA,
                       TammDeviceFieldModelParam.RF_TX_ER_POWER,
                       TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                       TammDeviceFieldModelParam.RF_ORPHAN_COMMUTATION,
                       TammDeviceFieldModelParam.RF_PUSH,
                       TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                       TammDeviceFieldModelParam.RF_AFFILIATION_PARAMS,
                       TammDeviceFieldModelParam.RF_AFFILIATION,
              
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
                       new(UIModelParam.AUTO_DLS),
                       new(UIModelParam.TIMEZONE),
                       new(UIModelParam.GAS_HOD),
                       new(UIModelParam.DISCO_DLMS),
                       new(UIModelParam.FW_METROLOGICAL),
                       new(UIModelParam.FW_NON_METROLOGICAL),
                       new(UIModelParam.UNITS_STATUS),
                       new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                       new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                       new(UIModelParam.IM_SETUP),

                       // Batteries
                       new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                       new(UIModelParam.BATTERY_0_REMAINING_TIME),
                       new(UIModelParam.BATTERY_0_CHANGE),
                       new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                       new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                       // Valve management
                       new(UIModelParam.VALVE_STATE),
                       new(UIModelParam.VALVE_REMOTE_CONTROL),
                       new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                       new(UIModelParam.VALVE_ENABLE_PASSWORD),
                       new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                       new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                       new(UIModelParam.VALVE_REMOTE_RECONNECT),
                       new(UIModelParam.LEAKAGE_TEST_FLOW),

                       // Measures
                       new(UIModelParam.VB),
                       new(UIModelParam.VE),
                       new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                       new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                       new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                       // Communication
                       new(UIModelParam.RADIO_MODULE),
                       new(UIModelParam.WAKE_UP1),
                       new(UIModelParam.WAKE_UP2),
                       new(UIModelParam.WAKE_UP3),
                       new(UIModelParam.WAKE_UP4),
                       new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                       new(UIModelParam.PM1_TX_POWER),
                       new(UIModelParam.PM1_ORFANO),
                       new(UIModelParam.PM1_PUSH),
                       new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                       new(UIModelParam.PM1_AFFILIATION),
                       new(UIModelParam.PM1_AFFILIATION_STATUS),
              
                       // Events
                       new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                       new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                       new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                       new(UIModelParam.METROLOGICAL_EVENT_RESET),
                       new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                       new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                       new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                       new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                   },
                   new SequenceModelParam[]
                   {
                       SequenceModelParam.SEQUENCE_IDENTIFICATION,
                       SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_AFFILIATION_METERITALIA_EF4EG4_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS,
                       SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS,
                   },
                   new DeviceActivityCode[]
                   {
                       DeviceActivityCode.Installation,
                       DeviceActivityCode.CommunicationManagement,
                       DeviceActivityCode.CommunicationTest,
                       DeviceActivityCode.ValveStateManagement,
                       DeviceActivityCode.ReadDiagnostics,
                       DeviceActivityCode.ValveManagement,
                       DeviceActivityCode.LeakageTest,
                       DeviceActivityCode.DiagnosticsReset,
                       DeviceActivityCode.DataReadings,
                       DeviceActivityCode.BatteryChange,
                       DeviceActivityCode.AdvancedSettings,
                       DeviceActivityCode.PM1Affiliation,
                       DeviceActivityCode.PushData,
                       DeviceActivityCode.TotalizersReadings,
                   },
                   TMSwFeatureCodes.Model_Siconia169_X058,
                   new Calibro[]
                   {
                       Calibro.G4
                   },
                   new string[] { KnownDeviceModels.ManufacturerSiconia })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookMaxEntriesPerRequest(5)
            .UseEventLogbookMaxEntriesPerRequest(5)
            .UseDailyLoadProfileMaxEntriesPerRequest(5)
            .UseWakeUpDurationMinutes(3);

            CommParameters.BaudRates = new uint[] { 19200 };

#if DEBUG_TEST_FEATURES            
            KeyT = KnownDeviceModels.SiconiaMIT0032316431291TestKeyC;
#endif

            SupportsVersioning = false;
            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}