using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointContracts;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CLIE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointContracts
{
    public class SupplyPointContractV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointContractV1Repository
    {
        public SupplyPointContractV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointContractV1 item = null;

                UTCKEY keyUtc = TrnModelKey.FromId<UTCKEY>(id, UnitOfWork.Encryptor);

                UTCEx utcEx = UTCDB.Load(service, keyUtc, UnitOfWork);
                if (utcEx != null)
                    item = SupplyPointContractV1MappingHelper.MapSupplyPointContractV1(utcEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointContractV1> Search(SupplyPointContractV1Constraints constraints, SupplyPointContractV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointContractV1> items = new List<SupplyPointContractV1>();

                var keyUtc = new TrnModelKeyArrayFilter<UTCKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<UTCEx> utcExItems = UTCDB.Search(constraints.Service, keyUtc, keySinfo, filters.CompanyDescription, filters.Status, filters.ExistenceDate, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                foreach (UTCEx utcEx in utcExItems)
                    items.Add(SupplyPointContractV1MappingHelper.MapSupplyPointContractV1(utcEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointContractV1 Create(MdmServiceKind service, SupplyPointContractV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                UTC utc = SupplyPointContractV1MappingHelper.MapSupplyPointContractV1(dto, ups, upd, UnitOfWork.Context);
                utc.IDN = keyUte.IDN;
                utc.KUT = keyUte.KUT;
                utc.CIN = "A"; // A:= Activation
                utc.KCLIE = GetKCLIE_China(new SINFOKEY() { IDN = keyUte.IDN });

                UTC utcCreated = UTCDB.Create(utc, UnitOfWork);

                if (utcCreated == null)
                    return null;

                SupplyPointContractV1 dtoCreated = Load(service, utcCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointContractV1 Update(MdmServiceKind service, SupplyPointContractV1 dto)
        {
            try
            {
                UTCKEY keyUtc = TrnModelKey.FromId<UTCKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtc.IDN);

                UTC utc = UTCDB.Load(service, keyUtc, UnitOfWork);

                if (utc == null)
                    return null;

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                SupplyPointContractV1MappingHelper.MapWithBaseSupplyPointV1(utc, dto, ups, upd, UnitOfWork.Context);

                UTC utcUpdated = UTCDB.Update(utc, UnitOfWork);

                if (utcUpdated == null)
                    return null;

                SupplyPointContractV1 dtoUpdated = Load(service, utcUpdated.GetId(UnitOfWork.Encryptor));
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
                UTCKEY keyUtc = TrnModelKey.FromId<UTCKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtc.IDN);

                int affectedRows = UTCDB.Delete(keyUtc, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool AllowedToDelete(SupplyPointContractV1 dto)
        {
            try
            {
                var keyUtc = new TrnModelKeyArrayFilter<UTCKEY>(dto.Id, UnitOfWork.Encryptor);

                var utvItems = UTVDB.Search(keyUtc, UnitOfWork);

                if (utvItems != null && utvItems.Count > 0)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private string GetKCLIE_China(SINFOKEY keySinfo)
        {
            List<CLIE> clieItems = CLIEDB.Search(null, new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, UnitOfWork.Encryptor), 1, UnitOfWork);

            return clieItems[0].KCLIE;
        }
    }
}
