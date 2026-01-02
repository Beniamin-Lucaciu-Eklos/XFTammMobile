using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enel.SMPR
{
    public interface ISMPRIdentityData : IDeviceIdentityData
    {
    }

    public class SMPRIdentityData : DeviceIdentityData, ISMPRIdentityData
    {
        public SMPRIdentityData(ITMDevice device)
            : base(device)
        {

        }
    }
}
