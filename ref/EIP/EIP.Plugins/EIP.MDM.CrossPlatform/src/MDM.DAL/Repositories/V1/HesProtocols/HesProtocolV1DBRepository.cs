using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesProtocols;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols
{
    public class HesProtocolV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IHesProtocolV1Repository
    {
        public InternalHesProtocolV1 LoadByHesProtocolCode(string deviceHesProtocolCode)
        {
            try
            {
                InternalHesProtocolV1 item = null;

                List<XLUT> xlutList = XLUTDB.SearchForHesProtocolCode(null, new TrnStringArrayFilter(deviceHesProtocolCode), false, 0, UnitOfWork);

                if (xlutList.Count == 0)
                    return null;

                item = HesProtocolV1MappingHelper.MapHesProtocolV1(xlutList[0], UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}