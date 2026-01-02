using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronGallusSvgBaseDeviceModel : DeviceModel
    {
        public ItronGallusSvgBaseDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.ITRON,
                  DeviceModelKind.ItronGallusSvg,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                    TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION,
                    TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                    TammDeviceFieldModelParam.LDN,
                    TammDeviceFieldModelParam.PDR,
                    TammDeviceFieldModelParam.GAS_HOD,
                    TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                    TammDeviceFieldModelParam.AUTO_DLS,
                    TammDeviceFieldModelParam.TIMEZONE,
                    TammDeviceFieldModelParam.WAKE_UP1,
                    TammDeviceFieldModelParam.UNITS_STATUS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                    TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                    TammDeviceFieldModelParam.BATTERY_CHANGE,
                    TammDeviceFieldModelParam.PIN,
                    TammDeviceFieldModelParam.APN,
                    TammDeviceFieldModelParam.APN_USN,
                    TammDeviceFieldModelParam.APN_PWD,
                    TammDeviceFieldModelParam.VALVE_CONTROL_STATE,
                    TammDeviceFieldModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON,
                    TammDeviceFieldModelParam.VALVE_CLOSING,
                    TammDeviceFieldModelParam.VALVE_OPENING,
                    //TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT,
                    //TammDeviceFieldModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME,
                    TammDeviceFieldModelParam.VB_TOTALIZER,
                    TammDeviceFieldModelParam.FW_NM,
                    TammDeviceFieldModelParam.FW_M,
                    TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                    TammDeviceFieldModelParam.SAC_IP,
                    TammDeviceFieldModelParam.SAC_PORT,
                    TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                    TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS,
                  },
                  new UIModelParamInfo[]
                  {
                      new UIModelParamInfo(UIModelParam.SN),
                      new UIModelParamInfo(UIModelParam.PDR),
                      new UIModelParamInfo(UIModelParam.CLOCK_DATE_TIME),
                      new UIModelParamInfo(UIModelParam.AUTO_DLS),
                      new UIModelParamInfo(UIModelParam.TIMEZONE),
                      new UIModelParamInfo(UIModelParam.GAS_HOD),
                      new UIModelParamInfo(UIModelParam.FW_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.FW_NON_METROLOGICAL),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_METER),
                      new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_RESET),
                      new UIModelParamInfo(UIModelParam.VALVE_STATE),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_CONTROL),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new UIModelParamInfo(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new UIModelParamInfo(UIModelParam.VB),
                      new UIModelParamInfo(UIModelParam.ENABLE_SAC_COMMUNICATION),
                      new UIModelParamInfo(UIModelParam.SAC_IP),
                      new UIModelParamInfo(UIModelParam.SAC_PORT),
                      new UIModelParamInfo(UIModelParam.WAKE_UP1),
                      new UIModelParamInfo(UIModelParam.APN_PWD),
                      new UIModelParamInfo(UIModelParam.APN_USN),
                      new UIModelParamInfo(UIModelParam.APN),
                      new UIModelParamInfo(UIModelParam.PIN),
                      new UIModelParamInfo(UIModelParam.VALVE_CONFIGURATION_ADDITIONAL_SETTINGS_ITRON),
                      new UIModelParamInfo(UIModelParam.LEAKAGE_TEST_DURATION),
                      new UIModelParamInfo(UIModelParam.WARNING_STATUS_NC_MN_DEPENDENT_SEQUENCE),
                      new UIModelParamInfo(UIModelParam.WARNING_STATUS_NO_MN_DEPENDENT_SEQUENCE),
                      new UIModelParamInfo(UIModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                      new UIModelParamInfo(UIModelParam.NON_METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_METER_DLMS,
                      SequenceModelParam.SEQUENCE_VALVE_LEAKAGE_TEST_METER_DLMS,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_METER_DLMS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_DLMS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_METER_DLMS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_METER_DLMS,
                      //SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.ValveManagement,
                      DeviceActivityCode.LeakageTest,
                      DeviceActivityCode.ValveStateManagement,
                      DeviceActivityCode.BatteryChange,
                  },
                  TMSwFeatureCodes.Model_ItronGallusSvg_X030,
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
           .UseWakeUpDurationMinutes(5);

#if DEBUG_TEST_FEATURES

            KeyC = KnownDeviceModels.ItronGallusSvGTestKeyC;
#endif

            SupportsVersioning = true;

            VolumeIntegerDigits = 6;
            VolumeFractionDigits = 3;
        }
    }
}