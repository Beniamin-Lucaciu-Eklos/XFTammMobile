using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Strategies;

namespace SACObjects.Communications
{
    //TODO [SAC_SHARED] to be registered
    public interface INmsNetworkManagerFactory
    {
        INmsNetworkManager Create(IEnrollManager manager, TimeZoneHelper timeConverter);
    }
}
