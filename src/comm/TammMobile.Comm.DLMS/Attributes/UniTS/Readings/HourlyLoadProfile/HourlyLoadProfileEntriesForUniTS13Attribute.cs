using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesForUniTS13Attribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_UNITS_13 };

        public HourlyLoadProfileEntriesForUniTS13Attribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 2, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesForUniTS13Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
