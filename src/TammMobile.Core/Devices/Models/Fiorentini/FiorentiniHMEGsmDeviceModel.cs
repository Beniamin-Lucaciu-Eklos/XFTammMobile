using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniHMEGsmDeviceModel : DeviceModel
    {
        public FiorentiniHMEGsmDeviceModel() :
            base(MdmServiceKind.Gas,
                TMManufacturer.FIORENTINI,
                DeviceModelKind.FiorentiniHmeGsm,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Dlms,
                ProtocolVersion.DLMS_UNITS_IM,
                MdmSecurityKeyKind.Installer.EnvelopInArray(),
                CommunicationProfile.Gprs,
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
                    TammDeviceFieldModelParam.AUTO_DLS,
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

                    // Misure
                    TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,

                    // Valvola
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,

                    // Gestione valvola
                    TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                    TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                    TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                    
                    // Moduli radio
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                    TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                    TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                    TammDeviceFieldModelParam.GSM_STATUS,

                    // Stato e diagnostica dispositivo
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.IM_SETUP,     

                    // Nuova installazione & Gestione comunicazione
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN_PWD,
                    TammDeviceFieldModelParam.APN_PWD,
                    TammDeviceFieldModelParam.WAKE_UP1,
                    TammDeviceFieldModelParam.SAC_IP,
                    TammDeviceFieldModelParam.SAC_PORT,

                    // Reset diagnostica
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,

                    // Lettura dati & Archivio
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,      

                    // Impostazioni avanzate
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

                    // Parametri relativi alle fatturazioni
                    new (UIModelParam.VB),
                    new (UIModelParam.VE),
                    new (UIModelParam.GAS_HOD),

                    // Batterie
                    new (UIModelParam.BATTERY_0_REMAINING_TIME),
                    new (UIModelParam.BATTERY_1_REMAINING_TIME),
                    new (UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                    new (UIModelParam.BATTERY_1_CHANGE),
                    new (UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                    new (UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),

                    // Misure
                    new (UIModelParam.T_CELSIUS),

                    // Valvola
                    new (UIModelParam.VALVE_STATE),
                    new (UIModelParam.VALVE_REMOTE_CONTROL),
                    new (UIModelParam.VALVE_CLOSURE_CAUSE),

                    // Gestione valvola
                    new (UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                    new (UIModelParam.VALVE_ENABLE_PASSWORD),
                    new (UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                    new (UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new (UIModelParam.VALVE_REMOTE_RECONNECT),

                    // Nuova installazione & Gestione comunicazione
                    new (UIModelParam.PIN),
                    new (UIModelParam.APN),
                    new (UIModelParam.APN_USN),
                    new (UIModelParam.APN_PWD),
                    new (UIModelParam.WAKE_UP1),
                    new (UIModelParam.RESULT_DETAIL_MESSAGE),

                    // Moduli radio
                    new (UIModelParam.SAC_IP),
                    new (UIModelParam.SAC_PORT),
                    new (UIModelParam.SAC_COMM_TEST),
                    new (UIModelParam.ENABLE_SAC_COMMUNICATION),
                    new (UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                    
                    // Stato e diagnostica dispositivo
                    new (UIModelParam.UNITS_STATUS),
                    new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new (UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new (UIModelParam.IM_SETUP),

                    // Reset diagnostica
                    new (UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Lettura dati & Archivio
                    new (UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new (UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new (UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new (UIModelParam.METROLOGICAL_EVENT_RESET),
                    new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new (UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                    // Sostituzione batteria
                    new (UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                    new (UIModelParam.PENDING_ACTIVITY_COUNTDOWN_ENDING_CAPABILITY),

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
                    SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_HME_GSM_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_GSM_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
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
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.FirmwareUpdate,
                },
                TMSwFeatureCodes.Model_FiorentiniHmeGsm_X016,
                new Calibro[]
                {
                    Calibro.G10,
                    Calibro.G16
                },
                new string[] { KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG6ToG40FiorentiniDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFromG40FiorentiniDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device)
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseMetrologicalLogbookMaxEntriesPerRequest(7)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(7)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(7)
            .UseWakeUpDurationMinutes(5);

            SupportsVersioning = false;
            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            CommParameters.BaudRates = new uint[] { 9600 };

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}