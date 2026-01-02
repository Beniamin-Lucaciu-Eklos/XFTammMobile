using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses
{
    public static class TammMobileLicenseV1MappingHelper
    {
        public static TammMobileLicenseV1 MapTammMobileLicenseV1(M_MOBACT mobact, ITrnContext context)
        {
            var license = new TammMobileLicenseV1();

            FillTammMobileLicenseV1(license, mobact, context);

            return license;
        }

        public static TammMobileLicenseV1 MapTammMobileLicenseV1(M_MOBACTEx mobact, ITrnContext context)
        {
            var license = new TammMobileLicenseV1();

            FillTammMobileLicenseV1(license, mobact, context);

            return license;
        }

        private static void FillTammMobileLicenseV1(TammMobileLicenseV1 license, M_MOBACT mobact, ITrnContext context)
        {
            license.Id = mobact.GetId(context.Encryptor);
            license.HandHeldId = BuildHandHeldId(mobact);
            license.Status = mobact.FST.Wrap(context);
            license.ExpirationDate = mobact.DTEX;
            license.ActivationKey = mobact.ACTID.ParseHexStringAsByteArray();
            license.HandHeldDescription = mobact.DES;
            license.Note = mobact.NTE;
            license.Platform = mobact.PLATFORM.Wrap(context);
            license.LastAccessDate = mobact.UPD;
            license.OperatorDescription = mobact.UPS;
            license.RegisterDate = mobact.URD;
            license.ApplicationVersion = mobact.APPV;
        }

        private static void FillTammMobileLicenseV1(TammMobileLicenseV1 license, M_MOBACTEx mobactEx, ITrnContext context)
        {
            FillTammMobileLicenseV1(license, (M_MOBACT)mobactEx, context);

            if (mobactEx.M_MOBHHT_PLATFORM.HasValue)
                license.Platform = mobactEx.M_MOBHHT_PLATFORM.Value.Wrap(context);

            if (!mobactEx.M_MOBHHT_APPV.IsNullOrWhiteSpace())
                license.ApplicationVersion = mobactEx.M_MOBHHT_APPV;

            if (!mobactEx.M_MOBHHT_DES.IsNullOrWhiteSpace())
                license.HandHeldDescription = mobactEx.M_MOBHHT_DES;
        }


        public static TammMobileLicenseExtendedV1 MapTammMobileLicenseExtendedV1(M_MOBACTEx mobactEx, ITrnContext context)
        {
            var license = new TammMobileLicenseExtendedV1();

            FillTammMobileLicenseV1(license, mobactEx, context);

            license.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(mobactEx, context);

            return license;
        }

        public static M_MOBACT MapTammMobileLicenseV1(TammMobileLicenseV1 license, ITrnContext context)
        {
            M_MOBACTKEY keyMobAct = TrnModelKey.FromId<M_MOBACTKEY>(license.Id, context.Encryptor);
            M_MOBHHTKEY keyHht = M_MOBHHTKEY.FromId(license.HandHeldId);

            return new M_MOBACT
            {
                IDN = keyMobAct.IDN,
                DEVICEID = keyMobAct.DEVICEID,
                FST = license.Status.Value.Value,
                APPV = license.ApplicationVersion,
                KHHT = keyHht.KHHT,
                DTEX = license.ExpirationDate,
                ACTID = license.ActivationKey.ToHexString(),
                DES = license.HandHeldDescription,
                NTE = license.Note,
                PLATFORM = license.Platform.Value.Value,
                UPD = license.LastAccessDate,
                UPS = license.OperatorDescription,
                URD = license.RegisterDate,
            };
        }

        public static M_MOBACT MapTammMobileLicenseV1(TammMobileLicenseRequestV1 request, TammMobileLicenseStatus status, DateTime? expirationDate, byte[] activationKey, WFMKEY wfmKey, ITrnContext context)
        {
            var hhtKey = M_MOBHHTKEY.FromId(request.HandHeldId);

            return new M_MOBACT
            {
                IDN = wfmKey.IDN,
                DEVICEID = request.DeviceId,
                FST = status,
                APPV = request.ApplicationVersion,
                KHHT = hhtKey.KHHT,
                DTEX = expirationDate,
                ACTID = activationKey?.ToHexString(),
                DES = request.HandHeldInfo.TrySerializeAsJson(context),
                NTE = null,
                PLATFORM = request.Platform.Value,
                UPD = DateTime.Now,
                UPS = request.Operator,
                URD = DateTime.Now,
            };
        }

        public static string BuildHandHeldId(M_MOBACT mobact)
        {
            var keyHHT = new M_MOBHHTKEY
            {
                IDN = mobact.IDN,
                KHHT = mobact.KHHT,
            };

            return keyHHT.GetId();
        }


    }
}
