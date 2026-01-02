using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Fiorentini
{
    public class FiorentiniSSMAquoDeviceModel : DeviceModel
    {
        public FiorentiniSSMAquoDeviceModel()
            : base(MdmServiceKind.Water,
                  TMManufacturer.FIORENTINI,
                  DeviceModelKind.FiorentiniSsmAquoEv,
                  TammMobileDeviceKind.GdM,
                  TammMobileDeviceProtocolKind.FiorentiniNfc,
                  ProtocolVersion.NFC_FIORENTINI,
                  MdmSecurityKeyKind.Password.EnvelopInArray(),
                  CommunicationProfile.NFC,
                  new TammDeviceFieldModelParam[]
                  {
                      // General
                      TammDeviceFieldModelParam.SERIAL_NUMBER,
                      TammDeviceFieldModelParam.LDN_UI_BOARD,
                      TammDeviceFieldModelParam.RANGE_AND_Q3_FIORENTINI_SSM_AQUO,
                      TammDeviceFieldModelParam.FW,
                      TammDeviceFieldModelParam.CLOCK_DATE_TIME,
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
                      TammDeviceFieldModelParam.VALVE_STATE,
                      TammDeviceFieldModelParam.VALVE_LIMITS_FIORENTINI_AQUO,
                      TammDeviceFieldModelParam.QM_INSTANTANEOUS,
                      TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS,
                      TammDeviceFieldModelParam.VM_TOTALIZER,
                      TammDeviceFieldModelParam.INVERSE_FLOW_TOTALIZER,
                      TammDeviceFieldModelParam.WMBUS_RADIO_MODULE,
                      TammDeviceFieldModelParam.LORA_RADIO_MODULE,
                      TammDeviceFieldModelParam.PUSH_LORA_FIORENTINI_AQUO,
                      TammDeviceFieldModelParam.PUSH_WMBUS_FIORENTINI_AQUO,
                  },
                  new UIModelParamInfo[]
                  {
                      // General
                      new(UIModelParam.SN),
                      new(UIModelParam.SN_EDITING_IN_MODEL_SELECTION),
                      new(UIModelParam.DEVICE_PASSWORD),
                      new(UIModelParam.LDN_UI_BOARD),
                      new(UIModelParam.RANGE_AND_Q3),
                      new(UIModelParam.DN),
                      new(UIModelParam.FLOW),
                      new(UIModelParam.FW),
                      new(UIModelParam.CLOCK_DATE_TIME),
                      new(UIModelParam.DISPLAY_DATA_VISUALIZATION_WATER),
                      new(UIModelParam.THRESHOLDS),
                      new(UIModelParam.INSTANTANEOUS_FLOW_WATER),
                      new(UIModelParam.AIR_TEMPERATURE),
                      new(UIModelParam.WATER_TEMPERATURE),
                      new(UIModelParam.ISTANTANEOUS_TOTALIZER_WATER),
                      new(UIModelParam.INVERSE_FLOW_TOTALIZER_WATER),
                      new(UIModelParam.DEVICE_PASSWORD),
                      new(UIModelParam.ICE_EVENT_START_DATE_WATER),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_FIORENTINI_AQUO),
                      new(UIModelParam.CURRENT_DIAGNOSTICS_RESET),

                      // Batteries
                      new(UIModelParam.BATTERY_0_REMAINING_TIME),
                      new(UIModelParam.BATTERY_1_REMAINING_TIME),

                      // Valve
                      new(UIModelParam.VALVE_STATE),
                      new(UIModelParam.VALVE_REMOTE_CONTROL),
                      new(UIModelParam.VALVE_CLOSURE_CAUSE),
                      new(UIModelParam.VALVE_CONFIGURATION_PGV_UNITS),
                      new(UIModelParam.VALVE_ENABLE_PASSWORD),
                      new(UIModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMS_THRESHOLD),
                      new(UIModelParam.VALVE_REMOTE_DISCONNECT),
                      new(UIModelParam.VALVE_REMOTE_RECONNECT),
                      new(UIModelParam.VALVE_ALLOWED_DAILY_CONSUMPTION_WATER),
                      new(UIModelParam.VALVE_LIMITATION_DAYS_REMAINING_WATER),
                      new(UIModelParam.VALVE_DECALITERS_LIMIT_WATER),
                      new(UIModelParam.VALVE_REMAINING_DAYS_LIMIT_WATER),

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

                      new(UIModelParam.ENABLE_RADIO_SIGNAL_MBUS_AQUO_LORA),
                      new(UIModelParam.PUSH_FIORENTINI_AQUO),

                  },
                  new SequenceModelParam[]
                  {
                      SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_INSTALLATION_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_DIAGNOSTICS_RESET_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_VALVE_CONFIGURATION_FIORENTINI_SSM_AQUO,
                      SequenceModelParam.SEQUENCE_VALVE_STATE_MANAGEMENT_FIORENTINI_SSM_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_FIORENTINI_AQUO,
                      SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_FIORENTINI_AQUO_LORA,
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
                  },
                  null,
                  new Calibro[]
                  {
                      Calibro.Undefined,
                  },
                  new string[] { KnownDeviceModels.ManufacturerFiorentini })
        {
            AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfiguratorOEM)
            .AddDeviceModule(MdmSwSettingConstants.TammMobileModuleCodeForWaterSmartMetersConfigurator)
            .UseType("03")
            .UseVersion("01")
            .UseAfterWritingDelay(TimeSpan.FromMilliseconds(200))
            .UseAfterReadingDelay(TimeSpan.FromMilliseconds(200));

            SupportsVersioning = false; // ok

            VolumeIntegerDigits = 5;
            VolumeFractionDigits = 3;

            User0Password = "0001";
            User0PasswordTypeId = '1';
        }
    }
}
