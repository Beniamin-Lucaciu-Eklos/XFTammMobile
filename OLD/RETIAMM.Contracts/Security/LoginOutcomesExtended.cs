using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Security
{
    public enum LoginOutcomesExtended
    {
        Success,
        SuccessAndMustChangePassword,
        WrongCredentials,
        WrongLoginInfo,
        AccessDenied,
        PasswordExpired,
        OtherErrors,
        TryAndBuyExpired,
    }
}
