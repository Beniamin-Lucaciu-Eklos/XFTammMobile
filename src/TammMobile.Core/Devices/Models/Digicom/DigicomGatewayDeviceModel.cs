using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Digicom
{
    public class DigicomGatewayDeviceModel : DeviceModel
    {
        public DigicomGatewayDeviceModel()
            : base(MdmServiceKind.Gas,
                  TMManufacturer.DIGICOM,
                  DeviceModelKind.DigicomGateway,
                  TammMobileDeviceKind.Gateway,
                  TammMobileDeviceProtocolKind.Dlms,
                  ProtocolVersion.DLMS_UNITS_IM_DIGICOM,
                  MdmSecurityKeyKind.Installer.EnvelopInArray(),
                  CommunicationProfile.Gprs,
                  new TammDeviceFieldModelParam[]
                  {
                      // General
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.LDN,
                      TammDeviceFieldModelParam.IM_FRAME_COUNTER,
                      TammDeviceFieldModelParam.MG_FRAME_COUNTER,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.AUTO_DLS,
                      TammDeviceFieldModelParam.TIMEZONE,

                      // Battery
                      TammDeviceFieldModelParam.BATTERY_0,
                      TammDeviceFieldModelParam.BATTERY_CHANGE,

                      // Communication
                      TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION,
                      TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_MODE_DEPENDENT_SAMGAS,
                      TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_DIGICOM_FW,
                      TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST,
                      TammDeviceFieldModelParam.GSM_STATUS,
                      TammDeviceFieldModelParam.GSM_SIGNAL_DBM,
                      TammDeviceFieldModelParam.WAKE_UP1_GATEWAY_DIGICOM,
                      TammDeviceFieldModelParam.PIN,
                      TammDeviceFieldModelParam.APN,
                      TammDeviceFieldModelParam.SAC_IP,
                      TammDeviceFieldModelParam.SAC_PORT,
                      TammDeviceFieldModelParam.APN_USN_PWD_SAMGAS_WITH_DIGICOM_FW,
                      TammDeviceFieldModelParam.RF_CHANNEL_PLAN,
                      TammDeviceFieldModelParam.RF_TX_ER_POWER,

                      // Firmware
                      TammDeviceFieldModelParam.FW_NM_DIGICOM_GATEWAY,

                      // UniTS status and diagnostic
                      TammDeviceFieldModelParam.UNITS_STATUS,
                      TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                      TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_DIGICOM_GATEWAY,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,

                      // Device lists
                      TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_RESET,

                      TammDeviceFieldModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.NOT_ENROLLED_DETECTED_LIST_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.NOT_ENROLLED_DETECTED_LIST_RESET,

                      TammDeviceFieldModelParam.WHITE_LIST_DEVICES_DOWNLOAD_RECORDS,
                      TammDeviceFieldModelParam.WHITE_LIST_DEVICES_DOWNLOADABLE_RECORDS,
                      TammDeviceFieldModelParam.WHITE_LIST_DEVICES_STORAGE_MAX_DEPTH,
                      TammDeviceFieldModelParam.WHITE_LIST_DEVICES_RESET,
                  },
                  new UIModelParamInfo[]
                  {
                      // General
                      new(UIModelParam.SN),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.AUTO_DLS),
                      new(UIModelParam.TIMEZONE),

                      // Battery
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_0_CHANGE),
                      new(UIModelParam.BATTERY_0_CHANGE_CAPACITY),
                      new(UIModelParam.BATTERY_CHANGE_DURATION_MINUTES),
                      new(UIModelParam.BATTERY_CHANGE_DLMS_UNITS_MESSAGE),
                      new(UIModelParam.PENDING_ACTIVITY_COUNTDOWN),

                      // Communication
                      new(UIModelParam.ENABLE_SAC_COMMUNICATION),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      new(UIModelParam.GSM_SIGNAL_DBM_LAST_COM),
                      new(UIModelParam.SAC_COMM_TEST),
                      new(UIModelParam.WAKE_UP1),
                      new(UIModelParam.WAKE_UP2),
                      new(UIModelParam.WAKE_UP3),
                      new(UIModelParam.WAKE_UP4),
                      new(UIModelParam.WAKE_UP_DURATION),
                      new(UIModelParam.PIN),
                      new(UIModelParam.APN),
                      new(UIModelParam.APN_USN),
                      new(UIModelParam.APN_PWD),
                      new(UIModelParam.PM1_CHANNEL_PLAN_DLMS_UNITS),
                      new(UIModelParam.PM1_TX_POWER),

                      // Firmware
                      new(UIModelParam.FW_NON_METROLOGICAL),

                      // UniTS status and diagnostic
                      new(UIModelParam.UNITS_STATUS),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_UNITS_GATEWAY),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      // Device lists
                      new(UIModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOAD_RECORDS),
                      new(UIModelParam.NOT_ENROLLED_DETECTED_LIST_DOWNLOADED_RECORDS),
                      new(UIModelParam.NOT_ENROLLED_DETECTED_LIST_RESET),

                      new(UIModelParam.ENROLLED_DETECTED_LIST_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.ENROLLED_DETECTED_LIST_DOWNLOAD_RECORDS),
                      new(UIModelParam.ENROLLED_DETECTED_LIST_DOWNLOADED_RECORDS),
                      new(UIModelParam.ENROLLED_DETECTED_LIST_RESET),

                      new(UIModelParam.WHITE_LIST_DOWNLOADABLE_RECORDS),
                      new(UIModelParam.WHITE_LIST_DOWNLOAD_RECORDS),
                      new(UIModelParam.WHITE_LIST_DOWNLOADED_RECORDS),
                      new(UIModelParam.WHITE_LIST_RESET),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_IDENTIFICATION,
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_INSTALLATION_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_BATTERY_CHANGE_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_GATEWAY_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_GSM_DEVICES_DLMS_UNITS,
                      SequenceModelParam.SEQUENCE_ADVANCED_SETTINGS_DLMS_UNITS,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                      DeviceActivityCode.DataReadings,
                      DeviceActivityCode.BatteryChange,
                      DeviceActivityCode.AdvancedSettings,
                  },
                  TMSwFeatureCodes.Model_DigicomGateway_X055,
                  new Calibro[]
                  {
                  },
                  new string[] { KnownDeviceModels.ManufacturerDigicom })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForGatewayDevice)
            .UseType("03")
            .UseVersion("01")
            .UseCommunicationTestAfterWritingDelaySecs(60)
            .UseWakeUpDurationMinutes(240);

            KeyT = KnownDeviceModels.DigicomDefaultKeyT;

            SupportsVersioning = false;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;
        }
    }
}