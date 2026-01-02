using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public interface ICommunicationsTraceLoggedV1Service : IMdmService<IMdmUnitOfWork>
    {
        List<InternalCommunicationsTraceLoggedV1> Search(CommunicationsTraceLoggedV1Filters filters);
        void Enqueue(InternalCommunicationsTraceBufferedV1 dto);
        Task CleanUpItemsAsync(int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken cancellationToken);
        Task ProcessBufferedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings);
        TrnDataOutcome<TrnDtoCollection> SearchForExtendedForApi(CommunicationsTraceLoggedV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(CommunicationsTraceLoggedV1Constraints constraints, CommunicationsTraceLoggedV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(CommunicationsTraceLoggedV1Constraints constraints);
        void ValidateSearchFilters(CommunicationsTraceLoggedV1Filters filters);
    }
}