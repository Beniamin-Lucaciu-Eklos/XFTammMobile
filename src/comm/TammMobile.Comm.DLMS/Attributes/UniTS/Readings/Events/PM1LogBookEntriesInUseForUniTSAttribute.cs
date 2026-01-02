using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class PM1LogbookEntriesInUseForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_LOGBOOK_DOWNLOADABLE_RECORDS };

        public PM1LogbookEntriesInUseForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogbookEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
