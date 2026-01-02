using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Operators
{
    /// <summary>
    /// Wfm TammMobile: operators (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/operators", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileOperatorV1Controller : MdmUnauthorizedController<IOperatorV1UnitOfWork>
    {
        public WfmTammMobileOperatorV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileOperatorV1Controller(IOperatorV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IOperatorV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetOperatorV1UnitOfWork(context);
        }

        /// <summary>
        /// Search operators
        /// </summary>
        /// <version>1</version>
        /// <param name="wfmId">Wfm Id</param>
        /// <returns>List of <see cref="OperatorV1"/> that matched the search criteria</returns>
        [Route("{wfmId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<OperatorV1>>))]
        public TrnWebApiResult Search(string wfmId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.OperatorV1Service.SearchForWfm(wfmId);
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