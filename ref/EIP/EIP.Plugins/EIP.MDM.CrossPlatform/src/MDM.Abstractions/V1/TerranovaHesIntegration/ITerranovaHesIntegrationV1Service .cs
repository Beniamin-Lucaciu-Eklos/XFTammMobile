using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration
{
    public interface ITerranovaHesIntegrationV1Service : IMdmService<IMdmUnitOfWork>
    {
        Task ElaborateTriggerMasterfilesCreateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ElaborateTriggerMasterfilesUpdateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ElaborateTriggerMasterfilesSubstituteAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ElaborateTriggerHesProtocolCodesUpdateAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        HesDeviceSaveOutcomeV1 CreateDeviceOnHes(InternalHesPluginV1 plugin, HesDeviceMainInfoV1 deviceInfo);
        HesDeviceSaveOutcomeV1 UpdateDeviceOnHes(InternalHesPluginV1 plugin, HesDeviceUpdateInfoV1 deviceInfo);
    }
}