using SACObjects.Communications.Protocols;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.Fiorentini
{
    public abstract class ICCIDFiotecBaseAttribute : CtrStringAttribute
    {
        public ICCIDFiotecBaseAttribute(CtrObj objID, ITMDevice device, MicroOperationParam supportedMicroOpeParam, params TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var parsedValue = value.InternalInfo.CCID;
            SetValue(parsedValue);
        }

        protected abstract IDeviceValue<string> ValueForWritingICCID(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingICCID(IDeviceValues valuesForReading);

        protected abstract string GetSetValue(IDeviceValues valuesForWriting);

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueForReadingICCID(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingICCID(valuesForReading).SetValue(Value, ValueForWritingICCID(valuesForWriting).ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingICCID(valuesForReading).Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(GetSetValue(valuesForWriting));
        }

        public override IEnumerable<byte> TypedValue => Encoding.ASCII.GetBytes(Value ?? string.Empty);
    }
}
