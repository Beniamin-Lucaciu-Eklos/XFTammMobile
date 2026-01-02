using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace TammMobile.Core.Data
{
    public static class HesPluginRepositoryMappingHelper
    {
        public static List<DbHesPlugin> MapDbHesPlugins(List<HesPluginMainInfoV1> hesPluginV1s, string companyId)
        {
            var items = hesPluginV1s.Select(hesPluginV1 => MapDbHesPlugin(hesPluginV1, companyId)).ToList();
            return items;
        }

        public static DbHesPlugin MapDbHesPlugin(HesPluginMainInfoV1 hesPlugin, string companyId)
        {
            return new DbHesPlugin
            {
                Id = hesPlugin.Id,
                CompanyId = companyId,
                Value = hesPlugin.Description,
            };
        }
    }
}
