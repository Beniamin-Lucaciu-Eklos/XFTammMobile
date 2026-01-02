using System;
using System.Linq;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures
{
    public class FiorentiniAquoZeroConsumptionEventDatesAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ZERO_CONSUMPTION_INFO };

        private DateTime? _startDate;
        private DateTime? _endDate;

        public FiorentiniAquoZeroConsumptionEventDatesAttribute(ITMDevice device)
            : base(0x4F, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoZeroConsumptionEventDatesAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] arrayValue = (byte[])value;

            SetValue(arrayValue);

            var nullTime = new byte[] { 255, 255 };
            var initialTime = new byte[] { 0, 0 };

            byte[] startDate = Value.Take(3).Concat(arrayValue[0] == 255 ? nullTime : initialTime).ToArray();
            byte[] endDate = Value.Skip(3).Take(3).Concat(arrayValue[0] == 255 ? nullTime : initialTime).ToArray();

            _startDate = FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(startDate);
            _endDate = FiorentiniAquoHelper.SafeConvertByteArrayValueToDateTime(endDate);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ZeroConsumptionEventStartDate.SetValue(_startDate, ValueException);
            valuesForReading.Water.ZeroConsumptionEventEndDate.SetValue(_endDate, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.ZeroConsumptionEventStartDate.Invalidate(exInvalidate);
            valuesForReading.Water.ZeroConsumptionEventEndDate.Invalidate(exInvalidate);
        }
    }
}
