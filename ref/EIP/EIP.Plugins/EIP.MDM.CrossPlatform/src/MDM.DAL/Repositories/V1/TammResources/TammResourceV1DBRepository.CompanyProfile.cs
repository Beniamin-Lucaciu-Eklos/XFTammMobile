using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources
{
    public partial class TammResourceV1DbRepository
    {
        private List<TammResourceV1> SearchForCompany(TrnStringFilter idh, MdmEnvironmentKind environment, TammResourceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            List<TammResourceV1> items = new List<TammResourceV1>();

            List<SINFO> sinfos = SINFODB.Search(null, null, null, idh, null, settings.MaxItems, UnitOfWork);
            foreach (SINFO sinfo in sinfos)
                items.Add(TammResourceV1MappingHelper.MapTammResourceV1(sinfo, environment, UnitOfWork.Context));

            return items;
        }
    }
}
