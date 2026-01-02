using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitDn169DlmsDeviceModel : DeviceModel
    {
        public MetersitDn169DlmsDeviceModel() :
            base(MdmServiceKind.Gas,
                TMManufacturer.METERSIT,
                DeviceModelKind.MetersitDomusNext169Dlms,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Dlms,
                ProtocolVersion.DLMS_UNITS_MG_METERSIT,
                MdmSecurityKeyKind.Management.EnvelopInArray(),
                CommunicationProfile.RF,
                new TammDeviceFieldModelParam[]
                {
                    // Informazioni dispositivo
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.DISCO,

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
                    
                    // Misurazioni
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                   
                    // Valvola
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                    TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                    TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                    TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,

                    // Batterie
                    TammDeviceFieldModelParam.BATTERY_0,
                    TammDeviceFieldModelParam.BATTERY_1,

                    // Moduli radio
                    TammDeviceFieldModelParam.RADIO_MODULE,
                    TammDeviceFieldModelParam.RF_TX_ER_POWER,

                    // Stato diagnostica e dispositivo
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                    TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                    TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                    TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,

                    // Eventi
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,

                    //nuova installazione
                    TammDeviceFieldModelParam.RF_WAKE_UP1,
                    TammDeviceFieldModelParam.RF_WAKE_UP2,
                    TammDeviceFieldModelParam.RF_WAKE_UP3,
                    TammDeviceFieldModelParam.RF_WAKE_UP4,
                    TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,

                    //gestione comunicazione
                    TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                    TammDeviceFieldModelParam.RF_ORPHAN_COMMUTATION,

                    // Sicurezza
                    TammDeviceFieldModelParam.MG_FRAME_COUNTER,

                    TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,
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

                    // Parametri relativi alle fatturazioni
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.GAS_HOD),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
	                new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
                    // Valvola
                    new(UIModelParam.VALVE_STATE),
                    new(UIModelParam.VALVE_REMOTE_CONTROL),
                    new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                    new(UIModelParam.VALVE_ENABLE_PASSWORD),
                    new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                    new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                    new(UIModelParam.VALVE_REMOTE_RECONNECT),
                    new(UIModelParam.VALVE_CLOSURE_CAUSE),

                    // Batterie
                    new(UIModelParam.BATTERY_0_REMAINING_TIME),
                    new(UIModelParam.BATTERY_1_REMAINING_TIME),
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),

                    // Moduli radio
                    new(UIModelParam.PM1_TX_POWER),

                    // Stato diagnostica e dispositivo
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Eventi
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),

                    // nuova installazione
                    new(UIModelParam.WAKE_UP1),
                    new(UIModelParam.WAKE_UP2),
                    new(UIModelParam.WAKE_UP3),
                    new(UIModelParam.WAKE_UP4),
                    new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                    new(UIModelParam.PM1_AFFILIATION_METERSIT),

                    //gestione comunicazione
                    new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                    new(UIModelParam.PM1_ORFANO),
                    new(UIModelParam.PM1_PUSH_METERSIT),

                    // Warnings
                    new(UIModelParam.WARNING_BATTERY_CHANGE_NO_OPERATION_NEEDED),
                },
                new SequenceModelParam[]
                {
                    SequenceModelParam.SEQUENCE_IDENTIFICATION,
                    SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METERSIT_DN,//check
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_TOTALIZERS_READINGS_DOWNLOAD_DLMS,

                },
                new DeviceActivityCode[]
                {
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.CommunicationManagement,
                    DeviceActivityCode.ValveManagement,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.PushData,
                    DeviceActivityCode.ValveStateManagement,
                    DeviceActivityCode.ReadDiagnostics,
                    DeviceActivityCode.TotalizersReadings,
                },
                TMSwFeatureCodes.Model_MetersitDomusNext169Dlms_X038,
                new Calibro[]
                {
                    Calibro.G4,
                    Calibro.G6,
                    Calibro.G10,
                    Calibro.G16,
                    Calibro.G25
                    },
                    new string[] { KnownDeviceModels.ManufacturerMetersit })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
           .UseMetrologicalLogbookMaxEntriesPerRequest(5)
           .UseEventLogbookMaxEntriesPerRequest(5)
           .UseDailyLoadProfileMaxEntriesPerRequest(5)
           .UseWakeUpDurationMinutes(3)
           .UseKeepAlive(
                interval: TimeSpan.FromMilliseconds(7000), 
                exclusiveAccessDelay: TimeSpan.FromMilliseconds(2000),
                schedulerMaxExecutionTime: TimeSpan.FromMinutes(15), 
                maxFailedJobRetries: 5);
            
            SupportsVersioning = false;

#if DEBUG_TEST_FEATURES
            //KeyC = KnownDeviceModels.MetersitMTSB034100856900TestKeyC;
            KeyC = KnownDeviceModels.MetersitMTSB037101545647TestKeyC;
#endif
            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}
