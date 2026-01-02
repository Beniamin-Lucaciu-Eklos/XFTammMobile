using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseConnectedEquipments;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseConnectedEquipments
{
    public class WarehouseConnectedEquipmentV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWarehouseConnectedEquipmentV1Repository
    {
        public WarehouseConnectedEquipmentV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                WarehouseConnectedEquipmentV1 item = null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadforWarehouseConnectedEquipment(service, keyMse, UnitOfWork);

                if (mseEx != null)
                    item = WarehouseConnectedEquipmentV1MappingHelper.MapWarehouseConnectedEquipmentV1(mseEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<WarehouseConnectedEquipmentV1> Search(WarehouseConnectedEquipmentV1Constraints constraints, WarehouseConnectedEquipmentV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<WarehouseConnectedEquipmentV1> items = new List<WarehouseConnectedEquipmentV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<MSEEx> mseExItems = MSEDB.SearchforWarehouseConnectedEquipment(constraints.Service, keyMse, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Description, filters.Kind, filters.PhoneNumber, settings.MaxItems, UnitOfWork);

                foreach (MSEEx mseEx in mseExItems)
                    items.Add(WarehouseConnectedEquipmentV1MappingHelper.MapWarehouseConnectedEquipmentV1(mseEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WarehouseConnectedEquipmentV1 CreateSim(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                MSE mse = WarehouseConnectedEquipmentV1MappingHelper.MapSimWarehouseConnectedEquipmentV1(dto, ups, upd, UnitOfWork.Context);
                mse.IDN = keySinfo.IDN;

                MSEDB.Create(mse, UnitOfWork);

                WarehouseConnectedEquipmentV1 dtoCreated = Load(service, mse.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WarehouseConnectedEquipmentV1 UpdateSim(MdmServiceKind service, WarehouseConnectedEquipmentV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                WarehouseConnectedEquipmentV1 dtoSaved = Load(service, dto.Id);

                if (dtoSaved == null)
                    return null;

                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(dto.Id, UnitOfWork.Encryptor);

                MSEEx mseEx = MSEDB.LoadforRegisteredConnectedEquipment(service, keyMse, UnitOfWork);

                MSE mse = MSEDB.Load(keyMse, UnitOfWork);

                WarehouseConnectedEquipmentV1MappingHelper.MapSimWithWarehouseConnectedEquipmentV1(mse, dto, ups, upd, UnitOfWork.Context);

                MSE mseUpdated = MSEDB.Update(mse, UnitOfWork);

                if (mseUpdated == null)
                    return null;

                if (!mseEx.IDN.IsNullOrEmpty() && !mseEx.KMU.IsNullOrEmpty() && !mseEx.KUT.IsNullOrEmpty() && !mseEx.KSE.IsNullOrEmpty())
                {
                    MMC mmc = MMCDB.Load(new MMCKEY() { IDN = mseEx.IDN, KMC = mseEx.KMC }, UnitOfWork);

                    WarehouseConnectedEquipmentV1MappingHelper.MapSimWithWarehouseConnectedEquipmentV1(mmc, dto, ups, upd, UnitOfWork.Context);

                    MMC mmcUpdated = MMCDB.Update(mmc, UnitOfWork);

                    if (mmcUpdated == null)
                        return null;
                }

                WarehouseConnectedEquipmentV1 dtoUpdated = Load(service, mseUpdated.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool AllowedToDelete(string id)
        {
            try
            {
                MSEKEY keyMse = TrnModelKey.FromId<MSEKEY>(id, UnitOfWork.Context.Encryptor);

                List<MMC> mmcItems = MMCDB.Search(new TrnModelKeyArrayFilter<MSEKEY>(keyMse, UnitOfWork.Context.Encryptor), null, 0, UnitOfWork);

                if (mmcItems != null && mmcItems.Count > 0)
                    throw new OperationCanceledException("Denied to delete Meter");

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return false;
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

        public int DeleteForDataSet(MdmServiceKind service, List<string> idItems)
        {
            try
            {
                int affectedRows = 0;

                idItems.ForEach(id => affectedRows += Delete(service, id));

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
