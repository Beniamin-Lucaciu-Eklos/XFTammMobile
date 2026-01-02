using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Users;

namespace Terranova.CrossPlatform.Mobile.Core.Users
{
    public interface ITrnMobileUser : ITrnUser, ITrnAcquireService<ITrnMobileUser>
    {
        string Description { get; set; }
        string CompanyId { get; set; }
        string Company { get; set; }
        string ProfileId { get; set; }

        bool IsLoggedOffline { get; set; }

        List<string> SwFeatureCodes { get; }
    }

    public class TrnMobileUser : TrnUser, ITrnMobileUser
    {
        public TrnMobileUser()
        {
            SwFeatureCodes = new List<string>();
        }

        public ITrnMobileUser Acquire(ITrnMobileUser other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                Description = other.Description;
                CompanyId = other.CompanyId;
                Company = other.Company;
                IsLoggedOffline = other.IsLoggedOffline;
                ProfileId = other.ProfileId;
                SwFeatureCodes.Clear();
                SwFeatureCodes.AddRange(other.SwFeatureCodes ?? new List<string>());
            }

            return this;
        }

        public new ITrnMobileUser Clear()
        {
            return Acquire(new TrnMobileUser());
        }

        public string Description { get; set; }

        public string CompanyId { get; set; }

        public string Company { get; set; }

        public string ProfileId { get; set; }

        public bool IsLoggedOffline { get; set; }

        public List<string> SwFeatureCodes { get; }
    }
}