
using System;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Web;
using Terranova.CrossPlatform.Core.Web;
using Terranova.CrossPlatform.Mobile.Core.Users;

namespace TammMobile.Core.Data
{
    public interface ITMWebApiRepository : ITrnWebApiClientRepository<ITrnMobileUser, ITMUnitOfWork>
    {
    }

    public abstract class TMWebApiRepository : TrnWebApiRepository<ITrnMobileUser, ITMUnitOfWork>, ITMWebApiRepository
    {
        protected TMWebApiRepository()
        {
        }
    }
}