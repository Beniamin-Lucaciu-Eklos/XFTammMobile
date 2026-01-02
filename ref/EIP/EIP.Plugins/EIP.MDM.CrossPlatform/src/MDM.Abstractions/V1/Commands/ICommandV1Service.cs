using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public interface ICommandV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, MdmCommandSource commandSource, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(ITrnConstraints constraints, StandAloneCommandV1Filters filters, TrnReportSettingsV1 settings);

        IEnumerable<WebStandAloneCommandV1> SearchForReport(StandAloneCommandV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<List<TrnDataItemOutcome<TammHesCommandActionRequestV1>>> UpdateForDataSet(IEnumerable<TammHesCommandActionRequestV1> requests, TrnDataItemOutcomeSettings settings);

        void ValidateSearchConstraints(ITrnConstraints constraints);

        void ValidateSearchFilters(CommandV1Filters filters);

        void ValidateSearchFilters(StandAloneCommandV1Filters filters);

        TrnDataOutcome<StandAloneCommandMainInfoV1> EnqueueForExternalApi(StandAloneCommandRequestV1 request);

        TrnDataOutcome<WebStandAloneCommandV1> EnqueueForWebApi(WebStandAloneCommandRequestV1 request);

        InternalStandAloneCommandV1 EnqueueInternal(InternalStandAloneCommandRequestV1 request);

        TrnDataOutcome<TrnDto> LoadForStandAloneCommandExtendedWebApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForStandAloneCommandWebApi(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);

        List<InternalStandAloneCommandV1> SearchForWebStandAloneCommands(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);

        InternalStandAloneCommandV1 LoadForStandAloneCommandExtended(string id);

        Task ProcessStandAloneCommandsV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task SendCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationToken cancellationToken);

        List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(List<InternalCommandHesV1> commands, CommandTargetTechnology commandTargetTechnology);

        List<QueueCommandV1> MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(int maxItemsPerIteration, CommandTargetTechnology commandTargetTechnology);

        List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(MdmHesPluginKind hesPlugin, List<InternalCommandHesV1> commands);

        int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true);

        List<InternalWorkOrderLogV1> CreateWorkOrderLogsForSentItemToTerranovaHesIfNeeded(QueueCommandV1 qc);

        bool UpdateOutcomeReceivedInfoFromHes(string hesTicket, TrnStringArrayFilter allowedCommandCodes, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);

        List<QueueCommandV1> MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
    }
}