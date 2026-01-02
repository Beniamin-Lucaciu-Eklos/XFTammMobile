using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniSSMIcon169DeviceModel : DeviceModel
    {
        public FiorentiniSSMIcon169DeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniSsmIcon169,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.RF,
                    new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.IM_SETUP,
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
                    //TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    TammDeviceFieldModelParam.RADIO_MODULE,
                    TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.RF_WAKE_UP2,
                    TammDeviceFieldModelParam.RF_WAKE_UP3,
                    TammDeviceFieldModelParam.RF_WAKE_UP4,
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
                    TammDeviceFieldModelParam.FW_UPDATE,
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME
                },
                  new UIModelParamInfo[]
                  {
                      new UIModelParamInfo(UIModelParam.SN),
                      new UIModelParamInfo(UIModelParam.PDR),
                      new UIModelParamInfo(UIModelParam.DISCO_DLMS),
                      new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                      new UIModelParamInfo(UIModelParam.AUTO_DLS),
                      new UIModelParamInfo(UIModelParam.TIMEZONE),
                      new UIModelParamInfo(UIModelParam.VB),
                      new UIModelParamInfo(UIModelParam.VE),
                      new UIModelParamInfo(UIModelParam.GAS_HOD),
                      new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_CHANGE_CAPACITY),
                      new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                      new UIModelParamInfo(UIModelParam.VALVE_STATE),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                      new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                      new UIModelParamInfo(UIModelParam.RADIO_MODULE),
                      new UIModelParamInfo(UIModelParam.WAKE_UP1),
                      new UIModelParamInfo(UIModelParam.WAKE_UP2),
                      new UIModelParamInfo(UIModelParam.WAKE_UP3),
                      new UIModelParamInfo(UIModelParam.WAKE_UP4),
                      new UIModelParamInfo(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),
                      new UIModelParamInfo(UIModelParam.PM1_AFFILIATION),
                      new UIModelParamInfo(UIModelParam.PM1_PUSH),
                      new UIModelParamInfo(UIModelParam.PM1_TX_POWER),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                      new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                      new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.TOTALIZERS_READINGS_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.FW_UPDATE_UNITS_MG),
                      new UIModelParamInfo(UIModelParam.FW_UPDATE_FILENAME),
                      new UIModelParamInfo(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      new UIModelParamInfo(UIModelParam.FW_UPDATE_HASHTAG),
                      new UIModelParamInfo(UIModelParam.FW_UPDATE_KDL),
                      new UIModelParamInfo(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                      new UIModelParamInfo(UIModelParam.PM1_ORFANO),
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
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
                  },
                  TMSwFeatureCodes.Model_FiorentiniSsmIcon169_X025,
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
           .UseMetrologicalLogbookProfileEntriesMaxCount(500)
           .UseMetrologicalLogbookMaxEntriesPerRequest(7)
           .UseEventLogbookProfileEntriesMaxCount(180)
           .UseEventLogbookMaxEntriesPerRequest(7)
           .UseDailyLoadProfileEntriesMaxCount(70)
           .UseDailyLoadProfileMaxEntriesPerRequest(7)
           .UseWakeUpDurationMinutes(5);

            KeyT = KnownDeviceModels.FiorentiniDefaultKeyT;

            SupportsVersioning = false;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;

        }
    }
}