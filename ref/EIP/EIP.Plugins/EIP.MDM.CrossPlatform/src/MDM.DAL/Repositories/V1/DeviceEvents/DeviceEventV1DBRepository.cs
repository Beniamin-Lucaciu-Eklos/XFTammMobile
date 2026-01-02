using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceEvents
{
    public class DeviceEventV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceEventV1Repository
    {
        public List<DeviceEventV1> Search(DeviceEventV1Constraints constraints, DeviceEventV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<DeviceEventV1> items = new();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_IEVEEx> eveExList = M_IEVEDB.Search(new TrnEnumFilter<MdmServiceKind>(constraints.Service), keySinfo, filters.DeviceSerialNumber, filters.SupplyPointCode, filters.Timestamp, filters.Value, filters.HesProtocolCode, filters.Timing, filters.RawCode, filters.RawDescription, settings.MaxItems, UnitOfWork);

                foreach (M_IEVEEx eveEx in eveExList)
                    items.Add(DeviceEventV1MappingHelper.MapDeviceEventV1(eveEx, UnitOfWork.Context));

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