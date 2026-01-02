using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.WaterTech
{
    public class WaterTechWtgsNBIoTDeviceModel : DeviceModel
    {
        public WaterTechWtgsNBIoTDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.WATERTECH,
                  DeviceModelKind.WaterTechWtNBIoT,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_MG_WATERTECH,
                  MdmSecurityKeyKind.Management.EnvelopInArray(),
                  CommunicationProfile.NBIoT,
                  new TammDeviceFieldModelParam[]
                  {
                      // Informazioni dispositivo
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // Firmware
                      TammDeviceFieldModelParam.FW_M_WATERTECH,
                      TammDeviceFieldModelParam.FW_NM_WATERTECH,

                      // Data e ora
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,

                      // Parametri relativi alle fatturazioni
                      TammDeviceFieldModelParam.VB_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER,
                      TammDeviceFieldModelParam.GAS_HOD,

                      // Batterie
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_1,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,
                      TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

                      // Valvola
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                      TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,

                      // Impostazioni comunicazione
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                      TammDeviceFieldModelParam.SAC_PORT,
                      TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,

                      // Push scheduler
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      // Randomisation
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,

                      //moduli radio
                      TammDeviceFieldModelParam.LTE_QOS_MONITORING,
                      TammDeviceFieldModelParam.LTE_ECL_MONITORING,
                      //stato della rete
                      TammDeviceFieldModelParam.MODEM_STATUS,
                      TammDeviceFieldModelParam.PP4_NETWORK_STATUS,

                      TammDeviceFieldModelParam.RF_PUSH,
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.PLMN_WATERTECH_NBIOT,
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.APN_USN_PWD_WATERTECH_NBIOT,

                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS_WATERTECH_NBIOT,

                      //push scheduler
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                  },
                  new UIModelParamInfo[]
                  {
                      new(UIModelParam.SN),
                      new(UIModelParam.PDR),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.TIMEZONE),
                      new(UIModelParam.AUTO_DLS),
                      new(UIModelParam.VB),
                      new(UIModelParam.VE),
                      new(UIModelParam.GAS_HOD),
                      new(UIModelParam.FW_METROLOGICAL),
                      new(UIModelParam.FW_NON_METROLOGICAL),
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new(UIModelParam.BATTERY_1_CHANGE),
                      new(UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                      new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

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
                      new(UIModelParam.PIN),
                      new(UIModelParam.PLMN),
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),

                      //moduli radio
                      new(UIModelParam.LTE_ECL),
                      new(UIModelParam.LTE_RSRP),
                      new(UIModelParam.LTE_RSRQ),

                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),
                      new(UIModelParam.UNITS_STATUS),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_RESET),

                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                      new(UIModelParam.PP4_MODEM_STATUS),
                      new(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),
                      new(UIModelParam.NETWORK_STATUS_STRATEGY),
                      new(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                      new(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                      new(UIModelParam.MODEM_NETWORK_STATUS),
                      new(UIModelParam.IM_SETUP),

                      new(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                      new(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                      new(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),
                      new(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                      new(UIModelParam.SAC_COMM_TEST_DISPLAY_RESULT_INFO_WATERTECH_NBIOT),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_METER_DLMS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_WATERTECH_WTGS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_METER_DLMS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_WATERTECH_WT_DLMS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_DLMS,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.TotalizersReadings,
                  },
                  TMSwFeatureCodes.Model_WaterTechWtNBIoT_X052,
                  new Calibro[]
                  {
                      Calibro.G1_6,
                      Calibro.G2_5,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerWaterTech })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseMetrologicalLogbookMaxEntriesPerRequest(10)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(10)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(10)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = false;

#if DEBUG_TEST_FEATURES
            KeyC = KnownDeviceModels.WaterTechWTTS034220007687TestKeyC;
#endif

            //SkipReleaseAssociation = true;
            CommParameters.BaudRates = new uint[] { 9600 };

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}