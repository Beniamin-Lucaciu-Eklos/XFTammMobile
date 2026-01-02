using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperationalUnit
{
    public class WorkForceOperationalUnitV1Service : MdmV1Service<IMdmUnitOfWork>, IWorkForceOperationalUnitV1Service
    {
        private readonly IWorkForceOperationalUnitV1DbRepository _repoWorkforceOperationalUnit;
        private readonly IEventTriggerRepository _repoEventTrigger;

        public WorkForceOperationalUnitV1Service(IWorkForceOperationalUnitV1DbRepository repoWorkforceOperationalUnit, IEventTriggerRepository repoEventTrigger)
        {
            _repoWorkforceOperationalUnit = repoWorkforceOperationalUnit;
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWorkforceOperationalUnit.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public async Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkforceOperationalUnitV1Service::SynchronizeFromMasterTableToTammExtendedTable: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var itemsCount = _repoWorkforceOperationalUnit.CreateMissingRowsFromMasterTableToTammExtendedTable(maxItemsPerIteration, enabledTriggersForCompanies);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, int updateThresholdInHours, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkforceOperationalUnitV1Service::CheckDataChangeForTriggerCreation: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var companyIdsWithEnabledTrigger = enabledTriggersForCompanies.Keys.Where(companyId => !(enabledTriggersForCompanies[companyId].IsNullOrEmpty()));
                var markedData = _repoWorkforceOperationalUnit.MarkNewItems(marker, maxItemsPerIteration, updateThresholdInHours, companyIdsWithEnabledTrigger);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked for processing with tag \"{marker}\" {markedData?.MarkedCount} elements. Elements to be processed: {markedData?.Items?.Count()}"));

                if (markedData?.Items.IsNullOrEmpty() ?? true)
                    return Task.FromResult(0);

                List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> changedItems = new();
                List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> deletedItems = new();
                List<EventTriggerForCreationV1> eventTriggerItems = new();

                var itemsByCompanyId = markedData.Items.GroupBy(item => item.CompanyId);

                foreach (var companyItems in itemsByCompanyId)
                {
                    var companyId = companyItems.Key;
                    if (!enabledTriggersForCompanies.ContainsKey(companyId) || enabledTriggersForCompanies[companyId].IsNullOrEmpty())
                        continue;

                    var enabledTriggers = enabledTriggersForCompanies[companyId];
                    var createEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate);
                    var deleteEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete);
                    var updateEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate);

                    foreach (var item in companyItems)
                    {
                        EventTriggerForCreationV1 tmpTriggerItem = null;

                        // Prepare the update/create/delete on the extension table
                        if (item.IsNewRow() || item.HasChanged())
                        {
                            changedItems.Add(item);
                        }
                        else if (item.IsDeletedRow())
                        {
                            deletedItems.Add(item);
                        }

                        // Prepare the triggers to be created
                        if (item.IsNewRow() && createEnabled)
                        {
                            tmpTriggerItem = new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.WorkforceOperationalUnitChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate,
                            };
                        } 
                        else if (item.IsDeletedRow() && deleteEnabled)
                        {
                            tmpTriggerItem = new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.WorkforceOperationalUnitChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete,
                            };
                        }
                        else if (item.HasChanged() && updateEnabled)
                        {
                            tmpTriggerItem = new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.WorkforceOperationalUnitChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate,
                            };
                        }

                        if (tmpTriggerItem != null)
                        {
                            tmpTriggerItem.SourceId = item.Id;
                            tmpTriggerItem.AdditionalInfo = EventTriggerV1MappingHelper.BuildAdditionalInfo(tmpTriggerItem.Action, item, UnitOfWork.Context);
                            eventTriggerItems.Add(tmpTriggerItem);
                        }
                    }
                }

                _repoEventTrigger.CreateForDataSet(eventTriggerItems);

                _repoWorkforceOperationalUnit.UpdateForDataChange(changedItems);

                _repoWorkforceOperationalUnit.Delete(deletedItems, marker);

                _repoWorkforceOperationalUnit.Unmark(marker);

                return Task.FromResult(markedData?.MarkedCount ?? 0);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating triggers for workforce operational units data change");

                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoWorkforceOperationalUnit.UnmarkForCleanup(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for workforce operational units data change");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WorkForceOperationalUnitV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WorkForceOperationalUnitV1> Search(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<WorkForceOperationalUnitV1> result = _repoWorkforceOperationalUnit.Search(constraints, filters, settings);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WorkForceOperationalUnitV1Constraints constraints)
        {
            if (constraints.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
        }

        public void ValidateSearchFilters(WorkForceOperationalUnitV1Filters filters)
        {
           // filters.Id?.Validate(TrnFilterMode.Equal);
           
        }
    }
}
