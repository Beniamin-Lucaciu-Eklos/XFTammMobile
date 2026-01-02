using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WebWorkForceOperator
{
    [SwaggerTag("WebWorkForceOperator", AddToDocument = true, Description = "WorkForce Operator")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/workforceoperator", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWorkForceOperatorV1Controller : MdmAuthorizedController<IWorkForceOperatorV1UnitOfWork>
    {
        public WebWorkForceOperatorV1Controller()
            : this(null)
        {
        }

        public WebWorkForceOperatorV1Controller(IWorkForceOperatorV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkForceOperatorV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkForceOperatorV1UnitOfWork(context);
        }

        /// <summary>
        /// Search served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="ServedMunicipalityV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="ServedMunicipalityV1"/> that matched the search criteria</returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceOperatorV1>>))]
        public TrnWebApiResult Search(string companyId, [FromUri] WorkForceOperatorV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WorkForceOperatorV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new WorkForceOperatorV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.WorkForceOperatorV1Service.SearchForApi(constraints, filters, settings);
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