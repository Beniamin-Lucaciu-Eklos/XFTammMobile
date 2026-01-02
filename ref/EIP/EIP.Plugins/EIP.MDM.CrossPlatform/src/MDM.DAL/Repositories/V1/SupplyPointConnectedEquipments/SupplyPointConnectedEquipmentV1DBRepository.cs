using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments
{
    public class SupplyPointConnectedEquipmentV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointConnectedEquipmentV1Repository
    {
        public SupplyPointConnectedEquipmentV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                MMCKEY mmcKey = TrnModelKey.FromId<MMCKEY>(id, UnitOfWork.Encryptor);

                SupplyPointConnectedEquipmentV1 item = null;

                MMCEx MMCEx = MMCDB.Load(service, mmcKey, UnitOfWork);

                if (MMCEx != null)
                    item = SupplyPointConnectedEquipmentV1MappingHelper.MapSupplyPointConnectedEquipmentV1(MMCEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointConnectedEquipmentV1> Search(SupplyPointConnectedEquipmentV1Constraints constraints, SupplyPointConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointConnectedEquipmentV1> items = new List<SupplyPointConnectedEquipmentV1>();

                var keyMcc = new TrnModelKeyArrayFilter<MMCKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.ConnectedEquipmentId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<MMCEx> mmcExList = MMCDB.Search(constraints.Service, keyMcc, keySinfo, filters.CompanyDescription, keyMse, filters.ConnectedEquipmentSerialNumber, filters.InstallationDate, filters.RemovalDate, filters.SupplyPointCode, keyUte, filters.ConnectedEquipmentKind, settings.MaxItems, UnitOfWork);

                foreach (MMCEx mmcEx in mmcExList)
                    items.Add(SupplyPointConnectedEquipmentV1MappingHelper.MapSupplyPointConnectedEquipmentV1(mmcEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointConnectedEquipmentV1 Create(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                // (!!!) ConnectedEquipment.Id - Code == "MSEKEY"
                MSE mse = MSEDB.Load(TrnModelKey.FromId<MSEKEY>(dto.ConnectedEquipment.Id, UnitOfWork.Context.Encryptor), UnitOfWork);

                MMC mmc = new MMC(mse);

                SupplyPointConnectedEquipmentV1MappingHelper.MapWithBaseSupplyPointConnectedEquipmentV1(mmc, dto, ups, upd, UnitOfWork.Context);
                mmc.IDN = keyUte.IDN;

                MMC mmcCreated = MMCDB.Create(mmc, UnitOfWork);

                if (mmcCreated == null)
                    return null;

                SupplyPointConnectedEquipmentV1 dtoCreated = Load(service, mmcCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointConnectedEquipmentV1 Update(MdmServiceKind service, SupplyPointConnectedEquipmentV1 dto)
        {
            try
            {
                MMCKEY keyMmc = TrnModelKey.FromId<MMCKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMmc.IDN);

                MMC mmc = MMCDB.Load(keyMmc, UnitOfWork);

                if (mmc == null)
                    return null;

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                SupplyPointConnectedEquipmentV1MappingHelper.MapWithBaseSupplyPointConnectedEquipmentV1(mmc, dto, ups, upd, UnitOfWork.Context);

                MMC mmcUpdated = MMCDB.Update(mmc, UnitOfWork);

                if (mmcUpdated == null)
                    return null;

                SupplyPointConnectedEquipmentV1 dtoUpdated = Load(service, mmcUpdated.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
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
                MMCKEY keyMmc = TrnModelKey.FromId<MMCKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMmc.IDN);

                int affectedRows = MMCDB.Delete(keyMmc, UnitOfWork);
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

