using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class PinForItronLLSCPAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PIN };

        public PinForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 0, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            uint? pin = valuesForWriting.SimPin.Value.TryParseAsUInt();
            SetValue(pin is not null && pin.Value > 0 ? pin.Value : (uint)0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            string normalizedPin = Value.ToString(CultureInfo.InvariantCulture).FormatAsMinimumFourDigitsPin();
            valuesForReading.SimPin.SetValue(normalizedPin, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.SimPin.Value, false);
        }
    }
}