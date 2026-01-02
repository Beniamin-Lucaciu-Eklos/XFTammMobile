using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.HP
{
    public class HPMeterItaliaGsmDeviceModel : DeviceModel
    {
        public HPMeterItaliaGsmDeviceModel() :
            base(MdmServiceKind.Gas,
                TMManufacturer.HPMETER,
                DeviceModelKind.HpMeterGsm,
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
                    TammDeviceFieldModelParam.GAS_HOD,

                    // Batterie
                    TammDeviceFieldModelParam.BATTERY_0,
                    TammDeviceFieldModelParam.BATTERY_CHANGE,
                    TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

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
                    TammDeviceFieldModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    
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

                    // Nuova installazione & Gestione comunicazione
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN,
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
                    new UIModelParamInfo(UIModelParam.SN),
                    new UIModelParamInfo(UIModelParam.PDR),

                    // Firmware
                    new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                    new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),

                    // Data e ora
                    new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                    new UIModelParamInfo(UIModelParam.AUTO_DLS),
                    new UIModelParamInfo(UIModelParam.TIMEZONE),

                    // Parametri relativi alle fatturazioni
                    new UIModelParamInfo(UIModelParam.VB),
                    new UIModelParamInfo(UIModelParam.VE),
                    new UIModelParamInfo(UIModelParam.GAS_HOD),

                    // Batterie
                    new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_TIME),
                    new UIModelParamInfo(UIModelParam.BATTERY_0_CHANGE),
                    new UIModelParamInfo(UIModelParam.BATTERY_0_CHANGE_CAPACITY),
                    new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                    new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),

                    // Valvola
                    new UIModelParamInfo(UIModelParam.VALVE_STATE),
                    new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                    new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),

                    // Gestione valvola
                    new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                    new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                    new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                    new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                    new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                    new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),

                    // Nuova installazione & Gestione comunicazione
                    new UIModelParamInfo(UIModelParam.PIN),
                    new UIModelParamInfo(UIModelParam.APN),
                    new UIModelParamInfo(UIModelParam.APN_USN),
                    new UIModelParamInfo(UIModelParam.APN_PWD),
                    new UIModelParamInfo(UIModelParam.WAKE_UP1),
                    new UIModelParamInfo(UIModelParam.WAKE_UP_DURATION),

                    // Moduli radio
                    new UIModelParamInfo(UIModelParam.SAC_IP),
                    new UIModelParamInfo(UIModelParam.SAC_PORT),
                    new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                    new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                    new UIModelParamInfo(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                    
                    // Stato e diagnostica dispositivo
                    new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                    new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),

                    // Reset diagnostica
                    new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Lettura dati & Archivio
                    new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                    new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                    // Sostituzione batteria
                    new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                },
                new SequenceModelParam[]
                {
                    SequenceModelParam.SEQUENCE_IDENTIFICATION,
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_START_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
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
                    //DeviceActivityCode.FirmwareUpdate,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.BatteryChange,
            },
                TMSwFeatureCodes.Model_HpMeterItaliaGsm_X026,
                new Calibro[]
                {
                        Calibro.G1_6,
                        Calibro.G2_5,
                        Calibro.G4,
                        Calibro.G6,
                },
                new string[] { KnownDeviceModels.ManufacturerHPMeter })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseMetrologicalLogbookMaxEntriesPerRequest(3)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(3)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(3)
            .UseWakeUpDurationMinutes(5);

            SupportsVersioning = false;

            KeyT = KnownDeviceModels.HPMeterDefaultKeyT;
            KeyC = KnownDeviceModels.HPMeterDefaultKeyC;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}