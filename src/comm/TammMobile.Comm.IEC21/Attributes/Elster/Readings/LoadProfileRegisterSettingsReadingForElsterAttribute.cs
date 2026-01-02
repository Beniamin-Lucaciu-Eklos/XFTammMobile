using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Readings
{
    public class LoadProfileRegisterSettingsReadingForElsterAttribute : IEC21TMDeviceField<ElsterLoadProfileRegister>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TRACE_CONFIGURATION_ELSTER };

        public LoadProfileRegisterSettingsReadingForElsterAttribute(ITMDevice device)
            : base("551001", "04", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoadProfileRegisterSettingsReadingForElsterAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string retValData = value[0].Substring(0, 4);
            Value = new ElsterLoadProfileRegister();
            Value.NumberOfPacketToBeRead = ElsterHelper.ExtractNumberOfPacketToBeRead(retValData);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }

        public override ElsterLoadProfileRegister Value { get; protected set; }
    }
}
