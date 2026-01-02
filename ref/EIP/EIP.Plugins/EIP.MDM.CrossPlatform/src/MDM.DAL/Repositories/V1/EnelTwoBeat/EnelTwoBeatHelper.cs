using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static class EnelTwoBeatHelper
    {
        public static readonly List<string> CommandCodesForWS = new List<string> {
            MdmCommandCode.EndDeviceConfiguration
        };

        public static readonly List<string> WorkOrderCodesForWS = new List<string>
        {
            MdmWorkOrderCode.EndDeviceConfiguration
        };
    }
}
