using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public InternalCommandV1 ParseTammHesOutcomeContentForInternalCommand(string raw)
        {
            var icmd = CommandOutcomeHelper.ParseTammHesOutcomeContentForInternalCommand(raw, UnitOfWork.Context);
            return icmd;
        }

        public InternalCommandV1 ParseTammHesResponseAsOutcomeForInternalCommand(string raw)
        {
            var icmd = CommandOutcomeHelper.ParseTammHesResponseAsOutcomeForInternalCommand(raw, UnitOfWork.Context);
            return icmd;
        }

        public InternalCommandV1 ParseDeviceCommunicationSessionStatisticsAsOutcomeForInternalCommand(string raw)
        {
            var icmd = CommandOutcomeHelper.ParseDeviceCommunicationSessionStatisticsAsOutcomeForInternalCommand(raw, UnitOfWork.Context);
            return icmd;
        }
    }
}
