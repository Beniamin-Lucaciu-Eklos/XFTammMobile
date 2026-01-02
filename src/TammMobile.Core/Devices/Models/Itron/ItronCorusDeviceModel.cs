using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronCorusDeviceModel : DeviceModel
    {

        public ItronCorusDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.ITRON,
                  DeviceModelKind.ItronCorus,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ITRON_CORUS,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.Gprs,

                  new TammDeviceFieldModelParam[]
                  {
                        //TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                        TammDeviceFieldModelParam.LDN,
                        TammDeviceFieldModelParam.PDR,
                        TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                        TammDeviceFieldModelParam.AUTO_DLS,
                        TammDeviceFieldModelParam.TIMEZONE,
                        TammDeviceFieldModelParam.GAS_HOD,
                        TammDeviceFieldModelParam.FW_M,
                        TammDeviceFieldModelParam.UNITS_STATUS,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                        TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                        TammDeviceFieldModelParam.BATTERY_0,
                        TammDeviceFieldModelParam.BATTERY_1,
                        TammDeviceFieldModelParam.BATTERY_CHANGE_ITRON_CORUS,
                        TammDeviceFieldModelParam.REMAINING_BATTERY_ITRON_CORUS,

                        TammDeviceFieldModelParam.VB_TOTALIZER,
                        TammDeviceFieldModelParam.VM_TOTALIZER,
                        TammDeviceFieldModelParam.VME_TOTALIZER,
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS,//DAILY_LOAD_PROFILE
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS,//DAILY_LOAD_PROFILE_ENTRIES
                        TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH,//DAILY_LOAD_PROFILE_PROFILE_ENTRIES

                        TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS_ITRON_CORUS,//QBC_HOURLY_LOAD_PROFILE
                        TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_ITRON_CORUS,//QBC_HOURLY_LOAD_PROFILE_PROFILE_ENTRIES
                        TammDeviceFieldModelParam.QB_TRACE_DOWNLOADABLE_RECORDS_ITRON_CORUS,//QBC_HOURLY_LOAD_PROFILE_ENTRIES

                        TammDeviceFieldModelParam.SAC_IP,
                        TammDeviceFieldModelParam.SAC_PORT,
                        TammDeviceFieldModelParam.PIN,
                        TammDeviceFieldModelParam.APN,
                        TammDeviceFieldModelParam.APN_USN_PWD,
                        TammDeviceFieldModelParam.APN_PWD,

                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_CURRENT_COUNTER,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS,
                        TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_CURRENT_COUNTER,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_STORAGE_MAX_DEPTH,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                        TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS,

                        TammDeviceFieldModelParam.WAKE_UP1,
                        // IMPOSTAZIONI AVANZATE
                        TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                        //TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                        TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                        TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                        TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                        //TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                        //TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,

                  },
                  new UIModelParamInfo[]
                  {
                        new (UIModelParam.SN),
                        new (UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                        //new (UIModelParam.UNITS_STATUS_ITRON_CORUS),
                        new (UIModelParam.UNITS_STATUS),
                        new (UIModelParam.VM_S),
                        new (UIModelParam.VME_S),
                        new (UIModelParam.BATTERY_CHANGE_ITRON_CORUS),
                        new (UIModelParam.SIGILLO_HW_SWITCHPROG_ITRON_CORUS),
                        new (UIModelParam.AUTO_DLS),
                        new (UIModelParam.CLOCK_DATE_TIME),
                        new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                        new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                        new (UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                        new (UIModelParam.FW_METROLOGICAL),
                        new (UIModelParam.GAS_HOD),
                        new (UIModelParam.LDN_UI_BOARD),
                        new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                        new (UIModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS),
                        new (UIModelParam.METROLOGICAL_EVENT_DOWNLOADED_RECORDS),
                        new (UIModelParam.METROLOGICAL_EVENT_RESET),
                        new (UIModelParam.PDR),
                        new (UIModelParam.TIMEZONE),
                        new (UIModelParam.VB),
                        new (UIModelParam.VM),
                        new (UIModelParam.VME),
                        new (UIModelParam.APN_PWD),
                        new (UIModelParam.APN_USN),
                        new (UIModelParam.APN),
                        new (UIModelParam.SAC_IP),
                        new (UIModelParam.SAC_PORT),
                        new (UIModelParam.PIN),
                        new (UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                        new (UIModelParam.WAKE_UP1),
                        new (UIModelParam.BATTERY_REMAINING_TIME_ITRON_CORUS),
                        new (UIModelParam.SAC_COMM_TEST),
                        new (UIModelParam.DAILY_TOTALIZER_DOWNLOAD_RECORDS),
                        new (UIModelParam.DAILY_TOTALIZER_DOWNLOADED_RECORDS),
                        new (UIModelParam.HOURLY_TRACE_DOWNLOAD_RECORDS),
                        new (UIModelParam.HOURLY_TRACE_DOWNLOADED_RECORDS),
                       
                        // Communication test
                        new UIModelParamInfo(UIModelParam.RESULT_DETAIL_MESSAGE),
                        new UIModelParamInfo(UIModelParam.SAC_COMM_TEST_ITRON_CORUS),
                  },
                  new SequenceModelParam[]
                  {
                        SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_DLMS,
                        SequenceModelParam.SEQUENCE_INSTALLATION_METER_DLMS,
                        SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_DLMS,
                        SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS,
                        SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_CORUS_DLMS,
                        SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_CORUS_DLMS,
                        SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS, 
                        SequenceModelParam.SEQUENCE_VOLUMES_ALIGNMENT_ITRON_CORUS_DLMS,
                        SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS,
                        SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_DLMS,
                        SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS
    },
                  new DeviceActivityCode[]
                  {
                        DeviceActivityCode.ReadDiagnostics,
                        DeviceActivityCode.Installation,
                        DeviceActivityCode.CommunicationManagement,
                        DeviceActivityCode.DiagnosticsReset,
                        DeviceActivityCode.DataReadings,
                        DeviceActivityCode.VolumesAlignment,
                        DeviceActivityCode.BatteryChange,
                        DeviceActivityCode.AdvancedSettings,

                  },
                  TMSwFeatureCodes.Model_ItronCorus_X027,
                  new Calibro[]
                  {
                        Calibro.G16,
                        Calibro.G25,
                        Calibro.G4,
                        Calibro.G6,
                  },
                  new string[] { KnownDeviceModels.ManufacturerItronCorus })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
           .UseType("03")
           .UseVersion("01")
           .UseMetrologicalLogbookProfileEntriesMaxCount(256)
           .UseMetrologicalLogbookMaxEntriesPerRequest(10)
           .UseEventLogbookProfileEntriesMaxCount(256)
           .UseEventLogbookMaxEntriesPerRequest(10)
           .UseDailyLoadProfileEntriesMaxCount(70)
           .UseDailyLoadProfileMaxEntriesPerRequest(6)
           .UseHourlyLoadProfileMaxEntriesPerRequest(70)//setQbcHourlyLoadProfileMaxBuffer
           .UseWakeUpDurationMinutes(5);

            SupportsVersioning = false;

            CommParameters.BaudRates = new uint[] { 9600 };

            KeyT = KnownDeviceModels.ItronCorusDefaultPWD;

            VolumeIntegerDigits = 8;
            VolumeFractionDigits = 3;
        }
    }
}