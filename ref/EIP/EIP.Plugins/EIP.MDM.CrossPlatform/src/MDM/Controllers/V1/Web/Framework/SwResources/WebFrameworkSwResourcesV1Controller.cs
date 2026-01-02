using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwResources;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Resources.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.SwResources
{
    /// <summary>
    /// Web: software resources (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/swresources", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkSwResourcesV1Controller : MdmUnauthorizedController<ISwResourcesV1UnitOfWork>
    {
        public WebFrameworkSwResourcesV1Controller()
            : this(null)
        {
        }

        public WebFrameworkSwResourcesV1Controller(ISwResourcesV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwResourcesV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwResourcesV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a Sw Resource
        /// </summary>
        /// <version>1</version>
        /// <param name="key">Sw Profile key</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="TrnSwResourceV1"/></returns>
        [Route("{key}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<TrnSwResourceV1>))]
        public TrnWebApiResult Load(string key, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwResourcesV1Service.LoadForApi(key, settings);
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
        /// Search Sw Resources
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="TrnSwResourceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TrnSwResourceV1"/> that matched the search criteria</returns> //TODO: nel doc c'è scritto SWResourceV1 invece di TrnSwResourceV1
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TrnSwResourceV1>>))] //TODO: nel doc c'è scritto SWResourceV1 invece di TrnSwResourceV1
        public TrnWebApiResult Search([FromUri] TrnSwResourceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new TrnSwResourceV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwResourcesV1Service.SearchForApi(filters, settings);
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