using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private bool IsManagedByEnelTwoBeatPlugin(string deviceSerialNumber, string supplyPointCode, string companyId)
        {
            try
            {
                var plugin = LoadPluginByDeviceSerialNumberOrSupplyPointCodeOrCompanyDefault(deviceSerialNumber, supplyPointCode, companyId);
                return plugin != null && plugin.Kind == MdmHesPluginKind.EnelTwoBeat;
            }
            catch (Exception ex)
            {
                _ = ex;
                return false;
            }
        }
    }
}