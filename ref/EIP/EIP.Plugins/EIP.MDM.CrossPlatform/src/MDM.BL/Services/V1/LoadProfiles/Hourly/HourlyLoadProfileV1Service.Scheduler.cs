using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles
{
    public partial class HourlyLoadProfileV1Service : MdmV1Service<IMdmUnitOfWork>, IHourlyLoadProfileV1Service
    {
        public async Task WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"HourlyLoadProfileV1Service::WorkFlowManager_SendUnknownHourlyLoadProfilesExportedToTammAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            try
            {
                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    long marker = GetNewNumericProcessingMarker();

                    int itemsCount = _repoUnknownExportHourlyLoadProfile.MarkForSendToMdm2(marker, maxItems);

                    var unknownExportHourlyLoadProfilesExported = _repoUnknownExportHourlyLoadProfile.GetMarkedItemsForMdm2(marker);

                    if (unknownExportHourlyLoadProfilesExported.IsNullOrEmpty())
                    {
                        return Task.FromResult(0);
                    }

                    UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked {unknownExportHourlyLoadProfilesExported.Count} Unknown Hourly Load Profiles Exported items with marker {marker}"));

                    var sentUnknownExportHourlyLoadProfilesExported = NotifyToTerranovaRetiAMMHourlyLoadProfiles(unknownExportHourlyLoadProfilesExported);

                    if (sentUnknownExportHourlyLoadProfilesExported.Count > 0)
                    {
                        _repoUnknownExportHourlyLoadProfile.FinalizeExportedItemsToMdm2(marker, sentUnknownExportHourlyLoadProfilesExported);
                    }

                    return Task.FromResult(sentUnknownExportHourlyLoadProfilesExported.Count);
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

        private Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> NotifyToTerranovaRetiAMMHourlyLoadProfiles(List<InternalUnknownHourlyLoadProfileExportedV1> unknownHourlyLoadProfilesExported)
        {
            var overallSentItems = new Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1>();

            var internalCompanyIdItems = unknownHourlyLoadProfilesExported.Select(x => x.InternalCompanyId).Distinct().ToList();

            foreach (var internalCompanyId in internalCompanyIdItems)
            {
                try
                {
                    var unknownHourlyLoadProfilesExportedForCompany = unknownHourlyLoadProfilesExported.Where(x => x.InternalCompanyId == internalCompanyId).ToList();

                    var externalId = CompanyV1MappingHelper.MapToExternalId(internalCompanyId, UnitOfWork.Context);

                    var retiAmmProxySettingsV1 = UnitOfWork.Framework.LoadRetiAmmProxySettings(externalId);

                    var mdm2Repository = TerranovaRetiAMMV1HesResolver.LoadTerranovaRetiAMMV1Repository(MdmHesPluginKind.Terranova, retiAmmProxySettingsV1, UnitOfWork);

                    var outcome = mdm2Repository.PushErpHourlyTraces(unknownHourlyLoadProfilesExportedForCompany);

                    if (outcome.Count == 0)
                        continue;

                    overallSentItems = overallSentItems.Union(outcome).ToDictionary(x => x.Key, x => x.Value);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Failed to send Unknown Hourly Load Profiles Exported items to MDM2: {ex.Message}");
                }
            }

            return overallSentItems;
        }

        public async Task WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalHourlyLoadProfilesExportedItemsAsync(int maxItemsPerIteration, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(WorkFlowElaboratedManager_PerfomCleanupUnknownHistoricalHourlyLoadProfilesExportedItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repoUnknownExportHourlyLoadProfile.UnknownHistoricalHourlyLoadProfilesExportedCleanup(thresholdDays, maxItems);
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