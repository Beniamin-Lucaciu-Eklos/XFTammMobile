using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    public interface IAuthV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadForApi(string token, TrnSearchSettingsV1 settings);

        TrnDataOutcome<TrnDto> LoginForApi(LoginInfoV1 loginInfo);

        TrnDataOutcome<TrnDto> ApplicationLoginForApi(LoginInfoV1 loginInfo);

        TrnDataOutcome<TrnDto> LogoutForApi(string token);

        string GetEipAuthToken(EipAuthenticationConfigurationV1 eipAuthParameters);
    }
}