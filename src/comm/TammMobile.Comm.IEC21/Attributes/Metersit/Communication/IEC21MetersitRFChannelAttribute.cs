using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitRFChannelAttribute : IEC21TMDeviceField<PhysicalChannel>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_CHANNEL_PLAN };

        private const string Channel1a = "020501";
        private const string Channel1b = "020502";
        private const string Channel2a = "010503";
        private const string Channel2b = "010504";
        private const string Channel3a = "020505";
        private const string Channel3b = "020506";

        public IEC21MetersitRFChannelAttribute(ITMDevice device)
            : base("7004", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitRFChannelAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string channelValue = value[0];

            switch (channelValue)
            {
                case Channel1a:
                    Value = PhysicalChannel.Channel_1a;
                    break;
                case Channel1b:
                    Value = PhysicalChannel.Channel_1b;
                    break;
                case Channel2a:
                    Value = PhysicalChannel.Channel_2a;
                    break;
                case Channel2b:
                    Value = PhysicalChannel.Channel_2b;
                    break;
                case Channel3a:
                    Value = PhysicalChannel.Channel_3a;
                    break;
                case Channel3b:
                    Value = PhysicalChannel.Channel_3b;
                    break;
                default:
                    throw new TammCriticalDeviceValueException($"Unknown channelValue: {channelValue}");
            }
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string rawValue;
                switch (Value)
                {
                    case PhysicalChannel.Channel_1a:
                        rawValue = Channel1a;
                        break;
                    case PhysicalChannel.Channel_1b:
                        rawValue = Channel1b;
                        break;
                    case PhysicalChannel.Channel_2a:
                        rawValue = Channel2a;
                        break;
                    case PhysicalChannel.Channel_2b:
                        rawValue = Channel2b;
                        break;
                    case PhysicalChannel.Channel_3a:
                        rawValue = Channel3a;
                        break;
                    case PhysicalChannel.Channel_3b:
                        rawValue = Channel3b;
                        break;

                    default:
                        throw new ArgumentException($"Invalid value {Value}");
                }

                IEC21TypedValue tv = new IEC21TypedValue
                {
                    { Register, rawValue }
                };

                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.RFChannel.Value.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.RFChannel.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.RFChannel.SetValue(valuesForWriting.RFChannel.Value, valuesForWriting.RFChannel.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.RFChannel.Invalidate(exInvalidate);
        }

        public override PhysicalChannel Value { get; protected set; }
    }
}
