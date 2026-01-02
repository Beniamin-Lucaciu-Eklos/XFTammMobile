using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SwModulesActivations
{
    /// <summary>
    /// Wfm TammMobile: SwModuleActivationInfo (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/swmodulesactivations", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileSwModuleActivationInfoV1Controller : MdmUnauthorizedController<ISwModuleActivationInfoV1UnitOfWork>
    {
        public WfmTammMobileSwModuleActivationInfoV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileSwModuleActivationInfoV1Controller(ISwModuleActivationInfoV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ISwModuleActivationInfoV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSwModuleActivationInfoV1UnitOfWork(context);
        }

        /// <summary>
        /// Search Software module activation info
        /// </summary>
        /// <version>1</version>
        /// <param name="wfmId">Wfm Id</param>
        /// <returns>List of <see cref="SwModuleActivationInfoV1"/> that matched the search criteria</returns>
        [Route("{wfmId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SwModuleActivationInfoV1>>))]
        public TrnWebApiResult Search(string wfmId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.SwModuleActivationInfoV1Service.SearchForWfmApi(wfmId);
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