using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Methods
{
    public class IEC21MetersitAutoConnectModeAttribute : IEC21TMDeviceField<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION };

        public IEC21MetersitAutoConnectModeAttribute(ITMDevice device)
            : base("3003", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitAutoConnectModeAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string val = value[0];
            Value = val is not null ? val.Contains("1") : false;
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value ? "01" : "00");
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IsSacCommunicationEnabled.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IsSacCommunicationEnabled.Invalidate(exInvalidate);
        }

        public override bool Value { get; protected set; }
    }
}
