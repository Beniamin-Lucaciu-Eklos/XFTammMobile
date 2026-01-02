using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour
{
    public partial class QuarterHourLoadProfileV1Service
    {
        private PluginCommunicationParameters LoadCommunicationParameters(string companyId, string companyInternalId, string erpCode)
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

            var companySettings = GetCompanySetting(companyId, companyInternalId, apiUrlParam, eipModeParam);

            var parameters = new PluginCommunicationParameters()
            {
                ApiUrl = companySettings.SingleOrDefault(x => x.Param == apiUrlParam)?.Value,
                EIPMode = companySettings.SingleOrDefault(x => x.Param == eipModeParam)?.Value
            };

            return parameters;
        }

        private List<CompanySettingV1> GetCompanySetting(string companyId, string companyInternalId, params string[] parameters)
        {
            var filters = new CompanySettingV1Filters
            {
                CompanyId = new TrnStringFilter(companyId),
                CompanyInternalId = new TrnStringFilter(companyInternalId),
                Param = new TrnStringArrayFilter(parameters),
            };

            var companySettings = _repoCompanySettings.Search(filters, new TrnSearchSettingsV1());

            return companySettings;
        }

        /// <summary>
        /// Removes tag for "locked" Quarter Hour Load Profiles. It is consider "locked" a Process with tag older than 2 hours.
        /// </summary>
        private void CleanupMarkedQuarterHourLoadProfiles()
        {
            long cleanupTag = GetCleanupNumericProcessingMarker();

            try
            {
                int cleanedUpQuarterHourLoadProfiles = _repoQuarterHourLoadProfiles.UnmarkProcessingAndExportingForCleanup(cleanupTag);
                UnitOfWork.Logger.WriteDebug($"Removed processing markers older than \"{cleanupTag}\" for {cleanedUpQuarterHourLoadProfiles} Quarter Hour Load Profiles");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Failed Removed processing markers older than \"{cleanupTag}\": {ex.Message} ");
            }
        }
    }
}