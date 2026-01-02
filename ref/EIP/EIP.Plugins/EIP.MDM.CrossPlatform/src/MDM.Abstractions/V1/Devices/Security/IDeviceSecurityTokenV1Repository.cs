using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security
{
    public interface IDeviceSecurityTokenV1Repository : ITrnRepository<IMdmUnitOfWork>
    {
        DeviceSecurityTokenOnHesOutcomeV1 GetToken(string pin);
    }
}
