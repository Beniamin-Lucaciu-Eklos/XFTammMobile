using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Samgas
{
    public class SamgasRse169DeviceModel : DeviceModel
    {
        public SamgasRse169DeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.SAMGAS,
                  DeviceModelKind.SamgasRse169,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM_SAMGAS,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.RF,
                  new TammDeviceFieldModelParam[]
                  {
                      TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.DISCO,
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
                      TammDeviceFieldModelParam.RADIO_MODULE,
                      TammDeviceFieldModelParam.RF_ORPHAN_COMMUTATION,
                      TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.RF_AFFILIATION,
                      TammDeviceFieldModelParam.RF_PUSH,
                      TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                      TammDeviceFieldModelParam.RF_AFFILIATION_PARAMS,
                      TammDeviceFieldModelParam.RF_TX_ER_POWER,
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
                      TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.RF_LOGBOOK_RESET,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
		              //ModelParam.DLMS_GLOBAL_SCRIPT,
                      TammDeviceFieldModelParam.FW_UPDATE,
                  },
                  new UIModelParamInfo[]
                  {
                      new(UIModelParam.SN),
                      new(UIModelParam.PDR),
                      new(UIModelParam.DISCO_DLMS),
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
                      new(UIModelParam.RADIO_MODULE),
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP2),
                      new(UIModelParam.WAKE_UP3),
                      new(UIModelParam.WAKE_UP4),
                      new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                      new(UIModelParam.PM1_AFFILIATION),
                      new(UIModelParam.PM1_PUSH),
                      new(UIModelParam.PM1_TX_POWER),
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
                      new(UIModelParam.FW_UPDATE_UNITS_MG),
                      //new(UIModelParam.FW_UPDATE_UNITS_IM),
                      new(UIModelParam.FW_UPDATE_FILENAME),
                      new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      //new(UIModelParam.PM1_INSTALLATION_MODE),
                      new(UIModelParam.FW_UPDATE_HASHTAG),
                      new(UIModelParam.FW_UPDATE_KDL),
                      new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                      new(UIModelParam.PM1_ORFANO),
                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_AFFILIATION_SAMGAS_169_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_169_DLMS_UNITS,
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
                      DeviceActivityCode.PM1Affiliation,
                      DeviceActivityCode.PushData,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.FirmwareUpdate,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.TotalizersReadings,
#if DEBUG_TEST_FEATURES
                      DeviceActivityCode.VolumesAlignment,
#endif
                  },
                  TMSwFeatureCodes.Model_SamgasRse169_X018,
                  new Calibro[]
                  {
                      Calibro.G1_6,
                      Calibro.G2_5,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForToG6FiorentiniPM1Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
            .UseType("03")
            .UseVersion("00")
            .UseMetrologicalLogbookProfileEntriesMaxCount(180)
            .UseMetrologicalLogbookMaxEntriesPerRequest(7)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(7)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(7)
            .UseWakeUpDurationMinutes(5);

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            SupportsVersioning = true;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class SamgasRse169FwDigicomDeviceModel : SamgasRse169DeviceModel
    {
        public SamgasRse169FwDigicomDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.Digicom;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_DIGICOM_FW,
                TammDeviceFieldModelParam.VALVE_CLOSING,
                TammDeviceFieldModelParam.VALVE_OPENING
            });
            _supportedUIParams.AddRange(
            new UIModelParamInfo[]
            {
                new(UIModelParam.LEAKAGE_TEST_DURATION)
            });
            MetrologicalLogbookProfileEntriesMaxCount = 180;
        }
    }

    internal class SamgasRse169FwDigicom300OrLatestDeviceModel : SamgasRse169DeviceModel
    {
        public SamgasRse169FwDigicom300OrLatestDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.DigicomFW300OrLatest;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_DIGICOM_FW,
                TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
            });
            _supportedUIParams.AddRange(
            new UIModelParamInfo[]
            {
                new(UIModelParam.LEAKAGE_TEST_DURATION)
            });
            MetrologicalLogbookProfileEntriesMaxCount = 180;
        }
    }

    internal class SamgasRse169FiorentiniFwBaseDeviceModel : SamgasRse169DeviceModel
    {
        public SamgasRse169FiorentiniFwBaseDeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW,
                TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW,
                TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
            });
            MetrologicalLogbookProfileEntriesMaxCount = 500;
        }
    }

    internal class SamgasRse169Fw400DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw400DeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW400;
            _supportedParams.Remove(TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD);
            RemoveUIModelParam(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD);
        }
    }

    internal class SamgasRse169Fw401DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw401DeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW401;
        }
    }

    internal class SamgasRse169Fw402DeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw402DeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW402;
        }
    }

    internal class SamgasRse169Fw601OrLatestDeviceModel : SamgasRse169FiorentiniFwBaseDeviceModel
    {
        public SamgasRse169Fw601OrLatestDeviceModel()
        {
            ModelVersion = DeviceModelVersionKind.FW601OrLatest;
        }
    }
}