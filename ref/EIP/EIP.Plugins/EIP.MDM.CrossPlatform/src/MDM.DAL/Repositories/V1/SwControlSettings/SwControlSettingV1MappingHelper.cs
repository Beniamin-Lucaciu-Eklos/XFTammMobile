using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwControlSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGCTLP;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwControlSettings
{
    public static class SwControlSettingV1MappingHelper
    {
        public static SwControlSettingV1 MapSwControlSettingV1(LGCTLP lgctlp, ITrnContext context)
        {
            return new SwControlSettingV1()
            {
                Id = lgctlp.GetId(context.Encryptor),
                ControlId = lgctlp.IDCTL,
                ElementId = lgctlp.IDEL,
                Key = lgctlp.TYPP,
                Value = lgctlp.VALP
            };
        }

        public static LGCTLP MapSwControlSettingV1(SwControlSettingV1 swControlSetting, ITrnContext context)
        {
            LGCTLPKEY keyLgctlp = TrnModelKey.FromId<LGCTLPKEY>(swControlSetting.Id, context.Encryptor);

            LGCTLP ctlp = new LGCTLP()
            {
                IDH = keyLgctlp.IDH,
                KLGN = keyLgctlp.KLGN,
                IDCTL = swControlSetting.ControlId,
                IDEL = swControlSetting.ElementId,
                TYPP = swControlSetting.Key,
                VALP = swControlSetting.Value
            };

            return ctlp;
        }
    }
}