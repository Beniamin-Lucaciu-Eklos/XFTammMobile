using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniSSMIcon250LTEDeviceModel : DeviceModel
    {
        public FiorentiniSSMIcon250LTEDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniSsmIcon250Lte,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM_SSM_ICON_250_LTE,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.NBIoT,
                  new TammDeviceFieldModelParam[]
                  {
                      //General
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.FW_M,
                      TammDeviceFieldModelParam.FW_NM,
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,

                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.PRESSURE_INSTANTANEOUS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.PROVER_PULSE_DURATION_WITH_KEYC,

                      //UNITS Status
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,

                      //Battery
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_1,

                      //Valve
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                      TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                      TammDeviceFieldModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,

                      //Measure
                      TammDeviceFieldModelParam.VB_TOTALIZER,
                      TammDeviceFieldModelParam.VE_TOTALIZER,
                      TammDeviceFieldModelParam.GAS_HOD,
                      //TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      //TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS_FIORENTINI_SSM_ICON250_LTE,

                      //Communication
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.PLMN,
                      TammDeviceFieldModelParam.GSM_STATUS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_1_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_2_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.PUSH_SCHEDULER_3_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_1_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_2_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.PUSH_SETTINGS_3_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.NBIOT_MODE_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.COMMUNICATION_MODULE_PAIRING_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.COMMUNICATION_PRIORITY_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.COMMUNICATION_BANDS_SETUP_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.MANUAL_COMMUNICATION,

                      //Metrological events
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,

                      //Not metrological events
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                      
                      //Alarms
                      TammDeviceFieldModelParam.ALARM_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.ALARM_EVENT_DOWNLOADABLE_RECORDS_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.ALARM_EVENT_STORAGE_MAX_DEPTH_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.ALARM_EVENT_CURRENT_COUNTER_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE,
                      
                      //FW update
                      //TammDeviceFieldModelParam.FW_UPDATE,

                      //Security
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.MG_SECURITY_KEYS_CHANGE_FIORENTINI_SSM_ICON250_LTE,
                      TammDeviceFieldModelParam.IM_SECURITY_KEYS_CHANGE_FIORENTINI_SSM_ICON250_LTE,
                  },
                  new UIModelParamInfo[]
                  {
                      //General
                      new (UIModelParam.SN),
                      new (UIModelParam.PDR),
                      new (UIModelParam.CLOCK_DATE_TIME),
                      new (UIModelParam.TIMEZONE),
                      new (UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.FW_METROLOGICAL),
                      new (UIModelParam.FW_NON_METROLOGICAL),
                      new (UIModelParam.P_PSI),
                      new (UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      //UNITS Status
                      new (UIModelParam.UNITS_STATUS),

                      //Battery
                      new (UIModelParam.BATTERY_0_REMAINING_TIME),
                      new (UIModelParam.BATTERY_1_REMAINING_TIME),

                      //Valve
                      new (UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new (UIModelParam.VALVE_REMOTE_RECONNECT),
                      new (UIModelParam.VALVE_LAST_CLOSURE_CAUSE_SSM_ICON250_LTE),
                      new (UIModelParam.VALVE_REMOTE_CONTROL),
                      new (UIModelParam.VALVE_STATE),
                      new (UIModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD_WRITE_ONLY_WITH_KEYC),
                      new (UIModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),

                      //Measure
                      new (UIModelParam.VB),
                      new (UIModelParam.VE),
                      new (UIModelParam.GAS_HOD),
                      //new (UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      //new (UIModelParam.DAILY_TOTALIZER_TEMPLATE_FIORENTINI_SSM_ICON250_LTE),

                      //Communication
                      new (UIModelParam.APN),
                      new (UIModelParam.PIN),
                      new (UIModelParam.SAC_IP),
                      new (UIModelParam.SAC_PORT),
                      new (UIModelParam.PLMN_UNITS_12_OR_LATEST),
                      new (UIModelParam.PUSH_SCHEDULER_1),
                      new (UIModelParam.PUSH_SCHEDULER_2),
                      new (UIModelParam.PUSH_SCHEDULER_3),
                      new (UIModelParam.PP_NETWORK_COMMUNICATION_STATUS_FIORENTINI_SSM_ICON_250_LTE),
                      new (UIModelParam.NBIOT_MODE_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.COMMUNICATION_MODULE_PAIRING_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.COMMUNICATION_MODULE_CURRENT_PAIRING_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.COMMUNICATION_BANDS_SETUP_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.SAC_COMM_TEST_FIORENTINI_SSM_ICON250_LTE),
                      new (UIModelParam.COMMUNICATION_PRIORITY_FIORENTINI_SSM_ICON250_LTE),

                      // Communication test
                      new (UIModelParam.RESULT_DETAIL_MESSAGE),

                      //Metrological events
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_RESET),

                      //Not metrological events
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),

                      //Alarms
                      new (UIModelParam.ALARM_EVENT_DOWNLOADABLE_RECORDS),
                      new (UIModelParam.ALARM_EVENT_DOWNLOADED_RECORDS),
                      new (UIModelParam.ALARM_EVENT_DOWNLOAD_RECORDS),
                      new (UIModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE),

                      //FW update
                      //new (UIModelParam.FW_UPDATE_FILENAME),
                      //new (UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      //new (UIModelParam.FW_UPDATE_HASHTAG),
                      //new (UIModelParam.FW_UPDATE_KDL),
                      //new (UIModelParam.FW_UPDATE_UNITS_MG),

                      //Security
                      new (UIModelParam.DEVICE_SECURITY_KEYS_CHANGE),
                      new (UIModelParam.PROVER_PULSE_DURATION_WITH_KEYC),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ALARM_MASK_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_DLMS_UNITS,
                      //SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DAILY_TOTALIZERS_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_NON_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ALARM_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_FIORENTINI_SSM_ICON250,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.AlarmManagement,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      //DeviceActivityCode.FirmwareUpdate,
                  },
                  TMSwFeatureCodes.Model_FiorentiniSsmIcon250Lte_X024,
                  new Calibro[]
                  {
                      Calibro.G1_6,
                      Calibro.G2_5,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerFiorentini, KnownDeviceModels.ManufacturerFiorentini })
        {
             AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniSsmIcon250LteDevice)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(500)
            .UseMetrologicalLogbookMaxEntriesPerRequest(5)
            .UseEventLogbookProfileEntriesMaxCount(500)
            .UseEventLogbookMaxEntriesPerRequest(5)
            .UseDailyLoadProfileEntriesMaxCount(180)
            .UseDailyLoadProfileMaxEntriesPerRequest(1)
            .UseAlarmLogbookProfileEntriesMaxCount(500)
            .UseAlarmLogbookMaxEntriesPerRequest(5)
            .UseWakeUpDurationMinutes(3);

            CommParameters.SkipReleaseAssociation = false;
            CommParameters.AfterConnectionDelay = TimeSpan.FromMilliseconds(2000);
            CommParameters.FirstHdlcConnectionTimeout = TimeSpan.FromMilliseconds(500);

            SupportsVersioning = true;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
            MeasurementSystem = DeviceMeasurementSystem.Imperial;

            LeakageTestMinDurationSec = 30;
            LeakageTestMaxDurationSec = 900;
        }
    }

    internal class FiorentiniSSMIcon250LTEGen1DeviceModel : FiorentiniSSMIcon250LTEDeviceModel
    {
        public FiorentiniSSMIcon250LTEGen1DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.FiorentiniSsmIcon250Gen1;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.PROVER_PULSES_NUMBER_WITH_KEYC);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PROVER_PULSES_NUMBER_WITH_KEYC));
        }
    }

    internal class FiorentiniSSMIcon250LTEGen2BaseDeviceModel : FiorentiniSSMIcon250LTEDeviceModel
    {
        protected FiorentiniSSMIcon250LTEGen2BaseDeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            _supportedParams.Add(TammDeviceFieldModelParam.PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.GAS_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE));

            _supportedParams.Add(TammDeviceFieldModelParam.FLOWRATE_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.FLOWRATE_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE));

            _supportedParams.Add(TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_FIORENTINI_SSM_ICON250_LTE);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION));

            _supportedParams.Add(TammDeviceFieldModelParam.READING_REMOTE_COMMUNICATION_ACTIVATION_DATE_FIORENTINI_SSM_ICON250_LTE);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.REMOTE_COMMUNICATION_ACTIVATION_DATE_FIORENTINI_SSM_ICON250_LTE));

            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_IM_FOR_FIORENTINI_SSM_ICON250_LTE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG_IM_MODALITY_FOR_FIORENTINI_SSM_ICON250_LTE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL_IM_MODALITY_FOR_FIORENTINI_SSM_ICON250_LTE));

            _supportedActivityCodes.Add(DeviceActivityCode.BatteryChange);
            _supportedActivityCodes.Add(DeviceActivityCode.LeakageTest);

            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_1_CHANGE_CAPACITY);

            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE_CAPACITY));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_ALLOWED_IN_MAINTENANCE_STATUS_ONLY));
        }
    }

    internal class FiorentiniSSMIcon250LTEGen2_260_248_DeviceModel : FiorentiniSSMIcon250LTEGen2BaseDeviceModel
    {
        public FiorentiniSSMIcon250LTEGen2_260_248_DeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            ModelVersion = DeviceModelVersionKind.FiorentiniSsmIcon250Gen2_260_248;

            _supportedParams.Add(TammDeviceFieldModelParam.PROVER_PULSES_NUMBER_WITH_KEYC);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PROVER_PULSES_NUMBER_WITH_KEYC));
        }
    }

    internal class FiorentiniSSMIcon250LTELatestGen2DeviceModel : FiorentiniSSMIcon250LTEGen2BaseDeviceModel
    {
        public FiorentiniSSMIcon250LTELatestGen2DeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            ModelVersion = DeviceModelVersionKind.FiorentiniSsmIcon250LatestGen2;

            _supportedParams.Add(TammDeviceFieldModelParam.PROVER_PULSES_NUMBER);
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.PROVER_PULSES_NUMBER));
        }
    }

    internal class FiorentiniSSMIcon250LTEGen3DeviceModel : FiorentiniSSMIcon250LTELatestGen2DeviceModel
    {
        public FiorentiniSSMIcon250LTEGen3DeviceModel()
        {
            SupportsVersioning = false;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            ModelVersion = DeviceModelVersionKind.FiorentiniSsmIcon250Gen3;

            //Valve
            _supportedParams.Remove(TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE);
            _supportedParams.Add(TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE_GEN3);

            _supportedSequenceParams.Remove(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_DLMS_UNITS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FOR_FIORENTINI_SSM_ICON250_GEN3_DLMS_UNITS);

            _supportedUIParams.Remove(new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_FIORENTINI_SSM_ICON250_LTE_GEN3));

            //Alarm mask
            _supportedParams.Remove(TammDeviceFieldModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE);
            _supportedParams.Add(TammDeviceFieldModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE_GEN3);

            _supportedUIParams.Remove(new UIModelParamInfo(UIModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE));
            _supportedUIParams.Add(new UIModelParamInfo(UIModelParam.ALARM_MASK_CONFIGURATION_FIORENTINI_SSM_ICON250_LTE_GEN3));
        }
    }
}
