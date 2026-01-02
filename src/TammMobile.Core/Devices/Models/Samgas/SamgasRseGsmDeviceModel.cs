using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Samgas
{
    public class SamgasRseGsmDeviceModel : DeviceModel
    {
        public SamgasRseGsmDeviceModel()
            : base(MdmServiceKind.Gas,
                TMManufacturer.SAMGAS,
                DeviceModelKind.SamgasRseGsm,
                TammMobileDeviceKind.GdM,
                TammMobileDeviceProtocolKind.Dlms,
                ProtocolVersion.DLMS_UNITS_IM_SAMGAS,
                MdmSecurityKeyKind.Installer.EnvelopInArray(),
                CommunicationProfile.Gprs,
                new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                    TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.DLS_BEGIN_END,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.GAS_HOD,
                    TammDeviceFieldModelParam.BATTERY_0,
                    TammDeviceFieldModelParam.BATTERY_1,
                    TammDeviceFieldModelParam.BATTERY_CHANGE,
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                    TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                    TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                    TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_MODE_DEPENDENT_SAMGAS,
                    TammDeviceFieldModelParam.SAC_PORT,
                    TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                    TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                    TammDeviceFieldModelParam.GSM_STATUS,
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.APN_PWD,
                    TammDeviceFieldModelParam.FW_M,
                    TammDeviceFieldModelParam.FW_NM,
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
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                    //ModelParam.DLMS_GLOBAL_SCRIPT,
                    TammDeviceFieldModelParam.FW_UPDATE,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                },
                new UIModelParamInfo[]
                {
                    new(UIModelParam.SN),
                    new(UIModelParam.PDR),
                    new(UIModelParam.CLOCK_DATE_TIME),
                    new(UIModelParam.AUTO_DLS),
                    new(UIModelParam.TIMEZONE),
                    new(UIModelParam.VB),
                    new(UIModelParam.VE),
                    new(UIModelParam.GAS_HOD),
                    new(UIModelParam.BATTERY_0_REMAINING_TIME),
                    new(UIModelParam.BATTERY_1_REMAINING_TIME),
                    new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                    new(UIModelParam.BATTERY_1_CHANGE),
                    new(UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                    new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                    new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                    new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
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
                    new(UIModelParam.APN),
                    new(UIModelParam.APN_USN),
                    new(UIModelParam.APN_PWD),
                    new(UIModelParam.SAC_IP),
                    new(UIModelParam.SAC_PORT),
                    new(UIModelParam.SAC_COMM_TEST),
                    new(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                    new(UIModelParam.WAKE_UP1),
                    new(UIModelParam.WAKE_UP_DURATION),
                    new(UIModelParam.LEAKAGE_TEST_FLOW),
                    new(UIModelParam.FW_METROLOGICAL),
                    new(UIModelParam.FW_NON_METROLOGICAL),
                    new(UIModelParam.UNITS_STATUS),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                    new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new(UIModelParam.METROLOGICAL_EVENT_RESET),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                    new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                    new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                    new(UIModelParam.FW_UPDATE_FILENAME),
                    new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                    new(UIModelParam.FW_UPDATE_HASHTAG),
                    new(UIModelParam.FW_UPDATE_KDL),
                    new(UIModelParam.FW_UPDATE_UNITS_MG),
                    new(UIModelParam.ENABLE_SAC_COMMUNICATION),
                    new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                    // Communication test
                    new(UIModelParam.RESULT_DETAIL_MESSAGE),
                },
                new SequenceModelParam[]
                {
                        SequenceModelParam.SEQUENCE_IDENTIFICATION,
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_GSM_DIGICOM_GATEWAY_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_GSM_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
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
                    DeviceActivityCode.LeakageTest,
                    DeviceActivityCode.ValveStateManagement,
                    DeviceActivityCode.FirmwareUpdate,
                    DeviceActivityCode.DataReadings,
                    DeviceActivityCode.AdvancedSettings,
                    DeviceActivityCode.BatteryChange,
                    DeviceActivityCode.TotalizersReadings,
                },
                TMSwFeatureCodes.Model_SamgasRseGsm_X017,
                new Calibro[]
                {
                    Calibro.G1_6,
                    Calibro.G2_5,
                    Calibro.G4,
                    Calibro.G6,
                },
                new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForToG6FiorentiniPP4Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookMaxEntriesPerRequest(7)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(7)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(7)
           .UseWakeUpDurationMinutes(5);

            SupportsVersioning = true;
            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            CommParameters.BaudRates = new uint[] { 9600 };

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class SamgasRseGsmFwDigicomDeviceModel : SamgasRseGsmDeviceModel
    {
        public SamgasRseGsmFwDigicomDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.Digicom;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
                new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    TammDeviceFieldModelParam.SAC_IP,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_DIGICOM_FW,
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_DIGICOM_FW,
                    TammDeviceFieldModelParam.WAKE_UP1_DIGICOM_FW,
                    TammDeviceFieldModelParam.VALVE_CLOSING,
                    TammDeviceFieldModelParam.VALVE_OPENING
                });
            _supportedUIParams.AddRange(
                 new UIModelParamInfo[]
                    {
                        new(UIModelParam.LEAKAGE_TEST_DURATION)
                    });

            UseMetrologicalLogbookProfileEntriesMaxCount(180);
        }
    }

    internal class SamgasRseGsmFwDigicom200OrLatestDeviceModel : SamgasRseGsmFwDigicomDeviceModel
    {
        public SamgasRseGsmFwDigicom200OrLatestDeviceModel() : base()
        {
            ModelVersion = DeviceModelVersionKind.DigicomFW200OrLatest;

            _supportedParams.Remove(TammDeviceFieldModelParam.VALVE_CLOSING);
            _supportedParams.Remove(TammDeviceFieldModelParam.VALVE_OPENING);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME);
        }
    }

    internal class SamgasRseGsmFiorentiniFwBaseDeviceModel : SamgasRseGsmDeviceModel
    {
        public SamgasRseGsmFiorentiniFwBaseDeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
               new TammDeviceFieldModelParam[]
               {
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.SAC_IP_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.APN_SAMGAS_GSM_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.WAKE_UP1,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
               });
            UseMetrologicalLogbookProfileEntriesMaxCount(500);
        }
    }

    internal class SamgasRseGsmFw301DeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw301DeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW301;
        }
    }

    internal class SamgasRseGsmFw302DeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw302DeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW302;
        }
    }

    internal class SamgasRseGsmFw500AndLatestDeviceModel : SamgasRseGsmFiorentiniFwBaseDeviceModel
    {
        public SamgasRseGsmFw500AndLatestDeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW500OrLatest;
        }
    }
}