using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadForWebApi(string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadForExtendedWebApi(string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDto> LoadMassiveForApi(string id, TrnSearchSettingsV1 settings);
        InternalWorkOrderV1 Load(string id);
        TrnDataOutcome<WorkOrderV1> EnqueueForExternalApi(WorkOrderRequestV1 request, bool mustImmediatelyProcess);
        TrnDataOutcome<WebWorkOrderV1> EnqueueForWebApi(WebWorkOrderRequestV1 request, bool mustImmediatelyProcess);
        TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveExternalApi(MassiveWorkOrderRequestV1 request);
        TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderReducedV1>>> EnqueueForMassiveWebApi(WebMassiveWorkOrderRequestV1 request);
        TrnDataOutcome<IEnumerable<byte>> CreateForWfmForApi(WfmWorkOrderRequestV1 request);
        TrnDataOutcome<TrnDtoCollection> SearchForWebApi(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchMassiveForApi(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<WorkOrderV1> UpdateForExternalApi(WorkOrderActionRequestV1 actionRequest);
        TrnDataOutcome<WebWorkOrderV1> UpdateForWebApi(WorkOrderActionRequestV1 actionRequest);
        Task NotifyOutcomeToRetiEnergiaAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        List<QueueCommandV1> EnqueueForHes();
        Task ObsoleteValidateAndProcessIncomingRequestsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ValidateAndProcessIncomingRequestsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ApplyStrategyForExpiredWorkOrdersAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ImportCommandsRawDataAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task ApplyMassiveWorkOrdersUpdateProceduresAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        void UpdateCommandByResponse(InternalCommandHesV1 command, CommandEnqueuingResponseV1 response);
        void BulkUpdateForSuccessfulSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo);
        void BulkUpdateForSuccessfulSentCommandsIfAllowed(MdmCommandSource commandSource, List<InternalSentCommandInfoV1> sentCommandsInfo);
        Task WorkFlowManagerAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        Task NotifyOutcomeToTerranovaWorkForceAsync(string token, IEnumerable<InternalWorkOrderV1> workOrders, CancellationToken cancellationToken);
        Task ApplyMassiveWorkOrderStatisticsUpdateStrategyAsync(CancellationToken cancellationToken);

        List<InternalMassiveWorkOrderExtendedV1> SearchMassive(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings);

        List<InternalCommandHesV1> SearchForSingleCommandStrategyforTest();
       
        List<InternalCommandHesV1> SearchForGroupedCommandsStrategyforTest();

        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);

        List<InternalCommandV1> BuildDefaultWorkOrderCommands(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null);

        List<InternalReadingRawDataV1> ExtractCommandReadingsFromWorkOrderFinalizeActionContent(WorkOrderFinalizeActionContentV1 content, MdmServiceKind service, string deviceSerialNumber, string commandCode, ITrnContext context);

        TrnDataOutcome<TrnDtoCollection> SearchCommandContensForWebApi(string workOrderId, CommandV1Filters filters, TrnSearchSettingsV1 settings);

        List<InternalWorkOrderV1> SearchForExtended(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings);

        InternalWorkForceOrderExtendedV1 LoadForWorkForceOrderExtended(string id);
        TrnDataOutcome<TrnDto> LoadForWorkForceOrderExtendedWebApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForWorkForceOrderExtendedWebApiByExternalId(string externaId, TrnSearchSettingsV1 settings);

        List<InternalWorkForceOrderV1> SearchForWorkForceOrder(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForWorkForceOrderWebApi(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings);

        InternalWorkForceOrderV1 Update(WorkForceOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface);
        TrnDataOutcome<WebWorkForceOrderV1> UpdateForWorkForceOrderWebApi(WorkForceOrderActionRequestV1 actionRequest);

        InternalWorkForceOrderV1 EnqueueWorkForceOrder(WebWorkForceOrderRequestV1 request, string requestOperatorId, string linkedId = null, int? requestIndex = null);
        TrnDataOutcome<List<TrnDataItemOutcome<WebWorkForceOrderV1>>> EnqueueForDataSetWorkForceOrderWebApi(List<WebWorkForceOrderRequestV1> requests, string requestOperatorId, TrnDataItemOutcomeSettings settings);
        TrnDataOutcome<TrnDtoCollection> SearchForWorkForceOrderWfmApi(string operatorId, TrnSearchSettingsV1 settings);
        TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>> UpdateForWorkForceOrderDatasetWfmApi(string operatorId, List<WorkForceOrderActionRequestV1> requests, TrnDataItemOutcomeSettings settings);

        Task WorkForceOrdersWorkFlowManagerAsync(int maxItemsPerIteration, CancellationToken cancellationToken);

        void ValidateWebRequest(WebWorkForceOrderRequestV1 request);
        
        void ValidateWorkForceOrderKeysRules(WebWorkForceOrderRequestV1 request, InternalTammMobileWorkOrderV1 imobwo);

        TrnDataOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>> EnqueueForDataSetWorkForceOrderWfmApi(List<WfmWorkForceOrderRequestV1> requests, TrnDataItemOutcomeSettings settings);

        void ValidateSearchFilters(WorkOrderV1Filters filters);

        void ValidateSearchFilters(MassiveWorkOrderV1Filters filters);

        void ValidateWorkForceOrderSearchFilters(WorkForceOrderV1Filters filters);

        TrnDtoCollection SearchForReport(ITrnConstraints constraints, WorkOrderV1Filters filters, TrnReportSettingsV1 settings);

        IEnumerable<WebWorkOrderReportV1> SearchForReport(WorkOrderV1Filters filters, TrnReportSettingsV1 settings);

        TrnDtoCollection SearchForWorkForceOrderReport(ITrnConstraints constraints, WorkForceOrderV1ReportFilters filters, TrnReportSettingsV1 settings);

        TrnDtoCollection SearchForReport(ITrnConstraints constraints, MassiveWorkOrderV1Filters filters, TrnReportSettingsV1 settings);

        IEnumerable<MassiveWorkOrderV1> SearchForReport(MassiveWorkOrderV1Filters filters, TrnReportSettingsV1 settings);

        void AppendMassiveOperationPreProcessData(InternalSwMassiveOperationInfoV1 massiveOperation, List<InternalSwMassiveOperationInfoImportItemV1> items, SwMassiveOperationsPreProcessData preProcessData);
        InternalSwMassiveOperationInfoImportItemV1 ElaborateMassiveOperation(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);
        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(int maxItemsPerIteration);
        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(int maxItemsPerIteration);
        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(int maxItemsPerIteration);
        List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(int maxItemsPerIteration);       

        ExecutedCmdV2 BuildStandardWorkOrderFlowOutcomeForTerranovaWorkForce(InternalWorkOrderV1 iwo);

        DWOContent BuildHesUnplannedWorkOrderOutcomeForTerranovaWorkForce(InternalWorkOrderV1 iwo);

        bool EnqueueHesUnplannedWorkOrderResponse(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response);

        bool EnqueueHesUnplannedWorkOrder(UnplannedWorkOrderRequestV1 request);

        bool UpdateForUndeliverableHesUnplannedWorkOrderResponse(InternalUndeliverableCommandInfoV1 commandInfo);

        bool UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(string responseId, string commandId, CommandRequestContentV1 sentContent, CommandAnswerContentV1 answerForSourceCommand, DateTime answerSentDate);

        WorkOrderReadingsDataResult GetReadingsData(InternalWorkOrderV1 workOrder, WorkOrderDataReadingElectricContentV1 workOrderDataReadingContent);

        Task UnmarkAllWorkOrderDataForCleanupAsync(CancellationToken cancellationToken);

        #region Automatic massive work order
        Task ReiterationAutomaticMassiveWorkOrderAsync(int? maxItemsPerIteration, CancellationToken cancellationToken);
        Task GenerateAutomaticMassiveWorkOrderAsync(int? maxItemsPerIteration, CancellationToken cancellationToken);

        #endregion


        List<QueueCommandV1> MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);

        Task ProcessReceivedStandardCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task ProcessReceivedCancellationCommandsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task ApplyStandardWorkOrderValidationStrategyAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        MarkedData<InternalWorkOrderV1> MarkWorkOrdersToNotify(string sourceCode, TrnStringArrayFilter companyId, TrnStringArrayFilter workOrderCode, IEnumerable<MdmWorkOrderFlow> flowItems, int maxItems);

        TrnDataOutcome<TrnDtoCollection> SearchForAutomaticMassiveWorkOrderStatisticsForApi(string companyId, DateTime dateSearch, TrnSearchSettingsV1 settings);
        List<InternalStatisticsMassiveWorkOrderV1> SearchForAutomaticMassiveWorkOrderStatistics(string companyId, DateTime dateSearch, int maxItems);
    }
}
