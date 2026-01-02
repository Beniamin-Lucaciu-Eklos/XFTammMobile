using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration
{
    public interface IEndDeviceConfigurationRepositoryFactory
    {
        IEndDeviceConfigurationV1Repository Create(InternalHesPluginV1 plugin, IMdmUnitOfWork uow);
    }
}
