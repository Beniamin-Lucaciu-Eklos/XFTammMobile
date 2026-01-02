using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Valve
{
    public class TamperingAttemptsThresholdForItronGallusAttribute : DLMSIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_TAMPERING_ATTEMPTS_THRESHOLD };

        public TamperingAttemptsThresholdForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 94, 39, 25, 255 }, 21, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TamperingAttemptsThresholdForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsArray(new Tsm.Dlms.Type.DlmsData[] { new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)Value) }); } }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object[])value) as Tsm.Dlms.Type.DlmsData[];
            base.OnAcquireValue(dlmsData[0].Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue((int)(valuesForWriting.ValveTamperingAttemptsThreshold.Value ?? 0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue((uint?)(Value != 0 ? Value : (int?)null), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.SetValue(valuesForWriting.ValveTamperingAttemptsThreshold.Value, valuesForWriting.ValveTamperingAttemptsThreshold.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveTamperingAttemptsThreshold.Invalidate(exInvalidate);
        }
    }
}