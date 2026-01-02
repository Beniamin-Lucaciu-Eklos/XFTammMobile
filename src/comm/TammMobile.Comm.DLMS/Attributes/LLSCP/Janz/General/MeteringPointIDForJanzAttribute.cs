using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class MeteringPointIdForJanzAttribute : PodBaseAttribute
    {
        public new int MaxLength = 20;

        public MeteringPointIdForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 1, 10, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeteringPointIdForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = ParseStringOrByteValue(value).RemoveNullTerminator();

            if (!Value.IsNullOrEmpty())
                Value = Value.Trim();
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return Value.ToOctetString(MaxLength);
            }
        }
    }
}