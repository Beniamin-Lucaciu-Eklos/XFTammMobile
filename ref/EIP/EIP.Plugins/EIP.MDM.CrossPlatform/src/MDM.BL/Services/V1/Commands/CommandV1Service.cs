using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public partial class CommandV1Service : MdmV1Service<IMdmUnitOfWork>, ICommandV1Service
    {
        private readonly ICommandV1Repository _repoCommands;
        private readonly ICommandRawDataV1Repository _repoBufferedCommands;
        private readonly ITammMobileWorkOrderV1Repository _tammMobileRepository;
        private readonly ISwSettingV1Repository _repoSwSettings;
        private readonly IReadingV1Repository _repoReadings;
        private readonly IEnelTwoBeatCommandV1Repository _repoEnelTwoBeatXml;
        private readonly IStandardHesIntegrationCommandV1Repository _repoStandardHesIntegrationXml;
        private readonly ITerranovaWorkForceV1Repository _repoTerranovaWorkForce;

        public CommandV1Service(ICommandV1Repository repoCommands, ICommandRawDataV1Repository repoBufferedCommands, ITammMobileWorkOrderV1Repository tammMobileRepository, ISwSettingV1Repository repoSwSettings, IReadingV1Repository repoReadings, IEnelTwoBeatCommandV1Repository repoEnelTwoBeatXml, IStandardHesIntegrationCommandV1Repository repoStandardHesIntegrationXml, ITerranovaWorkForceV1Repository repoTerranovaWorkForce)
        {
            _repoCommands = repoCommands;
            _repoBufferedCommands = repoBufferedCommands;
            _tammMobileRepository = tammMobileRepository;
            _repoSwSettings = repoSwSettings;
            _repoReadings = repoReadings;
            _repoEnelTwoBeatXml = repoEnelTwoBeatXml;
            _repoStandardHesIntegrationXml = repoStandardHesIntegrationXml;
            _repoTerranovaWorkForce = repoTerranovaWorkForce;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoCommands.UnitOfWork = UnitOfWork;
            _repoBufferedCommands.UnitOfWork = UnitOfWork;
            _tammMobileRepository.UnitOfWork = UnitOfWork;
            _repoSwSettings.UnitOfWork = UnitOfWork;
            _repoReadings.UnitOfWork = UnitOfWork;
            _repoEnelTwoBeatXml.UnitOfWork = UnitOfWork;
            _repoStandardHesIntegrationXml.UnitOfWork = UnitOfWork;
            _repoTerranovaWorkForce.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, MdmCommandSource commandSource, TrnSearchSettingsV1 settings)
        {
            try
            {
                var companyIdWithCommandCommunicationMonitorModuleEnabled = SearchCompanyIdWithCommandContentEnabled();

                var item = Load(id, commandSource);

                var dto = MapToWebApiCommandInfo(item, companyIdWithCommandCommunicationMonitorModuleEnabled);

                TrnDto apiDto = dto.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return apiDto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalCommandV1 Load(string id, MdmCommandSource commandSource)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalCommandV1 icmd = null;

                switch (commandSource)
                {
                    case MdmCommandSource.WorkOrder:
                        icmd = _repoCommands.LoadWorkOrderCommand(id);
                        break;

                    case MdmCommandSource.Standalone:
                        icmd = _repoCommands.LoadStandAloneCommand(id)?.HesCommand;
                        break;
                }

                if (icmd == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return icmd;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(ITrnConstraints constraints, StandAloneCommandV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<WebStandAloneCommandV1> items = SearchForReport(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public IEnumerable<WebStandAloneCommandV1> SearchForReport(StandAloneCommandV1Filters filters, TrnReportSettingsV1 settings)
        {
            IEnumerable<InternalStandAloneCommandV1> cmds = SearchForWebStandAloneCommands(filters, settings);

            var items = cmds.ToWebStandAloneCommandV1(UnitOfWork.Context);

            return items;
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var companyIdWithCommandCommunicationMonitorModuleEnabled = SearchCompanyIdWithCommandContentEnabled();

                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                List<InternalCommandV1> items = Search(constraints, filters, settings, true);

                List<CommandInfoV1> dtoItems = new List<CommandInfoV1>();

                items.ForEach(
                    x => dtoItems.Add(MapToWebApiCommandInfo(x, companyIdWithCommandCommunicationMonitorModuleEnabled))
                );

                var filteresDtoItems = dtoItems.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return filteresDtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<string> SearchCompanyIdWithCommandContentEnabled()
        {
            var companyIdItems = UnitOfWork.Framework.SearchForCompanyIdsWithModulesEnabled(MdmSwSettingConstants.CommandRawContentModuleCodes.ToArray(), new TrnSearchSettingsV1());

            return companyIdItems;
        }

        private CommandInfoV1 MapToWebApiCommandInfo(InternalCommandV1 icmd, List<string> companyIdWithCommandCommunicationMonitorModuleEnabled)
        {
            bool commandContentAllowed = CommandContentToWebApiAllowed(icmd.CompanyId, companyIdWithCommandCommunicationMonitorModuleEnabled);

            InternalCommandExtraInfoV1 extraInfo = null;

            if (commandContentAllowed)
                extraInfo = BuildCommandExtraInfo(icmd);

            return icmd.ToCommandInfoV1(extraInfo, commandContentAllowed, UnitOfWork.Context);
        }

        private InternalCommandExtraInfoV1 BuildCommandExtraInfo(InternalCommandV1 icmd)
        {
            InternalCommandExtraInfoV1 extraInfoV1 = null;

            //In attesa di gestione del flag remoto/locale sui comandi , il target può essere determinato così
            bool isWorkForceCommand = icmd.OutcomeContent != null && (icmd.OutcomeContent.Source == MdmCommandOutcomeSource.EnelSmpr || icmd.OutcomeContent.Source == MdmCommandOutcomeSource.WorkForceFinalize);

            if (isWorkForceCommand)
            {
                extraInfoV1 = new InternalCommandExtraInfoV1();

                WorkForceCommandOutcomeContentV1 outcome = icmd.OutcomeContent.Raw.TryDeserializeJson<WorkForceCommandOutcomeContentV1>(UnitOfWork.Context);

                var workForceRequestContent = _tammMobileRepository.ExtractCommandRequestContent(outcome?.TammMobileOutcome);
                var workForceOutcomeContent = _tammMobileRepository.ExtractCommandOutcomeContent(outcome?.TammMobileOutcome);

                extraInfoV1.RequestRawContent = workForceRequestContent?.Raw ?? string.Empty;
                extraInfoV1.OutcomeRawContent = workForceOutcomeContent?.Raw ?? string.Empty;
                extraInfoV1.RequestDate = extraInfoV1.ExecutionDate = outcome?.TammMobileOutcome?.ExecutionTimestamp;
            }

            return extraInfoV1;
        }

        public List<InternalCommandV1> Search(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings, bool orderByCreationDate)
        {
            try
            {
                ValidateSearchConstraints(constraints);
                ValidateSearchFilters(filters);

                var internalCommands = new List<InternalCommandV1>();

                var internalWorkOrderCommands = _repoCommands.SearchForCommandInfo(constraints, filters, settings, true, true, orderByCreationDate);
                var internalAdditionalWorkOrderCommands = _repoCommands.SearchForAdditionalCommandInfo(constraints, filters, settings, orderByCreationDate);

                if(!internalWorkOrderCommands.IsNullOrEmpty())
                    internalCommands.AddRange(internalWorkOrderCommands);

                if (!internalAdditionalWorkOrderCommands.IsNullOrEmpty())
                    internalCommands.AddRange(internalAdditionalWorkOrderCommands);

                return internalCommands;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool UpdateOutcomeReceivedInfoFromHes(string hesTicket, TrnStringArrayFilter allowedCommandCodes, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent)
        {
            try
            {
                int updateCount = _repoCommands.UpdateGenericCommandOutcomeReceivedInfoFromHes(hesTicket, allowedCommandCodes, outcomeDate, outcomeContent);
                return updateCount > 0;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>> UpdateForDataSet(IEnumerable<TammHesCommandActionRequestV1> requests, TrnDataItemOutcomeSettings settings)
        {
            try
            {
                if (requests == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                if (requests.Count() == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

                var processedRequests = new List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>();
                var validRequests = new List<TammHesCommandActionRequestV1>();

                foreach (var request in requests)
                {
                    TrnDataItemOutcome<TammHesCommandActionRequestV1> itemOutcome = null;
                    try
                    {
                        Validate(request);

                        validRequests.Add(request);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        itemOutcome = ex.AsError<TammHesCommandActionRequestV1>(request.ExternalId);
                        processedRequests.Add(itemOutcome);
                    }
                }

                if (!validRequests.IsNullOrEmpty())
                {
                    foreach (var validRequest in validRequests)
                    {
                        TrnDataItemOutcome<TammHesCommandActionRequestV1> itemOutcome = null;

                        try
                        {
                            var outcomeContent = new CommandOutcomeContentV1()
                            {
                                Source = MdmCommandOutcomeSource.TammHesUpdate,
                                Raw = validRequest.SerializeAsJson(UnitOfWork.Context),
                            };

                            _repoCommands.UpdateOutcomeReceivedInfoFromHes(validRequest.ExternalId, DateTime.Now, outcomeContent);

                            itemOutcome = (settings.DataItemIncluded ? validRequest : null).AsSuccess(validRequest.ExternalId);
                        }
                        catch (Exception ex)
                        {
                            UnitOfWork.Logger.WriteError(ex);
                            itemOutcome = ex.AsError<TammHesCommandActionRequestV1>(validRequest.ExternalId);
                        }

                        processedRequests.Add(itemOutcome);
                    }
                }

                var outcome = BuildDataOutcome(processedRequests, settings);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchConstraints(CommandV1Constraints constraints)
        {
            if (constraints.WorkOrderId.IsNullOrWhiteSpace())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WorkOrderId.ToKvp(constraints.WorkOrderId));
        }

        public void ValidateSearchConstraints(ITrnConstraints constraints)
        {
        }

        public void ValidateSearchFilters(CommandV1Filters filters)
        {
            filters.Code?.Validate(TrnFilterMode.Equal);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.HesTicket?.Validate(TrnFilterMode.Equal);
        }

        private void Validate(TammHesCommandActionRequestV1 actionRequest)
        {
            if (actionRequest == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Action);

            if (actionRequest.ExternalId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalId);

            if (!actionRequest.Status.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);
        }

        private bool CommandContentToWebApiAllowed(string companyId, List<string> allowedCompanyIdItems)
        {
            return allowedCompanyIdItems != null && allowedCompanyIdItems.Count > 0 && allowedCompanyIdItems.Contains(companyId);
        }

        public TrnDataOutcome<StandAloneCommandMainInfoV1> EnqueueForExternalApi(StandAloneCommandRequestV1 request)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromExternalRequest(request);

                ValidateExternalRequest(request, company.Id);

                InternalStandAloneCommandV1 iscmd = Enqueue(company, request, true);

                var item = iscmd.ToStandAloneCommandInfoV1(UnitOfWork.Context);

                return item.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalStandAloneCommandV1 EnqueueInternal(InternalStandAloneCommandRequestV1 request)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromInternalRequest(request);

                ValidateInternalRequest(request, company.Id);

                InternalStandAloneCommandV1 iscmd = Enqueue(company, request, false);

                return iscmd;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<WebStandAloneCommandV1> EnqueueForWebApi(WebStandAloneCommandRequestV1 request)
        {
            try
            {
                var company = ValidateAndLoadCompanyFromWebRequest(request);

                ValidateWebRequest(request, company.Id);

                InternalStandAloneCommandV1 iscmd = Enqueue(company, request, true);

                var item = iscmd.ToWebStandAloneCommandV1(UnitOfWork.Context);

                return item.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForStandAloneCommandExtendedWebApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                var iscmd = LoadForStandAloneCommandExtended(id);

                var companyIdWithCommandContentEnabled = SearchCompanyIdWithCommandContentEnabled();
                bool commandContentAllowed = CommandContentToWebApiAllowed(iscmd.Company.Id, companyIdWithCommandContentEnabled);

                var wscmd = iscmd.ToWebStandAloneCommandExtendedV1(commandContentAllowed, UnitOfWork.Context);

                TrnDto dto = wscmd.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalStandAloneCommandV1 LoadForStandAloneCommandExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var item = _repoCommands.LoadStandAloneCommand(id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForStandAloneCommandWebApi(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<InternalStandAloneCommandV1> iscmd = SearchForWebStandAloneCommands(filters, settings);

                var items = iscmd.ToWebStandAloneCommandV1(UnitOfWork.Context);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalStandAloneCommandV1> SearchForWebStandAloneCommands(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                var items = _repoCommands.SearchForWebStandAloneCommands(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(StandAloneCommandV1Filters filters)
        {
            filters.RequestId?.Validate(TrnFilterMode.Equal);
            filters.ExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);
            filters.TargetExternalId?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.Service?.Validate(TrnFilterMode.Equal);
            filters.StartDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);
            filters.Status?.Validate(TrnFilterMode.Equal);
            filters.ErpCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal); filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
            filters.Code?.Validate(TrnFilterMode.Equal);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true)
        {
            try
            {
                int count = _repoCommands.BulkUpdateForUndeliverableCommandsIfAllowed(commandInfo, cleanMarker);
                return count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}