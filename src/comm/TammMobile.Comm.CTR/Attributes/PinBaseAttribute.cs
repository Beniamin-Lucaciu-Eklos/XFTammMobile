using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public abstract class PinBaseAttribute : CtrStringAttribute
    {
        public PinBaseAttribute(CtrObj objID, ITMDevice device, MicroOperationParam supportedMicroOpeParam, params TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        private const string NullPin = "0000";

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.CurrentDeviceConfiguration.SimData.PIN.RemoveNullTerminator();

            if (parsedValue.IsNullOrWhiteSpace() || parsedValue == NullPin)
            {
                parsedValue = null;
            }

            SetValue(parsedValue);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(GetValueForWritingPin(valuesForWriting).Value);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.SimPin.Value;
            return descriptiveValue;
        }

        protected abstract IDeviceValue<string> GetValueForWritingPin(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> GetValueForReadingPin(IDeviceValues valuesForReading);

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            GetValueForReadingPin(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            GetValueForReadingPin(valuesForReading).SetValue(GetValueForWritingPin(valuesForWriting).Value, GetValueForWritingPin(valuesForWriting).ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetValueForReadingPin(valuesForReading).Invalidate(exInvalidate);
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();

            string valueToWrite = !Value.IsNullOrWhiteSpace() ? Value : NullPin;
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, valueToWrite);
            return ctrValue;
        }
    }
}
