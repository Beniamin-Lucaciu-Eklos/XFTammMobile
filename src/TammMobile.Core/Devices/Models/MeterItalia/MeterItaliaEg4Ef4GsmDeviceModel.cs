using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.MeterItalia
{
    public class MeterItaliaEg4Ef4GsmDeviceModel : DeviceModel
    {
        public MeterItaliaEg4Ef4GsmDeviceModel()
        : base(MdmServiceKind.Gas,
          TMManufacturer.METERITALIA,
          DeviceModelKind.MeterItaliaEg4Ef4Gsm,
          TammMobileDeviceKind.GdM,
          TammMobileDeviceProtocolKind.Dlms,
          ProtocolVersion.DLMS_UNITS_IM_METERITALIA,
          MdmSecurityKeyKind.Installer.EnvelopInArray(),
          CommunicationProfile.Gprs,
          new TammDeviceFieldModelParam[]
          {
                      // General
                      TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
                      TammDeviceFieldModelParam.GAS_HOD,
                      TammDeviceFieldModelParam.FW_M_METERITALIA,
                      TammDeviceFieldModelParam.FW_NM_METERITALIA,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,

                      // UniTS status
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // Battery
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,
                      TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

                      // Valve
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSING,
                      TammDeviceFieldModelParam.VALVE_OPENING,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                      TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,

                      // Leakage test
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_METERITALIA,

                      // Measures
                      TammDeviceFieldModelParam.VB_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER,

                      // Daily Load
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,

                      // Communication
                      TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                      TammDeviceFieldModelParam.SAC_IP_METERITALIA,
                      TammDeviceFieldModelParam.SAC_PORT,
                      
                      // Communication test
                      TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                      
                      // Connection
                      TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                      TammDeviceFieldModelParam.GSM_STATUS_METERITALIA,
                      TammDeviceFieldModelParam.WAKE_UP1,
                      TammDeviceFieldModelParam.PIN,
                      TammDeviceFieldModelParam.APN,
                      TammDeviceFieldModelParam.APN_USN_PWD,
                      TammDeviceFieldModelParam.APN_PWD,

                      // Metrological logbook
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,

                      // Event logbook
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,

                      // Security
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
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
                      new(UIModelParam.BATTERY_0_CHANGE_CAPACITY),
                      new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),                      
                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Valve
                      new(UIModelParam.VALVE_STATE),
                      new(UIModelParam.VALVE_REMOTE_CONTROL),
                      new(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new(UIModelParam.VALVE_REMOTE_RECONNECT),

                      // Valve leakage test
                      new(UIModelParam.LEAKAGE_TEST_FLOW),

                      // Measures
                      new(UIModelParam.VB),
                      new(UIModelParam.VE),

                      // Daily load
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                      // Communication
                      new(UIModelParam.ENABLE_SAC_COMMUNICATION),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      new(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),                      

                      // Communication test
                      new(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                      new(UIModelParam.MONITORING_COMMUNICATION_DATA),
                      new(UIModelParam.RESULT_DETAIL_MESSAGE),

                      // Connection
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP_DURATION),
                      new(UIModelParam.PIN),
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),   
                      
                      // Metrological logbook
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
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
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
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.TotalizersReadings,
          },
          TMSwFeatureCodes.Model_MeterItaliaEg4Ef4Gsm_X034,
          new Calibro[]
          {
                      Calibro.G4, //ok
          },
          new string[] { KnownDeviceModels.ManufacturerMeterItalia })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
           .UseType("03") // ??
           .UseVersion("01") // ??
           .UseMetrologicalLogbookMaxEntriesPerRequest(5)
           .UseEventLogbookMaxEntriesPerRequest(5)
           .UseDailyLoadProfileMaxEntriesPerRequest(5)
           .UseWakeUpDurationMinutes(5); // ??

            SupportsVersioning = true; // ok

#if DEBUG_TEST_FEATURES
            KeyT = KnownDeviceModels.MeterItaliaMIT0032010051235TestKeyT;
#endif
            CommParameters.BaudRates = new uint[] { 19200 };

            VolumeIntegerDigits = 7;
            VolumeFractionDigits = 3;

        }

        internal class MeterItaliaFW250601OrPreviousDeviceModel : MeterItaliaEg4Ef4GsmDeviceModel
        {
            public MeterItaliaFW250601OrPreviousDeviceModel()
            {
                SupportsVersioning = false;
                ModelVersion = DeviceModelVersionKind.MeterItaliaFW250601OrPrevious;

                _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS);
                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_DLMS_UNITS);

            }
        }

        internal class MeterItaliaFW250801_350400DeviceModel : MeterItaliaEg4Ef4GsmDeviceModel
        {
            public MeterItaliaFW250801_350400DeviceModel()
            {
                SupportsVersioning = false;
                ModelVersion = DeviceModelVersionKind.MeterItaliaFW250801_350400;

                _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);     
                
                _supportedParams.Add(TammDeviceFieldModelParam.GSM_SIGNAL_DATETIME);
                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS);
                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_250801_OR_LATEST);
            }
        }

        internal class MeterItaliaFW350401OrLatestDeviceModel : MeterItaliaEg4Ef4GsmDeviceModel
        {
            public MeterItaliaFW350401OrLatestDeviceModel()
            {
                SupportsVersioning = false;
                ModelVersion = DeviceModelVersionKind.MeterItaliaFW350401OrLatest;

                _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

                _supportedParams.Add(TammDeviceFieldModelParam.GSM_SIGNAL_DATETIME);
                _supportedParams.Add(TammDeviceFieldModelParam.BATTERY_1);
                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_METERITALIA_250801_OR_LATEST);
                _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_METER_ITALIA_GSM);
            }
        }
    }
}
