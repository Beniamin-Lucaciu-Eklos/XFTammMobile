using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.CompanyProfiles
{
    /// <summary>
    /// Web: company profile (TODO ADD DESCRIPTION)
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/companyprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileCompanyProfileV1Controller : MdmUnauthorizedController<ICompanyProfileV1UnitOfWork>
    {
        public WfmTammMobileCompanyProfileV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileCompanyProfileV1Controller(ICompanyProfileV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ICompanyProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Search companies
        /// </summary>
        /// <version>1</version>
        /// <param name="wfmId">Wfm Id</param>
        /// <returns>List of <see cref="CompanyProfileV1"/> that matched the search criteria</returns>        
        [Route("{wfmId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyProfileV1>>))]
        public TrnWebApiResult Search(string wfmId)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.CompanyProfileV1Service.SearchForWfm(wfmId);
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