using TammMobile.Core.Activities;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Itron
{
    public class ItronGallusSvgR1DeviceModel : ItronGallusSvgBaseDeviceModel
    {
        public ItronGallusSvgR1DeviceModel()
        {
            SupportsVersioning = false;
            ModelVersion = DeviceModelVersionKind.ItronGallusSVGR1;
            _supportedParams.Remove(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION);
            _supportedParams.AddRange(
            new TammDeviceFieldModelParam[]
            {
                TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_MODEM,
                TammDeviceFieldModelParam.BATTERY_0_PERCENTAGE,
                TammDeviceFieldModelParam.BATTERY_1_PERCENTAGE,
                TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW,
                TammDeviceFieldModelParam.CHANGE_UNITS_STATUS,
                TammDeviceFieldModelParam.UNITS_STATUS_NOT_CONFIGURED,
                TammDeviceFieldModelParam.UNITS_STATUS_MAINTENANCE,
                TammDeviceFieldModelParam.UNITS_STATUS_NORMAL,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL,
                TammDeviceFieldModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED,
                TammDeviceFieldModelParam.VALVE_STATE,


            });
            _supportedUIParams.AddRange(
            new UIModelParamInfo[]
            {
                new UIModelParamInfo(UIModelParam.UNITS_STATUS),
                new UIModelParamInfo(UIModelParam.CURRENT_DIAGNOSTICS_MODEM_ITRON_GALLUS),
                new UIModelParamInfo(UIModelParam.BATTERY_CHANGE_ITRON_RF1_sVG_DLMS),
                new UIModelParamInfo(UIModelParam.BATTERY_0_REMAINING_PERCENTAGE),
                new UIModelParamInfo(UIModelParam.BATTERY_1_REMAINING_PERCENTAGE),

            });
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_COMMUNICATION_MANAGEMENT_METER_DLMS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_BATTERY_CHANGE_ITRON_RF1sVG_DLMS);
            _supportedSequenceParams.Add(SequenceModelParam.SEQUENCE_INSTALLATION_ITRON_GALLUS_SVG_DLMS);

            _supportedActivityCodes.Add(DeviceActivityCode.AdvancedSettings);
        }
    }

}
