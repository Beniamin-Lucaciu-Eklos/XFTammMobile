using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Contracts.MDMServiceAMMReference;

namespace TammMobile.Contracts.Security
{
    public interface ILoginInfoExtended
    {
        string CleanValue { get; }
        bool IsOnlineLogin { get; }
        LoginInfo LoginInfo { get; }
        LoginMode Mode { get; }
        OPE_AMM Operator { get; }
        LoginOutcomesExtended Outcome { get; }
        string Token { get; }

        void SetAuthenticationResult(string token, OPE_AMM ope, LoginOutcomesExtended outcome, bool isOnlineLogin);
        void SetAuthenticationResult(string token, OPE_AMM ope, LoginOutcomes outcome, bool isOnlineLogin);
        string ToString();
    }
}
