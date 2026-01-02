using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged
{
    public class CommunicationsTraceLoggedV1Service : MdmV1Service<IMdmUnitOfWork>, ICommunicationsTraceLoggedV1Service
    {
        private readonly ICommunicationsTraceLoggedV1Repository _repo;

        public CommunicationsTraceLoggedV1Service(ICommunicationsTraceLoggedV1Repository repo)
        {
            _repo = repo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public List<InternalCommunicationsTraceLoggedV1> Search(CommunicationsTraceLoggedV1Filters filters)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<InternalCommunicationsTraceLoggedV1> items = _repo.Search(filters);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                InternalCommunicationsTraceLoggedExtendedV1 ictlEx = LoadForExtended(id);

                var ctlEx = ictlEx.ToCommunicationsTraceLoggedExtendedV1(UnitOfWork.Context);

                TrnDto dto = ctlEx.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForExtendedForApi(CommunicationsTraceLoggedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<InternalCommunicationsTraceLoggedExtendedV1> ictlExItems = SearchForExtended(filters, settings);

                var ctlExItems = ictlExItems.ToCommunicationsTraceLoggedExtendedV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = ctlExItems.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalCommunicationsTraceLoggedExtendedV1 LoadForExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalCommunicationsTraceLoggedExtendedV1 dto = _repo.LoadForExtended(id);

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommunicationsTraceLoggedExtendedV1> SearchForExtended(CommunicationsTraceLoggedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                /* Note:
                 - the raw value of the trace can contain up to 65K characters (e.g. "Firmware alignment") => large number of characters slows down the query
                 - To get the data as quickly as possible, at the moment, we reduce the value mapped into the RawValue property */
                bool rawValueIsPreview = true;
                List<InternalCommunicationsTraceLoggedExtendedV1> items = _repo.SearchForExtended(null, filters, settings, rawValueIsPreview);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CommunicationsTraceLoggedV1Constraints constraints, CommunicationsTraceLoggedV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<InternalCommunicationsTraceLoggedExtendedV1> items = _repo.SearchForExtended(constraints, filters, settings);

                var ctlExItems = items.ToCommunicationsTraceLoggedExtendedV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = ctlExItems.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                // this method is used when you want you want make flat nasted properties, i think you have to use this in report

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(CommunicationsTraceLoggedV1Filters filters)
        {
            filters.CommunicationId?.Validate(TrnFilterMode.Equal);
            filters.CommunicationTimestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.Between, TrnFilterMode.LesserOrEqual, TrnFilterMode.GreaterOrEqual }, TrnFilterMode.Between);
            filters.ExternalSystem?.Validate(TrnFilterMode.Equal);
            filters.Technology?.Validate(TrnFilterMode.Equal);
            filters.CommunicationTypeForQueueTechnology?.Validate(TrnFilterMode.Equal);
            filters.CommunicationRawValue?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Direction?.Validate(TrnFilterMode.Equal);
            filters.CommunicationStatus?.Validate(TrnFilterMode.Equal);
            filters.CommunicationStatusDetails?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ContentType?.Validate(TrnFilterMode.Equal);
            filters.Url?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.Address?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.AdditionalInfo?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            if (filters.CompanyId.IsApplicable())
            {
                filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            }
        }

        public void ValidateSearchConstraints(CommunicationsTraceLoggedV1Constraints constraints)
        {
        }

        //TODO [TRACES]
        public void Enqueue(InternalCommunicationsTraceBufferedV1 dto)
        {
            UnitOfWork.Traces.InternalCommunications.Enqueue(dto);
        }

        public virtual async Task CleanUpItemsAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(CleanUpItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = _repo.Cleanup(thresholdDays, maxItems);
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public virtual async Task ProcessBufferedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessBufferedItemsAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
                {
                    int itemsCount = SaveBufferedItems(maxItems, ct);
                    return Task.FromResult(itemsCount);
                };

                await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        //TODO [TRACES]
        public int SaveBufferedItems(int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            int itemsCreatedCount = 0;
            var iterationCount = 0;
            var continueToDequeueAndSave = true;
            var itemsToSave = new List<InternalCommunicationsTraceBufferedV1>();

            try
            {
                try
                {
                    while (continueToDequeueAndSave)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        var itemToSave = UnitOfWork.Traces.InternalCommunications.TryDequeue();

                        if (itemToSave == null)
                            break;

                        itemsToSave.Add(itemToSave);

                        iterationCount++;

                        continueToDequeueAndSave = maxItemsPerIteration > iterationCount;
                    };
                }
                catch (OperationCanceledException) { }

                itemsCreatedCount = SaveCommunicationsTraceItems(itemsToSave);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            return itemsCreatedCount;
        }

        private int SaveCommunicationsTraceItems(List<InternalCommunicationsTraceBufferedV1> itemsToSave)
        {
            int itemsCreatedCount = 0;

            if (itemsToSave != null && itemsToSave.Count > 0)
            {
                try
                {
                    var itemsCreated = _repo.CreateForDataSet(itemsToSave);
                    itemsCreatedCount = itemsCreated.Count;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            }

            return itemsCreatedCount;
        }
    }
}