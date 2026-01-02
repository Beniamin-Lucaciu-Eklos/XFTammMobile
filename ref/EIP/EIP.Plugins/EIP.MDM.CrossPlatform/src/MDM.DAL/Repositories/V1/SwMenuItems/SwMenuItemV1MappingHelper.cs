using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMenuItems;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwMenuItems
{
    public static class SwMenuItemV1MappingHelper
    {
        public static SwMenuItemV1 MapSwItemV1(XMNU xmnu, ITrnContext context)
        {
            XMNUKEY keyParent = null;

            if (!xmnu.KMNP.IsNullOrWhiteSpace())
                keyParent = new XMNUKEY() { KMN = xmnu.KMNP, APPN = xmnu.APPN };

            return new SwMenuItemV1()
            {
                Id = xmnu.GetId(context.Encryptor),
                Description = xmnu.DES,
                ParentId = keyParent?.GetId(context.Encryptor),
                Url = xmnu.URL,
                Index = xmnu.ORD,
                SmartMeteringApplicableServices = ORMHelper.DbValuesToServices(xmnu.LKSSM, context),
                SmartGridApplicableServices = ORMHelper.DbValuesToServices(xmnu.LKSSG, context),
                SmartThingsApplicableServices = ORMHelper.DbValuesToServices(xmnu.LKSST, context),
                SmartLightingApplicableServices = ORMHelper.DbValuesToServices(xmnu.LKSSL, context),
                SmartNetworkApplicableServices = ORMHelper.DbValuesToServices(xmnu.LKSSN, context),
            };
        }
    }
}