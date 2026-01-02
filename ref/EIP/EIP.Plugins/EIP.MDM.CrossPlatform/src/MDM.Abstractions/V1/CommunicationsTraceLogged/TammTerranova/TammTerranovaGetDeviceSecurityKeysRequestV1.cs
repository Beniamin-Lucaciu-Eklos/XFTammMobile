using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged.TammTerranova
{
    [ExcludeFromCodeCoverage]
    public class TammTerranovaGetDeviceSecurityKeysRequestV1
    {
        public string ExternalCompanyId { get; }

        public string RemoteReadingId { get; }

        public string DriverName { get; }

        public string ProfileId { get; }

        public TammTerranovaGetDeviceSecurityKeysRequestV1(string externalCompanyId, string remoteReadingId, string driverName, string profileId)
        {
            ExternalCompanyId = externalCompanyId;
            RemoteReadingId = remoteReadingId;
            DriverName = driverName;
            ProfileId = profileId;
        }
    }
}
