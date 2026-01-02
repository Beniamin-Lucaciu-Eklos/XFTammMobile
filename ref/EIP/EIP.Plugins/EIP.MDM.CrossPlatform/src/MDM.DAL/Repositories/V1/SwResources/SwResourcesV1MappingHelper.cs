using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.WebApi.Resources.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwResources
{
    public static class SwResourcesV1MappingHelper
    {
        public static TrnSwResourceV1 MapSwResourcesV1(string resxKey, TrnLanguage language, string value, string resourceSetKey, ITrnContext context)
        {
            return new TrnSwResourceV1
            {
                Key = resxKey,
                Language = language,
                Value = value,
                ResourceSetKey = resourceSetKey
            };
        }
    }
}
