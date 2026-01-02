using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical
{
    public abstract class DailyLoadProfileCaptureObjectsAttribute : DLMSAttribute<DeviceSearchCriteria<DateTime>>
    {
        public DailyLoadProfileCaptureObjectsAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParam)
            : base(obis, classId, id, device, microOpeParam, modelParam)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
        }

        public DeviceMeasuresSearchResult GetSearchResult() => BuildResult();

        protected abstract DeviceMeasuresSearchResult BuildResult();

        public override DeviceSearchCriteria<DateTime> Value { get; protected set; }
    }
}
