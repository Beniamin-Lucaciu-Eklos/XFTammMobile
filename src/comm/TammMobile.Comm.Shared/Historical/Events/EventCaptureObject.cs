using TammMobile.Comm.Shared.Historical;

namespace TammMobile.Comm.Shared.Events
{
    public class EventCaptureObject : CaptureObject
    {
        public int EventCode { get; set; }

        public int EventCounter { get; set; }

        protected override bool OnAcquireRawValues()
        {
            return true;
        }
    }
}
