using SACObjects.Communications.Protocols;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class Tel2Attribute : TelAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SIM_TEL2 };

        public Tel2Attribute(ITMDevice device)
            : base(CtrObj.RifTelServer2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Tel2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.SimTelephoneNumber;
        }

        protected override IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading)
        {
            return valuesForReading.SimTelephoneNumber2;
        }
    }
}