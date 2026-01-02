using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveEnablePinForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_ENABLE_PASSWORD };

        public ValveEnablePinForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 1, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveEnablePinForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort? valveEnablePin = valuesForWriting.ValveEnablePin.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            SetValue(valveEnablePin is not null && valveEnablePin.Value > 0 ? valveEnablePin.Value : (ushort)0);
            //SetValue(valveEnablePin is not null ? valveEnablePin.Value : (ushort)0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveEnablePin.SetValue(Value.ToString(CultureInfo.InvariantCulture), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveEnablePin.SetValue(valuesForWriting.ValveEnablePin.Value, valuesForWriting.ValveEnablePin.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveEnablePin.Invalidate(exInvalidate);
        }
    }
}
