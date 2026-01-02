using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronGallusNetDeviceModel : DeviceModel
    {
        public ItronGallusNetDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.ITRON,
                  DeviceModelKind.ItronGallusNet,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS_NET,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.RF,
                    new TammDeviceFieldModelParam[]
                {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                    TammDeviceFieldModelParam.DISCO,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.FW_M_ITRON_GALLUS_NET,
                    TammDeviceFieldModelParam.FW_NM_ITRON_GALLUS_NET,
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
                    TammDeviceFieldModelParam.IM_SETUP,
                    TammDeviceFieldModelParam.BATTERY_0,
                    TammDeviceFieldModelParam.BATTERY_1,
                    TammDeviceFieldModelParam.VALVE_STATE,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.VALVE_CLOSURE_CAUSE,
                    TammDeviceFieldModelParam.VALVE_CONFIGURATION_PGV,
                    TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD,
                    TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                    TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.VE_TOTALIZER,
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,//DAILY_LOAD_PROFILE
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,//DAILY_LOAD_PROFILE_ENTRIES
                    TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,//DAILY_LOAD_PROFILE_PROFILE_ENTRIES
                    TammDeviceFieldModelParam.RADIO_MODULE,
                    TammDeviceFieldModelParam.RF_WAKE_UP1_NO_BILLING_DATE,
                    TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL,
                    TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                    TammDeviceFieldModelParam.RF_TX_ER_POWER,
                    TammDeviceFieldModelParam.RF_ORPHAN_COMMUTATION,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_RESET,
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
                      new(UIModelParam.GAS_HOD),
                      new(UIModelParam.FW_METROLOGICAL),
                      new(UIModelParam.FW_NON_METROLOGICAL),
                      new(UIModelParam.UNITS_STATUS),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new(UIModelParam.IM_SETUP),
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),
                      new(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new(UIModelParam.VALVE_STATE),
                      new(UIModelParam.VALVE_REMOTE_CONTROL),
                      new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),
                      new(UIModelParam.VB),
                      new(UIModelParam.VE),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                      new(UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                      new(UIModelParam.RADIO_MODULE),
                      new(UIModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL),//WAKE_UP_RANDOMISATION_WINDOW
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP2),
                      new(UIModelParam.WAKE_UP3),
                      new(UIModelParam.WAKE_UP4),
                      new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                      new(UIModelParam.PM1_TX_POWER),//PM1_TX_ER_POWER
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.METROLOGICAL_EVENT_RESET),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                      new(UIModelParam.NON_METROLOGICAL_EVENT_RESET),
                      new(UIModelParam.FW_UPDATE_FILENAME),
                      new(UIModelParam.FW_UPDATE_VERSION_DESCRIPTION),
                      new(UIModelParam.FW_UPDATE_HASHTAG),
                      new(UIModelParam.FW_UPDATE_KDL),
                      new(UIModelParam.FW_UPDATE_UNITS_MG),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_STANDARD_METER_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.PM1Affiliation,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.ValveStateManagement,
                      //DeviceActivityCode.FirmwareUpdate, //[TMB-EMA] never tested
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.AdvancedSettings,
                      //DeviceActivityCode.BatteryChange,
                  },
                  TMSwFeatureCodes.Model_ItronGallusNet_X029,
                  new Calibro[]
                  {
                      Calibro.G1_6,
                      Calibro.G2_5,
                      Calibro.G4,
                      Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerItron })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)

           .UseType("03")
           .UseVersion("00")
           .UseMetrologicalLogbookProfileEntriesMaxCount(180)
           .UseMetrologicalLogbookMaxEntriesPerRequest(10)
           .UseEventLogbookProfileEntriesMaxCount(180)
           .UseEventLogbookMaxEntriesPerRequest(10)
           .UseDailyLoadProfileEntriesMaxCount(70)
           .UseDailyLoadProfileMaxEntriesPerRequest(10)
           .UseWakeUpDurationMinutes(5);

#if DEBUG_TEST_FEATURES
            //KeyC = KnownDeviceModels.ItronGallusNetITGK034390000002TestKeyC;
            KeyC = KnownDeviceModels.ItronGallusNetITGH034200023209TestKeyC;
#endif

            SupportsVersioning = true;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
        }
    }

    internal class ItronGallusNetKDeviceModel : ItronGallusNetDeviceModel
    {
        public ItronGallusNetKDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.ItronGallusNetK;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.GAS_HOD_ITRON_GALLUS_NET_K,
                TammDeviceFieldModelParam.RF_AFFILIATION_ITRON_GALLUS_NET,
                TammDeviceFieldModelParam.RF_PUSH,
                TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOAD_RECORDS,
                TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOADABLE_RECORDS,
                TammDeviceFieldModelParam.RF_LOGBOOK_RESET,

            });
            _supportedUIParams.AddRange(
            new UIModelParamInfo[]
            {
                new UIModelParamInfo(UIModelParam.PM1_PUSH),
                new UIModelParamInfo(UIModelParam.PM1_AFFILIATION)
            });
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_AFFILIATION_ITRON_GALLUS_NET_DLMS_UNITS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_PUSH_DATA_DLMS_UNITS);

            _supportedActivityCodes.Add(DeviceActivityCode.PushData);

        }
    }

    internal class ItronGallusNetHDeviceModel : ItronGallusNetDeviceModel
    {
        public ItronGallusNetHDeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.ItronGallusNetH;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.Add(TammDeviceFieldModelParam.GAS_HOD_ITRON_GALLUS_NET_H);
        }
    }
}