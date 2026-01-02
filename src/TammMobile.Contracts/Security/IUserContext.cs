
using TammMobile.Contracts.MDMServiceAMMReference;

namespace TammMobile.Contracts.Security
{
    public interface IUserContext
    {
        string CleanValue { get; }
        string Culture { get; }
        string IDN { get; }
        bool IsEmpty { get; }
        bool IsOnlineLogin { get; }
        bool IsUserLogged { get; }
        string KOP { get; }
        string Token { get; }
        string USN { get; }

        void Attach(ILoginInfoExtended loginInfoExtended);
        void Clear();
        OPE_BASE_AMM.NeutralCulture NeutralFromCulture(string culture);
    }
}