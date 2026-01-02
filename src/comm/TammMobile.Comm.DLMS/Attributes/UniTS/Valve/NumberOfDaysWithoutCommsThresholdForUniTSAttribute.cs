using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class NumberOfDaysWithoutCommsThresholdForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_NUMBER_OF_DAYS_WITHOUT_COMMUNICATIONS_THRESHOLD };

        public NumberOfDaysWithoutCommsThresholdForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 5, 255 }, 21, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NumberOfDaysWithoutCommsThresholdForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsArray(new Tsm.Dlms.Type.DlmsData[] { new Tsm.Dlms.Type.DlmsLongUnsigned(this.Value) }); } }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object[])value) as Tsm.Dlms.Type.DlmsData[];
            base.OnAcquireValue(dlmsData[0].Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort numberOfDays = valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value is not null ? valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value.Value : (ushort)0;
            SetValue(numberOfDays);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(Value != 0 ? Value : (ushort?)null, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.SetValue(valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.Value, valuesForWriting.ValveNumberOfDaysWithoutCommsThreshold.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveNumberOfDaysWithoutCommsThreshold.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.ValveNumberOfDaysWithoutCommsThreshold.Value, false);
        }
    }
}