using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users
{
    public interface IUserV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings);

        TrnDtoCollection SearchForReport(UserV1Filters filters, TrnStringFilter operatorCode, TrnReportSettingsV1 settings);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(UserV1Filters filters, TrnSearchSettingsV1 settings);

        List<UserV1> SearchForReport(UserV1Filters filters, TrnSearchSettingsV1 settings);

        List<UserV1> Search(bool applyLoggedUserRules, UserV1Filters filters, TrnSearchSettingsV1 settings);

        void ValidateSearchFilters(UserV1Filters filters);

        TrnDataOutcome<UserExtendedV1> Create(UserV1 dto);

        TrnDataOutcome<UserV1> Update(UserV1 dto);

        TrnDataOutcome<int> Delete(string id);

        TrnDataOutcome<TrnDto> LoadForAuthInfoApi(string email, TrnSearchSettingsV1 settings);

        TrnDataOutcome<UserV1> ChangeUsername(UserUsernameEditV1 dto);

        TrnDataOutcome<int> ChangePassword(UserPasswordEditV1 dto);

        TrnDataOutcome<int> ResetPassword(string id);
    }
}