using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    public interface IMassiveWorkForceDataReadingOrderV1DbRepository : IMdmRepository<IMdmUnitOfWork>
    {
        List<WebMassiveWorkForceDataReadingOrderV1> Search(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings);

        WebMassiveWorkForceDataReadingOrderExtendedV1 Load(string id);
        WebMassiveWorkForceDataReadingOrderExtendedV1 Load(InternalSwMassiveOperationInfoV1 massiveOperation);

        WebMassiveWorkForceDataReadingOrderRequestV1 Create(WebMassiveWorkForceDataReadingOrderRequestV1 request);

        WebMassiveWorkForceDataReadingOrderRequestV1 Update(WebMassiveWorkForceDataReadingOrderRequestV1 dto);

        WebMassiveWorkForceDataReadingOrderExtendedV1 ChangeMassiveOperationState(WebMassiveWorkForceDataReadingOrderExtendedV1 massiveWorkForceDataReading, string operatorDescription);

        WebMassiveWorkForceDataReadingOrderExtendedV1 ElaborateMassiveOperationItem(WebMassiveWorkForceDataReadingOrderExtendedV1 massiveWorkForceDataReading, string operatorDescription, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem);

        WebMassiveWorkForceDataReadingOrderV1 Update(WebMassiveWorkForceDataReadingOrderActionRequestV1 request);

        List<WorkForceDataReadingOrderRequestV1> SearchRequests(string massiveId);

        List<WorkForceDataReadingOrderOutcomeV1> SearchOutcomes(string massiveId);

        List<WfmMassiveWorkForceDataReadingOrderV1> SearchMassiveWorkForceDataReadingOrderAssigned(string operatorId, TrnSearchSettingsV1 settings);

        List<WfmWorkForceDataReadingOrderV1> DownloadWorkForceDataReadingOrder(string operatorId, string id, TrnSearchSettingsV1 settings);

        WfmMassiveWorkForceDataReadingOrderV1 LoadForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request);

        void UpdateWorkForceDataReadingOrder_UpdateStatus(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        void UpdateWorkForceDataReadingOrder_UpdateStatus_Cancel(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        int UpdateWorkForceDataReadingOrder_UpdateDownloadedOrders(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);
        

        int ChangeStatusWorkForceDataReadingOrder_UpdateToDownloaded(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        int UpdateWorkForceDataReadingOrder_DownloadedOnHandheld(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        int UpdateWorkForceDataReadingOrder_FinalizeLastDataBlock(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        int ChangeStatusWorkForceDataReadingOrder_UpdateToOutcomeReceived(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request, WfmMassiveWorkForceDataReadingOrderV1 dto);

        int MarkForElaborateOutcomeWorkForceDataReadingOrder(long marker, int maxItems);
        
        int UnmarkForCleanup(long cleanupMarker);

        void ElaborateOutcomeWorkForceDataReadingOrder(long marker);

        void DeleteOutcomeWorkForceDataReadingOrder(long marker);

        public List<InternalTammMobileReadingRawDataV1> GetMarkedOutcomeWorkForceDataReadingOrder(long marker, string idn, MdmServiceKind serviceKind);

        List<WebMassiveWorkForceDataReadingOrderExtendedV1> MassiveWorkForceDataReadingReadyToBeFinalize(int maxItems);

        int MarkPointOfMeasurementeWithoutOutcomeOrToBeCancel(string id, long marker, int maxItems);

        void ElaborateForFailedWorkForceDataReadingOrder(long marker);
       
        void FinalizeMassiveWorkForceDataReading(WebMassiveWorkForceDataReadingOrderV1 item);
        void CancelMassiveWorkForceDataReading(WebMassiveWorkForceDataReadingOrderV1 item);

        List<WfmWorkForceDataReadingOrderV1> SearchWorkForceDataReadingOrder(string massiveid);
        void UpdateStatisticMassiveWorkForceDataReadingInProgress(int maxItems);
    }
}