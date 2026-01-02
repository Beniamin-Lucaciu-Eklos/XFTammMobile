using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public abstract class LoadCaptureObjectsBaseForJanzAttribute : DLMSAttribute<DeviceSearchCriteria>
    {
        public LoadCaptureObjectsBaseForJanzAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParam)
            : base(obis, classId, id, device, microOpeParam, modelParam)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
        }

        public DeviceReadingsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected abstract DeviceReadingsSearchResult BuildResult();

        public override DeviceSearchCriteria Value { get; protected set; }
    }
}
