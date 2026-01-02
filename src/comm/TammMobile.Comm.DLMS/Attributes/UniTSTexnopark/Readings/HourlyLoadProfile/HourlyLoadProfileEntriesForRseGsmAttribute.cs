using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSTexnopark.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesForRseGsmAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_STORAGE_MAX_DEPTH_FIORENTINI_RSE };

        public HourlyLoadProfileEntriesForRseGsmAttribute(ITMDevice device)
            : base(new byte[] { 7, 1, 99, 99, 2, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesForRseGsmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
