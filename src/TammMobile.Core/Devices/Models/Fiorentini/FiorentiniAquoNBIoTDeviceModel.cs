using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniAquoNBIoTDeviceModel : DeviceModel
    {
        public FiorentiniAquoNBIoTDeviceModel()
            : base(MdmServiceKind.Water,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniAquoNBIoT,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.FiorentiniNfc,
                  ProtocolVersion.NFC_FIORENTINI,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.NFC,
                  new TammDeviceFieldModelParam[]
                  {
                      // General
                      TammDeviceFieldModelParam.SERIAL_NUMBER,
                      TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION,
                      TammDeviceFieldModelParam.SKIP_PUBLIC_IDENTIFICATION,
                      TammDeviceFieldModelParam.LDN_UI_BOARD,
                      TammDeviceFieldModelParam.RANGE_AND_Q3_FIORENTINI_SSM_AQUO,
                      TammDeviceFieldModelParam.FW,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
                      TammDeviceFieldModelParam.GMT_OFFSET,
                      TammDeviceFieldModelParam.DISPLAY_DATA_VISUALIZATION_WATER,
                      TammDeviceFieldModelParam.THRESHOLDS_FIORENTINI_AQUO_NBIOT,
                      TammDeviceFieldModelParam.NIGHT_CONSUMPTION,
                      TammDeviceFieldModelParam.WATER_CONSUMPTION,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.LEAKAGE_INFO,
                      TammDeviceFieldModelParam.BURST_INFO,
                      TammDeviceFieldModelParam.OVERFLOW_INFO,
                      TammDeviceFieldModelParam.INVERSE_FLUX_INFO,
                      TammDeviceFieldModelParam.BATTERY_INFO,
                      TammDeviceFieldModelParam.TAMPERING_INFO,
                      TammDeviceFieldModelParam.ICE_INFO,
                      TammDeviceFieldModelParam.REVERSE_INSTALLATION_INFO,
                      TammDeviceFieldModelParam.ZERO_CONSUMPTION_INFO,
                      TammDeviceFieldModelParam.QM_INSTANTANEOUS,
                      TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                      TammDeviceFieldModelParam.VM_TOTALIZER,
                      TammDeviceFieldModelParam.INVERSE_FLOW_TOTALIZER,

                      TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA,
                      TammDeviceFieldModelParam.NBIOT_CONFIGURATION_FIORENTINI_AQUO,
                      TammDeviceFieldModelParam.PLMN,
                      TammDeviceFieldModelParam.APN_NBIOT,
                      TammDeviceFieldModelParam.SAC_1,

                  },
                  new UIModelParamInfo[]
                  {
                      // General
                      new(UIModelParam.SN),
                      new(UIModelParam.DEVICE_PASSWORD),
                      new(UIModelParam.SN_EDITING_IN_MODEL_SELECTION),
                      new(UIModelParam.LDN_UI_BOARD),
                      new(UIModelParam.RANGE_AND_Q3),
                      new(UIModelParam.DN),
                      new(UIModelParam.FLOW),
                      new(UIModelParam.FW),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.GMT_OFFSET),
                      new(UIModelParam.DISPLAY_DATA_VISUALIZATION_WATER),
                      new(UIModelParam.THRESHOLDS),
                      new(UIModelParam.INSTANTANEOUS_FLOW_WATER),
                      new(UIModelParam.AIR_TEMPERATURE),
                      new(UIModelParam.WATER_TEMPERATURE),
                      new(UIModelParam.ISTANTANEOUS_TOTALIZER_WATER),
                      new(UIModelParam.INVERSE_FLOW_TOTALIZER_WATER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_AQUO),

                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),

                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),
                      new(UIModelParam.LEAKAGE_EVENT_START_DATE_WATER),
                      new(UIModelParam.LEAKAGE_EVENT_END_DATE_WATER),
                      new(UIModelParam.LEAKAGE_THRESHLOD_WATER),

                      new(UIModelParam.BURST_EVENT_START_DATE_WATER),
                      new(UIModelParam.BURST_EVENT_END_DATE_WATER),
                      new(UIModelParam.OVERFLOW_EVENT_START_DATE_WATER),
                      new(UIModelParam.OVERFLOW_EVENT_END_DATE_WATER),
                      new(UIModelParam.INVERSE_FLUX_EVENT_START_DATE_WATER),
                      new(UIModelParam.INVERSE_FLUX_EVENT_END_DATE_WATER),
                      new(UIModelParam.INVERSE_FLUX_THRESHLOD_WATER),
                      new(UIModelParam.BATTERY_EVENT_START_DATE_WATER),
                      new(UIModelParam.TAMPERING_EVENT_START_DATE_WATER),
                      new(UIModelParam.TAMPERING_EVENT_END_DATE_WATER),
                      new(UIModelParam.ICE_EVENT_START_DATE_WATER),
                      new(UIModelParam.FREEZING_THRESHOLD_WATER),
                      new(UIModelParam.REVERSE_INSTALLATION_EVENT_START_DATE_WATER),
                      new(UIModelParam.REVERSE_INSTALLATION_EVENT_END_DATE_WATER),
                      new(UIModelParam.ZERO_CONSUMPTION_EVENT_END_DATE_WATER),
                      new(UIModelParam.ZERO_CONSUMPTION_EVENT_START_DATE_WATER),

                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      new(UIModelParam.NBIOT_CONFIG_WATER),
                      new(UIModelParam.PUSH_FIORENTINI_AQUO),
                      new(UIModelParam.PLMN),
                      new(UIModelParam.APN),
                      new(UIModelParam.CLIENT1),
                      new(UIModelParam.SAC_IP),
                      new(UIModelParam.SAC_PORT),
                      new(UIModelParam.COMMUNICATION_INSIDE_INSTALLATION),

                      new(UIModelParam.NIGHT_CONSUMPTION_THRESHOLD_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_START_HOUR_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_END_HOUR_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_REMAINING_DAYS_OF_LIMITATION_WATER),

                      new(UIModelParam.HOURLY_CONSUMPTION_THRESHOLD_WATER),
                      new(UIModelParam.ZERO_CONSUMPTION_THRESHOLD_WATER),
                      new(UIModelParam.ZERO_CONSUMPTION_DAYS_WATER),
                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_INSTALLATION_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_AQUO_NBIOT,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                  },
                  TMSwFeatureCodes.Model_FiorentiniAquoNBIoT_X601,
                  new Calibro[]
                  {
                      Calibro.Undefined,
                  },
                  new string[] { KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfigurator)
            .UseType("03") // ??
            .UseVersion("01")
            .UseAfterWritingDelay(TimeSpan.FromMilliseconds(500))
            .UseAfterReadingDelay(TimeSpan.FromMilliseconds(500))
            .ConfigureNfcConnection(
                openTimeout: TimeSpan.FromSeconds(10),
                responseTimeout: TimeSpan.FromMilliseconds(2500),
                retries: 5); ;

            SupportsVersioning = false;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;

            User0Password = "0000";
            User0PasswordTypeId = '1';
        }
    }
}
