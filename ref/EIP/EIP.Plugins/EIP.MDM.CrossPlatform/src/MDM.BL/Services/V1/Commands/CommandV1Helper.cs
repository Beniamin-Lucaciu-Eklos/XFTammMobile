using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public static class CommandV1Helper
    {
        public static bool IsEnel2GDevice(string hesProtocolCode)
        {
            return !hesProtocolCode.IsNullOrEmpty() && hesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCode2GPrefix);
        }

        public static bool IsEnel1GDevice(string hesProtocolCode)
        {
            return !hesProtocolCode.IsNullOrEmpty() && hesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCode1GPrefix);
        }

        public static bool IsEnel1GOrComparableDevice(string hesProtocolCode)
        {
            return hesProtocolCode.IsNullOrEmpty() || !hesProtocolCode.StartsWith(MdmConstants.EnelHesProtocolCode2GPrefix);
        }

    }
}
