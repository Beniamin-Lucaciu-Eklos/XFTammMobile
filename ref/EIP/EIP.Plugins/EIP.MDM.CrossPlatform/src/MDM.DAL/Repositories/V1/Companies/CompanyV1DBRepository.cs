using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies
{
    public class CompanyV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICompanyV1Repository
    {
        public string GetCleanId(string id)
        {
            SINFOKEY key = TrnModelKey.FromId<SINFOKEY>(id, UnitOfWork.Encryptor);

            return key.GetId(TrnUnsecureClearTextEncryptor.Instance);
        }

        public string GetIdFromInternalId(string companyInternalId)
        {
            var key = new SINFOKEY()
            {
                IDN = companyInternalId,
            };

            return key.GetId(UnitOfWork.Encryptor);
        }

        public string GetInternalIdFromId(string id)
        {
            SINFOKEY key = TrnModelKey.FromId<SINFOKEY>(id, UnitOfWork.Encryptor);

            return key.IDN;
        }

        public string GetIdFromExternalId(string companyExternalId)
        {
            string id = null;
            try
            {
                var companies = Search(new CompanyV1Filters() { ExternalId = new TrnStringArrayFilter(companyExternalId) }, new TrnSearchSettingsV1() { MaxItems = 0 });
                if (companies != null && companies.Count == 1)
                    id = companies.First().Id;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return id;
        }

        public CompanyV1 Load(string id)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(id, UnitOfWork.Encryptor);
                SINFO sinfo = SINFODB.Load(keySinfo, UnitOfWork);

                CompanyV1 item = null;

                if (sinfo != null)
                    item = CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyV1> Search(CompanyV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                TrnStringArrayFilter idn = null;
                if (filters.CompanyId != null && filters.CompanyId.Value != null)
                {
                    idn = new TrnStringArrayFilter();
                    idn.Mode = filters.CompanyId.Mode;
                    foreach (string companyId in filters.CompanyId.Value)
                        idn.Value.Add(TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor).IDN);
                }

                TrnStringFilter idh = null;
                if (filters.CompanyProfileId != null && filters.CompanyProfileId.Value != null)
                {
                    idh = new TrnStringFilter();
                    idh.Mode = filters.CompanyProfileId.Mode;
                    idh.Value = TrnModelKey.FromId<SINFOCKEY>(filters.CompanyProfileId.Value, UnitOfWork.Encryptor).IDH;
                }

                List<CompanyV1> items = new List<CompanyV1>();

                List<SINFO> sinfos = SINFODB.Search(idn, filters.ExternalId, filters.Code, idh, filters.Description, settings.MaxItems, UnitOfWork);
                foreach (SINFO sinfo in sinfos)
                    items.Add(CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyV1> SearchForWfm(string wfmId)
        {
            try
            {
                List<CompanyV1> items = new List<CompanyV1>();
                WFMKEY keyOpe = WFMKEY.FromId(wfmId);

                List<SINFO> sinfos = SINFODB.Search(null, null, null, new TrnStringFilter(keyOpe.IDH), null, 0, UnitOfWork);
                foreach (SINFO sinfo in sinfos)
                    items.Add(CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyV1 Create(CompanyV1 dto)
        {
            try
            {
                SINFO sinfo = CompanyV1MappingHelper.MapCompanyV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    sinfo = SINFODB.Create(sinfo, UnitOfWork);

                    SINFOC sinfoc = new SINFOC();

                    sinfoc.TYCO = MdmCompanyProfileKind.Company;
                    sinfoc.DHIE = sinfo.DNE1;

                    sinfoc = SINFOCDB.Create(sinfoc, UnitOfWork);

                    List<SINFOH> sinfohs = new List<SINFOH>();
                    sinfohs.Add(new SINFOH() { IDN = sinfo.IDN, IDH = sinfoc.IDH });

                    List<SINFOCEx> owners = SINFOCDB.Search(null, null, null, new TrnEnumArrayFilter<MdmCompanyProfileKind>(MdmCompanyProfileKind.Owner), 0, UnitOfWork);
                    foreach (SINFOCEx owner in owners)
                        sinfohs.Add(new SINFOH() { IDN = sinfo.IDN, IDH = owner.IDH });

                    sinfohs.ForEach(sinfoh => SINFOHDB.Create(sinfoh, UnitOfWork));
                });

                CompanyV1 dtoCreated = CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyV1 Update(CompanyV1 dto)
        {
            try
            {
                SINFO sinfo = CompanyV1MappingHelper.MapCompanyV1(dto, UnitOfWork.Context);

                sinfo = SINFODB.Update(sinfo, UnitOfWork);

                if (sinfo == null)
                    return null;

                CompanyV1 dtoCreated = CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}