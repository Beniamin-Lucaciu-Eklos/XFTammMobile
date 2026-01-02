using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.Devices.Models.Metersit
{
    public class MetersitCINBIoTDlms13DeviceModel : DeviceModel
    {
        public MetersitCINBIoTDlms13DeviceModel()
            : base(MdmServiceKind.Gas,
                TMManufacturer.METERSIT,
                DeviceModelKind.MetersitCINBIoTDlms13,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Dlms,
                ProtocolVersion.DLMS_UNITS_MG_METERSIT,
                MdmSecurityKeyKind.Management.EnvelopInArray(),
                CommunicationProfile.NBIoT,
                new TammDeviceFieldModelParam[]
                {
                    // Generali
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.DLS_BEGIN_END,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.GAS_HOD,
                    TammDeviceFieldModelParam.FW_M_ASCII,
                    TammDeviceFieldModelParam.FW_NM_ASCII,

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

                    // Batterie
                    TammDeviceFieldModelParam.BATTERY_0,
                    TammDeviceFieldModelParam.BATTERY_CHANGE,
                    TammDeviceFieldModelParam.BATTERY_CHANGE_RESET,

                    // Parametri relativi alle fatturazioni
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.GAS_HOD,
                    
                    // Comunicazione
                    TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                    TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                    TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                    TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,

                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE,
                    TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,

                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE,
                    TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS,

                    TammDeviceFieldModelParam.LTE_QOS_MONITORING_UNITS_13,
                    TammDeviceFieldModelParam.LTE_ECL_MONITORING,
                    TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA,
                    TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                    TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                    TammDeviceFieldModelParam.PP4_NETWORK_STATUS,
                    TammDeviceFieldModelParam.PLMN_UNITS_13,
                    TammDeviceFieldModelParam.PIN_NBIOT,
                    TammDeviceFieldModelParam.APN_NBIOT,
                    TammDeviceFieldModelParam.APN_USN_PWD_NBIOT,
                    TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS,
                    TammDeviceFieldModelParam.MANUAL_COMMUNICATION,
                    TammDeviceFieldModelParam.GSM_STATUS,
                    TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM,

                    // Lettura dati
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS_METERSIT_CI_NBIOT,
                    TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_METERSIT_CI_NBIOT,
                    TammDeviceFieldModelParam.QB_TRACE_DOWNLOADABLE_RECORDS_METERSIT_CI_NBIOT,

                    // Eventi
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET_METERSIT_NBIOT,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET_METERSIT_NBIOT,//??

                    // Sicurezza
                    TammDeviceFieldModelParam.MG_FRAME_COUNTER,

                    TammDeviceFieldModelParam.KEEP_COMMUNICATION_ALIVE,
                },
                new UIModelParamInfo[] {
                    // Informazioni dispositivo
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),

                    // Firmware
                    new(UIModelParam.FW_METROLOGICAL),
                    new(UIModelParam.FW_NON_METROLOGICAL),

                    // Data e ora
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.AUTO_DLS),
                    new(UIModelParam.TIMEZONE),

                    // Batteries
                    new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                    new(UIModelParam.BATTERY_0_REMAINING_TIME),
                    new(UIModelParam.BATTERY_0_CHANGE),
                    new(UIModelParam.BATTERY_0_CHANGE_CAPACITY),
                    new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                    new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                    // Parametri relativi alle fatturazioni
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.GAS_HOD),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),

                    // Stato diagnostica e dispositivo
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_GATEWAY),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_CTR),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                    // Communication
                    new(UIModelParam.SAC_IP),
                    new(UIModelParam.SAC_PORT),
                    new(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE),
                    new(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE),
                    new(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE),
                    new(UIModelParam.LTE_RSRP),
                    new(UIModelParam.LTE_RSRQ),
                    new(UIModelParam.LTE_ECL),
                    new(UIModelParam.PLMN),
                    new(UIModelParam.PIN),
                    new(UIModelParam.APN),
                    new(UIModelParam.APN_USN),
                    new(UIModelParam.APN_PWD),
                    new(UIModelParam.PP4_MODEM_STATUS),
                    new(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),
                    new(UIModelParam.NETWORK_STATUS_STRATEGY),
                    new(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                    new(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),
                    new(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS),
                    new(UIModelParam.MONITORING_COMMUNICATION_DATA),
                    new(UIModelParam.RESULT_DETAIL_MESSAGE),

                    // Lettura dati
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new(UIModelParam.HOURLY_TRACE_DOWNLOAD_RECORDS),
                    new(UIModelParam.HOURLY_TRACE_DOWNLOADED_RECORDS),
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
                    SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_NBIOT_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                    SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_DLMS_METERSIT_CI_NBIOT,
                    SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                },
                new DeviceActivityCode[]
                {
                    DeviceActivityCode.Installation,
                    DeviceActivityCode.CommunicationManagement,
                    DeviceActivityCode.CommunicationTest,
                    DeviceActivityCode.DiagnosticsReset,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.PushData,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.ReadDiagnostics,
                },
                TMSwFeatureCodes.Model_MetersitCINBIoTDlms13_X063,
                new Calibro[]
                {
                    Calibro.G10,
                    Calibro.G16,
                    Calibro.G25,
                    Calibro.G40
                },
                new string[] { KnownDeviceModels.ManufacturerMetersit })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device)
           .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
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
            KeyC = KnownDeviceModels.MetersitCI13MTSB033D20053847TestKeyC;
#endif
            CommParameters.BaudRates = new uint[] { 9600 };
            CommParameters.SkipReleaseAssociation = true;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
        }
    }
}
