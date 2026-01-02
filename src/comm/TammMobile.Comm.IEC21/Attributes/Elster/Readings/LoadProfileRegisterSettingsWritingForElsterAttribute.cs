using TammMobile.Comm.IEC21.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Readings
{
    public class LoadProfileRegisterSettingsWritingForElsterAttribute : IEC21TMDeviceField<ElsterLoadProfileRegister>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TRACE_CONFIGURATION_ELSTER };

        public LoadProfileRegisterSettingsWritingForElsterAttribute(ITMDevice device)
            : base("551001", $"{ElsterLoadProfileRegister.NDHex}00", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoadProfileRegisterSettingsWritingForElsterAttribute), SupportedModelParams);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                SetValue(new ElsterLoadProfileRegister());

                //string register = Register.Remove(6, 6);

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, ElsterLoadProfileRegister.NDHex + "00");

                return tv;
            }
        }

        protected override void OnAcquireValue(string[] value)
        {
            //ACK
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }

        public override ElsterLoadProfileRegister Value { get; protected set; }
    }
}
