using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;
using static Mono.Security.X509.X520;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices
{
    public partial class WarehouseDeviceV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWarehouseDeviceV1Repository
    {
        public WarehouseDeviceV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                WarehouseDeviceV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadWarehouseDevice(keyMse, UnitOfWork);

                if (mseEx != null)
                    item = WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseDeviceV1> Search(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WarehouseDeviceV1> items = new List<WarehouseDeviceV1>();

                filters = filters ?? new WarehouseDeviceV1Filters();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);



                List<MSEEx> mseExItems = MSEDB.SearchforWarehouseDevice(constraints.Service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Description, filters.RemoteReadingId,
                    filters.DeviceHesProtocol, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), settings.MaxItems, UnitOfWork);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public List<WarehouseDeviceExtendedV1> SearchExtended(WarehouseDeviceV1Constraints constraints, WarehouseDeviceV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WarehouseDeviceExtendedV1> items = new List<WarehouseDeviceExtendedV1>();

                filters = filters ?? new WarehouseDeviceV1Filters();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<MSEEx> mseExItems = MSEDB.SearchforWarehouseDevice(constraints.Service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, 
                    filters.Description, filters.RemoteReadingId,  filters.DeviceHesProtocol, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), settings.MaxItems, UnitOfWork);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(WarehouseDeviceV1MappingHelper.MapWarehouseDeviceExtendedV1(mseEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseDeviceV1> SearchByExternalIdentifier(MdmServiceKind service, string companyId, TrnStringFilter serialNumber, TrnStringFilter remoteReadingId, TrnSearchSettingsV1 searchSettings)
        {
            try
            {
                List<WarehouseDeviceV1> items = new List<WarehouseDeviceV1>();

                if (companyId.IsNullOrEmpty())
                {
                    string message = "Must specify Company id!";
                    throw new TrnMissingParameterException(UnitOfWork.Resources, message, message, MdmProperty.CompanyId);
                }

                if (!serialNumber.IsApplicable() && !remoteReadingId.IsApplicable())
                {
                    string message = "Must specify Device serial number or Remote reading id!";
                    throw new TrnMissingParameterException(UnitOfWork.Resources, message, message, MdmProperty.SerialNumber, MdmProperty.RemoteReadingId);
                }

                TrnStringArrayFilter serialNumberFilter = null;
                TrnStringArrayFilter remoteReadingIdFilter = null;

                if (serialNumber.IsApplicable())
                {
                    serialNumberFilter = new TrnStringArrayFilter(serialNumber.Value)
                    {
                        Mode = serialNumber.Mode
                    };
                }

                if (remoteReadingId.IsApplicable())
                {
                    remoteReadingIdFilter = new TrnStringArrayFilter(remoteReadingId.Value)
                    {
                        Mode = remoteReadingId.Mode
                    };
                }

                var idn = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor).IDN;

                var mseItems = MSEDB.SearchByExternalIdentifier(new TrnStringFilter(idn), service, serialNumberFilter, remoteReadingIdFilter, searchSettings.MaxItems, UnitOfWork);

                if (!mseItems.IsNullOrEmpty())
                {
                    foreach (var mseItem in mseItems)
                    {
                        items.Add(WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseItem, UnitOfWork.Context));
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
        public WarehouseDeviceV1 LoadByExternalIdentifier(TrnStringFilter serialNumber, TrnStringFilter remoteReadingId)
        {
            try
            {
                WarehouseDeviceV1 item = null;

                if (!serialNumber.IsApplicable() && !remoteReadingId.IsApplicable())
                {
                    string message = "Must specify Device serial number or Remote reading id!";
                    throw new TrnMissingParameterException(UnitOfWork.Resources, message, message, MdmProperty.SerialNumber, MdmProperty.RemoteReadingId);
                }

                TrnStringArrayFilter serialNumberFilter = null;
                TrnStringArrayFilter remoteReadingIdFilter = null;

                if (serialNumber.IsApplicable())
                {
                    serialNumberFilter = new TrnStringArrayFilter(serialNumber.Value)
                    {
                        Mode = serialNumber.Mode
                    };
                }

                if (remoteReadingId.IsApplicable())
                {
                    remoteReadingIdFilter = new TrnStringArrayFilter(remoteReadingId.Value)
                    {
                        Mode = remoteReadingId.Mode
                    };
                }

                var mseItems = MSEDB.Search(null, serialNumberFilter, remoteReadingIdFilter, 1, UnitOfWork);

                if (!mseItems.IsNullOrEmpty())
                {
                    item = WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseItems.First(), UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(MdmServiceKind service, string id)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMse.IDN);

                int affectedRows = MSEDB.Delete(keyMse, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
