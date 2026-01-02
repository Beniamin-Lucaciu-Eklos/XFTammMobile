using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.HesPlugin
{
    [SwaggerTag("WebHesPluginV1", AddToDocument = true, Description = "Hes Plugin")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/hesplugins", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebHesPluginV1Controller : MdmAuthorizedController<IHesPluginV1UnitOfWork>
    {
        public WebHesPluginV1Controller()
            : this(null)
        {
        }

        public WebHesPluginV1Controller(IHesPluginV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IHesPluginV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetHesPluginV1UnitOfWork(context);
        }

        /// <summary>
        /// Hes plugin settings of specified company
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>Hes plugin company settings <see cref="HesPluginCompanySettingsV1"/></returns>
        [Route("companysettings/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginCompanySettingsV1>))]
        public TrnWebApiResult LoadCompanySettings(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new HesPluginV1Constraints() { CompanyId = companyId };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.HesPluginV1Service.LoadCompanySettingsForApi(constraints, settings);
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
        /// Updates a Hes plugin settings of specified company
        /// </summary>
        /// <version>1</version>
        /// <param name="hesPluginCompanySettings">Hes plugin settings to update</param>
        /// <returns>The updated <see cref="HesPluginCompanySettingsV1"/></returns>
        [Route("companysettings")]
        [HttpPut]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginCompanySettingsV1>))]
        public TrnWebApiResult Update(HesPluginCompanySettingsV1 hesPluginCompanySettings)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.HesPluginV1Service.UpdateForApi(hesPluginCompanySettings);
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
        /// Search Hes plugin settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="HesPluginV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of Hes plugin company <see cref="HesPluginV1"/></returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginV1>))]
        public TrnWebApiResult Search(string companyId, [FromUri] HesPluginV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new HesPluginV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new HesPluginV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.HesPluginV1Service.SearchForApi(constraints, filters, settings);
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
        /// Default hes plugin of specified company
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>Default hes plugin company <see cref="HesPluginV1"/></returns>
        [Route("{companyId}/default")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginV1>))]
        public TrnWebApiResult LoadDefaultCompanyHesPlugin(string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new HesPluginV1Constraints() { CompanyId = companyId };
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.HesPluginV1Service.LoadDefaultCompanyHesPluginForApi(constraints, settings);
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
        /// Get a hes plugin for specified device
        /// </summary>
        /// <param name="deviceSerialNumber">Device serial number</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="HesPluginV1"/> for device serial number</returns>
        [Route("devices/{deviceSerialNumber}")]
        [HttpGet]
        [Obsolete]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginV1>))]
        public TrnWebApiResult Load(string deviceSerialNumber, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.HesPluginV1Service.LoadByDeviceSerialNumberForApi(deviceSerialNumber, settings);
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
        /// Get a hes plugin for specified device
        /// </summary>
        /// <param name="companyId">Company Id</param>
        /// <param name="deviceId">Device Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="HesPluginV1"/> For device Id or Company default</returns>
        [Route("devices/{companyId}/{deviceId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginV1>))]
        public TrnWebApiResult Load(string deviceId, string companyId, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.HesPluginV1Service.LoadByDeviceIdOrCompanyDefaultForApi(deviceId, companyId, settings);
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