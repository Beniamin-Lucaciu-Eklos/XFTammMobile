using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniSSMIconNBIoTDeviceModel : DeviceModel
    {
        public FiorentiniSSMIconNBIoTDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniSsmIconNBIoT,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.NBIoT,
                  new TammDeviceFieldModelParam[]
                  {
                      // Informazioni dispositivo
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,

                      // Firmware
                      TammDeviceFieldModelParam.FW_M,
                      TammDeviceFieldModelParam.FW_NM,
                      TammDeviceFieldModelParam.FW_UPDATE,

                      // Data e ora
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,

                      // Parametri relativi alle fatturazioni
                      TammDeviceFieldModelParam.VB_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER,
                      TammDeviceFieldModelParam.GAS_HOD,

                      // Valvola
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      
                      // Batterie
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_1,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,

                      // Moduli radio
                      TammDeviceFieldModelParam.LTE_QOS_MONITORING,
                      TammDeviceFieldModelParam.LTE_ECL_MONITORING,

                      // Stato della rete
                      TammDeviceFieldModelParam.PP4_NETWORK_STATUS,

                      // Stato e diagnostica dispositivo
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // NUOVA INSTALLAZIONE
                      // Push scheduler
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,
                      // Impostazioni sim
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.PLMN,
                      // Impostazioni di rete
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.APN_USN_PWD_NBIOT,
                      TammDeviceFieldModelParam.APN_PWD,
                      // impostazioni comunicazione
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                      TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA,
                      TammDeviceFieldModelParam.SAC_PORT,

                      //GESTIONE VALVOLA
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                      TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,

                      // RESET DIAGNOSTICA
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,

                      // LETTURA DATI
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,

                      // IMPOSTAZIONI AVANZATE
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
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

                      // Batterie
                      new (UIModelParam.BATTERY_0_REMAINING_TIME),
                      new (UIModelParam.BATTERY_1_REMAINING_TIME),
                      new (UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new (UIModelParam.BATTERY_1_CHANGE),
                      new (UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                      new (UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new (UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Moduli radio
                      new (UIModelParam.LTE_ECL),
                      new (UIModelParam.LTE_RSRP),
                      new (UIModelParam.LTE_RSRQ),

                      // Stato della rete
                      new (UIModelParam.PP4_MODEM_STATUS),
                      new (UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),
                      new (UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                      new (UIModelParam.NETWORK_STATUS_STRATEGY),
                      new (UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                      
                      // Stato e diagnostica dispositivo
                      new (UIModelParam.UNITS_STATUS),
                      new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new (UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new (UIModelParam.IM_SETUP),

                      // IMPOSTAZIONI -> NUOVA INSTALLAZIONE
                      new (UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                      new (UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                      new (UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),

                      // Impostazioni sim
                      new (UIModelParam.PIN),
                      new (UIModelParam.PLMN_UNITS_12_OR_LATEST),
                      // Impostazioni di rete
                      new (UIModelParam.APN),
                      new (UIModelParam.APN_USN),
                      new (UIModelParam.APN_PWD),
                      // Impostazioni comunicazione
                      new (UIModelParam.SAC_IP),
                      new (UIModelParam.SAC_PORT),
                      // Communication test
                      new (UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                      new (UIModelParam.MONITORING_COMMUNICATION_DATA),
                      new (UIModelParam.RESULT_DETAIL_MESSAGE),

                      // GESTIONE VALVOLA
                      new (UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new (UIModelParam.VALVE_ENABLE_PASSWORD),
                      new (UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new (UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new (UIModelParam.VALVE_REMOTE_RECONNECT),

                      // RESET DIAGNOSTICA
                      new (UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new (UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),

                      // LETTURA DATI
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                      new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),

                      //FW update
                      new(UIModelParam.FW_UPDATE_FILENAME),
                      new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      new(UIModelParam.FW_UPDATE_HASHTAG),
                      new(UIModelParam.FW_UPDATE_KDL),
                      new(UIModelParam.FW_UPDATE_UNITS_MG),

                      // SOSTITUZIONE BATTERIA
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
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
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_NBIOT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_BATTERY_1_CHANGE_CAPACITY,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_NBIOT_DLMS_UNITS,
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
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.FirmwareUpdate,
                      DeviceActivityCode.TotalizersReadings,
                  },
                  TMSwFeatureCodes.Model_FiorentiniSsmIconNBIoT_X023,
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
            .UseMetrologicalLogbookMaxEntriesPerRequest(5)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(5)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(5)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = false;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            CommParameters.BaudRates = new uint[] { 9600 };

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}