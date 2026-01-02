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

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.HesPlugin
{
    [SwaggerTag("WebHesPluginV1", AddToDocument = true, Description = "Hes Plugins")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/hesplugins", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileHesPluginV1Controller : MdmAuthorizedController<IHesPluginV1UnitOfWork>
    {
        public WfmTammMobileHesPluginV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileHesPluginV1Controller(IHesPluginV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IHesPluginV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetHesPluginV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Hes plugin settings
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="HesPluginV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of Hes plugin company <see cref="HesPluginMainInfoV1"/></returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<HesPluginMainInfoV1>))]
        public TrnWebApiResult Search(string companyId, [FromUri] HesPluginV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new HesPluginV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new HesPluginV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.HesPluginV1Service.SearchForWfmApi(constraints, filters, settings);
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