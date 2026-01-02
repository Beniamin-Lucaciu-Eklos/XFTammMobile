using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting
{
    public static class CompanySettingV1MappingHelper
    {
        public static CompanySettingV1 MapCompanySettingV1(CFGNEG cfgneg)
        {
            return new CompanySettingV1
            {
                Param = cfgneg.PARAM,
                Value = cfgneg.VALPARAM
            };
        }

        public static CompanySettingV1 MapCompanySettingV1(SwSettingBaseInfoV1 setting)
        {
            return new CompanySettingV1
            {
                Param = setting.Key,
                Value = setting.Value
            };
        }
        
    }
}
