using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Framework.Users.AvailableCompanies
{
    [SwaggerTag("WebFrameworkUserAvailableCompanyV1", AddToDocument = true, Description = "Web: Available companies for logged user")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/framework/useravailablecompanies", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebFrameworkUserAvailableCompanyV1Controller : MdmAuthorizedController<ICompanyV1UnitOfWork>
    {
        public WebFrameworkUserAvailableCompanyV1Controller()
            : this(null)
        {
        }

        public WebFrameworkUserAvailableCompanyV1Controller(ICompanyV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ICompanyV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetCompanyV1UnitOfWork(context);
        }

        /// <summary>
        /// Search available companies for logged user
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">Search criteria: see <see cref="CompanyV1Filters"/></param>
        /// <param name="settings">Search settings: see <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="CompanyV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<CompanyV1>>))]
        public TrnWebApiResult Search([FromUri] CompanyV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new CompanyV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.CompanyV1Service.SearchAvailableCompaniesForLoggedUserApi(filters, settings);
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