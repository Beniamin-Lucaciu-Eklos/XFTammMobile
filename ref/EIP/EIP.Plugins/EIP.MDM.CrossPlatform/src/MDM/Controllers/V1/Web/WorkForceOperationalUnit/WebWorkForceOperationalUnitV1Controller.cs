using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.RealTime.Notifications;
using Terranova.EIP.Plugin.MDM.RealTime.SwMassiveOperations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.WebWorkForceOperationalUnit
{
    [SwaggerTag("WebWorkForceOperationalUnit", AddToDocument = true, Description = "Work force operational unit")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/workforceoperationalunits", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebWorkForceOperationalUnitV1Controller : MdmAuthorizedController<IWorkForceOperationalUnitV1UnitOfWork>
    {
        public WebWorkForceOperationalUnitV1Controller()
            : this(null)
        {
        }

        public WebWorkForceOperationalUnitV1Controller(IWorkForceOperationalUnitV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IWorkForceOperationalUnitV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetWorkForceOperationalUnitV1UnitOfWork(context);
        }


        /// <summary>
        /// Search served municipality
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="WorkForceOperationalUnitV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="WorkForceOperationalUnitV1"/> that matched the search criteria</returns>
        [Route("{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<WorkForceOperationalUnitV1>>))]
        public TrnWebApiResult Search(string companyId, [FromUri] WorkForceOperationalUnitV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new WorkForceOperationalUnitV1Constraints() { CompanyId = companyId };
                    filters = filters ?? new WorkForceOperationalUnitV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome =  UnitOfWork.WorkForceOperationalUnitV1Service.SearchForApi(constraints, filters, settings);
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