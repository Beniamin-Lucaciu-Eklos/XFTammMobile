using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwPreferences;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGNPREF;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwPreferences
{
    public static class SwPreferenceV1MappingHelper
    {
        public static SwPreferenceV1 MapSwPreferenceV1(LGNPREF lgnpref, ITrnContext context)
        {
            return new SwPreferenceV1()
            {
                Id = lgnpref.GetId(context.Encryptor),
                Key = lgnpref.TPREF,
                Value = lgnpref.VPREF
            };
        }

        public static LGNPREF MapSwPreferenceV1(SwPreferenceV1 swPreference, ITrnContext context)
        {
            LGNPREFKEY key = TrnModelKey.FromId<LGNPREFKEY>(swPreference.Id, context.Encryptor);

            LGNPREF lgnpref = new LGNPREF()
            {
                IDH = key.IDH,
                KLGN = key.KLGN,
                TPREF = swPreference.Key,
                VPREF = swPreference.Value
            };

            return lgnpref;
        }
    }
}