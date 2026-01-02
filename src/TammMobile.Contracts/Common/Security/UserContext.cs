using TammMobile.Contracts.Security;
using TammMobile.Common.Extensions;
using System.Diagnostics;
using TammMobile.Contracts.MDMServiceAMMReference;

namespace TammMobile.Common.Security
{
    public sealed class UserContext : IUserContext
    {
        private ILoginInfoExtended LoginInfoExtended { get; set; }

        public string IDN
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.Operator.With(o => o.IDN)); }
        }

        public string KOP
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.Operator.With(o => o.KOP)); }
        }

        public string USN
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.Operator.With(o => o.USN)); }
        }

        public string Token
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.Token); }
        }

        public string CleanValue { get { return LoginInfoExtended.With(x => x.CleanValue); } }

        public bool IsOnlineLogin
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.IsOnlineLogin, false); }
        }

        public bool IsEmpty
        {
            [DebuggerStepThrough]
            get
            { return LoginInfoExtended.With(x => x.Token.IsNullOrEmpty() || x.Operator == null, true); }
        }

        public bool IsUserLogged { get { return LoginInfoExtended != null; } }

        public string Culture
        {
            get
            {
                switch (LoginInfoExtended.With(x => x.Operator.With(ope => ope.LNG)))
                {
                    case OPE_BASE_AMM.NeutralCulture.IT:
                        return "it-IT";
                    case OPE_BASE_AMM.NeutralCulture.EN:
                        return "en-US";
                    case OPE_BASE_AMM.NeutralCulture.ES:
                        return "es-ES";
                    default:
                        return null;
                }
            }
        }

        public OPE_BASE_AMM.NeutralCulture NeutralFromCulture(string culture)
        {
            switch (culture)
            {
                case "en-US":
                    return OPE_BASE_AMM.NeutralCulture.EN;
                case "es-ES":
                    return OPE_BASE_AMM.NeutralCulture.ES;
                default:
                    return OPE_BASE_AMM.NeutralCulture.IT;
            }
        }

        public void Clear()
        {
            LoginInfoExtended = null;
        }

        public void Attach(ILoginInfoExtended loginInfoExtended)
        {
            LoginInfoExtended = loginInfoExtended;
        }
    }
}
