using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using System;
using System.Text;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public abstract class TelAttribute : CtrStringAttribute
    {
        public TelAttribute(CtrObj objID, ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            Value = null;
            var parsedValue = value.CurrentDeviceConfiguration.SimData;
            if (parsedValue != null
                && parsedValue.TelephoneNumber != null)
            {
                string _value = parsedValue.TelephoneNumber;
                int index = _value.IndexOf(";");
                if (index >= 0)
                    Value = _value.Substring(0, index);
                else
                    Value = _value;
            }

            SetValue(Value);
        }

        public override string Value { get; protected set; }

        public static byte[] TelephoneNumberToByteArray(string telNumber, ProtocolVersion protocolVersion)
        {
            byte[] result;

            if ((protocolVersion & ProtocolVersion.CTR_ANY_V2) != 0)
            {
                result = new byte[21];
                for (int i = 0; i < result.Length; i++)
                    result[i] = 0x00;
                byte[] telNumberByteArray = Encoding.ASCII.GetBytes(telNumber);

                int index = 0;
                result[index] = 0x03;

                for (int j = 0; j < System.Math.Min(14, telNumberByteArray.Length); j++)
                {
                    result[++index] = telNumberByteArray[j];
                }
            }
            else if ((protocolVersion & ProtocolVersion.CTR_ANY_V8) != 0)
            {
                result = new byte[22];
                for (int i = 0; i < result.Length; i++)
                    result[i] = 0x00;
                byte[] telNumberByteArray = Encoding.ASCII.GetBytes(telNumber);

                int index = 0;
                result[index] = 0x03;

                for (int j = 0; j < System.Math.Min(16, telNumberByteArray.Length); j++)
                {
                    result[++index] = telNumberByteArray[j];
                }
                result[17] = 0x01;
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + protocolVersion.ToString() + "' for Tel Attribute");

            return result;
        }

        protected abstract IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ValueForWritingTel(valuesForWriting).Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueForReadingTel(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingTel(valuesForReading).SetValue(ValueForWritingTel(valuesForWriting).Value, ValueForWritingTel(valuesForWriting).ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingTel(valuesForReading).Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = ValueForReadingTel(values).Value;
            return descriptiveValue;
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = "SMS;" + Value;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}