using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.Strategies;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacNmsNetworkManagerFactory : INmsNetworkManagerFactory
{
    public INmsNetworkManager Create(IEnrollManager manager, TimeZoneHelper timeConverter) => new TMSacNmsNetworkManager();
}
