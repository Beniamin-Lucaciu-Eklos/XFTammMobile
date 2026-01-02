using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRFieldBase : TMDeviceField
    {
        public SMPRFieldBase()
            : base(null, default, default)
        {
            Name = string.Format(nameof(SMPRFieldBase));
        }

        public override Type ValueType => throw new NotImplementedException();

        public override ITammDeviceField AcquireValue(object value)
        {
            throw new NotImplementedException();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            throw new NotImplementedException();
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            throw new NotImplementedException();
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            throw new NotImplementedException();
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            throw new NotImplementedException();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            throw new NotImplementedException();
        }

        protected override object OnGetValue()
        {
            throw new NotImplementedException();
        }
    }
}
