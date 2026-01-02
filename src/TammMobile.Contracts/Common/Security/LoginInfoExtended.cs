using TammMobile.Contracts.Security;
using System.Globalization;
using TammMobile.Contracts.MDMServiceAMMReference;

namespace TammMobile.Common.Security
{
    public class LoginInfoExtendedEx : ILoginInfoExtended
    {
        public LoginInfoExtendedEx(string idn, string username, string cleanValue, LoginMode mode, string tokenDate, string ipAddress)
        {
            this.CleanValue = cleanValue;

            this.LoginInfo = new LoginInfo()
            {
                Idn = idn,
                Username = username,
                Mode = mode,
                IPAddress = ipAddress,
            };

            UpdateTokenInfo(tokenDate);

            Outcome = LoginOutcomesExtended.OtherErrors;
        }

        public LoginInfo LoginInfo { get; protected set; }
        public string Token { get; protected set; }
        public OPE_AMM Operator { get; protected set; }
        public string CleanValue { get; protected set; }
        public LoginMode Mode { get; protected set; }
        public LoginOutcomesExtended Outcome { get; protected set; }
        public bool IsOnlineLogin { get; protected set; }

        public static LoginOutcomesExtended ConvertToLoginOutcomesExtended(LoginOutcomes outcome)
        {
            switch (outcome)
            {
                case LoginOutcomes.AccessDenied:
                    return LoginOutcomesExtended.AccessDenied;
                case LoginOutcomes.PasswordExpired:
                    return LoginOutcomesExtended.PasswordExpired;
                case LoginOutcomes.Success:
                    return LoginOutcomesExtended.Success;
                case LoginOutcomes.SuccessAndMustChangePassword:
                    return LoginOutcomesExtended.SuccessAndMustChangePassword;
                case LoginOutcomes.WrongCredentials:
                    return LoginOutcomesExtended.WrongCredentials;
                case LoginOutcomes.WrongLoginInfo:
                    return LoginOutcomesExtended.WrongLoginInfo;

                default:
                    return LoginOutcomesExtended.OtherErrors;
            }
        }

        public void SetAuthenticationResult(string token, OPE_AMM ope, LoginOutcomes outcome, bool isOnlineLogin)
        {
            SetAuthenticationResult(token, ope, ConvertToLoginOutcomesExtended(outcome), isOnlineLogin);
        }

        public void SetAuthenticationResult(string token, OPE_AMM ope, LoginOutcomesExtended outcome, bool isOnlineLogin)
        {
            this.Token = token;
            this.Operator = ope;
            this.Outcome = outcome;
            this.IsOnlineLogin = isOnlineLogin;
        }

        private void UpdateTokenInfo(string tokenDate)
        {
            this.LoginInfo.TokenDate = tokenDate;
            this.LoginInfo.EncryptedValue = SecurityHelper.EncryptString(this.CleanValue + this.LoginInfo.TokenDate);
        }

        public override string ToString()
        {
            string info = string.Format(CultureInfo.InvariantCulture, "Idn:{1}, Username:{2}, EncryptedValue:{3}, Mode:{4}, TokenDate:{5}, IPAddress:{6}", LoginInfo.Idn, LoginInfo.Username, LoginInfo.EncryptedValue, LoginInfo.Mode, LoginInfo.TokenDate, LoginInfo.IPAddress);
            return info;
        }
    }
}
