using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    public interface ISwMassiveOperationV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SwMassiveOperationV1 Load(string id);

        InternalSwMassiveOperationInfoV1 InternalLoad(string id);

        List<InternalSwMassiveOperationInfoV1> InternalSearch(string userId, TrnEnumArrayFilter<TrnOperationStatus> status, int maxItems);
        List<SwMassiveOperationV1> Search(SwMassiveOperationV1Filters filters, TrnSearchSettingsV1 settings);

        string GetId(string userId, DateTime dt, ITrnContext context);
        InternalSwMassiveOperationInfoV1 Create(InternalSwMassiveOperationInfoV1 dto);
        InternalSwMassiveOperationInfoV1 Update(InternalSwMassiveOperationInfoV1 dto);

        InternalSwMassiveOperationInfoImportItemV1 CreateProcessingItem(string swMassiveOperationId, int indexRow, InternalSwMassiveOperationInfoImportItemV1 item);
        List<InternalSwMassiveOperationInfoV1> SearchImportKindItems(TrnOperationStatus status, int maxItems);
        InternalSwMassiveOperationInfoV1 GetFirstWithProcessingItemsInProgress();
        int ChangeStatus(string id, TrnOperationStatus currentStatus, TrnOperationStatus newStatus, string message);

        List<InternalSwMassiveOperationInfoImportItemV1> MarkProcessingItems(long marker, InternalSwMassiveOperationInfoV1 dto, MdmMassiveOperationImportDataFileStatusKind status, int maxItems);

        int DeleteProcessingItems(string swMassiveOperationId);

        int ChangeProcessingItemsStatusByMarker(long marker, MdmMassiveOperationImportDataFileStatusKind oldStatus, MdmMassiveOperationImportDataFileStatusKind newStatus);
        int ChangeStatusInfo(string id, MdmMassiveOperationImportDataFileStatusKind newStatus, string message);
        List<InternalSwMassiveOperationInfoImportItemV1> SearchProcessingItems(string massiveOperationId);
        int CalculateProcessingInfo(string id);
        bool CleanupMassiveOperations(long cleanupTag);
        bool IsCodeSupported(string code);
    }
}
