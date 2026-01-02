using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes
{
    public abstract class DLMSNumericAttribute<T> : DLMSAttribute<T>
        where T : struct
    {
        public DLMSNumericAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device)
        {
        }

        public DLMSNumericAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            if (ReadMode != TammDeviceFieldReadMode.None)
            {
                SetValue((T)value);
            }
            else
            {
                throw new InvalidOperationException();
            }
        }

        public override T Value { get; protected set; }
    }

    public class DLMSByteAttribute : DLMSNumericAttribute<byte>
    {
        public DLMSByteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsUnsigned(Value);
            }
        }
    }

    public class DLMSSByteAttribute : DLMSNumericAttribute<sbyte>
    {
        public DLMSSByteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSSByteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsInteger(Value);
            }
        }
    }

    public class DLMSBoolAttribute : DLMSNumericAttribute<bool>
    {
        public DLMSBoolAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSBoolAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsBool(Value);
            }
        }
    }

    public class DLMSShortAttribute : DLMSNumericAttribute<short>
    {
        public DLMSShortAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSShortAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsLong(Value);
            }
        }
    }

    public class DLMSUShortAttribute : DLMSNumericAttribute<ushort>
    {
        public DLMSUShortAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsLongUnsigned(Value);
            }
        }
    }

    public class DLMSIntAttribute : DLMSNumericAttribute<int>
    {
        public DLMSIntAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSIntAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsDoubleLong(Value);
            }
        }
    }

    public class DLMSUIntAttribute : DLMSNumericAttribute<uint>
    {
        public DLMSUIntAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSUIntAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Value);
            }
        }
    }

    public class DLMSUInt64Attribute : DLMSNumericAttribute<UInt64>
    {
        public DLMSUInt64Attribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsLong64Unsigned(Value);
            }
        }
    }

    public class DLMSLongAttribute : DLMSNumericAttribute<long>
    {
        public DLMSLongAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : this(obis, classId, id, device, default)
        {
        }

        public DLMSLongAttribute(byte[] obis, ushort classId, byte id, ITMDevice device,
                                    MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsLong64(Value);
            }
        }
    }
}
