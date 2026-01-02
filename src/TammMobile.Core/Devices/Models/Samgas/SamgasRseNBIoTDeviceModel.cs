using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Samgas
{
    public class SamgasRseNBIoTDeviceModel : DeviceModel
    {
        public SamgasRseNBIoTDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.SAMGAS,
                  DeviceModelKind.SamgasRseNBIoT,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM_SAMGAS,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.NBIoT,
                  new TammDeviceFieldModelParam[]
                  {
                      TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.PDR,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.TIMEZONE,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.DLS_BEGIN_END,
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
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                      TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                      TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.SAC_PORT,
                      TammDeviceFieldModelParam.NBIOT_SIGNAL_DBM,
                      TammDeviceFieldModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW,
                      TammDeviceFieldModelParam.RF_PUSH,
                      TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                      TammDeviceFieldModelParam.PIN_NBIOT,
                      TammDeviceFieldModelParam.PLMN_SAMGAS_NBIOT_GEN2,
                      TammDeviceFieldModelParam.APN_SAMGAS_NBIOT_FIORENTINI_FW,
                      TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_FIORENTINI_FW,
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
                      TammDeviceFieldModelParam.FW_UPDATE,
                      TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.IM_SETUP
                  },
                  new UIModelParamInfo[]
                  {
                      new(UIModelParam.SN),
                      new(UIModelParam.PDR),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.TIMEZONE),
                      new(UIModelParam.AUTO_DLS),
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
                      new(UIModelParam.PLMN),
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      new(UIModelParam.SAC_COMM_TEST),
                      new(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP2),
                      new(UIModelParam.WAKE_UP3),
                      new(UIModelParam.WAKE_UP4),
                      new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                      new(UIModelParam.LEAKAGE_TEST_DURATION),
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
                      new(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
                      
                      //FW update
                      new(UIModelParam.FW_UPDATE_FILENAME),
                      new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      new(UIModelParam.FW_UPDATE_HASHTAG),
                      new(UIModelParam.FW_UPDATE_KDL),
                      new(UIModelParam.FW_UPDATE_UNITS_MG),

                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                      new(UIModelParam.PP4_MODEM_STATUS),
                      new(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS),
                      new(UIModelParam.NETWORK_STATUS_STRATEGY),
                      new(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION),
                      new(UIModelParam.NETWORK_STATUS_ORPHAN_STATE),

                      // Communication test
                      new(UIModelParam.MONITORING_COMMUNICATION_DATA),
                      new(UIModelParam.RESULT_DETAIL_MESSAGE),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_FIORENTINI_AND_SAMGAS_NBIOT_DLMS_UNITS,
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
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.FirmwareUpdate,
                      DeviceActivityCode.TotalizersReadings,
                  },
                  TMSwFeatureCodes.Model_SamgasRseNBIoT_X019,
                  new Calibro[]
                  {
                      Calibro.G16,
                      Calibro.G25,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerSamgas, KnownDeviceModels.ManufacturerFiorentini })
        {
            //TMBL TODO KnownSoftwareModules.DIB
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForFiorentiniNBIoTDevice)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForNBIoTDevice)
            .UseType("03")
            .UseVersion("01")
            .UseMetrologicalLogbookProfileEntriesMaxCount(180)
            .UseMetrologicalLogbookMaxEntriesPerRequest(7)
            .UseEventLogbookProfileEntriesMaxCount(180)
            .UseEventLogbookMaxEntriesPerRequest(7)
            .UseDailyLoadProfileEntriesMaxCount(70)
            .UseDailyLoadProfileMaxEntriesPerRequest(7)
            .UseWakeUpDurationMinutes(3);

            SupportsVersioning = true;

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }

    internal class FiorentiniRseNBIoTGen2DeviceModel : SamgasRseNBIoTDeviceModel
    {
        public FiorentiniRseNBIoTGen2DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.FiorentiniNBIoTGen2;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);

            RemoveUIModelParam(UIModelParam.PP4_MODEM_STATUS);
            RemoveUIModelParam(UIModelParam.PP_NETWORK_COMMUNICATION_STATUS);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_STRATEGY);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_COMMUNICATION_SESSION);
            RemoveUIModelParam(UIModelParam.NETWORK_STATUS_ORPHAN_STATE);
            RemoveUIModelParam(UIModelParam.MONITORING_COMMUNICATION_DATA);
        }
    }

    internal class FiorentiniRseNBIoTGen3DeviceModel : SamgasRseNBIoTDeviceModel
    {
        public FiorentiniRseNBIoTGen3DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.FiorentiniNBIoTGen3;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.Remove(TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Remove(TammDeviceFieldModelParam.APN_PWD);
            _supportedParams.Add(TammDeviceFieldModelParam.APN_USN_PWD_FIORENTINI_NBIOT);
            _supportedParams.Remove(TammDeviceFieldModelParam.PLMN_SAMGAS_NBIOT_GEN2);
            _supportedParams.Add(TammDeviceFieldModelParam.PLMN);
            _supportedParams.Remove(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_SAMGAS_NBIOT_GEN2);
            _supportedParams.Remove(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_SAMGAS_NBIOT_GEN2);
            _supportedParams.Remove(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_SAMGAS_NBIOT_GEN2);
            _supportedParams.Remove(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_SAMGAS_NBIOT_GEN2);
            _supportedParams.Add(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP1_UNITS_12);
            _supportedParams.Add(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP2_UNITS_12);
            _supportedParams.Add(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP3_UNITS_12);
            _supportedParams.Add(TammDeviceFieldModelParam.SAC_IP_PUSH_SETUP4_UNITS_12);
            _supportedParams.Remove(TammDeviceFieldModelParam.RF_PUSH);
            _supportedParams.Add(TammDeviceFieldModelParam.MANUAL_COMMUNICATION);
            _supportedParams.Remove(TammDeviceFieldModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2);
            _supportedParams.Add(TammDeviceFieldModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN3);
            _supportedParams.Remove(TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Remove(TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL);
            
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SAMGAS_WITH_FIORENTINI_FW);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_AND_CLOSED_VALVE_SETTINGS_SAMGAS_WITH_FIORENTINI_FW);

            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE);
            _supportedParams.Add(TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_AND_CLOSED_VALVE_SETTINGS);

            _supportedParams.Add(TammDeviceFieldModelParam.PP4_NETWORK_STATUS);
            _supportedParams.Add(TammDeviceFieldModelParam.LTE_QOS_MONITORING);
            _supportedParams.Add(TammDeviceFieldModelParam.LTE_ECL_MONITORING);
            _supportedParams.Add(TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS);
            _supportedParams.Add(TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA);

            _supportedUIParams.Add(new(UIModelParam.PUSH_SCHEDULER_ON_CLOSED_VALVE));
            _supportedUIParams.Add(new(UIModelParam.PUSH_SCHEDULER_ON_OPENED_AND_CLOSED_VALVE));
            _supportedUIParams.Add(new(UIModelParam.PUSH_SCHEDULER_ON_ORPHAN_STATE));
            RemoveUIModelParam(UIModelParam.WAKE_UP1);
            RemoveUIModelParam(UIModelParam.WAKE_UP2);
            RemoveUIModelParam(UIModelParam.WAKE_UP3);
            RemoveUIModelParam(UIModelParam.WAKE_UP4);
            RemoveUIModelParam(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL);

            RemoveUIModelParam(UIModelParam.GSM_SIGNAL_DBM_LAST_COM);

            _supportedSequenceParams.Remove(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN2_DLMS_UNITS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_SAMGAS_NBIOT_GEN3_DLMS_UNITS);

            _supportedUIParams.Add(new(UIModelParam.LTE_ECL));
            _supportedUIParams.Add(new(UIModelParam.LTE_RSRP));
            _supportedUIParams.Add(new(UIModelParam.LTE_RSRQ));

            RemoveUIModelParam(UIModelParam.SAC_COMM_TEST);

            _supportedUIParams.Add(new(UIModelParam.SAC_COMM_TEST_WITH_COMMUNICATION_PARAMETERS));

            SacManualCommunicationDefaultDelay = 15;
            SacManualCommunicationDefaultPushIndex = 1;

            CommParameters.CommunicationTestAfterWritingDelaySecs = 5;
        }
    }
}