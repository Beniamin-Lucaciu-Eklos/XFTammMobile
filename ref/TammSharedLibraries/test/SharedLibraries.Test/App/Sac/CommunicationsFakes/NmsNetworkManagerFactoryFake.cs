using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.Strategies;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class NmsNetworkManagerFactoryFake : INmsNetworkManagerFactory
{
    public INmsNetworkManager Create(IEnrollManager manager, TimeZoneHelper timeConverter) => new NmsNetworkManagerFake();
}
