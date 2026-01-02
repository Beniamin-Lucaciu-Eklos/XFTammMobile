using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitResetCurrentDiagnosticsAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET };

        public IEC21MetersitResetCurrentDiagnosticsAttribute(ITMDevice device) : base("9001", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitResetCurrentDiagnosticsAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue => new IEC21TypedValue() { {Register, Value } };

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue("0");
        }
    }
}
