using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Resources;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Resources
{
    /// <summary>
    /// Wfm TammMobile: Resources (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/resources", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileResourceV1Controller : MdmUnauthorizedController<ITammResourceV1UnitOfWork>
    {
        public WfmTammMobileResourceV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileResourceV1Controller(ITammResourceV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ITammResourceV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetTammResourceV1UnitOfWork(context);
        }

        /// <summary>
        /// Search tamm mobile resources
        /// </summary>
        /// <version>1</version>
        /// <returns>List of <see cref="TammMobileResourceV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TammMobileResourceV1>>))]
        public TrnWebApiResult Search()
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammResourceV1Service.SearchForWfm(new TrnSearchSettingsV1());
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