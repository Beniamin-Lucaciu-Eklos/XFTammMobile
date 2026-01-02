using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanyProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Companies
{
    /// <summary>
    /// Web: tamm companies (TODO ADD DESCRIPTION)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/companies", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammCompanyV1Controller : MdmAuthorizedController<ICompanyProfileV1UnitOfWork>
    {
        public WebTammCompanyV1Controller()
            : this(null)
        {
        }

        public WebTammCompanyV1Controller(ICompanyProfileV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ICompanyProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Search companies not linked to specified holding
        /// </summary>
        /// <version>1</version>
        /// <param name="companyProfileId">Company profile Id</param>
        /// <param name="filters">See <see cref="UnlinkedCompanyV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CompanyV1"/> that matched the search criteria</returns>
        [Route("unlinked/{companyprofileid}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyV1>>))]
        public TrnWebApiResult SearchForUnlinked(string companyProfileId, [FromUri] UnlinkedCompanyV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new UnlinkedCompanyV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyProfileV1Service.SearchForUnlinkedForApi(companyProfileId, filters, settings);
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