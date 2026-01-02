using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.PIM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints
{
    public partial class SupplyPointV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointV1Repository
    {
        public SupplyPointV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointV1 item = null;

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(id, UnitOfWork.Encryptor);

                UTEEx uteEx = UTEDB.Load(keyUte, service, UnitOfWork);

                if (uteEx != null)
                    item = SupplyPointV1MappingHelper.MapSupplyPointV1(uteEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointReducedV1 LoadByCode(MdmServiceKind service, string supplyPointCode)
        {
            try
            {
                SupplyPointReducedV1 item = null;

                var ute = UTEDB.Load(service, supplyPointCode, UnitOfWork);

                if (ute != null)
                    item = SupplyPointV1MappingHelper.MapSupplyPointReducedV1(ute, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointMainInfoV1 LoadByCode(string supplyPointCode)
        {
            try
            {
                SupplyPointMainInfoV1 item = null;

                UTEEx uteEx = UTEDB.LoadforSupplyPointMainInfoByCode(supplyPointCode, UnitOfWork);

                if (uteEx != null)
                    item = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(uteEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointExtendedV1 LoadForExtended(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointExtendedV1 item = null;

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(id, UnitOfWork.Encryptor);

                UTEEx uteEx = UTEDB.Load(keyUte, service, UnitOfWork);

                if (uteEx != null)
                    item = (SupplyPointV1MappingHelper.MapSupplyPointExtendedV1(uteEx, UnitOfWork.Context) as SupplyPointExtendedV1);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointV1> Search(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointV1> items = new List<SupplyPointV1>();

                var key = new TrnModelKeyArrayFilter<UTEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyImp = new TrnModelKeyArrayFilter<IMPKEY>(filters.PlantId, UnitOfWork.Encryptor);

                List<UTEEx> uteExList = UTEDB.Search(new TrnEnumFilter<MdmServiceKind>(constraints.Service), key, filters.Code, filters.MasterCode, filters.IsMaster, filters.ExistenceDate,
                                                        filters.SupplyStatus, keySinfo, filters.CompanyDescription, null, filters.ContractActivationDate,
                                                        filters.ContractBillingSystem, filters.ContractStatus, filters.ContractConditionPhysicalQuantityRange,
                                                        filters.CustomerDescription, filters.CustomerCode, filters.CustomerTaxOrVatCode,
                                                        keyImp, filters.PlantDescription, filters.PositionAddress, filters.PositionState,
                                                        filters.PositionProvince, filters.PositionCity, filters.PositionPostalCode, filters.PositionStreet,
                                                        filters.PositionBlock, filters.PositionStreetNumber, filters.PositionSuite, filters.PositionRoom,
                                                        null, filters.Location, filters.Accessibility,
                                                        filters.MeterSerialNumber, filters.MeterDescription, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), filters.MeterInstallationDate,
                                                        filters.MeterRemovalDate, filters.MeterEnrollmentDate, filters.MeterFirmwareVersion, filters.Note, filters.ReferenceDate,
                                                        settings.MaxItems, UnitOfWork);

                foreach (UTEEx uteEx in uteExList)
                    items.Add(SupplyPointV1MappingHelper.MapSupplyPointV1(uteEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointExtendedV1> SearchForExtended(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointExtendedV1> items = new List<SupplyPointExtendedV1>();

                var key = new TrnModelKeyArrayFilter<UTEKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyImp = new TrnModelKeyArrayFilter<IMPKEY>(filters.PlantId, UnitOfWork.Encryptor);

                List<UTEEx> uteExList = UTEDB.Search(new TrnEnumFilter<MdmServiceKind>(constraints.Service), key, filters.Code, filters.MasterCode, filters.IsMaster, filters.ExistenceDate,
                                                        filters.SupplyStatus, keySinfo, filters.CompanyDescription, null, filters.ContractActivationDate,
                                                        filters.ContractBillingSystem, filters.ContractStatus, filters.ContractConditionPhysicalQuantityRange,
                                                        filters.CustomerDescription, filters.CustomerCode, filters.CustomerTaxOrVatCode,
                                                        keyImp, filters.PlantDescription, filters.PositionAddress, filters.PositionState,
                                                        filters.PositionProvince, filters.PositionCity, filters.PositionPostalCode, filters.PositionStreet,
                                                        filters.PositionBlock, filters.PositionStreetNumber, filters.PositionSuite, filters.PositionRoom,
                                                        null, filters.Location, filters.Accessibility,
                                                        filters.MeterSerialNumber, filters.MeterDescription, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.MeterSizeClass), filters.MeterInstallationDate,
                                                        filters.MeterRemovalDate, filters.MeterEnrollmentDate, filters.MeterFirmwareVersion, filters.Note, filters.ReferenceDate,
                                                        settings.MaxItems, UnitOfWork);

                foreach (UTEEx uteEx in uteExList)
                    items.Add(SupplyPointV1MappingHelper.MapSupplyPointExtendedV1(uteEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointMainInfoV1> Search(string code, string masterCode, TrnSearchSettingsV1 settings)
        {
            List<SupplyPointMainInfoV1> items = new List<SupplyPointMainInfoV1>();

            TrnStringArrayFilter codeFilter = null;
            if (!code.IsNullOrEmpty())
            {
                codeFilter = new TrnStringArrayFilter(code);
                codeFilter.Mode = TrnFilterMode.Equal;
            }

            TrnStringArrayFilter masterCodeFilter = null;
            if (!masterCode.IsNullOrEmpty())
            {
                masterCodeFilter = new TrnStringArrayFilter(masterCode);
                masterCodeFilter.Mode = TrnFilterMode.Equal;
            }

            List<UTEEx> uteExList = UTEDB.Search(null, null, codeFilter, masterCodeFilter, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, settings.MaxItems, UnitOfWork);

            foreach (UTEEx uteEx in uteExList)
                items.Add(SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(uteEx, UnitOfWork.Context));

            return items;
        }

        public SupplyPointV1 Create(MdmServiceKind service, SupplyPointV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                string kpp = GetKPP_China(keySinfo, dto.Plant);

                UTE ute = SupplyPointV1MappingHelper.MapSupplyPointV1(dto, kpp, ups, upd, UnitOfWork.Context);
                ute.IDN = keySinfo.IDN;

                UTE uteCreated = UTEDB.Create(ute, UnitOfWork);

                if (uteCreated == null)
                    return null;

                SupplyPointV1 dtoCreated = Load(service, uteCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointV1 Update(MdmServiceKind service, SupplyPointV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(dto.Company.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.Id, UnitOfWork.Encryptor);

                UTE ute = UTEDB.Load(keyUte, service, UnitOfWork);

                if (ute == null)
                    return null;

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                string kpp = GetKPP_China(keySinfo, dto.Plant);

                SupplyPointV1MappingHelper.MapWithBaseSupplyPointV1(ute, dto, kpp, ups, upd, UnitOfWork.Context);

                UTE uteUpdated = UTEDB.Update(ute, UnitOfWork);

                if (uteUpdated == null)
                    return null;

                SupplyPointV1 dtoUpdated = Load(service, uteUpdated.GetId(UnitOfWork.Encryptor));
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
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                int affectedRows = UTEDB.Delete(keyUte, UnitOfWork);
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

        private string GetKCOM(string idn, string region, string province, string city)
        {
            TrnStringArrayFilter idnItems = new TrnStringArrayFilter(idn);
            TrnStringArrayFilter cityDescription = new TrnStringArrayFilter(city);
            TrnStringArrayFilter proviceDescription = new TrnStringArrayFilter(province);
            TrnStringArrayFilter regionDescription = new TrnStringArrayFilter(region);

            List<CSE> cseItems = CSEDB.Search(null, idnItems, cityDescription, proviceDescription, regionDescription, 1, UnitOfWork);

            return cseItems[0].KCOM;
        }

        private string GetKST(string idn, string city, string street)
        {
            TrnStringArrayFilter idnItems = new TrnStringArrayFilter(idn);
            TrnStringArrayFilter cityDescription = new TrnStringArrayFilter(city);
            TrnStringArrayFilter streetDescription = new TrnStringArrayFilter(street);

            List<STE> steItems = STEDB.Search(null, idnItems, streetDescription, cityDescription, 1, UnitOfWork);

            return steItems[0].KST;
        }

        private string GetKPP_China(SINFOKEY keySinfo, PlantMainInfoV1 plant)
        {
            if (plant == null)
                return "999"; // fake KPP

            IMPKEY keyImp = TrnModelKey.FromId<IMPKEY>(plant.Id, UnitOfWork.Context.Encryptor);

            return GetKPP_China(keySinfo, keyImp);
        }

        private string GetKPP_China(SINFOKEY keySinfo, IMPKEY keyImp)
        {
            TrnDateTimeFilter existenceDate = new TrnDateTimeFilter();
            existenceDate.Value = DateTime.Now;
            existenceDate.Mode = TrnFilterMode.GreaterOrEqual;

            List<PIM> pimItems = PIMDB.Search(null, new TrnModelKeyArrayFilter<IMPKEY>(keyImp, UnitOfWork.Encryptor), new TrnModelKeyArrayFilter<SINFOKEY>(keySinfo, UnitOfWork.Encryptor), existenceDate, 1, UnitOfWork);

            return pimItems[0].KPP;
        }
    }
}