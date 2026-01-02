using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointStatus;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTSTA;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointStatus
{
    public class SupplyPointStatusV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointStatusV1Repository
    {
        public SupplyPointStatusV1 Load(MdmServiceKind service, string id)
        {
            try
            {
                SupplyPointStatusV1 item = null;

                UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(id, UnitOfWork.Encryptor);

                UTSTAEx utstaEx = UTSTADB.Load(service, keyUtsta, UnitOfWork);

                if (utstaEx != null)
                    item = SupplyPointStatusV1MappingHelper.MapSupplyPointStatusV1(utstaEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointStatusV1> Search(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointStatusV1> items = new List<SupplyPointStatusV1>();

                var keyUtsta = new TrnModelKeyArrayFilter<UTSTAKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);

                List<UTSTAEx> utstaExItems = UTSTADB.Search(constraints.Service, keyUtsta, keySinfo, filters.CompanyDescription, filters.ExistenceDate, filters.Status, filters.Note, keyUte, filters.SupplyPointCode, settings.MaxItems, UnitOfWork);

                foreach (UTSTAEx utstaEx in utstaExItems)
                    items.Add(SupplyPointStatusV1MappingHelper.MapSupplyPointStatusV1(utstaEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointStatusV1 Create(MdmServiceKind service, SupplyPointStatusV1 dto)
        {
            try
            {
                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(dto.SupplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                UTSTA utsta = SupplyPointStatusV1MappingHelper.MapSupplyPointStatusV1(dto, ups, upd, UnitOfWork.Context);
                utsta.IDN = keyUte.IDN;
                utsta.KUT = keyUte.KUT;
                utsta.TYP = "M"; // M: Manual

                UTSTA utstaCreated = UTSTADB.Create(utsta, UnitOfWork);

                if (utstaCreated == null)
                    return null;

                SupplyPointStatusV1 dtoCreated = Load(service, utstaCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointStatusV1 Update(MdmServiceKind service, SupplyPointStatusV1 dto)
        {
            try
            {
                UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtsta.IDN);

                UTSTA utsta = UTSTADB.Load(keyUtsta, UnitOfWork);

                if (utsta == null)
                    return null;

                Delete(service, dto.Id);

                SupplyPointStatusV1 dtoUpdated = Create(service, dto);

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
                UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtsta.IDN);

                int affectedRows = UTSTADB.Delete(keyUtsta, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        #region (Giacomo) do not delete !!! 
        /* public SupplyPointStatusV1 Load(MdmServiceKind service, string supplyPointId, string id)
        {
            try
            {
                SupplyPointStatusV1 item = null;

                UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(id, UnitOfWork.Encryptor);
                UTEKEY keyUte = new UTEKEY() { IDN = keyUtsta.IDN, KUT = keyUtsta.KUT };

                var constraints = new SupplyPointStatusV1Constraints() { Service = service, SupplyPointId = supplyPointId };

                var filters = new SupplyPointStatusV1Filters()
                {
                    Id = new TrnStringFilter(id) { Mode = TrnFilterMode.Equal }
                };

                var searchResult = Search(constraints, filters, new TrnSearchSettingsV1());

                if (searchResult == null || searchResult.Count == 0)
                    return item;

                item = searchResult[0];

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SupplyPointStatusV1> Search(SupplyPointStatusV1Constraints constraints, SupplyPointStatusV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SupplyPointStatusV1> items = new List<SupplyPointStatusV1>();

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(constraints.SupplyPointId, UnitOfWork.Encryptor);

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<UTEUTSTA> uteUtstaItems = UTSTADB.Search(constraints.Service, keyUte, keySinfo, filters.CompanyDescription, filters.Note, settings.MaxItems, UnitOfWork);

                var uteUtstaElaborated = CreateUteUtstaElaborated(uteUtstaItems);

                if (filters.Id.IsApplicable() && filtersAreApplicable(uteUtstaElaborated))
                {
                    UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(filters.Id.Value, UnitOfWork.Encryptor);
                    uteUtstaElaborated = uteUtstaElaborated.Where(x => x.IDN == keyUtsta.IDN && x.KUT == keyUtsta.KUT && x.FSO == keyUtsta.FSO && x.DTIN == keyUtsta.DTIN).ToList();
                }

                if (filters.ExistenceDate.IsApplicable() && filtersAreApplicable(uteUtstaElaborated))
                {
                    if (filters.ExistenceDate.Mode == TrnFilterMode.GreaterOrEqual)
                        uteUtstaElaborated = uteUtstaElaborated.Where(x => x.DTIN >= filters.ExistenceDate.Value).ToList();
                    else if (filters.ExistenceDate.Mode == TrnFilterMode.LesserOrEqual)
                        uteUtstaElaborated = uteUtstaElaborated.Where(x => x.DTEN <= filters.ExistenceDate.Value).ToList();
                    else if (filters.ExistenceDate.Mode == TrnFilterMode.Between)
                        uteUtstaElaborated = uteUtstaElaborated.Where(x => x.DTIN >= filters.ExistenceDate.FromValue && x.DTEN <= filters.ExistenceDate.ToValue).ToList();
                }

                if (filters.Status.IsApplicable() && filtersAreApplicable(uteUtstaElaborated))
                    uteUtstaElaborated = uteUtstaElaborated.Where(x => filters.Status.Value.Contains(x.FSO.Value)).ToList();

                //maxitems
                if (settings.MaxItems > 0 && filtersAreApplicable(uteUtstaElaborated))
                    uteUtstaElaborated.Take(settings.MaxItems);

                foreach (UTEUTSTA uteUtsta in uteUtstaElaborated)
                    items.Add(SupplyPointStatusV1MappingHelper.MapSupplyPointStatusV1(uteUtsta, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointStatusV1 Create(MdmServiceKind service, SupplyPointStatusEditInfoV1 dto, SupplyPointMainInfoV1 supplyPoint)
        {
            try
            {
                // !!! the USTA table represents the user statuses other than active
                if (dto.Status != MdmSupplyPointStatusKind.Active)
                    return Load(service, supplyPoint.Id, dto.Id);

                UTEKEY keyUte = TrnModelKey.FromId<UTEKEY>(supplyPoint.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUte.IDN);

                string typ = "M"; // (!!!) manual
                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                UTSTA utsta = new UTSTA();

                utsta.IDN = keyUte.IDN;
                utsta.KUT = keyUte.KUT;
                utsta.FSO = dto.Status;
                utsta.DTIN = dto.From.Value;
                utsta.DTEN = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                utsta.TYP = typ;
                utsta.UPS = ups;
                utsta.UPD = upd;

                UTSTA utstaCreated = UTSTADB.Create(utsta, UnitOfWork);

                if (utstaCreated == null)
                    return null;

                SupplyPointStatusV1 dtoCreated = Load(service, supplyPoint.Id, utstaCreated.GetId(UnitOfWork.Encryptor));
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointStatusV1 Update(MdmServiceKind service, SupplyPointStatusEditInfoV1 dto, SupplyPointMainInfoV1 supplyPoint)
        {
            try
            {
                // !!! the USTA table represents the user statuses other than active
                if (dto.Status == MdmSupplyPointStatusKind.Active)
                    return Load(service, supplyPoint.Id, dto.Id);

                UTSTAKEY keyUtsta = TrnModelKey.FromId<UTSTAKEY>(dto.Id, UnitOfWork.Context.Encryptor);

                UserCapabilities.ThrowIfCannotAccessByIdn(keyUtsta.IDN);

                UTSTA utsta = UTSTADB.Load(keyUtsta, UnitOfWork);

                if (utsta == null)
                    return null;

                string ups = UnitOfWork.Context.UserNameOrApplicationName;
                DateTime upd = DateTime.Now;

                utsta.DTIN = dto.From.Value;
                utsta.DTEN = dto.To.HasValue ? dto.To.Value : DateTime.MaxValue;
                utsta.UPS = ups;
                utsta.UPD = upd;

                UTSTA utstaUpdated = UTSTADB.Update(utsta, UnitOfWork);

                if (utstaUpdated == null)
                    return null;

                SupplyPointStatusV1 dtoUpdated = Load(service, supplyPoint.Id, utstaUpdated.GetId(UnitOfWork.Encryptor));
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool filtersAreApplicable(List<UTEUTSTA> items)
        {
            return items != null && items.Count > 1;
        }

        private List<UTEUTSTA> CreateUteUtstaElaborated(List<UTEUTSTA> items)
        {
            if ((items == null || items.Count == 0) || (!items[0].DTON.HasValue))
                return items;

            List<UTEUTSTA> uteUtstaElaborated = new List<UTEUTSTA>();

            if (items.Count == 1 && !items[0].FSO.HasValue)
            {
                uteUtstaElaborated.Add(ActiveUTEUTSTA(items[0].IDN, items[0].KUT, items[0].CODUTE, items[0].MASTERCODE, items[0].KS, items[0].DTON, items[0].DTOF, items[0].DTON, items[0].DTOF));

                return uteUtstaElaborated;
            }

            // sort
            items = items.OrderBy(x => x.DTIN).ToList();

            items.ForEach(x => { x.DTON = x.DTON ?? DateTime.MinValue; x.DTOF = x.DTOF ?? DateTime.MaxValue; });

            //first element
            if (items[0].DTON.Value < items[0].DTIN)
                uteUtstaElaborated.Add(ActiveUTEUTSTA(items[0].IDN, items[0].KUT, items[0].CODUTE, items[0].MASTERCODE, items[0].KS, items[0].DTON, items[0].DTOF, items[0].DTON, items[0].DTIN.Value.AddDays(-1)));

            int cnt = items.Count;
            for (int i = 0; i < cnt; i++)
            {
                uteUtstaElaborated.Add(items[i]);

                if (i + 1 < cnt)
                {
                    TimeSpan diff = items[i + 1].DTIN.Value - items[i].DTEN.Value;
                    if (diff.TotalDays > 1)
                        uteUtstaElaborated.Add(ActiveUTEUTSTA(items[i].IDN, items[i].KUT, items[i].CODUTE, items[0].MASTERCODE, items[i].KS, items[i].DTON, items[i].DTOF, items[i].DTEN.Value.AddDays(1), items[i + 1].DTIN.Value.AddDays(-1)));
                }
            }

            //last element
            if (items[cnt - 1].DTOF.Value > items[cnt - 1].DTEN)
                uteUtstaElaborated.Add(ActiveUTEUTSTA(items[cnt - 1].IDN, items[cnt - 1].KUT, items[cnt - 1].CODUTE, items[cnt - 1].MASTERCODE, items[cnt - 1].KS, items[cnt - 1].DTON, items[cnt - 1].DTOF, items[cnt - 1].DTEN.Value.AddDays(1), items[cnt - 1].DTOF));

            return uteUtstaElaborated;
        }

        private UTEUTSTA ActiveUTEUTSTA(string idn, string kut, string codute, string mastercode, MdmServiceKind ks, DateTime? dton, DateTime? dtof, DateTime? dtin, DateTime? dten)
        {
            return new UTEUTSTA()
            {
                IDN = idn,
                KUT = kut,
                CODUTE = codute,
                MASTERCODE = mastercode,
                KS = ks,
                DTON = dton,
                DTOF = dtof,
                DTIN = dtin,
                DTEN = dten,
                FSO = MdmSupplyPointStatusKind.Active,
            };
        } */
        #endregion
    }
}
