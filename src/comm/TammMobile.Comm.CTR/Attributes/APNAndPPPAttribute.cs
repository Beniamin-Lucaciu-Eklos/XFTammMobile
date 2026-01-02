using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class APNAndPPPAttribute : APNAndPPPBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN };

        public APNAndPPPAttribute(ITMDevice device)
            : base(CtrObj.GRPS_DCE1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(APNAndPPPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading)
        {
            return valuesForReading.Apn;
        }

        protected override IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Apn;
        }

        protected override IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading)
        {
            return valuesForReading.Username;
        }

        protected override IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Username;
        }

        protected override IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading)
        {
            return valuesForReading.Password;
        }

        protected override IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.Password;
        }

        public override ApnParameters Value { get; protected set; }
    }
}