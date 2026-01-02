using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwSettings;
using Terranova.WebApi.Controllers;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.AutomaticMassiveWorkOrderSettings
{
    /// <summary>
    /// Automatic Massive Workorder Settings
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/automaticmassiveworkordersettings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpAutomaticMassiveWorkOrderSettingsV1Controller : MdmAuthorizedController<ISwSettingV1UnitOfWork>
    {
        public ErpAutomaticMassiveWorkOrderSettingsV1Controller()
            : this(null)
        {
        }

        public ErpAutomaticMassiveWorkOrderSettingsV1Controller(ISwSettingV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwSettingV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwSettingV1UnitOfWork(context);
        }

        /// <summary>
        /// Load Automatic Massive WorkOrder Electric Settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="AutomaticMassiveWorkOrderElectricSettingsV1"/></returns>
        [Route("electric/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<AutomaticMassiveWorkOrderElectricSettingsV1>))]
        public TrnWebApiResult LoadAutomaticMassiveWorkOrderElectricSettings(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwSettingV1Service.LoadAutomaticMassiveWorkOrderElectricSettingsForApi(companyId, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Update an Automatic Massive WorkOrder Electric Settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="automaticMassiveWorkOrderElectricSettings">Automatic Massive WorkOrder Electric Settings</param>
        /// <returns>The updated <see cref="AutomaticMassiveWorkOrderElectricSettingsV1"/></returns>
        [Route("electric/{companyId}")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<AutomaticMassiveWorkOrderElectricSettingsV1>))]
        public TrnWebApiResult UpdateAutomaticMassiveWorkOrderElectricSettings(string companyId, AutomaticMassiveWorkOrderElectricSettingsV1 automaticMassiveWorkOrderElectricSettings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.CreateAutomaticMassiveWorkOrderElectricSettingsForApi(companyId, automaticMassiveWorkOrderElectricSettings, true);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Delete an Automatic Massive WorkOrder Electric Settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <returns>The deleted <see cref="int"/></returns>
        [Route("electric/{companyId}")]
        [HttpDelete]
        [SwaggerResponse(typeof(TrnDataOutcome<int>))]
        public TrnWebApiResult DeleteAutomaticMassiveWorkOrderElectricSettings(string companyId)
        {
            try
            {
                return DeleteResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwSettingV1Service.DeleteAutomaticMassiveWorkOrderElectricSettingsForApi(companyId, true);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}