using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public InternalWorkForceOrderExtendedV1 LoadForWorkForceOrderExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var iwfo = _repoWorkForceOrders.LoadForExtended(id);
                if (iwfo == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                FillWithTammMobileData(iwfo);

                return iwfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void FillWithTammMobileData(InternalWorkForceOrderExtendedV1 iwfo)
        {
            var tammMobileOutcome = iwfo.ExternalContent?.Finalize?.GetTammMobileActivityOutcomeOrDefault(iwfo.Code, UnitOfWork.Context);

            var workForceRequestContent = _tammMobileRepository.ExtractCommandRequestContent(tammMobileOutcome);
            var workForceOutcomeContent = _tammMobileRepository.ExtractCommandOutcomeContent(tammMobileOutcome);

            var extraInfoV1 = new InternalCommandExtraInfoV1();

            extraInfoV1.RequestRawContent = workForceRequestContent?.Raw ?? string.Empty;
            extraInfoV1.OutcomeRawContent = workForceOutcomeContent?.Raw ?? string.Empty;
            extraInfoV1.RequestDate = extraInfoV1.ExecutionDate = tammMobileOutcome?.ExecutionTimestamp;

            iwfo.WorkForceCommandExtraInfo = extraInfoV1;
            iwfo.WorkForceOutcome = tammMobileOutcome;

            var commandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(iwfo.Service, iwfo.Code, iwfo.ExternalContent?.Request?.Content, UnitOfWork.Context);
            var workForceCommandExecutionDate = iwfo.WorkForceExecutionDate ?? tammMobileOutcome?.ExecutionTimestamp;

            iwfo.WorkForceCommand = new InternalCommandV1
            {
                CleanId = null,
                Code = commandCode,
                CompanyId = iwfo.Company.Id,
                Content = iwfo.ExternalContent?.WorkForceOrder.TrySerializeAsJson(UnitOfWork.Context),
                CreationDate = iwfo.CreationDate,
                Description = MdmCommandCodeExtensions.GetCommandCodeResource(commandCode, UnitOfWork.Context.Resources, UnitOfWork.Context.User.GetCultureInfo()),
                DeviceSerialNumber = iwfo.DeviceSerialNumber,
                ExecutionDate = workForceCommandExecutionDate,
                IsPrimary = true,
                OutcomeContent = workForceOutcomeContent,
                OutcomeDate = iwfo.WorkForceOutcomeDate,
                FailureInfo = new CommandFailureInfoV1(iwfo.WorkForceFailureInfo),
                RequestContent = workForceRequestContent,
                RequestSentDate = workForceCommandExecutionDate,
                Status = ComputeWorkForceCommandStatus(iwfo.Status, iwfo.WorkForceResult, tammMobileOutcome),
                SupplyPointCode = iwfo.SupplyPointCode,
                WorkOrder = iwfo.ToWorkOrderMainInfoV1(UnitOfWork.Context),
            };
        }

        public TrnDataOutcome<TrnDto> LoadForWorkForceOrderExtendedWebApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                var iwfo = LoadForWorkForceOrderExtended(id);

                TryComputeTammMobileReadings(iwfo);

                var companyIdWithCommandContentEnabled = SearchCompanyIdWithCommandContentEnabled();
                bool allowCommandRawContentToWebApi = AllowCommandRawContentToWebApi(iwfo.Company.Id, companyIdWithCommandContentEnabled);

                var wfo = iwfo.ToWebWorkForceOrderExtendedV1(iwfo.Readings, allowCommandRawContentToWebApi, UnitOfWork.Context);

                TrnDto dto = wfo.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForWorkForceOrderExtendedWebApiByExternalId(string externaId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (externaId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalId);

                //TODO OTTIMIZZARE
                var filters = new WorkForceOrderV1Filters
                {
                    ExternalId = new TrnStringFilter(externaId),
                };

                var iwfoItems = SearchForWorkForceOrder(filters, settings);

                if (iwfoItems == null || iwfoItems?.Count != 1)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(externaId));

                return LoadForWorkForceOrderExtendedWebApi(iwfoItems.First().Id, settings);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalWorkForceOrderV1> SearchForWorkForceOrder(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateWorkForceOrderSearchFilters(filters);

                List<InternalWorkForceOrderV1> items = _repoWorkForceOrders.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void TryComputeTammMobileReadings(InternalWorkForceOrderExtendedV1 iwfoEx)
        {
            try
            {
                var readings = _tammMobileRepository.TryExtractRawReadings(iwfoEx.WorkForceOutcome)?.ToReadingV1(iwfoEx.WorkForceOutcomeDate ?? DateTime.Now, iwfoEx.Company, iwfoEx.SupplyPointCode, UnitOfWork.Context);

                var readingsBaseInfo = readings.ToReadingBaseInfoV1(UnitOfWork.Context);

                iwfoEx.Readings = readingsBaseInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }
        }

        private List<InternalWorkForceOrderExtendedV1> SearchForWorkForceOrderExtended(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateWorkForceOrderSearchFilters(filters);

                List<InternalWorkForceOrderExtendedV1> iwfoItems = _repoWorkForceOrders.SearchForExtended(filters, settings);

                if (iwfoItems != null && iwfoItems.Count > 0)
                {
                    iwfoItems.ForEach(iwfo =>
                    {
                        FillWithTammMobileData(iwfo);
                    });
                }

                return iwfoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWorkForceOrderWebApi(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<InternalWorkForceOrderV1> iwfoItems = SearchForWorkForceOrder(filters, settings);

                var wwfomItems = iwfoItems.ToWebWorkForceOrderV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = wwfomItems.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWorkForceOrderWfmApi(string operatorId, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (operatorId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorId);

                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                var filters = new WorkForceOrderV1Filters()
                {
                    WorkForceOperatorId = new TrnStringFilter() { Value = operatorId },
                    Status = new TrnEnumArrayFilter<MdmWorkForceOrderStatus>(MdmWorkForceOrderStatus.Assigned)
                };

                var iwfoItems = SearchForWorkForceOrder(filters, settings);

                var wfoItems = iwfoItems.ToWorkForceOrderV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = wfoItems.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>> EnqueueForDataSetWorkForceOrderWfmApi(List<WfmWorkForceOrderRequestV1> requests, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (requests == null || requests.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                var companyIdWithWorkForceOrderModuleEnabled = SearchCompanyIdWithBackofficeCommandsManagementUsingSmprIntegrationModuleEnabled();

                var items = new List<TrnDataItemOutcome<WorkOrderMainInfoV1>>();
                foreach (var request in requests)
                {
                    string outcomeId = request.ExternalId;

                    TrnDataItemOutcome<WorkOrderMainInfoV1> itemOutcome = null;
                    try
                    {
                        ValidateWfmRequest(request);
                        ValidateWorkForceOrderRequestBusinessRules(request.CompanyId, companyIdWithWorkForceOrderModuleEnabled);

                        var workforceOrder = EnqueueWorkForceOrder(request);

                        itemOutcome = workforceOrder.ToWorkOrderMainInfoV1(UnitOfWork.Context).AsSuccess(outcomeId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<WorkOrderMainInfoV1>(outcomeId);
                    }

                    items.Add(itemOutcome);
                }

                var outcome = BuildDataOutcome(items, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>> EnqueueForDataSetWorkForceOrderWebApi(List<WebWorkForceOrderRequestV1> requests, string requestOperatorId, TrnDataItemOutcomeSettings settings)
        {
            Func<List<WebWorkForceOrderRequestV1>, bool> HasLinkedRequest = (hasLinkedRequest) =>
            {
                return requests.Count > 1;
            };

            try
            {
                if (requests == null || requests.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                if (requestOperatorId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RequestOperatorId);

                int lastCreatedIndexForLinkedWorkForceOrder = 0;
                string lastCreatedWorkForceOrderExternalId = null;

                var companyIdWithWorkForceOrderModuleEnabled = SearchCompanyIdWithBackofficeCommandsManagementUsingSmprIntegrationModuleEnabled();

                bool hasError = false;

                var items = new List<TrnDataItemOutcome<WebWorkForceOrderV1>>();
                foreach (var request in requests)
                {
                    TrnDataItemOutcome<WebWorkForceOrderV1> itemOutcome = null;
                    try
                    {
                        ValidateWebRequest(request);
                        ValidateWorkForceOrderRequestBusinessRules(request.CompanyId, companyIdWithWorkForceOrderModuleEnabled);

                        if (HasLinkedRequest(requests))
                        {
                            lastCreatedIndexForLinkedWorkForceOrder = ++lastCreatedIndexForLinkedWorkForceOrder;
                        }

                        var workforceOrder = EnqueueWorkForceOrder(request, requestOperatorId, lastCreatedWorkForceOrderExternalId, lastCreatedIndexForLinkedWorkForceOrder > 0 ? lastCreatedIndexForLinkedWorkForceOrder : (int?)null);

                        lastCreatedWorkForceOrderExternalId = workforceOrder.ExternalId;

                        itemOutcome = workforceOrder.ToWebWorkForceOrderV1(UnitOfWork.Context).AsSuccess(request.Id ?? workforceOrder.Id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<WebWorkForceOrderV1>(request.Id);
                        hasError = true;
                    }
                    items.Add(itemOutcome);

                    if (hasError)
                        break;
                }

                if (hasError)
                {
                    var createdItems = items.Where(x => x.Status == TrnDataOutcomeStatus.Success && x.DataItem != null && !x.DataItem.Id.IsNullOrEmpty()).Select(y => y.DataItem);
                    if (createdItems?.Count() > 0)
                    {
                        createdItems.Each(x =>
                        {
                            try
                            {
                                _repoWorkForceOrders.Delete(x.Id);
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, "Unable to delete created work force order");
                            }
                        });
                    }
                }

                var outcome = BuildDataOutcome(items, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>> UpdateForWorkForceOrderDatasetWfmApi(string operatorId, List<WorkForceOrderActionRequestV1> request, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (operatorId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.OperatorId);

                if (request == null || request.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                var items = new List<TrnDataItemOutcome<WorkOrderMainInfoV1>>();

                foreach (var element in request)
                {
                    TrnDataItemOutcome<WorkOrderMainInfoV1> itemOutcome;
                    try
                    {
                        var iwfo = Update(element, MdmWebApiInterface.Wfm);
                        itemOutcome = iwfo.ToWorkOrderMainInfoV1(UnitOfWork.Context).AsSuccess(element.Id);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<WorkOrderMainInfoV1>(element.Id);
                    }
                    items.Add(itemOutcome);
                }

                var outcome = BuildDataOutcome(items, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateWorkForceOrderSearchFilters(WorkForceOrderV1Filters filters)
        {
            filters.Code?.Validate(TrnFilterMode.Equal);
            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
            filters.CreationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.ExternalId?.Validate(TrnFilterMode.Equal);
            filters.HesCommunicationResult?.Validate(TrnFilterMode.Equal);
            filters.Id?.Validate(TrnFilterMode.Equal);
            filters.LinkedExternalId?.Validate(TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.WorkForceExecutionDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.WorkForceOperatorId?.Validate(TrnFilterMode.Equal);
            filters.WorkForceResult?.Validate(TrnFilterMode.Equal);
        }

        public TrnDataOutcome<WebWorkForceOrderV1> UpdateForWorkForceOrderWebApi(WorkForceOrderActionRequestV1 actionRequest)
        {
            try
            {
                var iwfo = Update(actionRequest, MdmWebApiInterface.Web);
                var wo = iwfo.ToWebWorkForceOrderV1(UnitOfWork.Context);
                var outcome = wo.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForWorkForceOrderReport(ITrnConstraints constraints, WorkForceOrderV1ReportFilters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkForceOrderV1ReportFilters();
                filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);

                var iwfoItems = SearchForWorkForceOrderExtended(filters, settings);

                var companiesWithModuleEnabled = UnitOfWork.Framework.SearchForCompanyIdsWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForMassiveExtractionOfActivitiesFromBOAndMeasurements, new TrnSearchSettingsV1());

                if (filters.IncludeReadings)
                {
                    if (iwfoItems != null && iwfoItems.Count > 0)
                        iwfoItems.ForEach(x =>
                            {
                                TryComputeTammMobileReadings(x);
                            });

                    var propertiesIncludingReadings = TrnReportSettingsV1.CloneProperties(settings.Properties);

                    string ratePrefix = $" {UnitOfWork.Context.Resources.GetResource("RatePrefix", UnitOfWork.Context.User.GetCultureInfo())}";

                    for (int i = 1; i <= 2; i++)
                    {
                        string outerProperty = i == 1 ? MdmProperty.Reading1 : MdmProperty.Reading2;

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergy}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + " (Wh)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutput}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + " (Wh)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActiveEnergyOutputT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Active_Energy_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergy}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + " (Varh)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Import", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutput}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + " (Varh)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ReactiveEnergyOutputT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmQuarterHourLoadProfileMeasureType_Reactive_Energy_Inductive_Export", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPower}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + " (W)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Wit", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });

                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutput}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + " (W)" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputTimestamp}", Text = UnitOfWork.Context.Resources.GetResource("ReadingReferenceDate", UnitOfWork.Context.User.GetCultureInfo()) });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT1}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "1" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT2}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "2" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT3}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "3" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT4}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "4" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT5}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "5" });
                        propertiesIncludingReadings.Add(new TrnPropertyInfo() { Name = $"{outerProperty}.{MdmProperty.ActivePeakPowerOutputT6}", Text = UnitOfWork.Context.Resources.GetResource("MdmReadingMeasureType_PeakPower_Active_Exc", UnitOfWork.Context.User.GetCultureInfo()) + ratePrefix + "6" });
                    }

                    settings.Properties = propertiesIncludingReadings;
                }

                var wwfomItems = iwfoItems.ToWebWorkForceOrderReportV1(companiesWithModuleEnabled, UnitOfWork.Context);

                TrnDtoCollection dtoItems = wwfomItems.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}