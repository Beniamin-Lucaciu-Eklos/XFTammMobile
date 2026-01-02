using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLGMSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;


namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin
{
    public class HesPluginV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IHesPluginV1Repository
    {
        public InternalHesPluginV1 Load(string warehouseDeviceId, string supplyPointMeterId)
        {
            try
            {
                InternalHesPluginV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);

                MMUKEY keyMmu = TrnModelKey.FromId<MMUKEY>(supplyPointMeterId, UnitOfWork.Encryptor);

                M_PLG mplg = M_PLGDB.Load(keyMse, keyMmu, UnitOfWork);

                if (mplg == null)
                    return null;

                item = HesPluginV1MappingHelper.MapInternalHesPluginV1(mplg, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 Load(string id)
        {
            try
            {
                M_PLGKEY keyPlg = TrnModelKey.FromId<M_PLGKEY>(id, UnitOfWork.Context.Encryptor);
                
                var item = Load(keyPlg);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalHesPluginV1 Load(M_PLGKEY mplgKey)
        {
            try
            {
                InternalHesPluginV1 item = null;

                M_PLG mplg = M_PLGDB.Load(mplgKey, UnitOfWork);

                if (mplg == null)
                    return null;

                item = HesPluginV1MappingHelper.MapInternalHesPluginV1(mplg, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalHesPluginV1> Search(InternalHesPluginV1Filters filters)
        {
            try
            {
                filters = filters ?? new InternalHesPluginV1Filters();

                TrnModelKeyArrayFilter<SINFOKEY> keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Context.Encryptor);

                TrnModelKeyArrayFilter<MSEKEY> keyMse = null;

                if (filters.DeviceId.IsApplicable())
                    keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Context.Encryptor);

                TrnModelKeyArrayFilter<M_PLGKEY> keyMplg = null;

                if (filters.Id.IsApplicable())
                    keyMplg = new TrnModelKeyArrayFilter<M_PLGKEY>(filters.Id.Value, UnitOfWork.Context.Encryptor);

                List<M_PLG> m_plgs = new List<M_PLG>();

                if (filters.DeviceSerialNumber.IsApplicable() || filters.SupplyPointCode.IsApplicable() || filters.RemoteReadingId.IsApplicable())
                    m_plgs = M_PLGDB.SearchForDevice(keySinfo, keyMse, filters.DeviceSerialNumber, filters.SupplyPointCode, filters.RemoteReadingId, filters.Kind, 0, UnitOfWork);
                else
                    m_plgs = M_PLGDB.Search(keyMplg, filters.Description ?? null, keySinfo, filters.Kind, null, 0, UnitOfWork);

                List<InternalHesPluginV1> items = new List<InternalHesPluginV1>();

                foreach (M_PLG m_plg in m_plgs)
                    items.Add(HesPluginV1MappingHelper.MapInternalHesPluginV1(m_plg, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 SearchPrimaryCompanyPlugin(string companyId)
        {
            try
            {
                var plugins = SearchPrimaryCompanyPlugin(new TrnStringArrayFilter(companyId));
                return plugins.FirstOrDefault();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalHesPluginV1> SearchPrimaryCompanyPlugin(TrnStringArrayFilter companyIdItems)
        {
            try
            {
                TrnModelKeyArrayFilter<SINFOKEY> keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(companyIdItems, UnitOfWork.Context.Encryptor);

                List<M_PLG> m_plgItems = M_PLGDB.Search(null, null, keySinfo, null, new TrnBooleanFilter(true), 0, UnitOfWork);

                List<InternalHesPluginV1> items = new List<InternalHesPluginV1>();

                foreach (M_PLG m_plg in m_plgItems)
                    items.Add(HesPluginV1MappingHelper.MapInternalHesPluginV1(m_plg, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 Create(InternalHesPluginV1 dto)
        {
            try
            {
                var m_plg = HesPluginV1MappingHelper.MapInternalPluginV1(dto, UnitOfWork.Context);

                m_plg = M_PLGDB.Create(m_plg, UnitOfWork);

                var dtoCreated = HesPluginV1MappingHelper.MapInternalHesPluginV1(m_plg, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 Update(InternalHesPluginV1 dto)
        {
            try
            {
                var m_plg = HesPluginV1MappingHelper.MapInternalPluginV1(dto, UnitOfWork.Context);

                m_plg = M_PLGDB.Update(m_plg, UnitOfWork);

                var updatedto = HesPluginV1MappingHelper.MapInternalHesPluginV1(m_plg, UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsLinkedToDevices(string id)
        {
            try
            {
                var key = TrnModelKey.FromId<M_PLGKEY>(id, UnitOfWork.Encryptor);

                var items = M_PLGMSEDB.Search(new TrnModelKeyArrayFilter<M_PLGKEY>(key, UnitOfWork.Encryptor), null, 0, UnitOfWork);

                return !items.IsNullOrEmpty();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                var key = TrnModelKey.FromId<M_PLGKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = 0;

                UnitOfWork.Transactional(inTransaction =>
                {
                    affectedRows = M_PLGDB.Delete(key, UnitOfWork);
                    M_PLGMSEDB.Delete(key, UnitOfWork);
                });

                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginDeviceV1 CreateHesPluginDevice(InternalHesPluginDeviceV1 hesPluginDevice)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(hesPluginDevice.DeviceId, UnitOfWork.Context.Encryptor);
                M_PLGKEY keyMplg = TrnModelKey.FromId<M_PLGKEY>(hesPluginDevice.HesPluginId, UnitOfWork.Context.Encryptor);

                M_PLGMSE mplgMse = HesPluginV1MappingHelper.MapM_PLGMSE(keyMse, keyMplg);

                mplgMse = M_PLGMSEDB.Create(mplgMse, UnitOfWork);

                var createdItem = HesPluginV1MappingHelper.MapInternalHesPluginDeviceV1(mplgMse, UnitOfWork.Context);
                return createdItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteHesPluginForDevice(string deviceId)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Context.Encryptor);

                var mplgMseKey = new M_PLGMSEKEY()
                {
                    IDN = keyMse.IDN,
                    KSE = keyMse.KSE
                };

                var affectedRows = M_PLGMSEDB.Delete(mplgMseKey, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalHesPluginV1 LoadHesPluginForDevice(string deviceId)
        {
            try
            {
                InternalHesPluginV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(deviceId, UnitOfWork.Context.Encryptor);

                M_PLG mplg = M_PLGDB.Load(keyMse, null, UnitOfWork);

                if (mplg == null)
                    return null;

                item = HesPluginV1MappingHelper.MapInternalHesPluginV1(mplg, UnitOfWork.Context);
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
