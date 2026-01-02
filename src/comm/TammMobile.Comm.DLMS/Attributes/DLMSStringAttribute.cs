using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes
{
    public abstract class DLMSStringAttribute : DLMSAttribute<string>
    {
        public DLMSStringAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, MicroOperationParam.Unassigned)
        {
        }

        public DLMSStringAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(ParseStringOrByteValue(value));
        }

        protected string ParseStringOrByteValue(object value)
        {
            string parsedValue;

            if (value is byte[])
                parsedValue = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
            else
                parsedValue = (string)value;

            return parsedValue;
        }

        public override string Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }

    public class DLMSOctetStringAttribute : DLMSStringAttribute
    {
        public DLMSOctetStringAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, MicroOperationParam.Unassigned)
        {
        }

        public DLMSOctetStringAttribute(byte[] obis, ushort classId, byte id,
                                        ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
           : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return Value.ToOctetString();
            }
        }
    }
}