using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointBillingSystems;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointBillingSystems
{
    public class SupplyPointBillingSystemV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointBillingSystemV1Repository
    {
        public SupplyPointBillingSystemV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointBillingSystemV1 item = null;

                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(id, UnitOfWork.Encryptor);

                UTEUTPAR uteUtpar = UTPARDB.Load(service, keyUtpar, UnitOfWork);

                if (uteUtpar != null)
                    item = SupplyPointBillingSystemV1MappingHelper.MapSupplyPointBillingSystemV1(uteUtpar, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointBillingSystemV1> Search(SupplyPointBillingSystemV1Constraints constraints, SupplyPointBillingSystemV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointBillingSystemV1> items = new List<SupplyPointBillingSystemV1>();

                var keyUtpar = new TrnModelKeyArrayFilter<UTPARKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                var filterParam = new TrnStringArrayFilter(UTPARConstants.PrepaymentMode);
                filterParam.Mode = TrnFilterMode.Equal;

                List<UTEUTPAR> uteUtparItems = UTPARDB.Search(constraints.Service, keyUte, keySinfo, filters.CompanyDescription, keyUtpar, filterParam, settings.MaxItems, UnitOfWork);

                foreach (UTEUTPAR uteUtpar in uteUtparItems)
                    items.Add(SupplyPointBillingSystemV1MappingHelper.MapSupplyPointBillingSystemV1(uteUtpar, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointBillingSystemV1 Create(MdmServiceKind service, SupplyPointBillingSystemV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                UTPAR utpar = SupplyPointBillingSystemV1MappingHelper.MapSupplyPointBillingSystemV1(dto, ups, upd, UnitOfWork.Context);
                utpar.IDN = keyUte.IDN;
                utpar.KUT = keyUte.KUT;

                UTPAR utuCreated = UTPARDB.Create(utpar, UnitOfWork);

                if (utuCreated == null)
                    return null;

                SupplyPointBillingSystemV1 dtoCreated = Load(service, utuCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointBillingSystemV1 Update(MdmServiceKind service, SupplyPointBillingSystemV1 dto)
        {
            try
            {
                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtpar.IDN);

                UTPAR utpar = UTPARDB.Load(keyUtpar, UnitOfWork);

                if (utpar == null)
                    return null;

                Delete(service, dto.Id);

                SupplyPointBillingSystemV1 dtoUpdated = Create(service, dto);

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
                UTPARKEY keyUtpar = TrnModelKey.FromId<UTPARKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtpar.IDN);

                int affectedRows = UTPARDB.Delete(keyUtpar, UnitOfWork);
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
