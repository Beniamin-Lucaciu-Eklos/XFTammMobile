using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings
{
    public abstract class IECLogbookEventsCaptureObjectAttribute : IEC21StringAttribute
    {
        protected IECLogbookEventsCaptureObjectAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected abstract DeviceEventsSearchResult BuildResult();
    }
}
