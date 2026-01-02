using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsRejectedV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchExtendedForApi(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnSearchSettingsV1 settings);
        TrnDtoCollection SearchForReport(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnReportSettingsV1 settings);
        void ValidateSearchConstraints(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints);
        void ValidateSearchFilters(DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters);
    }
}