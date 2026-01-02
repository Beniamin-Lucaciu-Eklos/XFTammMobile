using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected
{
    public interface ILoadProfileRejectedV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> SearchForApi(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnReportSettingsV1 settings);
        
        void ValidateSearchConstraints(LoadProfileRejectedV1Constraints constraints);
        
        void ValidateSearchFilters(LoadProfileRejectedV1Filters filters);
    }
}