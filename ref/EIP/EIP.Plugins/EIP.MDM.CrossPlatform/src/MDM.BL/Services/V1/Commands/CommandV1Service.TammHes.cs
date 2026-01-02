using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service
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
