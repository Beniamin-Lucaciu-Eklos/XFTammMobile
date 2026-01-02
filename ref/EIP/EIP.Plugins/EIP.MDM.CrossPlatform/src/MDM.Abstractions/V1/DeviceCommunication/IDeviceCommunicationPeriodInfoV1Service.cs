using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunicationPeriod
{
    public interface IDeviceCommunicationPeriodInfoV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings);
        void ValidateSearchFilters(WebDeviceCommunicationPeriodInfoV1Filters filters);
        List<WebDeviceCommunicationPeriodInfoV1> Search(MdmServiceKind service, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DeviceCommunicationPeriodInfoV1Constraints constraints, WebDeviceCommunicationPeriodInfoV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(DeviceCommunicationPeriodInfoV1Constraints constraints);
        TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings);
        WebDailyDeviceCommunicationInfoV1 Load(MdmServiceKind service, string day, string deviceId, TrnSearchSettingsV1 settings);
        Task ElaborateTriggerDailyDeviceCommunicationAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);
        List<TammDeviceCommunicationDashboardV1> SearchForDashboard(MdmServiceKind service, string companyId, TammDeviceCommunicationDashboardV1Filters filters, TrnSearchSettingsV1 settings);
    }
}