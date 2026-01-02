using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile
{
    public class DailyLoadProfileProfileEntriesForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_STORAGE_MAX_DEPTH };

        public DailyLoadProfileProfileEntriesForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileProfileEntriesForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
