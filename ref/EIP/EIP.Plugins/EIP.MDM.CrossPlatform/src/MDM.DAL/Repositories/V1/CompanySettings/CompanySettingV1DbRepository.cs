using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting
{
    public class CompanySettingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ICompanySettingV1Repository
    {
        public string EnabledParameterFlag => ORMConstants.EnabledParameterFlag;

        public CompanySettingV1 Load(string id)
        {
            try
            {
                CompanySettingV1 item = null;

                var cfgneg = UnitOfWork.Settings.Load(id);

                if (cfgneg != null)
                    item = CompanySettingV1MappingHelper.MapCompanySettingV1(cfgneg);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CompanySettingV1> Search(CompanySettingV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<CompanySettingV1> items = new List<CompanySettingV1>();

                string filterCompanyId = null;
                if (filters.CompanyId.IsApplicable())
                {
                    filterCompanyId = filters.CompanyId.Value;
                }

                if (filters.CompanyInternalId.IsApplicable())
                {
                    SINFOKEY keySinfo = new SINFOKEY() { IDN = filters.CompanyInternalId.Value };
                    filterCompanyId = keySinfo.GetId(UnitOfWork.Encryptor);
                }
                
                var cfgs = UnitOfWork.Settings.Search(filterCompanyId, filters.Param);

                foreach (SwSettingBaseInfoV1 cfg in cfgs)
                    items.Add(CompanySettingV1MappingHelper.MapCompanySettingV1(cfg));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
