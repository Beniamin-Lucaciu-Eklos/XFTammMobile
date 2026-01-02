using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidBalance
{
    public class PrepaidBalanceV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IPrepaidBalanceV1Repository
    {
        public List<PrepaidBalanceV1> Search(PrepaidBalanceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<PrepaidBalanceV1> items = new List<PrepaidBalanceV1>();

                List<M_IREAPrepaymentBalance> balances = M_IREADB.SearchForPrepaymentBalance(filters?.SerialNumber, filters?.SupplyPointCode, settings.MaxItems, UnitOfWork);
                foreach (M_IREAPrepaymentBalance balance in balances)
                    items.Add(PrepaidBalanceV1MappingHelper.MapPrepaidBalanceV1(balance, UnitOfWork.Context));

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