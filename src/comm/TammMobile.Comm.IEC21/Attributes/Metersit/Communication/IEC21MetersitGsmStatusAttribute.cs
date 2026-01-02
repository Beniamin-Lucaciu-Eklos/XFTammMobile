using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitGsmStatusAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GPRS_STATUS_METERSIT_NBIOT };

        public GsmStatus GsmStatus { get; protected set; }

        public IEC21MetersitGsmStatusAttribute(ITMDevice device)
            : base("8101", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitGsmStatusAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            GsmStatus = IEC21MetersitHelper.ParseMetersitGsmStatus(Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatus.SetValue(GsmStatus);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatus.Invalidate(exInvalidate);
        }
    }
}
