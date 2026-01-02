using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmTelemanagementServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        IWorkOrderV1Service WorkOrder { get; }

        ICommandV1Service Command { get; }

        InternalSwMassiveOperationInfoImportItemV1 ImportDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);

        InternalSwMassiveOperationInfoImportItemV1 CheckDeviceSecurityKeys(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);

        TrnDataOutcome<TrnDto> EnqueueDeviceSecurityKeysImportRequest(InternalSwMassiveOperationInfoV1 operation, SecurityKeysImportRequestV1 request);

        Task SendCommandsToTerranovaHesAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task UnmarkStandAloneAndGenericCommandsForCleanupAsync(CancellationToken cancellationToken);

        #region EnelTwoBeat
        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(int maxItemsPerIteration);
        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(int maxItemsPerIteration);

        List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(int maxItemsPerIteration);

        List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(int maxItemsPerIteration);

        List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(List<InternalCommandHesV1> commands, CommandTargetTechnology commandTargetTechnology);

        List<QueueCommandV1> MarkAndBuildSingleSendStrategyStandAloneCommandsForEnelTwoBeat(int maxItemsPerIteration, CommandTargetTechnology commandTargetTechnology);
        #endregion EnelTwoBeat

        #region Standard hes integration kit

        List<QueueCommandV1> MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind hesPlugin, int maxItemsPerIteration, string companyInternalId = null);
        List<QueueCommandV1> BuildQueueCommandsForStandardHesIntegrationSingleSendStrategy(MdmHesPluginKind hesPlugin, List<InternalCommandHesV1> commands);
        #endregion

        int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true);

        bool EnqueueHesUnplannedWorkOrderResponse(string companyIdOrExternalCode, bool isCompanyExternalCode, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response);

        bool EnqueueHesUnplannedWorkOrder(UnplannedWorkOrderRequestV1 request);

        bool UpdateForUndeliverableHesUnplannedWorkOrderResponse(InternalUndeliverableCommandInfoV1 commandInfo);

        Task UnmarkAllWorkOrderDataForCleanupAsync(CancellationToken cancellationToken);
    }
}
