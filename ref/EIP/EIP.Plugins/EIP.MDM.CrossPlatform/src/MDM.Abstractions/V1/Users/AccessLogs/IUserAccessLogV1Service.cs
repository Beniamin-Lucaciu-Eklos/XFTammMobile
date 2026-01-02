using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs
{
    public interface IUserAccessLogV1Service : IMdmService<IMdmUnitOfWork>
    {
        void ValidateSearchFilters(UserAccessLogV1Filters filters);

        TrnDtoCollection SearchForReport(UserAccessLogV1Filters filters, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(UserAccessLogV1Filters filters, TrnSearchSettingsV1 settings);

        //List<UserAccessLogV1> Search(UserAccessLogV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
