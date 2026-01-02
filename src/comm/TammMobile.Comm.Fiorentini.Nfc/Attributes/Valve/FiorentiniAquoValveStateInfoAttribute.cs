using System.Collections;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Water.Fiorentini.SSMAquo;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes
{
    public class FiorentiniAquoValveStateInfoAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        private FiorentiniSsmAquoValveStatus _currentValveStatus;
        private byte _decalitersLimit;
        private byte _remainingDaysLimit;

        public FiorentiniAquoValveStateInfoAttribute(ITMDevice device)
            : base(0x6E, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoValveStateInfoAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((byte[])value);

            BitArray flagsVector = FiorentiniAquoHelper.ConvertByteArrayValueToBitArray(Value);
            _currentValveStatus = FiorentiniAquoHelper.GetValveStatusFromNibbleBitArray(flagsVector, 0, 3);

            _decalitersLimit = Value[5];
            _remainingDaysLimit = Value[6];
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ValveCurrentStatus.SetValue(_currentValveStatus, ValueException);

            bool? currentValveOutputState = _currentValveStatus.ToValveOutputState();
            if (currentValveOutputState is not null)
                valuesForReading.ValveState.SetValue(currentValveOutputState.Value, ValueException);
            else
                valuesForReading.ValveState.Invalidate(new TammCriticalDeviceValueException($"Unknown Valve Output State {_currentValveStatus}"));

            valuesForReading.Water.ValveDecalitersLimit.SetValue(System.Convert.ToSByte(_decalitersLimit), ValueException);
            valuesForReading.Water.ValveRemainingDaysLimit.SetValue(System.Convert.ToSByte(_remainingDaysLimit), ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ValveCurrentStatus.Invalidate(exInvalidate);
            valuesForReading.ValveState.Invalidate(exInvalidate);
            valuesForReading.Water.ValveDecalitersLimit.Invalidate(exInvalidate);
            valuesForReading.Water.ValveRemainingDaysLimit.Invalidate(exInvalidate);
        }
    }
}
