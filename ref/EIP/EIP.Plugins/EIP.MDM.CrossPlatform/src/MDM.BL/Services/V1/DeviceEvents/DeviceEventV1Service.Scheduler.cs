using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceEvents
{
    public partial class DeviceEventV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceEventV1Service
    {
        public async Task WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"DeviceEventV1Service::WorkFlowManager_SendUnknownDeviceEventsExportedToTammAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoUnknownExportDeviceEvent.MarkForSendToMdm2(marker, maxItems);

                    var unknownDeviceEventsExported = _repoUnknownExportDeviceEvent.GetMarkedItemsForMdm2(marker);

                    if (unknownDeviceEventsExported.IsNullOrEmpty())
                    {
                        return Task.FromResult(0);
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked {unknownDeviceEventsExported.Count} Unknown Device Events Exported items with marker {marker}"));

                    var sentUnknownDeviceEventsExported = NotifyToTerranovaRetiAMMDeviceEvents(unknownDeviceEventsExported);

                    if (sentUnknownDeviceEventsExported.Count > 0)
                    {
                        _repoUnknownExportDeviceEvent.FinalizeExportedItemsToMdm2(marker, sentUnknownDeviceEventsExported);
                    }

                    return Task.FromResult(sentUnknownDeviceEventsExported.Count);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, GetCompleteLogMessage("An error occurred"));
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }

        private Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> NotifyToTerranovaRetiAMMDeviceEvents(List<InternalUnknownDeviceEventExportedV1> unknownDeviceEventsExported)
        {
            var overallSentItems = new Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1>();

            var internalCompanyIdItems = unknownDeviceEventsExported.Select(x => x.InternalCompanyId).Distinct().ToList();

            foreach (var internalCompanyId in internalCompanyIdItems)
            {
                try
                {
                    var unknownDeviceEventsExportedForCompany = unknownDeviceEventsExported.Where(x => x.InternalCompanyId == internalCompanyId).ToList();

                    var externalId = CompanyV1MappingHelper.MapToExternalId(internalCompanyId, UnitOfWork.Context);

                    var retiAmmProxySettingsV1 = UnitOfWork.Framework.LoadRetiAmmProxySettings(externalId);

                    var mdm2Repository = TerranovaRetiAMMV1HesResolver.LoadTerranovaRetiAMMV1Repository(MdmHesPluginKind.Terranova, retiAmmProxySettingsV1, UnitOfWork);

                    var outcome = mdm2Repository.PushErpDeviceEvents(unknownDeviceEventsExportedForCompany);

                    if (outcome.Count == 0)
                        continue;

                    overallSentItems = overallSentItems.Union(outcome).ToDictionary(x => x.Key, x => x.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send Unknown Device Events Exported items to MDM2: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        public async Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalDeviceEventsExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalDeviceEventsExportedItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoUnknownExportDeviceEvent.UnknownHistoricalDeviceEventsExportedCleanup(thresholdDays, maxItems);
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}