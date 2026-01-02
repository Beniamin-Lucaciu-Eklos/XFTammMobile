using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    public interface ISwMassiveOperationV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        SwMassiveOperationV1 Load(string id);

        TrnDtoCollection SearchForReport(SwMassiveOperationV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(SwMassiveOperationV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(SwMassiveOperationV1Filters filters);


        InternalSwMassiveOperationInfoV1 Enqueue(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                    UploadedUserFileInfoV1 fileInfo,
                                                    string dataType, MdmServiceKind? service,
                                                    string requestUserId,
                                                    string requestOperatorId);

        InternalSwMassiveOperationInfoV1 Enqueue<T>(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                    UploadedUserFileInfoV1 fileInfo,
                                                    string dataType, MdmServiceKind? service,
                                                    string requestUserId, 
                                                    string requestOperatorId, 
                                                    T entities) where T : class;

        bool ChangeStatusInfo(string id, TrnOperationStatus currentStatus, TrnOperationStatus requestedStatus, string message);
        bool DeleteProcessingItems(string swMassiveOperationId);

        void ImportFileAndMoveToProcessingStatus(InternalSwMassiveOperationInfoV1 operation);
        void GenerateReportAndCompleteOperation(InternalSwMassiveOperationInfoV1 operation);

        int ChangeProcessingItemsStatusByMarker(long marker, MdmMassiveOperationImportDataFileStatusKind currentStatus, MdmMassiveOperationImportDataFileStatusKind newStatus);
        List<InternalSwMassiveOperationInfoImportItemV1> MarkProcessingItems(InternalSwMassiveOperationInfoV1 dto, MdmMassiveOperationImportDataFileStatusKind status, int maxItems);
        int ChangeStatusItemInfo(string id, MdmMassiveOperationImportDataFileStatusKind newStatus, string message);
        int MassiveOperationUpdateProgress(string id);
        List<InternalSwMassiveOperationInfoV1> SearchImportKindItems(TrnOperationStatus status, int maxItems);
        InternalSwMassiveOperationInfoV1 GetFirstWithElementInProgress();

        bool CleanupMassiveOperations();
        bool IsExpired(InternalSwMassiveOperationInfoV1 operation, int maxDaysValidityMassiveOperation);
    }
}