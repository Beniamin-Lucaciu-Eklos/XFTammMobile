using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Companies
{
    /// <summary>
    /// Wfm TammMobile: Companies (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/companies", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileCompanyV1Controller : MdmUnauthorizedController<ICompanyV1UnitOfWork>
    {
        public WfmTammMobileCompanyV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileCompanyV1Controller(ICompanyV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ICompanyV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyV1UnitOfWork(context);
        }

        /// <summary>
        /// Search companies
        /// </summary>
        /// <version>1</version>
        /// <param name="wfmId">Wfm Id</param>
        /// <returns>List of <see cref="CompanyV1"/> that matched the search criteria</returns>
        [Route("{wfmid}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyV1>>))]
        public TrnWebApiResult Search(string wfmId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyV1Service.SearchForWfm(wfmId);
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