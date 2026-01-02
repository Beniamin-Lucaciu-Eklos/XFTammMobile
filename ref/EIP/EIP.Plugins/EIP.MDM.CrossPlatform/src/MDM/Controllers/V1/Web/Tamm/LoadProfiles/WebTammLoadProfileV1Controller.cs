using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.Tamm.LoadProfiles
{
    //[SwaggerTag("WebLoadProfileV1", AddToDocument = true, Description = @"Web: Load Profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/loadprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammLoadProfileV1Controller : MdmAuthorizedController<ILoadProfileV1UnitOfWork>
    {
        public WebTammLoadProfileV1Controller()
            : this(null)
        {
        }

        public WebTammLoadProfileV1Controller(ILoadProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ILoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetLoadProfileV1UnitOfWork(context);
        }


        /// <summary>
        /// Search Versioned Load Profile Chart
        /// </summary>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="version">Load profile version</param>
        /// <param name="filters">See <see cref="VersionedLoadProfileChartV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="VersionedLoadProfileChartV1"/> that matched the search criteria</returns>
        [Route("versioned/{service}/{version}/chart")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<VersionedLoadProfileChartV1>>))]
        public TrnWebApiResult SearchChart(MdmServiceKind service, uint version, [FromUri] VersionedLoadProfileChartV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new VersionedLoadProfileInfoV1Constraints()
                    {
                        Service = service,
                        Version = version,
                    };
                    filters = filters ?? new VersionedLoadProfileChartV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.LoadProfileService.SearchChartForApi(constraints, filters, settings);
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