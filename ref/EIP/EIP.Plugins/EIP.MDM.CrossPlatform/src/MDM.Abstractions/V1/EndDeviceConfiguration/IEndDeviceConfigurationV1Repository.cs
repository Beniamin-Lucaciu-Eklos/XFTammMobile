using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration
{
    public interface IEndDeviceConfigurationV1Repository : ITrnRepository<IMdmUnitOfWork>
    {
        string GetMeterSerialNumber(EndDeviceConfigurationV1Filters filters);
        string GetSupplyPointCode(EndDeviceConfigurationV1Filters filters);

        EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, string userId, DeviceSecurityKeysSearchParameters securityParameters = null);
    }
}
