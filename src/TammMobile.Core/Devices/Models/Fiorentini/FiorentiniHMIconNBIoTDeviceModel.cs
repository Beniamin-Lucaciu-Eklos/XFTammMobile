using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniHMIconNBIoTDeviceModel : DeviceModel
    {
        public FiorentiniHMIconNBIoTDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniHMIconNBIoT,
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
                      
                      // Batterie
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_1,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,

                      // Moduli radio
                      TammDeviceFieldModelParam.LTE_QOS_MONITORING_UNITS_13,

                      // Stato della rete
                      TammDeviceFieldModelParam.PP4_NETWORK_STATUS,

                      // Stato e diagnostica dispositivo
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.IM_SETUP,

                      // NUOVA INSTALLAZIONE
                      // Push scheduler
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SAMGAS_WITH_FIORENTINI_FW,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_AND_CLOSED_VALVE_SETTINGS_SAMGAS_WITH_FIORENTINI_FW,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,

                      // Impostazioni sim
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.PLMN_UNITS_13,

                      // Impostazioni di rete
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.APN_USN_PWD_FIORENTINI_NBIOT,

                      // impostazioni comunicazione
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                      TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA,
                      TammDeviceFieldModelParam.SAC_PORT,
                      TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM,
                      TammDeviceFieldModelParam.NBIOT_STATUS_FIORENTINI,

                      // RESET DIAGNOSTICA
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,

                      // LETTURA DATI
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS_UNITS_13,
                      TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_UNITS_13,
                      TammDeviceFieldModelParam.QB_TRACE_DOWNLOADABLE_RECORDS_UNITS_13,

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
                      new UIModelParamInfo(UIModelParam.SN),
                      new UIModelParamInfo(UIModelParam.PDR),
                      new UIModelParamInfo(UIModelParam.KEYC),

                      // Firmware
                      new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),

                      // Data e ora
                      new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                      new UIModelParamInfo(UIModelParam.AUTO_DLS),
                      new UIModelParamInfo(UIModelParam.TIMEZONE),

                      // Parametri relativi alla fatturazione
                      new UIModelParamInfo(UIModelParam.VB),
                      new UIModelParamInfo(UIModelParam.VE),
                      new UIModelParamInfo(UIModelParam.GAS_HOD),

                      // Batterie
                      new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                      new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Moduli radio
                      new UIModelParamInfo(UIModelParam.LTE_RSRP),
                      new UIModelParamInfo(UIModelParam.LTE_RSRQ),

                      // Stato della rete
                      new UIModelParamInfo(UIModelParam.PP4_MODEM_STATUS),//NETWORK_STATUS_MODEM_STATE
                      new UIModelParamInfo(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),//NETWORK_STATUS_CONNECTION_STATE
                      new UIModelParamInfo(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                      new UIModelParamInfo(UIModelParam.NETWORK_STATUS_STRATEGY),
                      new UIModelParamInfo(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),

                      // Stato e diagnostica dispositivo
                      new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new UIModelParamInfo(UIModelParam.IM_SETUP),

                      // IMPOSTAZIONI -> NUOVA INSTALLAZIONE
                      new UIModelParamInfo(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                      new UIModelParamInfo(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                      new UIModelParamInfo(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),

                      // Impostazioni sim
                      new UIModelParamInfo(UIModelParam.PIN),
                      new UIModelParamInfo(UIModelParam.PLMN),
                      
                      // Impostazioni di rete
                      new UIModelParamInfo(UIModelParam.APN),
                      new UIModelParamInfo(UIModelParam.APN_USN),
                      new UIModelParamInfo(UIModelParam.APN_PWD),
                      
                      // Impostazioni comunicazione
                      new UIModelParamInfo(UIModelParam.SAC_IP),
                      new UIModelParamInfo(UIModelParam.SAC_PORT),
                      // Communication test
                      new UIModelParamInfo(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                      new UIModelParamInfo(UIModelParam.MONITORING_COMMUNICATION_DATA),
                      new UIModelParamInfo(UIModelParam.RESULT_DETAIL_MESSAGE_FIORENTINI_HM_ICON_NBIOT),

                        
                      // RESET DIAGNOSTICA
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      // LETTURA DATI
                      new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.HOURLY_TRACE_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.HOURLY_TRACE_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                      // SOSTITUZIONE BATTERIA
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Aggiornamento FW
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
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_NBIOT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_NBIOT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_DLMS_UNITS_13,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.FirmwareUpdate,
                  },
                  TMSwFeatureCodes.Model_FiorentiniHMIconNBIoT_X022,
                  new Calibro[]
                  {
                      Calibro.G10,
                      Calibro.G16,
                      Calibro.G25
                  },
                  new string[] { KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG6ToG40FiorentiniDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG40FiorentiniDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseMetrologicalLogbookMaxEntriesPerRequest(10)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(10)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(10)
            .UseHourlyLoadProfileMaxEntriesPerRequest(10)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = false;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            CommParameters.BaudRates = new uint[] { 9600 };

            DefaultScaler = 0.01d;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 2;
        }
    }
}