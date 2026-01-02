using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Rejected;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles.Rejected
{
    public class LoadProfileRejectedV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ILoadProfileRejectedV1Repository
    {
        public List<LoadProfileRejectedV1> SearchForRejected(LoadProfileRejectedV1Constraints constraints, LoadProfileRejectedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new LoadProfileRejectedV1Filters();

                var items = new List<LoadProfileRejectedV1>();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                var from = new DateTime(constraints.Year, constraints.Month, 1);
                var to = new DateTime(constraints.Year, constraints.Month, DateTime.DaysInMonth(constraints.Year, constraints.Month));

                TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange;
                TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange;
                LoadProfileInfoV1MappingHelper.MapPhysicalQuantityRangeKindForAllService(constraints.Service, filters.ContractConditionPhysicalQuantityRange, out gasPhysicalQuantityRange, out noGasPhysicalQuantityRange);

                var uteLPRejectedItems = M_ILPQRDB.SearchforUTELoadProfileRejected(constraints.Service, from, to, constraints.PhysicalQuantity, keySinfo, filters.CompanyDescription, filters.SupplyPointCode, filters.SupplyPointCustomer, filters.IsInstalledDevice, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, filters.DeviceHesProtocolCode, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, filters.Source,
                    WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), filters.DeviceStatus, settings.MaxItems, UnitOfWork);

                if (uteLPRejectedItems == null || uteLPRejectedItems.Count == 0)
                    return items;

                foreach (var uteLP in uteLPRejectedItems)
                {
                    items.Add(LoadProfileRejectedV1MappingHelper.MapLoadProfileRejectedV1(uteLP, UnitOfWork.Context));
                }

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