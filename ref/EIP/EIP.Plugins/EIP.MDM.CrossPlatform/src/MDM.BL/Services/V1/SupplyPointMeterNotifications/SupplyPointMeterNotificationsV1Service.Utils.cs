using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications
{
    public partial class SupplyPointMeterNotificationsV1Service
    {
        private PluginCommunicationParameters LoadCommunicationParameters(string companyId, string erpCode)
        {
            string apiUrlParam;
            string eipModeParam;

            switch (erpCode)
            {
                case MdmErpCode.TerranovaReadings:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaReadingsEipMode;
                    break;

                case MdmErpCode.TerranovaWorkForce:
                    apiUrlParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceApiUrl;
                    eipModeParam = MdmSwSettingConstants.ParamCodeForTerranovaWorkWorceEipMode;
                    break;

                default:
                    throw new ArgumentException($"ErpCode: {erpCode}");
            }

            var companySettings = GetCompanySetting(companyId, apiUrlParam, eipModeParam);

            var parameters = new PluginCommunicationParameters()
            {
                ApiUrl = companySettings.SingleOrDefault(x => x.Param == apiUrlParam)?.Value,
                EIPMode = companySettings.SingleOrDefault(x => x.Param == eipModeParam)?.Value
            };

            return parameters;
        }

        private List<CompanySettingV1> GetCompanySetting(string companyId, params string[] parameters)
        {
            var filters = new CompanySettingV1Filters
            {
                CompanyId = new TrnStringFilter(companyId),
                Param = new TrnStringArrayFilter(parameters),
            };

            var companySettings = _repoCompanySettings.Search(filters, new TrnSearchSettingsV1());

            return companySettings;
        }
    }
}