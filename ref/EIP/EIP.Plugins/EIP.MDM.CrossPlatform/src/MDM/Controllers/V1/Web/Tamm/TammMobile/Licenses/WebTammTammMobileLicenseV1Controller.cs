using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.TammMobile.Licenses
{
    /// <summary>
    /// Web Tamm license (TODO ADD DESCRIPTION)
    /// </summary>    
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/tammmobile/licenses", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammTammMobileLicenseV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebTammTammMobileLicenseV1Controller()
            : this(null) { }

        public WebTammTammMobileLicenseV1Controller(IMdmUnitOfWork uow)
            : base(uow) { }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Search licenses
        /// </summary>
        /// <version>1</version>
        /// <param name="filters">See <see cref="TammMobileLogV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TammMobileLicenseExtendedV1"/> that matched the search criteria</returns>
        [Route()]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TammMobileLicenseExtendedV1>>))]
        public TrnWebApiResult Search([FromUri] TammMobileLicenseV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new TammMobileLicenseV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.TammMobile.License.SearchForApi(filters, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }

        /// <summary>
        /// Update License
        /// </summary>
        /// <version>1</version>
        /// <param name="tammMobileLicense">See <see cref="TammMobileLogV1Filters"/></param>
        /// <returns>The updated <see cref="TammMobileLicenseV1"/></returns>
        [Route()]
        [HttpPatch]
        [SwaggerResponse(typeof(TrnDataOutcome<TammMobileLicenseExtendedV1>))]
        public TrnWebApiResult Update(TammMobileLicenseEditV1 tammMobileLicense)
        {
            try
            {
                return UpdateResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammMobile.License.UpdateForApi(tammMobileLicense);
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