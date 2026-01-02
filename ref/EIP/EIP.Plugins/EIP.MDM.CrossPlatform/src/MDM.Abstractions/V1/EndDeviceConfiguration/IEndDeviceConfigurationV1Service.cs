using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDeviceConfiguration
{
    public interface IEndDeviceConfigurationV1Service : IMdmService<IMdmUnitOfWork>
    {
        EndDeviceConfigurationWriteMeterRegistersOutcomeV1 WriteMeterRegisters(string messageToSend, InternalHesPluginV1 plugin);
    }
}