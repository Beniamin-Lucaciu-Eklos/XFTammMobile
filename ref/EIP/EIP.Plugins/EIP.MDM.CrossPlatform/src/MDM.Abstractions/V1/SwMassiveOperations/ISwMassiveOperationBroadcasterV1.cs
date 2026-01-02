using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    public interface ISwMassiveOperationBroadcasterV1
    {
        void Broadcast(SwMassiveOperationInfoV1 data, TrnDtoSettings settings);
        void BroadcastUser(SwMassiveOperationInfoV1 data, TrnDtoSettings settings, string userId);
    }
}