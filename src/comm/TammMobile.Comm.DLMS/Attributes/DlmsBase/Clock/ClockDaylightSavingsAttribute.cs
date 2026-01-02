using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsAttribute : DLMSAttribute<byte[]>
    {
        public ClockDaylightSavingsAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsOctetString(Value); } }

        protected override void OnAcquireValue(object value)
        {
            SetValue((byte[])value);
        }

        public override bool IsValid { get { return ValueException is null && Value is not null && Value.Length == 12; } }

        public override byte[] Value { get; protected set; }
    }
}
