using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwFeatures
{
    public static class SwFeatureV1MappingHelper
    {
        public const string ResourcePrefix = "SwFeatureCode";

        public static SwFeatureV1 MapSwFeatureV1(XPERMISSIONS xper, ITrnContext context)
        {
            string code = xper.TYP.GetDbValue() + xper.IDPER;

            return new SwFeatureV1()
            {
                Id = xper.GetId(context.Encryptor),
                Code = code,
                Description = MapDescription(code, xper.DES, context),
                Kind = xper.TYP.Wrap(context),
                Application = xper.APPN.Wrap(context),
                EncodingInfo = xper.DAC,
                SortValue = xper.ORD,
            };
        }

        [Obsolete]
        public static SwFeatureActivationInfoV1 MapSwFeatureActivationInfoV1(XPERMISSIONSEx xperex, ITrnContext context)
        {
            SwFeatureV1 swFeature = MapSwFeatureV1(xperex, context);

            return new SwFeatureActivationInfoV1()
            {
                Id = swFeature.Id,
                Code = swFeature.Code,
                Application = swFeature.Application,
                Description = swFeature.Description,
                Kind = swFeature.Kind,
                ActivationStatus = xperex.FAB.Wrap(context),
                EncodingInfo = swFeature.EncodingInfo,
                SortValue = swFeature.SortValue,
            };
        }

        public static string MapDescription(string code, string defaultDescription, ITrnContext context)
        {
            string resource = context.Resources.GetConstantResource(ResourcePrefix, code, context.User.GetCultureInfo());

            if (!resource.IsNullOrEmpty())
                return resource;

            return defaultDescription;
        }

        public static XPERMISSIONSEx MapXPERMISSION(XPERMISSIONS xper, MdmSwFeatureActivationStatus status)
        {
            return new XPERMISSIONSEx()
            {
                APPN = xper.APPN,
                IDPER = xper.IDPER,
                DAC = xper.DAC,
                DES = xper.DES,
                LKS = xper.LKS,
                LMO = xper.LMO,
                ORD = xper.ORD,
                TYP = xper.TYP,
                FAB = status
            };
        }

    }

}