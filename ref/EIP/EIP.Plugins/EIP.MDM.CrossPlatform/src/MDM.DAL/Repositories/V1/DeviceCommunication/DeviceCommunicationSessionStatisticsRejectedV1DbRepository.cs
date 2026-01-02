using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsRejectedV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsRejectedV1Repository
    {
        public List<DeviceCommunicationSessionStatisticsRejectedExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsRejectedV1Constraints constraints, DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceCommunicationSessionStatisticsRejectedExtendedV1Filters();

                var items = new List<DeviceCommunicationSessionStatisticsRejectedExtendedV1>();

                var keyMicomdr = new TrnModelKeyArrayFilter<M_ICOMDRKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<UFIKEY> keyUfi = null;
                TrnModelKeyArrayFilter<UTUKEY> keyUtu = null;
                if (filters.CustomerId.IsApplicable())
                {
                    string code = TrnModelKey.ExtractCode(filters.CustomerId.Value, UnitOfWork.Encryptor);
                    if (code == UFIKEY.Code)
                        keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                    else if (code == UTUKEY.Code)
                        keyUtu = new TrnModelKeyArrayFilter<UTUKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                }

                List<M_ICOMDREx> micomdrExList = M_ICOMDRDB.SearchforExtended(keyMicomdr, filters.Source, filters.Date, filters.Result, filters.FailReason, filters.Mode, filters.LastHesStrategyStep, keySinfo, filters.CompanyDescription, keyMse, filters.DeviceService, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, keyUte, filters.SupplyPointCode, keyUfi, keyUtu, filters.CustomerCode, filters.CustomerDescription, settings.MaxItems, UnitOfWork);

                foreach (var micomdrEx in micomdrExList)
                {
                    items.Add(DeviceCommunicationSessionStatisticsRejectedV1MappingHelper.MapDeviceCommunicationSessionStatisticsRejectedExtendedV1(micomdrEx, UnitOfWork.Context));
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