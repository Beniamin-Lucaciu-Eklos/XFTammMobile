using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalWorkOrderV1 Load(string id);
        InternalWorkOrderV1 LoadForExtended(string id);
        List<InternalWorkOrderV1> Search(InternalWorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        List<InternalWorkOrderV1> SearchForExtended(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        List<InternalWorkOrderV1> SearchForWeb(WorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        InternalWorkOrderV1 Create(InternalWorkOrderV1 dto);
        InternalWorkOrderV1 Update(InternalWorkOrderV1 dto);
        InternalWorkOrderV1 UpdateForSupplyPointAndMeter(InternalWorkOrderV1 dto, SupplyPointMeterV1 supplyPointMeter);
        int UpdateForNotificationsOutcomes(List<InternalSentWorkOrderNotificationOutcomeV1> workOrdersNotificationsOutcomes);
        int UpdateForNotificationOutcome(InternalSentWorkOrderNotificationOutcomeV1 workOrderNotificationOutcome);
        List<InternalWorkOrderV1> Mark(string tag, WorkOrderV1Filters filters, IEnumerable<MdmWorkOrderFlow> flowItems, TrnSearchSettingsV1 settings);
        List<InternalWorkOrderV1> MarkWorkOrdersInProgressHaveAllCommandsCompleted(string marker, TrnSearchSettingsV1 settings);
        int FillAndMarkTerranovaReadingsWorkOrdersWithSupplyAndDeviceId(string marker, int maxItems);
        int Unmark(List<string> tags);
        int UnmarkForCleanup(string cleanupTag);
        int MassiveMarkedTerranovaReadingsWorkOrdersValidation(string maker);
        [Obsolete]
        int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, string massiveWorkOrderId = null);
        [Obsolete]
        int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> code, string massiveWorkOrderId = null);
        int TerranovaMassiveWorkOrdersSupplyPointMeterCoherenceValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, string massiveWorkOrderId, int maxItems);
        int TerranovaMassiveWorkOrdersSupplyPointValidation(TrnEnumArrayFilter<MdmInternalWorkOrderCode> workOrderCode, string massiveWorkOrderId, int maxItems);
        int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems);
        int MassiveUpdateOfExpiredDataReadingRemoteMassiveWorkOrder(int maxItems);
        int MassiveUpdateOfExpiredDataReadingWorkForceMassiveWorkOrder(int maxItems);
        int MassiveUpdateOfDataReadingMassiveWorkOrderExecutionStatusByCommandOutcome(int maxItems);
        int MassiveUpdateOfDataReadingMassiveWorkOrderCommunicationStatusByExecutionStatus(int maxItems);
        int MassiveUpdateOfDataReadingWorkForceMassiveWorkOrderWithStandardFlowStatusByExecutionStatus(int maxItems);
        int MassiveUpdateOfStandardRemoteMassiveWorkOrderByCommandOutcome(int maxItems);
        int MassiveUpdateOfStandardMassiveWorkOrderExecutionStatusByCommandsStatus(int maxItems);
        int MassiveUpdateOfWorkOrderStatusByExecutionStatusAndCommandCreation(int maxItems);
        int MassiveUpdateOfExpiredStandardMassiveWorkOrder(int maxItems);
        int BulkUpdateStatusInfo(List<InternalWorkOrderStatusInfoV1> workOrdersStatusInfo);

        int UpdateExternalContent(string id, WorkOrderExternalContentV1 externalContent);

        int UpdateDeviceInfo(string id, string deviceId, string deviceSerialNumber);

        int UpdateForDueDateWorkForceOrderRecalculationStrategy(string id, MdmWorkOrderStatus status, MdmWorkOrderMacroPhaseStatus executionStatus, MdmWorkOrderMacroPhaseStatus communicationStatus, DateTime dueDate, WorkOrderExternalContentV1 externalContent);

        int UpdateStatusInfo(string id, MdmWorkOrderStatus status, MdmWorkOrderMacroPhaseStatus requestStatus, MdmWorkOrderMacroPhaseStatus executionStatus, MdmWorkOrderMacroPhaseStatus communicationStatus);

        int MassiveUpdateOfRemoteDataReadingWorkOrderByReadingsInStorage(string marker, InternalReadingV1Filters readingFilter);

        bool CreateUnplannedOrderResponseAction(string companyId, MdmHesPluginKind hesPlugin, WorkOrderResponseV1 response);
        bool ArchiviateUnplannedOrderResponseAction(string id, string outcomeRawContent);
        List<InternalCommandHesV1> MarkWorkOrderResponseCommandsToSend(long marker, TrnEnumArrayFilter<MdmWorkOrderAction> actions, TrnEnumFilter<MdmHesPluginKind> hesPluginKind, TrnSearchSettingsV1 settings, string companyInternalId = null);
        int UnmarkActionsForCleanup(long cleanupMarker);

        int MassiveSecondLevelValidationOfRemoteMassiveDataReadingWorkOrders();

        int CancelIfNotInFinalStatus(string id, bool applyCancelStatusImmediately, WorkOrderFailureInfoV1 failureInfo, DateTime? endDate, MdmWorkOrderMacroPhaseStatus? requestStatus, MdmWorkOrderMacroPhaseStatus? executionStatus, MdmWorkOrderMacroPhaseStatus? communicationStatus, DateTime? cancellationRequestDate, string cancellationRequestOperatorDescription, string cancellationRequestNote);

        string GetInternalCompanyIdOrDefault(string workOrderId);
    }
}
