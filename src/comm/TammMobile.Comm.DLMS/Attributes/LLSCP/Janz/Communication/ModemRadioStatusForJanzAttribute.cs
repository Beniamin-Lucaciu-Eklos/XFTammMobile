using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Communication
{
    public class ModemRadioStatusForJanzAttribute : DLMSAttribute<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MODEM_STATUS };

        private const byte On = 1;
        private const byte Off = 0;

        public ModemRadioStatusForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 128, 30, 11, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ModemRadioStatusForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsUnsigned(Value); } }

        protected override void OnAcquireValue(object value)
        {
            Value = (byte)value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ModemStatus status = Value == Off
                ? ModemStatus.Off
                : ModemStatus.On;
            valuesForReading.ModemStatus.SetValue(status, ValueException);

        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ModemStatus.Value == ModemStatus.On ? On : Off);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ModemStatus.SetValue(valuesForWriting.ModemStatus.Value, ValueException);
        }

        protected override void InvalidateReading(TammValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ModemStatus.Invalidate(exInvalidate);
        }

        public override byte Value { get; protected set; }
    }
}