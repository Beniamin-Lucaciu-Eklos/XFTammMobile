using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings
{
    public static class TammMobileSettingV1MappingHelper
    {
        public static CFGNEG MapSwSettingV1ToCFGNEG(WFMKEY wfmKey, SwSettingV1 swSetting)
        {
            return new CFGNEG
            {
                IDN = wfmKey.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }
        public static M_SCFG MapSwSettingV1ToM_SCFG(WFMKEY wfmKey, SwSettingV1 swSetting)
        {
            return new M_SCFG
            {
                IDN = wfmKey.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }

        public static CFGNEG MapSwSettingV1ToCFGNEG(SwSettingV1 swSetting, ITrnContext context)
        {
            M_SCFGKEY keyCfgneg = TrnModelKey.FromId<M_SCFGKEY>(swSetting.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(swSetting.Company?.Id, context.Encryptor);

            return new CFGNEG
            {
                IDN = keyCfgneg.IDN ?? keySinfo.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }
        public static M_SCFG MapSwSettingV1ToM_SCFG(SwSettingV1 swSetting, ITrnContext context)
        {
            M_SCFGKEY keyCfgneg = TrnModelKey.FromId<M_SCFGKEY>(swSetting.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(swSetting.Company?.Id, context.Encryptor);

            return new M_SCFG
            {
                IDN = keyCfgneg.IDN ?? keySinfo.IDN,
                PARAM = swSetting.Key,
                VALPARAM = swSetting.Value,
            };
        }
        public static SwSettingV1 MapSwSettingV1(CFGNEGEx cfgnegEx, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = cfgnegEx.GetId(context.Encryptor),
                Key = cfgnegEx.PARAM,
                Value = cfgnegEx.VALPARAM,
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(cfgnegEx, context)
            };
        }

        public static SwSettingV1 MapSwSettingV1(CFGNEG cfgneg, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = cfgneg.GetId(context.Encryptor),
                Key = cfgneg.PARAM,
                Value = cfgneg.VALPARAM,
            };
        }

        public static SwSettingV1 MapSwSettingV1(M_SCFG scfg, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = scfg.GetId(context.Encryptor),
                Key = scfg.PARAM,
                Value = scfg.VALPARAM,
            };
        }

        public static SwSettingV1 MapSwSettingV1(M_SCFGEx scfg, ITrnContext context)
        {
            return new SwSettingV1
            {
                Id = scfg.GetId(context.Encryptor),
                Key = scfg.PARAM,
                Value = scfg.VALPARAM,
                Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(scfg, context)
            };
        }

        public static string ExtractCompanyId(string wfmId, ITrnContext context)
        {
            var wfmKey = WFMKEY.FromId(wfmId);
            var sinfoKey = new SINFOKEY() { IDN = wfmKey.IDN };

            return sinfoKey.GetId(context.Encryptor);
        }
    }
}