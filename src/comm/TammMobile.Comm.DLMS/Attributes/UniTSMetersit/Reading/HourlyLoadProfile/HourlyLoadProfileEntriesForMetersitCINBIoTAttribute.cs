using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesForMetersitCINBIoTAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_METERSIT_CI_NBIOT };

        public HourlyLoadProfileEntriesForMetersitCINBIoTAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 1, 4, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesForMetersitCINBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
