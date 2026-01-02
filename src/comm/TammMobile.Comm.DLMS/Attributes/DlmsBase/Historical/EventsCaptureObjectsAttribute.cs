using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical
{
    public abstract class EventsCaptureObjectsAttribute : DLMSAttribute<DeviceSearchCriteria<ushort>>
    {
        protected EventsCaptureObjectsAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParam)
            : base(obis, classId, id, device, microOpeParam, modelParam)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
        }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected abstract DeviceEventsSearchResult BuildResult();

        public override DeviceSearchCriteria<ushort> Value { get; protected set; }

        public const int GMEEventDateTime_Index = 0;

        public const int GMEEventCodeNumber_Index = 1;
    }
}
