using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class Tel1Attribute : TelAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SIM_TEL };

        public Tel1Attribute(ITMDevice device)
            : base(CtrObj.RifTelServer1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Tel1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting)
        {
            var rightDeviceValue = valuesForWriting.SimTelephoneNumber;
            return rightDeviceValue;
        }

        protected override IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimTelephoneNumber;
        }
    }
}