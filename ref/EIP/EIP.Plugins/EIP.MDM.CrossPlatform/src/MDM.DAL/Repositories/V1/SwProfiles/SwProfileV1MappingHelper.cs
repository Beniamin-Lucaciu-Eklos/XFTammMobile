using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OCF;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwProfiles
{
    public static class SwProfileV1MappingHelper
    {
        private const string TypMenuCode = "T";

        public static SwProfileReducedV1 MapSwProfileReducedV1(OPCEx opcEx, ITrnContext context)
        {
            SINFOKEY keySinfo = new SINFOKEY() { IDN = opcEx.IDN };

            return new SwProfileReducedV1()
            {
                Id = opcEx.GetId(context.Encryptor),
                Description = opcEx.DOC,
                Application = opcEx.APPN.Wrap(context),
                Kind = opcEx.TYPP.Wrap(context),
                Company = new CompanyMainInfoV1()
                {
                    Id = keySinfo.GetId(context.Encryptor),
                    Description = opcEx.DNE1
                },
            };
        }

        public static OPCEx MapSwProfileReducedV1(SwProfileReducedV1 swProfileReduced, ITrnContext context)
        {
            OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(swProfileReduced.Id, context.Encryptor);
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(swProfileReduced.Company.Id, context.Encryptor);

            OPCEx opcExt = new OPCEx()
            {
                IDN = keyOpc.IDN ?? keySinfo.IDN,
                KOC = keyOpc.KOC,
                DOC = swProfileReduced.Description,
                APPN = swProfileReduced.Application.IfNull(() => TrnApplicationKind.Desktop)
            };

            if (swProfileReduced.Kind.HasValue())
                opcExt.TYPP = swProfileReduced.Kind;

            return opcExt;
        }


        public static List<OCF> MapSwFeatureV1(OPCKEY opcKey, List<SwFeatureV1> swFeatures, ITrnContext context)
        {
            List<OCF> ocfItems = new List<OCF>();

            if (swFeatures == null || swFeatures.Count == 0)
                return ocfItems;

            foreach (var swFeature in swFeatures)
            {
                XPERMISSIONSKEY keyXpermissions = TrnModelKey.FromId<XPERMISSIONSKEY>(swFeature.Id, context.Encryptor);

                ocfItems.Add(new OCF()
                {
                    FAB = MdmSwFeatureActivationStatus.Activated,
                    FFU = OCFHelper.BuildFFU(keyXpermissions.TYP.GetDbValue(), keyXpermissions.IDPER)
                });
            }

            ocfItems.ForEach(x =>
            {
                x.IDN = opcKey.IDN;
                x.KOC = opcKey.KOC;
            });

            return ocfItems;
        }


        public static List<OCF> MapSwMenuItemV1(OPCKEY opcKey, List<SwMenuItemV1> swMenuItems, ITrnContext context)
        {
            List<OCF> ocfItems = new List<OCF>();

            if (swMenuItems == null || swMenuItems.Count == 0)
                return ocfItems;

            foreach (var swMenuItem in swMenuItems)
            {
                XMNUKEY keyXmnu = TrnModelKey.FromId<XMNUKEY>(swMenuItem.Id, context.Encryptor);
                ocfItems.Add(new OCF()
                {
                    FAB = MdmSwFeatureActivationStatus.Activated,
                    FFU = OCFHelper.BuildFFU(TypMenuCode, keyXmnu.KMN)
                });
            }

            ocfItems.ForEach(x =>
            {
                x.IDN = opcKey.IDN;
                x.KOC = opcKey.KOC;
            });

            return ocfItems;
        }

        public static bool HasAdminPermission(LGN lgn)
        {
            return UserV1MappingHelper.HasAdminAdminPermission(lgn);
        }

    }
}