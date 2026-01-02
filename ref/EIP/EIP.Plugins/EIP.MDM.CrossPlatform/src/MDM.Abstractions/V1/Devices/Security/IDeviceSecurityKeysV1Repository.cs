using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    public interface IDeviceSecurityKeysV1Repository : ITrnRepository<IMdmUnitOfWork>
    {
        DeviceSecurityKeysSearchOnHesOutcomeV1 SearchKeys(string remoteReadingId, TrnEnumArrayFilter<MdmSecurityKeyKind> Kind, DeviceSecurityKeysSearchParameters securityParameters = null);
        string ComputeRemoteReadingId(DeviceSecurityKeysV1Filters filters);
        string ComputeRemoteReadingId(string deviceSerialNumber, string protocolCode);
        DeviceSecurityKeysImportOnHesOutcomeV1 Import(DeviceSecurityKeysFileColumns rowFile);
    }
}
