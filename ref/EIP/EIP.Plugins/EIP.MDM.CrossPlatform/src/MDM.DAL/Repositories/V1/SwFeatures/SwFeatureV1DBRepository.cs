using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures
{
    public class SwFeatureV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwFeatureV1Repository
    {
        public List<SwFeatureV1> Search(SwFeatureV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwFeatureV1> items = new List<SwFeatureV1>();

                List<XPERMISSIONS> xperList = XPERMISSIONSDB.Search(filters.Application, filters.Kind, filters.Description, settings.MaxItems, UnitOfWork);

                foreach (XPERMISSIONS xper in xperList)
                    items.Add(SwFeatureV1MappingHelper.MapSwFeatureV1(xper, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}