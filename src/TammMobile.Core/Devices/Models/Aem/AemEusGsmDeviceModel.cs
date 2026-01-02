using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Aem
{
    public class AemEusGsmDeviceModel : DeviceModel
    {
        public AemEusGsmDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.AEM,
                  DeviceModelKind.AemEusGsm,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_MG_AEM,
                  MdmSecurityKeyKind.Management.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                      // Informazioni dispositivo
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,

                      // Firmware
                      TammDeviceFieldModelParam.FW_M_ASCII,
                      TammDeviceFieldModelParam.FW_NM_ASCII,

                      // Data e ora
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
                      TammDeviceFieldModelParam.TIMEZONE,

                      // Parametri relativi alle fatturazioni
                      TammDeviceFieldModelParam.VB_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER,
                      TammDeviceFieldModelParam.GAS_HOD_AEM_EUS,

                      // Batterie
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,
                      TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

                      // Valvola
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

                      // Nuova installazione & Gestione comunicazione
                      TammDeviceFieldModelParam.APN,
                      TammDeviceFieldModelParam.APN_USN_PWD,
                      TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.PIN,
                      TammDeviceFieldModelParam.SAC_IP,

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
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                  },
                  new UIModelParamInfo[]
                  {
                      // Informazioni dispositivo
                      new (UIModelParam.SN),
                      new (UIModelParam.PDR),

                      // Firmware
                      new (UIModelParam.FW_METROLOGICAL),
                      new (UIModelParam.FW_NON_METROLOGICAL),

                      // Data e ora
                      new (UIModelParam.CLOCK_DATE_TIME),
                      new (UIModelParam.AUTO_DLS),
                      new (UIModelParam.TIMEZONE),

                      // Parametri relativi alla fatturazione
                      new (UIModelParam.VB),
                      new (UIModelParam.VE),
                      new (UIModelParam.GAS_HOD),

                      // Valvola
                      new (UIModelParam.VALVE_STATE),
                      new (UIModelParam.VALVE_CLOSURE_CAUSE),
                      new (UIModelParam.VALVE_REMOTE_CONTROL),
                      new (UIModelParam.LEAKAGE_TEST_DURATION),
                      new (UIModelParam.LEAKAGE_TEST_FLOW),
                      new (UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new (UIModelParam.VALVE_REMOTE_RECONNECT),
                      new (UIModelParam.VALVE_REMOTE_DISCONNECT),

                      // Batterie
                      new (UIModelParam.BATTERY_0_REMAINING_TIME),
                      new (UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                      new (UIModelParam.BATTERY_CHANGE_AEM_EUS_GSM),

                      // Network status
                      //new (UIModelParam.RADIO_MODULE),
                      //new (UIModelParam.PM1_ORFANO),
                      //new (UIModelParam.PM1_TX_POWER),

                      // Nuova installazione e Comunicazione
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),
                      new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                      new(UIModelParam.PIN),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      //new(UIModelParam.WAKE_UP1),
                      //new(UIModelParam.WAKE_UP2),
                      //new(UIModelParam.WAKE_UP3),
                      //new(UIModelParam.WAKE_UP4),
                      //new(UIModelParam.PM1_AFFILIATION),
                      //new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),

                      // Eventi e Consumi giornalieri
                      new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new (UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new (UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new (UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new (UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                      // UniTS status and diagnostic
                      new (UIModelParam.UNITS_STATUS),
                      new (UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_GSM_DLMS_UNITS, //To check...
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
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
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.TotalizersReadings,
                      DeviceActivityCode.AdvancedSettings,
                  },
                  TMSwFeatureCodes.Model_AemEusGsm_X001,
                  new Calibro[]
                  {
                      Calibro.G4,
                  },
                  new string[] { KnownDeviceModels.ManufacturerAEM })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(180)
            .UseMetrologicalLogbookMaxEntriesPerRequest(3)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(13)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = false;

#if DEBUG_TEST_FEATURES
            KeyC = KnownDeviceModels.AemAEM2034116900377TestKeyC;
#endif

            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.WakeUpOpticalPort = true;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}
