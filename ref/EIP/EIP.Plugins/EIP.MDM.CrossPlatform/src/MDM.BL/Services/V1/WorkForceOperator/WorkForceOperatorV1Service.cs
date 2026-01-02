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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperator;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOperator
{
    public class WorkForceOperatorV1Service : MdmV1Service<IMdmUnitOfWork>, IWorkForceOperatorV1Service
    {
        private readonly IWorkForceOperatorV1DbRepository _repoWorkforceOperator;
        private readonly IEventTriggerRepository _repoEventTrigger;

        public WorkForceOperatorV1Service(IWorkForceOperatorV1DbRepository repoWorkforceOperator, IEventTriggerRepository repoEventTrigger)
        {
            _repoWorkforceOperator = repoWorkforceOperator;
            _repoEventTrigger = repoEventTrigger;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWorkforceOperator.UnitOfWork = UnitOfWork;
            _repoEventTrigger.UnitOfWork = UnitOfWork;
        }

        public async Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkforceOperatorV1Service::SynchronizeFromMasterTableToTammExtendedTable: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                var itemsCount = _repoWorkforceOperator.CreateMissingRowsFromMasterTableToTammExtendedTable(maxItemsPerIteration, enabledTriggersForCompanies);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public async Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, int updateThresholdInHours, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"WorkforceOperatorV1Service::CheckDataChangeForTriggerCreation: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                var companyIdsWithEnabledTrigger = enabledTriggersForCompanies.Keys.Where(companyId => !(enabledTriggersForCompanies[companyId].IsNullOrEmpty()));
                var markedData = _repoWorkforceOperator.MarkNewItems(marker, maxItemsPerIteration, updateThresholdInHours, companyIdsWithEnabledTrigger);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage($"Marked for processing with tag \"{marker}\" {markedData?.MarkedCount} elements. Elements to be processed: {markedData?.Items?.Count()}"));

                if (markedData?.Items.IsNullOrEmpty() ?? true)
                    return Task.FromResult(0);

                List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> changedItems = new();
                List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> deletedItems = new();
                List<EventTriggerForCreationV1> eventTriggerItems = new();

                var itemsByCompanyId = markedData.Items.GroupBy(item => item.CompanyId);

                foreach (var companyItems in itemsByCompanyId)
                {
                    var companyId = companyItems.Key;
                    if (!enabledTriggersForCompanies.ContainsKey(companyId) || enabledTriggersForCompanies[companyId].IsNullOrEmpty())
                        continue;

                    var enabledTriggers = enabledTriggersForCompanies[companyId];
                    var createEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate);
                    var deleteEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete);
                    var updateEnabled = enabledTriggers.Contains(MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate);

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
                                Type = MdmEventTriggerType.WorkforceOperatorChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate,
                            };
                        }
                        else if (item.IsDeletedRow() && deleteEnabled)
                        {
                            tmpTriggerItem = new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.WorkforceOperatorChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete,
                            };
                        }
                        else if (item.HasChanged() && updateEnabled)
                        {
                            tmpTriggerItem = new EventTriggerForCreationV1()
                            {
                                Type = MdmEventTriggerType.WorkforceOperatorChange,
                                Action = MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate,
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

                _repoWorkforceOperator.UpdateForDataChange(changedItems);

                _repoWorkforceOperator.Delete(deletedItems, marker);

                _repoWorkforceOperator.Unmark(marker);

                return Task.FromResult(markedData?.MarkedCount ?? 0);
            };

            try
            {
                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                        .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error while creating triggers for workforce operators data change");

                UnitOfWork.ThrowIfNotConnected();
            }

            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoWorkforceOperator.UnmarkForCleanup(cleanupTag);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error on tag cleanup for workforce operators data change");
                throw;
            }

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(WorkForceOperatorV1Constraints constraints, WorkForceOperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<WorkForceOperatorV1> items = Search(constraints, filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WorkForceOperatorV1> Search(WorkForceOperatorV1Constraints constraints, WorkForceOperatorV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                List<WorkForceOperatorV1> result = _repoWorkforceOperator.Search(constraints, filters, settings);

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(WorkForceOperatorV1Constraints constraints)
        {
            if (constraints.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
        }

        public void ValidateSearchFilters(WorkForceOperatorV1Filters filters)
        {
            // filters.Id?.Validate(TrnFilterMode.Equal);

        }
    }
}
