using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes
{
    public abstract class FiorentiniAquoDeviceField : FiorentiniNfcDeviceField
    {
        public FiorentiniAquoDeviceField(byte command, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(command, device, microOpeParam, modelParams)
        {
            ValueException = new TammMissingDeviceValueException();
            Name = this.GetType().Name.Replace("Attribute", string.Empty);
        }

        public virtual SsmAquoTypedValue TypedValue => null;
    }

    public abstract class FiorentiniAquoDeviceField<T> : FiorentiniAquoDeviceField
    {
        public FiorentiniAquoDeviceField(byte command, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(command, device, MicroOperationParam.Unassigned, modelParams)
        {
        }

        public FiorentiniAquoDeviceField(byte command, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
           : base(command, device, microOpeParam, modelParams)
        {
        }

        public virtual void SetValue(T value)
        {
            SetValue(value, null, true);
        }

        public virtual void SetValue(T value, TammDeviceValueException valueException)
        {
            SetValue(value, valueException, IsExpected);
        }

        public virtual void SetValue(T value, TammDeviceValueException valueException, bool isExpected)
        {
            ValueException = valueException;
            Value = value;
            IsExpected = isExpected;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override sealed object OnGetValue()
        {
            return Value;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            //managed by derived classes
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //managed by derived classes
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //managed by derived classes
            return null;
        }

        public new abstract T Value { get; protected set; }

        public override Type ValueType { get { return typeof(T); } }
    }
}
