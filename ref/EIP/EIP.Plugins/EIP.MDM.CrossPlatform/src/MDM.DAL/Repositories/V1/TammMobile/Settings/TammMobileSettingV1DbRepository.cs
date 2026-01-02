using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.WebApi.Query.V1;
using static Mono.Security.Cryptography.PKCS8;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings
{
    public class TammMobileSettingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ITammMobileSettingV1Repository
    {
        public string EnabledParameterFlag => "X";

        public SwSettingV1 Load(string id)
        {
            try
            {
                return UnitOfWork.Settings.Load(id);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwSettingV1> Search(InternalTammMobileSettingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var swSettings = new List<SwSettingV1>();

                var idnFilter = new TrnStringArrayFilter();
                if (filters != null && filters.CompanyId.IsApplicable())
                {
                    idnFilter.Mode = filters.CompanyId.Mode;
                    foreach (string companyId in filters.CompanyId.Value)
                        idnFilter.Value.Add(TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor).IDN);
                }

                TrnStringArrayFilter cfgnegFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };
                TrnStringArrayFilter mscfgFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };

                if (filters != null && filters.Parameters.IsApplicable())
                {
                    foreach (var item in filters?.Parameters.Value)
                    {
                        if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(item))
                        {
                            mscfgFilter.Value.Add(item);
                        }
                        else
                        {
                            cfgnegFilter.Value.Add(item);
                        }
                    }
                }
                if (cfgnegFilter.IsValid)
                {
                    List<CFGNEG> cfgnegS = CFGNEGDB.Search(idnFilter, cfgnegFilter, 0, UnitOfWork);
                    if (cfgnegS != null)
                    {
                        foreach (var cfgneg in cfgnegS)
                            swSettings.Add(TammMobileSettingV1MappingHelper.MapSwSettingV1(cfgneg, UnitOfWork.Context));
                    }
                }

                if (mscfgFilter.IsValid)
                {
                    List<M_SCFG> cfgnegS = M_SCFGDB.Search(idnFilter, mscfgFilter, 0, UnitOfWork);
                    if (cfgnegS != null)
                    {
                        foreach (var cfgneg in cfgnegS)
                            swSettings.Add(TammMobileSettingV1MappingHelper.MapSwSettingV1(cfgneg, UnitOfWork.Context));
                    }
                }

                return swSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Create(string wfmId, SwSettingV1 dto)
        {
            try
            {
                WFMKEY wfmKey = WFMKEY.FromId(wfmId);


                string id = "";

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(dto.Key))
                {
                    M_SCFG cfg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToM_SCFG(wfmKey, dto);
                    cfg = M_SCFGDB.Create(cfg, UnitOfWork);
                    id = cfg.GetId(UnitOfWork.Encryptor);
                }
                else
                {
                    CFGNEG cfg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToCFGNEG(wfmKey, dto);
                    cfg = CFGNEGDB.Create(cfg, UnitOfWork);
                    id = cfg.GetId(UnitOfWork.Encryptor);
                }

                SwSettingV1 dtoCreated = Load(id);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Create(SwSettingV1 dto)
        {
            try
            {

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(dto.Key))
                {
                    M_SCFG cfg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToM_SCFG(dto, UnitOfWork.Context);
                    cfg = M_SCFGDB.Create(cfg, UnitOfWork);
                }
                else
                {
                    CFGNEG cfg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToCFGNEG(dto, UnitOfWork.Context);
                    cfg = CFGNEGDB.Create(cfg, UnitOfWork);
                }

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Update(SwSettingV1 dto)
        {
            try
            {
                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(dto.Key))
                {

                    M_SCFG cfgneg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToM_SCFG(dto, UnitOfWork.Context);
                    M_SCFGDB.Delete(cfgneg, UnitOfWork);
                    var item = M_SCFGDB.Create(cfgneg, UnitOfWork);
                    dto = TammMobileSettingV1MappingHelper.MapSwSettingV1(item, UnitOfWork.Context);
                    return dto;
                }
                else {
                    CFGNEG cfgneg = TammMobileSettingV1MappingHelper.MapSwSettingV1ToCFGNEG(dto, UnitOfWork.Context);
                    CFGNEGDB.Delete(cfgneg, UnitOfWork);
                    var item = CFGNEGDB.Create(cfgneg, UnitOfWork);
                    dto = TammMobileSettingV1MappingHelper.MapSwSettingV1(item, UnitOfWork.Context);
                    return dto;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Load(string wfmId, string setting)
        {
            try
            {
                WFMKEY wfmKey = WFMKEY.FromId(wfmId);

                var key = new M_SCFGKEY() { IDN = wfmKey.IDN, PARAM = setting };

                return Load(key.GetId(UnitOfWork.Encryptor));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwSettingV1> Search(string wfmId, params string[] settingsParameters)
        {
            try
            {
                var wfmKey = WFMKEY.FromId(wfmId);

                var swSettingItems = Search(new TrnStringArrayFilter(wfmKey.IDH), new TrnStringArrayFilter(settingsParameters), new TrnSearchSettingsV1());

                return swSettingItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwSettingV1> Search(TrnStringArrayFilter idh, TrnStringArrayFilter settingsParameters, TrnSearchSettingsV1 settings)
        {
            try
            {
                var swSettingItems = new List<SwSettingV1>();

                TrnStringArrayFilter cfgnegFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };
                TrnStringArrayFilter mscfgFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };

                foreach (var item in settingsParameters.Value)
                {
                    if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(item))
                    {
                        mscfgFilter.Value.Add(item);
                    }
                    else
                    {
                        cfgnegFilter.Value.Add(item);
                    }
                }
                if (cfgnegFilter.IsValid)
                {
                    var cfgnegExItems = CFGNEGDB.SearchForExtended(idh, cfgnegFilter, null, 0, UnitOfWork);

                    foreach (var cfgnegEx in cfgnegExItems)
                        swSettingItems.Add(TammMobileSettingV1MappingHelper.MapSwSettingV1(cfgnegEx, UnitOfWork.Context));
                }
                if (mscfgFilter.IsValid)
                {
                    var cfgnegExItems = M_SCFGDB.SearchForExtended(idh, mscfgFilter, null, 0, UnitOfWork);

                    foreach (var cfgnegEx in cfgnegExItems)
                        swSettingItems.Add(TammMobileSettingV1MappingHelper.MapSwSettingV1(cfgnegEx, UnitOfWork.Context));
                }

                return swSettingItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public string BuildWfmId(string companyProfileId, string companyId)
        {
            SINFOCKEY keySinfoc = TrnModelKey.FromId<SINFOC>(companyProfileId, UnitOfWork.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

            WFMKEY keyWfm = new WFMKEY() { IDN = keySinfo.IDN, IDH = keySinfoc.IDH };
            return keyWfm.GetId();
        }

        public string ExtractCompanyId(string wfmId)
        {
            return TammMobileSettingV1MappingHelper.ExtractCompanyId(wfmId, UnitOfWork.Context);
        }

        public string ExtractCompanyProfileId(string wfmId)
        {
            var wfmKey = WFMKEY.FromId(wfmId);
            var sinfocKey = new SINFOCKEY() { IDH = wfmKey.IDH };

            return sinfocKey.GetId(UnitOfWork.Encryptor);
        }

        public SwSettingV1 Build(SwSettingBaseInfoV1 dto, CompanyMainInfoV1 company)
        {
            var swSetting = SwSettingV1MappingHelper.MapSwSettingV1(dto, company, UnitOfWork.Context);
            return swSetting;
        }
    }
}