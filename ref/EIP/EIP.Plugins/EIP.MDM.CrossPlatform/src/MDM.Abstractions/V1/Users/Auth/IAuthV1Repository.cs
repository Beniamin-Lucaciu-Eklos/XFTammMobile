using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth
{
    public interface IAuthV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        LoginResultV1 Login(LoginInfoV1 loginInfo);
        string GetTokenFromApplicationLogin(EipAuthenticationConfigurationV1 eipAuthParameters);
        LogoutResultV1 Logout(string token);
        TokenInfoResultV1 LoadTokenInfo(string token);
        bool IsFormAuthenticationActive(string token);
        bool IsFormAuthenticationActiveForUser(string token, string usercode, ref string username);
        UserChangeUserNameOutcomeV1 ChangeUserName(string token, string usercode, string username);
        UserChangePasswordOutcomeV1 ChangePassword(string token, string usercode, string currentPassword, string newPassword);
        string FindUserCode(string token, string email);
        RegisterUserOutcomeV1 RegisterUser(string token, string email, string username, string urlReturn);
        RestoreUserPasswordOutcomeV1 RestoreUserPassword(string token, string userCode, string urlReturn);
        AuthInfoV1 LoadAuthInfoByEmail(string token, string email);
        AuthInfoV1 LoadAuthInfo(string token, string userCode);
    }
}
