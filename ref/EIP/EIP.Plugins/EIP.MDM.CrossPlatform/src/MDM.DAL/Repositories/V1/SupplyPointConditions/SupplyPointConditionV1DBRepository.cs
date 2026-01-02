using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointConditions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTV;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConditions
{
    public class SupplyPointConditionV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointConditionV1Repository
    {
        public SupplyPointConditionV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointConditionV1 item = null;

                if (service == MdmServiceKind.Electric)
                {
                    UTVKEY keyUtv = TrnModelKey.FromId<UTVKEY>(id, UnitOfWork.Encryptor);

                    UTVEx utvEx = UTVDB.Load(service, keyUtv, UnitOfWork);

                    //if (utvEx != null)
                    //    item = SupplyPointConditionV1MappingHelper.MapSupplyPointConditionV1(utvEx, UnitOfWork.Context);
                }
                else
                {
                    UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(id, UnitOfWork.Encryptor);

                    UTEEx uteEx = UTEDB.Load(keyUte, service, UnitOfWork);

                    //if (uteEx != null)
                    //    item = SupplyPointConditionV1MappingHelper.MapSupplyPointConditionV1(uteEx, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointConditionV1> Search(SupplyPointConditionV1Constraints constraints, SupplyPointConditionV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointConditionV1> items = new List<SupplyPointConditionV1>();

                if (constraints.Service == MdmServiceKind.Electric)
                {
                    var keyUtv = new TrnModelKeyArrayFilter<UTVKEY>(filters.Id, UnitOfWork.Encryptor);
                    var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                    var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                    var keyUtc = new TrnModelKeyArrayFilter<UTCKEY>(filters.SupplyContractId, UnitOfWork.Encryptor);

                    List<UTVEx> utvExItems = UTVDB.Search(constraints.Service, keyUtv, keySinfo, filters.CompanyDescription, filters.PhysicalQuantityRange, filters.ExistenceDate, keyUte, filters.SupplyPointCode, keyUtc, settings.MaxItems, UnitOfWork);

                    //foreach (UTVEx utvEx in utvExItems)
                    //    items.Add(SupplyPointConditionV1MappingHelper.MapSupplyPointConditionV1(utvEx, UnitOfWork.Context));
                }
                else
                {
                    var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.Id, UnitOfWork.Encryptor);
                    var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                    var keyUtc = new TrnModelKeyArrayFilter<UTCKEY>(filters.SupplyContractId, UnitOfWork.Encryptor);

                    List<UTEEx> uteExList = UTEDB.Search(new TrnEnumFilter<MdmServiceKind>(constraints.Service), keyUte, new TrnStringArrayFilter(filters.SupplyPointCode.Value), null, null, filters.ExistenceDate, null, keySinfo, filters.CompanyDescription, keyUtc, null, null, null, filters.PhysicalQuantityRange, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, settings.MaxItems, UnitOfWork);

                    //foreach (UTEEx uteEx in uteExList)
                    //    items.Add(SupplyPointConditionV1MappingHelper.MapSupplyPointConditionV1(uteEx, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointConditionV1 Create(MdmServiceKind service, SupplyPointConditionV1 dto, SupplyPointMainInfoV1 supplyPoint)
        {
            try
            {
                SupplyPointConditionV1 dtoCreated = null;

                if (service == MdmServiceKind.Electric)
                {
                    UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(supplyPoint.Id, UnitOfWork.Context.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                    string ups = UnitOfWork.Context.UserNameOrApplicationName;
                    DateTime upd = DateTime.Now;

                    TrnDateTimeFilter existenceDate = new TrnDateTimeFilter();
                    existenceDate.Mode = TrnFilterMode.Between;
                    //existenceDate.FromValue = dto.From;
                    //existenceDate.ToValue = dto.To;

                    UTC utc = (UTCDB.Search(service, null, new TrnModelKeyArrayFilter<SINFOKEY>(new SINFOKEY() { IDN = keyUte.IDN }, UnitOfWork.Context.Encryptor), null, null, existenceDate, new TrnModelKeyArrayFilter<UTEKEY>(keyUte, UnitOfWork.Context.Encryptor), null, 1, UnitOfWork)).First();

                    UTV utv = new UTV();

                    utv.IDN = keyUte.IDN;
                    utv.KUT = keyUte.KUT;
                    utv.KUC = utc.KUC;
                    //utv.AMIN = dto.From.Value;
                    //utv.AMEN = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                    //utv.DVON = dto.From.Value;
                    //utv.DVOF = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                    utv.TTE = dto.PhysicalQuantityRange;
                    utv.UPV = ups;
                    utv.DTV = upd;

                    UTV utvCreated = UTVDB.Create(utv, UnitOfWork);

                    if (utvCreated == null)
                        return null;

                    dtoCreated = Load(service, utvCreated.GetId(UnitOfWork.Encryptor));
                }
                else
                {
                    dto.Id = supplyPoint.Id;

                    dtoCreated = Update(service, dto);
                }

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointConditionV1 Update(MdmServiceKind service, SupplyPointConditionV1 dto)
        {
            try
            {
                SupplyPointConditionV1 dtoUpdated = null;

                if (service == MdmServiceKind.Electric)
                {
                    UTVKEY keyUtv = TrnModelKey.FromId<UTVKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdn(keyUtv.IDN);

                    UTV utv = UTVDB.Load(keyUtv, UnitOfWork);

                    if (utv == null)
                        return null;

                    string ups = UnitOfWork.Context.UserNameOrApplicationName;
                    DateTime upd = DateTime.Now;

                    //utv.AMIN = dto.From.Value;
                    //utv.AMEN = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                    //utv.DVON = dto.From.Value;
                    //utv.DVOF = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                    utv.TTE = dto.PhysicalQuantityRange;
                    utv.UPV = ups;
                    utv.DTV = upd;

                    UTV utvUpdated = UTVDB.Update(utv, UnitOfWork);

                    if (utvUpdated == null)
                        return null;

                    dtoUpdated = Load(service, utvUpdated.GetId(UnitOfWork.Encryptor));
                }
                else
                {
                    UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                    UTE ute = UTEDB.Load(keyUte, UnitOfWork);

                    if (ute == null)
                        return null;

                    string ups = UnitOfWork.Context.UserNameOrApplicationName;
                    DateTime upd = DateTime.Now;

                    ute.XMB = dto.PhysicalQuantityRange == MdmPhysicalQuantityRangeKind.Medium;
                    ute.UPS = ups;
                    ute.UPD = upd;

                    UTE uteUpdated = UTEDB.UpdateXMB(ute, UnitOfWork);

                    if (uteUpdated == null)
                        return null;

                    dtoUpdated = Load(service, uteUpdated.GetId(UnitOfWork.Encryptor));
                }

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

                if (service == MdmServiceKind.Electric)
                {
                    UTVKEY keyUtv = TrnModelKey.FromId<UTVKEY>(id, UnitOfWork.Context.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdn(keyUtv.IDN);

                    int affectedRows = UTVDB.Delete(keyUtv, UnitOfWork);
                    return affectedRows;
                }
                else
                    throw new TrnNotSupportedException($"Delete method not Implemented foe service: {service}");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
