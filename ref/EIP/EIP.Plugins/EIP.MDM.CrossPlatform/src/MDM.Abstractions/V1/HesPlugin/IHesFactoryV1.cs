using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    public interface IHesFactoryV1
    {
        IHesDeviceV1Repository CreateHesDeviceRepository(InternalHesPluginV1 plugin, IMdmUnitOfWork uow);
    }
}
