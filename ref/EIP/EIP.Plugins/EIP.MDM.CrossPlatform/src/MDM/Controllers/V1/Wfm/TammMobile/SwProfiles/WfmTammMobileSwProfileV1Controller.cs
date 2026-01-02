using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SwProfiles
{
    /// <summary>
    /// Wfm TammMobile: software profiles (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/swprofiles", ApiVersions.ApiVersion1)]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileSwProfileV1Controller : MdmAuthorizedController<ISwProfileV1UnitOfWork>
    {
        public WfmTammMobileSwProfileV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileSwProfileV1Controller(ISwProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISwProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Get a Tamm mobile sw Profile
        /// </summary>
        /// <version>1</version>
        /// <param name="id">Tamm Mobile Profile Id</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="TammMobileProfileV1"/></returns>
        [Route("{id}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileProfileV1>))]
        public TrnWebApiResult Load(string id, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SwProfileV1Service.LoadForWfmApi(id, settings);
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