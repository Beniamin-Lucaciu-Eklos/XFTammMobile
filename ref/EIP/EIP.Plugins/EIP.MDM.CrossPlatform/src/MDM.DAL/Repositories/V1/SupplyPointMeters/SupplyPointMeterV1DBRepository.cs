using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters
{
    
    public partial class SupplyPointMeterV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointMeterV1Repository
    {
        public SupplyPointMeterV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointMeterV1 item = null;

                MMUKEY keyMmu = TrnModelKey.FromId<MMUKEY>(id, UnitOfWork.Encryptor);

                MMUEx mmuEx = MMUDB.Load(service, keyMmu, UnitOfWork);
                if (mmuEx != null)
                    item = SupplyPointMeterV1MappingHelper.MapSupplyPointMeterV1(mmuEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSupplyPointMeterV1 LoadForInternal(MdmServiceKind service, string companyId, string supplyPointCode, string meterSerialNumber)
        {
            try
            {
                InternalSupplyPointMeterV1 item = null;

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                var mmuEx = MMUDB.LoadForInternal(service, keySinfo, supplyPointCode, meterSerialNumber, UnitOfWork);

                if (mmuEx != null)
                    item = SupplyPointMeterV1MappingHelper.MapInternalSupplyPointMeterV1(mmuEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSupplyPointMeterV1> SearchForInternal(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<InternalSupplyPointMeterV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(deviceId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(supplyPointId, UnitOfWork.Encryptor);
                TrnStringArrayFilter fltSupplyPointCode = supplyPointCode.IsApplicable() ? new TrnStringArrayFilter(supplyPointCode.Value) : null;

                var mmuItems = MMUDB.Search(keyMse, keyUte, fltSupplyPointCode, settings.MaxItems, UnitOfWork);

                if (!mmuItems.IsNullOrEmpty())
                    foreach (MMU mmu in mmuItems)
                        items.Add(SupplyPointMeterV1MappingHelper.MapInternalSupplyPointMeterV1(mmu, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointMeterV1> Search(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointMeterV1> items = new List<SupplyPointMeterV1>();

                var keyMmu = new TrnModelKeyArrayFilter<MMUKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<MMUEx> mmuExItems = MMUDB.Search(constraints.Service, keyMmu, keySinfo, filters.CompanyDescription, filters.SerialNumber, filters.Kind, filters.InstallationDate, filters.RemovalDate, filters.EnrollmentDate, filters.ExistenceDate, filters.SupplyPointCode, keyUte, null, settings.MaxItems, UnitOfWork);

                foreach (MMUEx mmuEx in mmuExItems)
                    items.Add(SupplyPointMeterV1MappingHelper.MapSupplyPointMeterV1(mmuEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointMeterV1> Search(MdmServiceKind service, MeterV1 dto, TrnDateTimeFilter existenceDate)
        {
            try
            {
                List<SupplyPointMeterV1> items = new List<SupplyPointMeterV1>();

                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(dto.Id, UnitOfWork.Encryptor);

                List<MMUEx> mmuExItems = MMUDB.Search(service, null, null, null, null, null, null, null, null, existenceDate, null, null, keyMse, 0, UnitOfWork);

                foreach (MMUEx mmuEx in mmuExItems)
                    items.Add(SupplyPointMeterV1MappingHelper.MapSupplyPointMeterV1(mmuEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointMeterV1 Create(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                MSE mse = MSEDB.Load(TrnModelKey.FromId<MSEKEY>(dto.Meter.Id, UnitOfWork.Context.Encryptor), UnitOfWork);

                MMU mmu = new MMU(mse);

                SupplyPointMeterV1MappingHelper.MapWithBaseSupplyPointMeterV1(mmu, dto, ups, upd, UnitOfWork.Context);
                mmu.IDN = keyUte.IDN;

                MMU mmuCreated = MMUDB.Create(mmu, UnitOfWork);

                if (mmuCreated == null)
                    return null;

                SupplyPointMeterV1 dtoCreated = Load(service, mmuCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointMeterV1 Update(MdmServiceKind service, SupplyPointMeterV1 dto)
        {
            try
            {
                MMUKEY keyMmu = TrnModelKey.FromId<MMUKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMmu.IDN);

                MMU mmu = MMUDB.Load(keyMmu, UnitOfWork);

                if (mmu == null)
                    return null;

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                SupplyPointMeterV1MappingHelper.MapWithBaseSupplyPointMeterV1(mmu, dto, ups, upd, UnitOfWork.Context);

                MMU mmuUpdated = MMUDB.Update(mmu, UnitOfWork);

                if (mmuUpdated == null)
                    return null;

                SupplyPointMeterV1 dtoUpdated = Load(service, mmuUpdated.GetId(UnitOfWork.Encryptor));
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
                MMUKEY keyMmu = TrnModelKey.FromId<MMUKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyMmu.IDN);

                int affectedRows = MMUDB.Delete(keyMmu, UnitOfWork);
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
