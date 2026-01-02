using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public interface ICommandV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalCommandV1 Load(string id);
        InternalCommandV1 LoadWorkOrderCommand(string id, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        InternalCommandHesV1 LoadForInternalCommandHes(string id, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        List<InternalCommandV1> Search(InternalCommandV1Filters filters, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        List<InternalCommandV1> SearchForWorkOrder(string workOrderId, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        List<InternalCommandV1> SearchForCommandInfo(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false, bool orderByCreationDate = false);
        List<InternalCommandHesV1> Search(TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, TrnEnumArrayFilter<MdmWorkOrderMacroPhaseStatus> workOrderExecutionStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        InternalCommandV1 Create(InternalCommandV1 dto);
        InternalCommandV1 Update(InternalCommandV1 dto);
        int UpdateCommandsForExpiredWorkOrder(string workOrderId, CommandFailureInfoV1 failureInfo);
        List<InternalCommandV1> Mark(string marker, TrnStringArrayFilter workOrderCode, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnStringArrayFilter erpCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings, bool recoverySerialNumberIfNeeded = false, bool recoveryDeviceIdIfNeeded = false);
        int UnmarkWorkOrderCommands(List<string> tags);
        int Unmark(MdmCommandSource commandSource, List<string> tags);
        int UnmarkWorkOrderCommandsForCleanup(string cleanupTag);
        int UpdateAnswerReceivedInfoFromHes(string ticket, bool isAccepted, DateTime? answerReceivedDate, string answerRawContent, DateTime? sentRequestDate, string sentRawContent, CommandFailureInfoV1 failureInfo);
        int UpdateOutcomeReceivedInfoFromHes(string ticket, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);
        int UpdateGenericCommandOutcomeReceivedInfoFromHes(string ticket, TrnStringArrayFilter allowedCommandCodes, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);
        int UpdateOutcomeReceivedInfoIfAllowed(string id, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);
        int BulkUpdateForProcessedCommandsIfAllowed(List<InternalProcessedCommandInfoV1> processedCommandsInfo);
        int UpdateForProcessedCommandIfAllowed(InternalProcessedCommandInfoV1 processedCommandInfo);
        int BulkUpdateForSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo, bool cleanMarker = true);
        int UpdateForRejectedCommandsIfAllowed(string hestkt, string hestktgrp, CommandFailureInfoV1 failureInfo, DateTime? dtar, string datar);
        int BulkUpdateForRejectedCommandsIfAllowed(List<InternalRejectedCommandInfoV1> rejectedCommandsInfo, bool cleanMarker = false);
        int BulkCreate(List<InternalCommandV1> commands);
        int UpdateDeviceInfo(string id, string deviceId);
        int UpdateAdditionalDeviceInfo(string id, string additionalDeviceId);
        int ForceUpdateOutcomeReceivedInfo(string id, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);
        int UpdateAnswerSentInfoToHes(string commandId, DateTime? answerSentDate, string answerRawContent);

        List<InternalCommandV1> SearchForWorkForceOrder(string workForceOrderId, TrnSearchSettingsV1 settings);
        List<InternalCommandHesV1> SearchForWorkForceOrder(TrnEnumArrayFilter<MdmWorkForceOrderStatus> workForceOrderStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings);

        int UnmarkGenericCommands(List<string> markers);
        int UnmarkGenericCommandsForCleanup(string cleanupMarker);
        InternalCommandV1 UpdateGenericCommand(InternalCommandV1 dto);

        InternalCommandV1 Create(InternalCommandV1 dto, MdmCommandSource source);

        int MarkStandAloneCommands(string marker, MarkStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);
        InternalStandAloneCommandV1 LoadStandAloneCommand(string id);
        InternalStandAloneCommandV1 LoadStandAloneCommandByHesCommandId(string hesCommandId);
        List<InternalStandAloneCommandV1> SearchStandAloneCommands(InternalStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);
        InternalStandAloneCommandV1 Create(InternalStandAloneCommandV1 dto);
        List<InternalStandAloneCommandV1> SearchForWebStandAloneCommands(StandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);
        int UnmarkStandAloneCommandsForCleanup(string cleanupMarker);
        List<InternalStandAloneCommandV1> MarkStandAloneCommandsForProcessing(string marker, MarkForProcessingStandAloneCommandV1Filters filters, TrnSearchSettingsV1 settings);
        int UnmarkStandAloneCommands(List<string> markers);
        int UpdateStandAloneCommandStatusInfo(string id, MdmStandAloneCommandStatus status, FailureInfoV1 failureInfo, string operatorDescription);
        List<InternalCommandHesV1> SearchForStandAloneCommands(TrnEnumArrayFilter<MdmStandAloneCommandStatus> standAloneCommandStatus, TrnEnumArrayFilter<MdmCommandStatus> commandStatus, TrnBooleanFilter commandToSent, TrnStringArrayFilter commandCode, TrnSearchSettingsV1 settings);
        List<InternalCommandV1> MarkGenericCommandsForProcessing(string marker, MarkForProcessingCommandV1Filters filters, TrnSearchSettingsV1 settings);
        int MassiveUpdateForPendingStandAloneCommands(int maxItems);
        int MassiveUpdateForEndedStandAloneCommands(int maxItems);
        int MassiveUpdateForExpiredStandAloneCommands(int maxItems);
        int MassiveDeviceIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode);
        int MassiveSupplyPointIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode);
        int MassiveTargetIdSupplyPointIdValidationForStandAloneCommands(string marker, MdmStandAloneCommandStatus expectedNextStatus, TrnStringArrayFilter commandCode);
        int UpdateStandAloneCommandErpCommunicationStatusInfo(string id, InternalErpRequestNotificationOutcomeV1 outcome);
        List<InternalCommandHesV1> MarkWorkOrderCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, TrnStringArrayFilter workOrderCode, TrnStringFilter massiveWorkOrderId, TrnBooleanFilter isMassiveWorkOrder, bool loadExtendedWorkOrderdata, int maxItems, string companyInternalId = null);
        List<InternalCommandHesV1> MarkWorkForceOrderCommandsToSend(string marker, int maxItems);
        List<InternalCommandHesV1> MarkStandAloneCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, int maxItems, string companyInternalId = null);
        int MassiveSecondLevelValidationForClockSynchronizationStandAloneCommand(string marker, MdmStandAloneCommandStatus expectedNextStatus);

        int BulkUpdateForSentCommandsIfAllowed(MdmCommandSource commandSource, List<InternalSentCommandInfoV1> commandsInfo, bool cleanMarker = true);
        int BulkUpdateForUndeliveredCommandsIfAllowed(MdmCommandSource commandSource, List<InternalUndeliveredCommandInfoV1> commandInfo, bool cleanMarker = true);
        int BulkUpdateForUndeliverableCommandsIfAllowed(MdmCommandSource commandSource, List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true);
        int BulkUpdateForUndeliverableCommandsIfAllowed(List<InternalUndeliverableCommandInfoV1> commandInfo, bool cleanMarker = true);

        int CancelAllWorkOrderCommandsNotInFinalStatus(string workOrderId, CommandFailureInfoV1 failureInfo);
        int CancelWorkOrderCommandNotInFinalStatus(string commandId, CommandFailureInfoV1 failureInfo);
        int CancelWorkOrderCommandIfNotSended(string commandId, CommandFailureInfoV1 failureInfo);

        InternalCommandV1 CreateAdditionalCommand(InternalCommandV1 dto);
        List<InternalCommandHesV1> MarkWorkOrderAdditionalCommandsToSend(string marker, MdmHesPluginKind pluginKind, TrnStringArrayFilter commandCode, TrnEnumArrayFilter<MdmCommandStatus> linkedWorkOrderCommandStatus, bool loadOnlyNotNullLinkedCommand, TrnStringFilter massiveWorkOrderId, TrnBooleanFilter isMassiveWorkOrder, bool loadExtendedWorkOrderdata, int maxItems, string companyInternalId = null);
        List<InternalCommandV1> MarkWorkOrderAdditionalCommands(string marker, TrnEnumArrayFilter<MdmWorkOrderStatus> workOrderStatus, MdmCommandStatus commandStatus, TrnStringArrayFilter commandCode, TrnEnumFilter<MdmWorkOrderExecutionMode> executionMode, TrnSearchSettingsV1 settings);
        int UnmarkWorkOrderAdditionalCommands(List<string> tags);
        int UpdateForProcessedAdditionalCommandIfAllowed(InternalProcessedCommandInfoV1 processedCommandInfo);
        List<InternalCommandV1> SearchForAdditionalCommandInfo(CommandV1Constraints constraints, CommandV1Filters filters, TrnSearchSettingsV1 settings, bool orderByCreationDate = false);
        int UpdateAdditionalCommandStatusInfo(string id, MdmCommandStatus status, CommandFailureInfoV1 failureInfo);
        int UpdateAdditionalCommandsForExpiredWorkOrder(string workOrderId, CommandFailureInfoV1 failureInfo);
        int UnmarkWorkOrderAdditionalCommandsForCleanup(string cleanupMarker);
        int UpdateOutcomeReceivedInfoFromHesForAdditionalCommand(string ticket, DateTime outcomeDate, CommandOutcomeContentV1 outcomeContent);
        int UpdateFailedStatusForRetry(InternalCommandV1 command);
    }
}
