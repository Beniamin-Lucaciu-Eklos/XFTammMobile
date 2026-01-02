using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPOx.M_ULPOT;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HourlyLoadProfiles
{
    public class HourlyLoadProfileRawDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IHourlyLoadProfileRawDataV1Repository
    {
        public InternalTammMobileHourlyLoadProfileRawDataV1 CreateTammMobile(InternalTammMobileHourlyLoadProfileRawDataV1 item)
        {
            var orm = TammMobileHourlyLoadProfileRawDataV1MappingHelper.MapToM_ULPOT(item, UnitOfWork);
            M_ULPOTDB.Create(orm, UnitOfWork);
            return item;
        }

        public List<InternalTammMobileHourlyLoadProfileRawDataV1> CreateForTammMobileDataSet(List<InternalTammMobileHourlyLoadProfileRawDataV1> items)
        {
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_ULPOT> lpoItems = new();
                items.ForEach(item =>
                {
                    var lpo = TammMobileHourlyLoadProfileRawDataV1MappingHelper.MapToM_ULPOT(item, UnitOfWork);
                    lpoItems.Add(lpo);
                });
                M_ULPOTDB.BulkInsert(lpoItems, UnitOfWork);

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
