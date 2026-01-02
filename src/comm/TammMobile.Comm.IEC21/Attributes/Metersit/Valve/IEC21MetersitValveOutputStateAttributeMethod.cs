using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveOutputStateAttributeMethod : IEC21TMDeviceField<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        public IEC21MetersitValveOutputStateAttributeMethod(ITMDevice device)
            : base("5", "1", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveOutputStateAttributeMethod), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            //nothing to do here
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                const string OpenedValue = "0";
                const string CloseValue = "1";
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value ? OpenedValue : CloseValue);
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ValveState.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveState.SetValue(valuesForWriting.ValveState.Value, valuesForWriting.ValveState.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveState.Invalidate(exInvalidate);
        }

        public override bool Value { get; protected set; }
    }
}