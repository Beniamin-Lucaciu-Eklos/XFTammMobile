using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.RealTime;

namespace Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations
{
    public class SwMassiveOperationBroadcaster : TrnBroadcaster<SwMassiveOperationHub, SwMassiveOperationInfoV1>, ISwMassiveOperationBroadcasterV1
    {
        public override void Broadcast(SwMassiveOperationInfoV1 data, TrnDtoSettings settings)
        {
            var dto = data.FilterProperties(settings);
            HubContext.Clients.All.notifyMassiveOperationChange(dto);
        }

        public override void BroadcastUser(SwMassiveOperationInfoV1 data, TrnDtoSettings settings, string userId)
        {
            var dto = data.FilterProperties(settings);
            HubContext.Clients.Group(MdmBaseHub.GroupNameFromUserId(userId)).notifyMassiveOperationChange(dto);
        }
    }
}