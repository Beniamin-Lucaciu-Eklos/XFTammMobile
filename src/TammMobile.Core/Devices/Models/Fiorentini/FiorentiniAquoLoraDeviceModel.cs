using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniAquoLoraDeviceModel : DeviceModel
    {
        public FiorentiniAquoLoraDeviceModel()
            : base(MdmServiceKind.Water,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniAquoLora,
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
                      TammDeviceFieldModelParam.DST_OFFSET,
                      TammDeviceFieldModelParam.DISPLAY_DATA_VISUALIZATION_WATER,
                      TammDeviceFieldModelParam.THRESHOLDS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS,
                      TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET,
                      TammDeviceFieldModelParam.LEAKAGE_INFO,
                      TammDeviceFieldModelParam.BURST_INFO,
                      TammDeviceFieldModelParam.OVERFLOW_INFO,
                      TammDeviceFieldModelParam.INVERSE_FLUX_INFO,
                      TammDeviceFieldModelParam.BATTERY_INFO,
                      TammDeviceFieldModelParam.TAMPERING_INFO,
                      TammDeviceFieldModelParam.ICE_INFO,
                      TammDeviceFieldModelParam.QM_INSTANTANEOUS,
                      TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                      TammDeviceFieldModelParam.VM_TOTALIZER,
                      TammDeviceFieldModelParam.INVERSE_FLOW_TOTALIZER,
                      TammDeviceFieldModelParam.REVERSE_INSTALLATION_INFO,
                      TammDeviceFieldModelParam.NIGHT_CONSUMPTION,
                      TammDeviceFieldModelParam.WMBUS_RADIO_MODULE,
                      TammDeviceFieldModelParam.LORA_RADIO_MODULE,
                      TammDeviceFieldModelParam.RADIO_INFO_FIORENTINI_AQUO,
                      TammDeviceFieldModelParam.PUSH_LORA_FIORENTINI_AQUO,
                      TammDeviceFieldModelParam.PUSH_WMBUS_FIORENTINI_AQUO,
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
                      new(UIModelParam.DST_OFFSET),
                      new(UIModelParam.DISPLAY_DATA_VISUALIZATION_WATER),
                      new(UIModelParam.THRESHOLDS),
                      new(UIModelParam.INSTANTANEOUS_FLOW_WATER),
                      new(UIModelParam.AIR_TEMPERATURE),
                      new(UIModelParam.WATER_TEMPERATURE),
                      new(UIModelParam.ISTANTANEOUS_TOTALIZER_WATER),
                      new(UIModelParam.INVERSE_FLOW_TOTALIZER_WATER),
                      new(UIModelParam.ICE_EVENT_START_DATE_WATER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_AQUO),

                      // Radio modules info
                      new(UIModelParam.RSSI_LORA),
                      new(UIModelParam.SPREADING_FACTOR_LORA),

                      // Batteries
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),

                      // Thresholds
                      new(UIModelParam.LEAKAGE_THRESHLOD_WATER),
                      new(UIModelParam.INVERSE_FLUX_THRESHLOD_WATER),

                      // Leakage
                      new(UIModelParam.LEAKAGE_TEST_DURATION),
                      new(UIModelParam.LEAKAGE_TEST_FLOW),
                      new(UIModelParam.LEAKAGE_EVENT_START_DATE_WATER),
                      new(UIModelParam.LEAKAGE_EVENT_END_DATE_WATER),

                      // Night consuption
                      new(UIModelParam.NIGHT_CONSUMPTION_THRESHOLD_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_START_HOUR_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_END_HOUR_WATER),
                      new(UIModelParam.NIGHT_CONSUMPTION_REMAINING_DAYS_OF_LIMITATION_WATER),

                      // Events
                      new(UIModelParam.BURST_EVENT_START_DATE_WATER),
                      new(UIModelParam.BURST_EVENT_END_DATE_WATER),
                      new(UIModelParam.OVERFLOW_EVENT_START_DATE_WATER),
                      new(UIModelParam.OVERFLOW_EVENT_END_DATE_WATER),
                      new(UIModelParam.INVERSE_FLUX_EVENT_START_DATE_WATER),
                      new(UIModelParam.INVERSE_FLUX_EVENT_END_DATE_WATER),
                      new(UIModelParam.BATTERY_EVENT_START_DATE_WATER),
                      new(UIModelParam.TAMPERING_EVENT_START_DATE_WATER),
                      new(UIModelParam.TAMPERING_EVENT_END_DATE_WATER),
                      new(UIModelParam.REVERSE_INSTALLATION_EVENT_START_DATE_WATER),
                      new(UIModelParam.REVERSE_INSTALLATION_EVENT_END_DATE_WATER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      // Communication
                      new(UIModelParam.PUSH_FIORENTINI_AQUO_WITH_PARAMETERS),
                      new(UIModelParam.FORCE_RADIO_ON),
                      new(UIModelParam.FORCE_LORA_JOIN),

                      // WMBus communication setup
                      new(UIModelParam.ENABLE_RADIO_SIGNAL_MBUS_AQUO_LORA),
                      new(UIModelParam.WMBUS_TRASMISSIONS_SETUP_AQUO_LORA),

                      // Lora communication setup
                      new(UIModelParam.ENABLE_RADIO_SIGNAL_LORA),
                      new(UIModelParam.DAILY_TRASMISSIONS_LORA),
                      new(UIModelParam.ENABLE_SPREADING_FACTOR_LORA),
                      new(UIModelParam.ENABLE_HOURLY_DATA_TRANSMISSION_LORA),

                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_INSTALLATION_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_AQUO_LORA,
                      SequenceModelParam.SEQUENCE_FORCE_LORA_JOIN,
                      SequenceModelParam.SEQUENCE_FORCE_RADIO_ON,
                  },
                  new DeviceActivityCode[]
                  {
                      DeviceActivityCode.ReadDiagnostics,
                      DeviceActivityCode.Installation,
                      DeviceActivityCode.CommunicationManagement,
                      DeviceActivityCode.CommunicationTest,
                      DeviceActivityCode.DiagnosticsReset,
                  },
                  TMSwFeatureCodes.Model_FiorentiniAquoLora_X600,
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
            .UseAfterWritingDelay(TimeSpan.FromMilliseconds(200))
            .UseAfterReadingDelay(TimeSpan.FromMilliseconds(200))
            .ConfigureNfcConnection(
                openTimeout: TimeSpan.FromSeconds(10),
                responseTimeout: TimeSpan.FromMilliseconds(2500),
                retries: 5);

            SupportsVersioning = false;

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;

            User0Password = "0001";
            User0PasswordTypeId = '1';
        }
    }
}
