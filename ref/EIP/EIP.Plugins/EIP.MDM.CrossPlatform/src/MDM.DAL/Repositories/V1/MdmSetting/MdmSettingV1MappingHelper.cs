using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting
{
    public static class MdmSettingV1MappingHelper
    {
        public static MdmSettingV1 Map(M_MDMCFG orm)
        {
            return new MdmSettingV1()
            {
                HostId = orm.CORE,
                Param = orm.PARAM,
                Configuration = orm.VALPARAM,
                StartValidityDate = orm.DTIN
            };
        }

        public static M_MDMCFG Map(MdmSettingV1 dto)
        {
            return new M_MDMCFG()
            {
                CORE = dto.HostId,
                PARAM = dto.Param,
                VALPARAM = dto.Configuration
            };
        }
    }
}