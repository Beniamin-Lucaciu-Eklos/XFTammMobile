using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications;
using Terranova.WebApi.Users;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Users
{
    public interface IMdmUser : ITrnWebApiUser, ITrnAcquireService<IMdmUser>
    {
        IMdmClientEnvironmentParams ClientEnvironmentParams { get; }
        string CompanyProfileId { get; set; }
        MdmCompanyProfileKind CompanyProfileKind { get; set; }
        TrnEnumArrayFilter<TrnLanguage> LanguageFilter { get; }
    }

    public class MdmUser : TrnWebApiUser, IMdmUser
    {
        public MdmUser()
            : this(new MdmClientEnvironmentParams())
        {
        }

        public MdmUser(IMdmClientEnvironmentParams clientEnvironmentParams)
        {
            ClientEnvironmentParams = clientEnvironmentParams;
        }

        public TrnEnumArrayFilter<TrnLanguage> LanguageFilter => new TrnEnumArrayFilter<TrnLanguage>(LanguageTag.ToTrnLanguageOrDefault());

        public string CompanyProfileId { get; set; }

        public MdmCompanyProfileKind CompanyProfileKind { get; set; }

        public virtual IMdmUser Acquire(IMdmUser other)
        {
            if (other != null && other != this)
            {
                base.Acquire(other);

                CompanyProfileId = other.CompanyProfileId;
                CompanyProfileKind = other.CompanyProfileKind;
                ClientEnvironmentParams.Acquire(other.ClientEnvironmentParams);
            }

            return this;
        }

        public IMdmClientEnvironmentParams ClientEnvironmentParams { get; private set; }
    }
}
