using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.HandHelds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Settings;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.HandHelds
{
    public static class TammMobileHandHeldV1MappingHelper
    {
        public static TammMobileHandHeldV1 MapTammMobileHandHeldV1(M_MOBHHT mobhht, ITrnContext context)
        {
            return new TammMobileHandHeldV1
            {
                Id = mobhht.GetId(),
                HandHeldDescription = mobhht.DES,
                Platform = mobhht.PLATFORM,
                ApplicationVersion = mobhht.APPV,
                CreationDate = mobhht.UCD,
                CompanyId = new SINFOKEY { IDN = mobhht.IDN }.GetId(context.Encryptor),
            };
        }

        public static M_MOBHHT MapTammMobileHandHeldV1(TammMobileHandHeldV1 hht, ITrnContext context)
        {
            var keyHht = M_MOBHHTKEY.FromId(hht.Id);
            var keySinfo = TrnModelKey.FromId<SINFOKEY>(hht.CompanyId, context.Encryptor);

            return new M_MOBHHT
            {
                IDN = keySinfo.IDN.IfNullOrWhiteSpace(() => keyHht.IDN),
                KHHT = keyHht.KHHT,
                PLATFORM = hht.Platform,
                APPV = hht.ApplicationVersion,
                DES = hht.HandHeldDescription,
                UCD = hht.CreationDate ?? DateTime.Now,
            };
        }

        public static TammMobileHandHeldV1 MapTammMobileHandHeldV1(TammMobileLicenseRequestV1 licenseRequest, ITrnContext context)
        {
            string companyId = TammMobileSettingV1MappingHelper.ExtractCompanyId(licenseRequest.WfmId, context);

            return new TammMobileHandHeldV1
            {
                ApplicationVersion = licenseRequest.ApplicationVersion,
                CreationDate = DateTime.Now,
                CompanyId = companyId,
                HandHeldDescription = licenseRequest.HandHeldInfo.TrySerializeAsJson(context),
                Platform = licenseRequest.Platform.Value,
            };
        }
    }
}
