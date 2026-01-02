using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    public interface IMassiveWorkForceDataReadingOrderV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForWebApi(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings);

        List<WebMassiveWorkForceDataReadingOrderV1> Search(MassiveWorkForceDataReadingOrderV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings);

        WebMassiveWorkForceDataReadingOrderExtendedV1 Load(string id, TrnSearchSettingsV1 settings);

        WebMassiveWorkForceDataReadingOrderRequestV1 Enqueue(WebMassiveWorkForceDataReadingOrderRequestV1 request, string TAMMPluginCode, UploadedUserFileInfoV1 uploadFileInfo, string requestOperatorId);

        InternalSwMassiveOperationInfoV1 ChangeMassiveOperationState(InternalSwMassiveOperationInfoV1 massiveOperation);

        InternalSwMassiveOperationInfoImportItemV1 ImportMassiveOperationItem(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData);

        TrnDataOutcome<WebMassiveWorkForceDataReadingOrderV1> UpdateForWebApi(WebMassiveWorkForceDataReadingOrderActionRequestV1 request);

        WebMassiveWorkForceDataReadingOrderV1 Update(WebMassiveWorkForceDataReadingOrderActionRequestV1 request);

        void ValidateSearchConstraints(TrnConstraints constraints);

        TrnDtoCollection SearchForReport(TrnConstraints constraints, MassiveWorkForceDataReadingOrderV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForTemporaryRequestsForWebApi(string fileId, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchOutcomesForApi(string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchRequestsForApi(string id, TrnSearchSettingsV1 settings);
        IEnumerable<WorkForceDataReadingOrderRequestV1> SearchRequests(string id, TrnSearchSettingsV1 settings);
        IEnumerable<WorkForceDataReadingOrderOutcomeV1> SearchOutcomes(string id, TrnSearchSettingsV1 settings);


        List<WorkForceDataReadingOrderRequestV1> SearchForTemporaryRequests(string fileId, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(MassiveWorkForceDataReadingOrderV1Filters filters);

        TrnDataOutcome<TrnDtoCollection> SearchMassiveWorkForceDataReadingOrderAssignedForApi(string operatorId, TrnSearchSettingsV1 settings);

        List<WfmMassiveWorkForceDataReadingOrderV1> SearchMassiveWorkForceDataReadingOrderAssigned(string operatorId, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> DownloadWorkForceDataReadingOrderForApi(string operatorId, string id, TrnSearchSettingsV1 settings);

        List<WfmWorkForceDataReadingOrderV1> DownloadWorkForceDataReadingOrder(string operatorId, string id, TrnSearchSettingsV1 settings);

        TrnDataOutcome<WfmMassiveWorkForceDataReadingOrderV1> UpdateWorkForceDataReadingOrderForApi(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request);

        Task ElaborateOutcomeWorkForceDataReadingOrderAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        Task FinalizeMassiveWorkForceDataReadingAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        WfmMassiveWorkForceDataReadingOrderV1 UpdateWorkForceDataReadingOrder(WfmMassiveWorkForceDataReadingOrderActionRequestV1 request);
    }
}