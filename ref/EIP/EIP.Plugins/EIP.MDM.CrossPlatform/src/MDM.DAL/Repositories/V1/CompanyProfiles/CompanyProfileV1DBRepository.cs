using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanyProfiles
{
    public class CompanyProfileV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICompanyProfileV1Repository
    {
        public CompanyProfileV1 Load(string id)
        {
            try
            {
                var filters = new CompanyProfileV1Filters()
                {
                    Id = new TrnStringArrayFilter(id)
                };

                var settings = new TrnSearchSettingsV1()
                {
                    MaxItems = 1
                };

                List<CompanyProfileV1> items = Search(null, filters, settings);

                CompanyProfileV1 item = null;

                if (items != null && items.Count == 1)
                    item = items[0];

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyProfileV1> Search(string masterCompanyProfileId, CompanyProfileV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                TrnStringArrayFilter idh = null;

                if (filters.Id != null && filters.Id.Value != null)
                {
                    idh = new TrnStringArrayFilter();
                    idh.Mode = filters.Id.Mode;
                    foreach (string idEnc in filters.Id.Value)
                        idh.Value.Add(TrnModelKey.FromId<SINFOCKEY>(idEnc, UnitOfWork.Encryptor).IDH);
                }

                TrnStringArrayFilter idn = null;

                if (filters.CompanyId.IsApplicable())
                {
                    idn = new TrnStringArrayFilter();
                    idn.Mode = filters.CompanyId.Mode;
                    foreach (string idnEnc in filters.CompanyId.Value)
                        idn.Value.Add(TrnModelKey.FromId<SINFOKEY>(idnEnc, UnitOfWork.Encryptor).IDN);
                }

                List<CompanyProfileV1> items = new List<CompanyProfileV1>();

                string masterIdh = masterCompanyProfileId.IfNotNull(() => TrnModelKey.FromId<SINFOC>(masterCompanyProfileId, UnitOfWork.Encryptor).IDH, () => null);

                List<SINFOCEx> sinfocExItems = SINFOCDB.Search(masterIdh, idh, idn, filters.Kind, settings.MaxItems, UnitOfWork);
                foreach (SINFOCEx sinfocEx in sinfocExItems)
                {
                    List<SINFO> sinfos = SINFODB.Search(null, null, null, new TrnStringFilter(sinfocEx.IDH), null, 0, UnitOfWork);
                    items.Add(CompanyProfileV1MappingHelper.MapCompanyProfileV1(sinfocEx, sinfos, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public List<CompanyProfileV1> SearchForWfm(string wfmId)
        {
            try
            {
                List<CompanyProfileV1> items = new List<CompanyProfileV1>();
                WFMKEY keyOpe = WFMKEY.FromId(wfmId);

                List<SINFOCEx> sinfocExItems = SINFOCDB.Search(null, new TrnStringArrayFilter(keyOpe.IDH), null, null, 0, UnitOfWork);
                foreach (SINFOCEx sinfocEx in sinfocExItems)
                {
                    List<SINFO> sinfos = SINFODB.Search(null, null, null, new TrnStringFilter(sinfocEx.IDH), null, 0, UnitOfWork);
                    items.Add(CompanyProfileV1MappingHelper.MapCompanyProfileV1(sinfocEx, sinfos, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyProfileV1 Create(CompanyProfileV1 dto)
        {
            try
            {
                CompanyProfileV1 dtoCreated = null;

                SINFOC sinfoc = CompanyProfileV1MappingHelper.MapCompanyProfileV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    sinfoc = SINFOCDB.Create(sinfoc, UnitOfWork);

                    dto.Id = sinfoc.GetId(UnitOfWork.Encryptor);
                    SaveLinkedCompanies(dto);

                    dtoCreated = Load(sinfoc.GetId(UnitOfWork.Encryptor));
                });

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CompanyProfileV1 Update(CompanyProfileV1 dto)
        {
            try
            {
                CompanyProfileV1 dtoUpdated = null;

                SINFOC sinfoc = CompanyProfileV1MappingHelper.MapCompanyProfileV1(dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    sinfoc = SINFOCDB.Update(sinfoc, UnitOfWork);

                    if (sinfoc != null)
                    {
                        SaveLinkedCompanies(dto);
                        dtoUpdated = Load(sinfoc.GetId(UnitOfWork.Encryptor));
                    }
                });

                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void SaveLinkedCompanies(CompanyProfileV1 item)
        {
            try
            {
                var key = TrnModelKey.FromId<SINFOC>(item.Id, UnitOfWork.Encryptor);

                List<SINFOH> sinfohItems = new List<SINFOH>();

                if (!item.LinkedCompanies.IsNullOrEmpty())
                {
                    foreach (CompanyV1 comp in item.LinkedCompanies)
                    {
                        sinfohItems.Add(new SINFOH()
                        {
                            IDN = TrnModelKey.FromId<SINFO>(comp.Id, UnitOfWork.Encryptor).IDN,
                            IDH = TrnModelKey.FromId<SINFOC>(item.Id, UnitOfWork.Encryptor).IDH,
                        });
                    }

                    UnitOfWork.Transactional(inTransaction =>
                    {
                        SINFOHDB.Delete(key.IDH, UnitOfWork);

                        foreach (SINFOH sinfoh in sinfohItems)
                            SINFOHDB.Create(sinfoh, UnitOfWork);
                    });
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
