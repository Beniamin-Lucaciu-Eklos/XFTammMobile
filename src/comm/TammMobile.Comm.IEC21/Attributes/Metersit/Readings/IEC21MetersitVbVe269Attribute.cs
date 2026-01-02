using System.Collections.Generic;
using TammMobile.Comm.IEC21.Attributes.Historical;
using TammMobile.Comm.IEC21.Types.Readings.LoadProfile;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Readings
{
    public class IEC21MetersitVbVe269Attribute : DailyLoadProfileForIecAttribute<IEC21LoadProfileMetersitCaptureObject>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VB_VE_269_METERSIT };

        public IEC21MetersitVbVe269Attribute(ITMDevice device)
            : base("900", DefaultRegisterArgument, DefaultRegistersCount, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitVbVe269Attribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            var captureObject = new IEC21LoadProfileMetersitCaptureObject();
            captureObject.SetData(value, 1, Device.Logger);
            SetValue(new List<IEC21LoadProfileMetersitCaptureObject> { captureObject });
        }
    }
}