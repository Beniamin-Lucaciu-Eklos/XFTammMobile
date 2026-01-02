using TammMobile.Core.Activities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Security;

namespace TammMobile.Core.Devices.Models.Aem
{
    public class AemEus2169DeviceModel : DeviceModel
    {
        public AemEus2169DeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.AEM,
                  DeviceModelKind.AemEus2169,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_MG_AEM,
                  MdmSecurityKeyKind.Management.EnvelopInArray(),
                  CommunicationProfile.RF,
                  new TammDeviceFieldModelParam[]
                  {
                      // Informazioni dispositivo
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.DISCO,

                      // Firmware
                      TammDeviceFieldModelParam.FW_M_ASCII,
                      TammDeviceFieldModelParam.FW_NM_ASCII,

                      // Data e ora
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.AUTO_DLS_DEVIATION,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
                      TammDeviceFieldModelParam.TIMEZONE,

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
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                      TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,

                      // Nuova installazione & Gestione comunicazione
                      TammDeviceFieldModelParam.RF_PUSH,
                      TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.RF_WAKE_UP1_UNITS_11,
                      TammDeviceFieldModelParam.RADIO_MODULE,
                      TammDeviceFieldModelParam.RF_AFFILIATION,
                      TammDeviceFieldModelParam.RF_AFFILIATION_PARAMS,
                      TammDeviceFieldModelParam.RF_ORPHAN_COMMUTATION,
                      TammDeviceFieldModelParam.RF_TX_ER_POWER,
                      TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                      TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.RF_LOGBOOK_RESET,

                      // UniTS status
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // Eventi e Consumi giornalieri
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                  },
                  new UIModelParamInfo[]
                  {
                      // Informazioni dispositivo
                      new(UIModelParam.SN),
                      new(UIModelParam.PDR),
                      new(UIModelParam.DISCO_DLMS),

                      // Firmware
                      new(UIModelParam.FW_METROLOGICAL),
                      new(UIModelParam.FW_NON_METROLOGICAL),

                      // Data e ora
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.AUTO_DLS),
                      new(UIModelParam.TIMEZONE),

                      // Parametri relativi alla fatturazione
                      new(UIModelParam.VB),
                      new(UIModelParam.VE),
                      new(UIModelParam.GAS_HOD),

                      // Valvola
                      new(UIModelParam.VALVE_STATE),
                      new(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new(UIModelParam.VALVE_REMOTE_CONTROL),
                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),
                      new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),

                      // Batterie
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                      new(UIModelParam.BATTERY_CHANGE_AEM_EUS2_169),

                      // Network status
                      new(UIModelParam.RADIO_MODULE),
                      new(UIModelParam.PM1_ORFANO),
                      new(UIModelParam.PM1_TX_POWER),

                      // Nuova installazione e Comunicazione
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP2),
                      new(UIModelParam.WAKE_UP3),
                      new(UIModelParam.WAKE_UP4),
                      new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                      new(UIModelParam.PM1_AFFILIATION),
                      new(UIModelParam.PM1_PUSH),
                      new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),

                      // Eventi e Consumi giornalieri
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                      // UniTS status and diagnostic
                      new(UIModelParam.UNITS_STATUS),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_AFFILIATION_AEM_169_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_AEM_EUS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.PM1Affiliation,
                      DeviceActivityCode.PushData,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.TotalizersReadings,
                      DeviceActivityCode.AdvancedSettings,
                  },
                  TMSwFeatureCodes.Model_AemEus2169_X003,
                  new Calibro[]
                  {
                      Calibro.G4,
                  },
                  new string[] { KnownDeviceModels.ManufacturerAEM })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(180)
            .UseMetrologicalLogbookMaxEntriesPerRequest(6)
            .UseEventLogbookProfileEntriesMaxCount(2048)
            .UseEventLogbookMaxEntriesPerRequest(8)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(10)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = false;

#if DEBUG_TEST_FEATURES
            KeyC = KnownDeviceModels.AemAEM2034019000123TestKeyC;
#endif

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.WakeUpOpticalPort = true;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}