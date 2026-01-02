using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitRadioModuleCommutationTMDeviceFieldMethod : IEC21MetersitDeviceStatusBaseAttribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RADIO_MODULE };

        public IEC21MetersitRadioModuleCommutationTMDeviceFieldMethod(ITMDevice device)
            : base(device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitRadioModuleCommutationTMDeviceFieldMethod), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForReading.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? DeviceStatus.Normal : DeviceStatus.NotConfigured);
        }
    }
}