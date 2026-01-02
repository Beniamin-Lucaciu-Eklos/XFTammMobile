using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitDeviceStatusBaseAttribute : IEC21TMDeviceField<DeviceStatus>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.UNITS_STATUS };

        private const string Normal = "1";
        private const string NotConfigured = "0";

        protected IEC21MetersitDeviceStatusBaseAttribute(ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
             : base("3002", "1", device, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            SetValue(value[0] == Normal ? DeviceStatus.Normal : DeviceStatus.NotConfigured);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(Value, ValueException);

            //Lo stato determina anche la comunicazione con il sac e con il concentratore
            bool isNormalDeviceStatus = Value == DeviceStatus.Normal;
            UniTSPM1NetworkStatusModeFlags rfMode = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, isNormalDeviceStatus);
            valuesForReading.PM1NetworkStatus.SetValue(rfMode);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);

            bool isNormalDeviceStatus = valuesForWriting.Status.Value == DeviceStatus.Normal;
            UniTSPM1NetworkStatusModeFlags rfMode = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, isNormalDeviceStatus);
            valuesForReading.PM1NetworkStatus.SetValue(rfMode, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
            valuesForReading.PM1NetworkStatus.Invalidate(exInvalidate);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value == DeviceStatus.Normal ? Normal : NotConfigured);
                return tv;
            }
        }
        public override DeviceStatus Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException is null && this.Value != DeviceStatus.InError; } }
    }

    public class IEC21MetersitDeviceStatusAttribute : IEC21MetersitDeviceStatusBaseAttribute
    {
        public IEC21MetersitDeviceStatusAttribute(ITMDevice device)
            : base(device, SupportedModelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitDeviceStatusAttribute), SupportedModelParams);
        }
    }
}
