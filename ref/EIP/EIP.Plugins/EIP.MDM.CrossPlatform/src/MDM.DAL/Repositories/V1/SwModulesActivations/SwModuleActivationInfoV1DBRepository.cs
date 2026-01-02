using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations
{
    public class SwModuleActivationInfoV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwModuleActivationInfoV1Repository
    {
        public string EnabledParameterFlag => "X";

        public SwModuleActivationInfoV1 Load(string id)
        {
            try
            {
                SwModuleActivationInfoV1 item = null;

                XMDLEXKEY keyXmdlEx = TrnModelKey.FromId<XMDLEXKEY>(id, UnitOfWork.Encryptor);

                XMDLEX xmdlEx = XMDLEXDB.Load(keyXmdlEx, UnitOfWork);

                if (xmdlEx != null)
                    item = SwModuleActivationInfoV1MappingHelper.MapSwModuleActivationInfo(xmdlEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwModuleActivationInfoV1 Update(SwModuleActivationInfoV1 dto)
        {
            try
            {
                CFGNEG cfgneg = SwModuleActivationInfoV1MappingHelper.MapSwModuleActivationInfo(dto, UnitOfWork.Context);

                CFGNEGDB.Delete(new M_SCFGKEY() { IDN = cfgneg.IDN, PARAM = cfgneg.PARAM }, UnitOfWork);

                cfgneg = CFGNEGDB.Create(cfgneg, UnitOfWork);

                if (cfgneg == null)
                    return null;

                SwModuleActivationInfoV1 dtoUpdated = Load(dto.Id);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwModuleActivationInfoV1> Search(SwModuleActivationInfoV1Filters filters, TrnEnumArrayFilter<TrnLanguage> language, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<SwModuleActivationInfoV1> items = new List<SwModuleActivationInfoV1>();
                Dictionary<string, SINFOKEY> contextCompaniesIdItems = new Dictionary<string, SINFOKEY>();

                if (filters.CompanyId.IsApplicable())
                {
                    filters.CompanyId.Value.ForEach(id => contextCompaniesIdItems.Add(id, TrnModelKey.FromId<SINFOKEY>(id, UnitOfWork.Encryptor)));
                }
                else
                {
                    UserCapabilities.IdnItems.Each(idn => contextCompaniesIdItems.Add((new SINFOKEY() { IDN = idn }).IDN, new SINFOKEY() { IDN = idn }));
                }

                foreach (string contextCompanyId in contextCompaniesIdItems.Keys)
                {
                    List<XMDLEX> xmdlExItems = XMDLEXDB.Search(contextCompaniesIdItems[contextCompanyId].IDN, language, filters.SwModuleCode, filters.SwModuleName, filters.SwModuleDescription, filters.SwModuleApplication, filters.CompanyDescription, filters.isActive, settings.MaxItems, UnitOfWork);

                    if (xmdlExItems != null && xmdlExItems.Count > 0)
                        foreach (XMDLEX xmdlEx in xmdlExItems)
                            items.Add(SwModuleActivationInfoV1MappingHelper.MapSwModuleActivationInfo(xmdlEx, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<CompanyMainInfoV1> items = new List<CompanyMainInfoV1>();

                List<SINFO> sinfoItems = XMDLEXDB.SearchForCompaniesWithModuleEnabled(moduleCode, settings.MaxItems, UnitOfWork);

                if (sinfoItems != null && sinfoItems.Count > 0)
                {
                    foreach (SINFO sinfo in sinfoItems)
                        items.Add(CompanyV1MappingHelper.MapCompanyV1(sinfo, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<string> SearchForCompanyIdsWithModulesEnabled(string[] moduleCodes, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<string> items = new List<string>();

                List<SINFOKEY> sinfoItems = XMDLEXDB.SearchForCompaniesWithModuleEnabled(moduleCodes, settings.MaxItems, UnitOfWork);

                if (sinfoItems != null && sinfoItems.Count > 0)
                {
                    items.AddRange(sinfoItems.Select(x => x.GetId(UnitOfWork.Encryptor)));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwModuleActivationInfoV1> SearchForWfm(string wfmId)
        {
            try
            {
                List<SwModuleActivationInfoV1> items = new List<SwModuleActivationInfoV1>();
                WFMKEY wfmKey = WFMKEY.FromId(wfmId);

                List<XMDLEX> xmdlExItems = XMDLEXDB.Search(wfmKey.IDN, null, null, null, null, null, null, new TrnBooleanFilter(true), 0, UnitOfWork);

                if (xmdlExItems != null && xmdlExItems.Count > 0)
                    foreach (XMDLEX xmdlEx in xmdlExItems)
                        items.Add(SwModuleActivationInfoV1MappingHelper.MapSwModuleActivationInfo(xmdlEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public bool IsModuleCodeEnabled(string companyId, string moduleCode)
        {
            try
            {
                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                var cfgnegkey = new M_SCFGKEY { IDN = sinfoKey.IDN, PARAM = moduleCode };
                var cfgneg = CFGNEGDB.Load(cfgnegkey, UnitOfWork);

                return cfgneg != null && cfgneg.VALPARAM == EnabledParameterFlag;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<string> SearchForEnabledModuleCodes(string companyId, params string[] moduleCodes)
        {
            try
            {
                if (moduleCodes.IsNullOrEmpty())
                    return new List<string>();

                var sinfoKey = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                var cfgnegItems = CFGNEGDB.Search(sinfoKey.IDN, new TrnStringArrayFilter(moduleCodes), 0, UnitOfWork);
                return cfgnegItems.Where(x => x.VALPARAM == EnabledParameterFlag).Select(y => y.PARAM).ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}