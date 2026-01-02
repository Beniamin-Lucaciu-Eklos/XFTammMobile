using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class APNAndPPP2Attribute : APNAndPPPBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_2 };

        public APNAndPPP2Attribute(ITMDevice device)
            : base(CtrObj.GRPS_DCE2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(APNAndPPP2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading)
        {
            return valuesForReading.Apn2;
        }

        protected override IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Apn;
        }

        protected override IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading)
        {
            return valuesForReading.Username2;
        }

        protected override IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Username;
        }

        protected override IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading)
        {
            return valuesForReading.Password2;
        }

        protected override IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Password;
        }

        public override ApnParameters Value { get; protected set; }
    }
}