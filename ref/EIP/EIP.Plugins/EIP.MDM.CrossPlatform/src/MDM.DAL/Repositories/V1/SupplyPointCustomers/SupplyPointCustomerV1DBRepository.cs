using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointCustomers;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointCustomers
{
    public class SupplyPointCustomerV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointCustomerV1Repository
    {
        public SupplyPointCustomerV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointCustomerV1 item = null;

                UTUKEY keyUtu = TrnModelKey.FromId<UTUKEY>(id, UnitOfWork.Encryptor);

                UTUEx utuEx = UTUDB.Load(keyUtu, service, UnitOfWork);

                if (utuEx != null)
                    item = SupplyPointCustomerV1MappingHelper.MapSupplyPointCustomerV1(utuEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointCustomerV1> Search(SupplyPointCustomerV1Constraints constraints, SupplyPointCustomerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointCustomerV1> items = new List<SupplyPointCustomerV1>();

                var keyUtu = new TrnModelKeyArrayFilter<UTUKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<UTUEx> utuExList = UTUDB.Search(constraints.Service, keyUtu, keySinfo, filters.CompanyDescription, filters.ExistenceDate, keyUfi, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                foreach (UTUEx utuEx in utuExList)
                    items.Add(SupplyPointCustomerV1MappingHelper.MapSupplyPointCustomerV1(utuEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointCustomerV1 Create(MdmServiceKind service, SupplyPointCustomerV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                // (!!!) dto.Customer.Id - Code == "UFIKEY"
                UFI ufi = UFIDB.Load(TrnModelKey.FromId<UFIKEY>(dto.Customer.Id, UnitOfWork.Context.Encryptor), UnitOfWork);

                UTU utu = new UTU(ufi);

                SupplyPointCustomerV1MappingHelper.MapWithBaseSupplyPointCustomerV1(utu, dto, ups, upd, UnitOfWork.Context);
                utu.IDN = keyUte.IDN;

                UTU utuCreated = UTUDB.Create(utu, UnitOfWork);

                if (utuCreated == null)
                    return null;

                SupplyPointCustomerV1 dtoCreated = Load(service, utuCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointCustomerV1 Update(MdmServiceKind service, SupplyPointCustomerV1 dto)
        {
            try
            {
                UTUKEY keyUtu = TrnModelKey.FromId<UTUKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtu.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                UTU utu = UTUDB.Load(keyUtu, service, UnitOfWork);

                SupplyPointCustomerV1MappingHelper.MapWithBaseSupplyPointCustomerV1(utu, dto, ups, upd, UnitOfWork.Context);

                UTU utuUpdated = UTUDB.Update(utu, UnitOfWork);

                if (utuUpdated == null)
                    return null;

                SupplyPointCustomerV1 dtoUpdated = Load(service, utuUpdated.GetId(UnitOfWork.Encryptor));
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
                UTUKEY keyUtu = TrnModelKey.FromId<UTUKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtu.IDN);

                int affectedRows = UTUDB.Delete(keyUtu, UnitOfWork);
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
