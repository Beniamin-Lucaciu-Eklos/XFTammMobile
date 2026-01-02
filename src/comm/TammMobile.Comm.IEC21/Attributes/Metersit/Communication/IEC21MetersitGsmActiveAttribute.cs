using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitGsmActiveAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GPRS_STATUS_METERSIT_NBIOT };

        private readonly string _command = "128";

        public IEC21MetersitGsmActiveAttribute(ITMDevice device)
            : base("8100", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitGsmActiveAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { { Register, _command } };
    }
}
