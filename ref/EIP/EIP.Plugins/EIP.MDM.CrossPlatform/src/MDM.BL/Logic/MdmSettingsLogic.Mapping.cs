using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;

namespace Terranova.EIP.Plugin.MDM.BL.Logic
{
    public partial class MdmSettingsLogic
    {
        private CompanySettingV1 MapFromCFGNEG(CFGNEG cfgneg)
        {
            return new CompanySettingV1()
            {
                Param = cfgneg.PARAM,
                Value = cfgneg.VALPARAM
            };
        }

        private CFGNEG MapToCFGNEG(string companyId, CompanySettingV1 mdmSetting)
        {
            return new CFGNEG()
            {
                IDN = companyId,
                PARAM = mdmSetting.Param,
                VALPARAM = mdmSetting.Value
            };
        }
    }
}