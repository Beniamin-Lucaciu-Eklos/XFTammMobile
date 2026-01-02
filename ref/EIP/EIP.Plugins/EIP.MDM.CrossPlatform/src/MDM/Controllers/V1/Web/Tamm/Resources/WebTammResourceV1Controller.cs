using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammResources;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.Resources
{
    /// <summary>
    /// Web: tamm ui resources (enums, db lut, etc..)
    /// </summary>
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/resources", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammResourceV1Controller : MdmAuthorizedController<ITammResourceV1UnitOfWork>
    {
        public WebTammResourceV1Controller()
            : this(null)
        {
        }

        public WebTammResourceV1Controller(ITammResourceV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override ITammResourceV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetTammResourceV1UnitOfWork(context);
        }

        /// <summary>
        /// Search general tamm resources
        /// </summary>
        /// <version>1</version>
        /// <param name="environment">See <see cref="MdmEnvironmentKind"/></param>
        /// <param name="filters">See <see cref="TammResourceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TammResourceV1"/> that matched the search criteria</returns>
        [Route("{environment}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TammResourceV1>>))]
        public TrnWebApiResult SearchForGeneralResources(MdmEnvironmentKind environment, [FromUri] TammResourceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammResourceV1Service.SearchForApiGeneralResources(environment, filters, settings);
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
        /// Search tamm resources of a company
        /// </summary>
        /// <version>1</version>
        /// <param name="environment">See <see cref="MdmEnvironmentKind"/></param>
        /// <param name="companyId">Company Id</param>
        /// <param name="filters">See <see cref="TammResourceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TammResourceV1"/> that matched the search criteria</returns>
        [Route("{environment}/companies/{companyId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TammResourceV1>>))]
        public TrnWebApiResult SearchForCompanyResources(MdmEnvironmentKind environment, string companyId, [FromUri] TammResourceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammResourceV1Service.SearchForApiCompanyResources(environment, companyId, filters, settings);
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
        ///  Search tamm resources of a company profile
        /// </summary>
        /// <version>1</version>
        /// <param name="environment">See <see cref="MdmEnvironmentKind"/></param>
        /// <param name="companyProfileId">Company profile Id</param>
        /// <param name="filters">See <see cref="TammResourceV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="TammResourceV1"/> that matched the search criteria</returns>
        [Route("{environment}/companyprofiles/{companyProfileId}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<TammResourceV1>>))]
        public TrnWebApiResult SearchForCompanyProfileResources(MdmEnvironmentKind environment, string companyProfileId, [FromUri] TammResourceV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var outcome = UnitOfWork.TammResourceV1Service.SearchForApiCompanyProfileResources(environment, companyProfileId, filters, settings);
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