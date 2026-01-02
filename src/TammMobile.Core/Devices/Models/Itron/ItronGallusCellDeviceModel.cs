using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronGallusCellDeviceModel : DeviceModel
    {
        public ItronGallusCellDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.ITRON,
                  DeviceModelKind.ItronGallusCell,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                    new TammDeviceFieldModelParam[]
                {
                        TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.PDR,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.TIMEZONE,
                        TammDeviceFieldModelParam.GAS_HOD,
                        TammDeviceFieldModelParam.FW_M,
                        TammDeviceFieldModelParam.FW_NM,
                        TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                        TammDeviceFieldModelParam.UNITS_STATUS,
                        TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                        TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_MODEM,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                        TammDeviceFieldModelParam.WAKE_UP1,
                        TammDeviceFieldModelParam.IM_SETUP,
                        TammDeviceFieldModelParam.BATTERY_0,
                        TammDeviceFieldModelParam.BATTERY_1,
                        TammDeviceFieldModelParam.BATTERY_CHANGE,
                        TammDeviceFieldModelParam.VALVE_STATE,
                        TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                        TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                        TammDeviceFieldModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON,
                        TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                        TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                        TammDeviceFieldModelParam.VALVE_CLOSING,
                        TammDeviceFieldModelParam.VALVE_OPENING,
                        TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                        TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                        TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                        TammDeviceFieldModelParam.VB_TOTALIZER,
                        TammDeviceFieldModelParam.VE_TOTALIZER,
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.SAC_IP,
                        TammDeviceFieldModelParam.SAC_PORT,
                        TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                        TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST_RESULT_BY_MDM,
                        TammDeviceFieldModelParam.PIN,
                        TammDeviceFieldModelParam.APN,
                        TammDeviceFieldModelParam.APN_USN,
                        TammDeviceFieldModelParam.APN_PWD,
                        TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
                },
                  new UIModelParamInfo[]
                  {
                      new UIModelParamInfo(UIModelParam.SN),
                      new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                      new UIModelParamInfo(UIModelParam.WARNING_STATUS_NO_MN_DEPENDENT_SEQUENCE),
                      new UIModelParamInfo(UIModelParam.WARNING_STATUS_NC_MN_DEPENDENT_SEQUENCE),
                      new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_ITRON_GALLUS),
                      new UIModelParamInfo(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                      new UIModelParamInfo(UIModelParam.AUTO_DLS),
                      new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                      new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                      new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.GAS_HOD),
                      new UIModelParamInfo(UIModelParam.IM_SETUP),
                      new UIModelParamInfo(UIModelParam.SAC_IP),
                      new UIModelParamInfo(UIModelParam.SAC_PORT),
                      new UIModelParamInfo(UIModelParam.SAC_COMM_TEST),
                      new UIModelParamInfo(UIModelParam.PDR),
                      new UIModelParamInfo(UIModelParam.TIMEZONE),
                      new UIModelParamInfo(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                      new UIModelParamInfo(UIModelParam.VALVE_STATE),
                      new UIModelParamInfo(UIModelParam.VB),
                      new UIModelParamInfo(UIModelParam.VE),
                      new UIModelParamInfo(UIModelParam.APN_PWD),
                      new UIModelParamInfo(UIModelParam.APN_USN),
                      new UIModelParamInfo(UIModelParam.APN),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_FLOW),
                      new UIModelParamInfo(UIModelParam.PIN),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON),
                      new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new UIModelParamInfo(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new UIModelParamInfo(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new UIModelParamInfo(UIModelParam.WAKE_UP1),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                  },
                  new SequenceModelParam[]
                  {

                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_SVG_DLMS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_ITRON_GALLUS_CELL,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_GALLUS_CELL_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,//SEQUENCE_HISTORICAL_DATA_DOWNLOAD_ITRON_GALLUS_CELL???
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS,
                      SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS,

                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.AdvancedSettings,

                  },
                  TMSwFeatureCodes.Model_ItronGallusCell_X028,
                  new Calibro[]
                  {
                      Calibro.G1_6,
                      Calibro.G2_5,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerItron })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)

           .UseType("03")
           .UseVersion("00")
           .UseMetrologicalLogbookProfileEntriesMaxCount(256)
           .UseMetrologicalLogbookMaxEntriesPerRequest(10)
           .UseEventLogbookProfileEntriesMaxCount(256)
           .UseEventLogbookMaxEntriesPerRequest(10)
           .UseWakeUpDurationMinutes(5);


#if DEBUG_TEST_FEATURES

            KeyC = KnownDeviceModels.ItronGallusCellITGG034200160270TestKeyC;
#endif

            SupportsVersioning = false;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
        }
    }
}