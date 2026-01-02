using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SecurityKeys
{
    /// <summary>
    /// Web Tamm: device security keys
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/tamm/securitykeys", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebTammDevicesSecurityKeysV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WebTammDevicesSecurityKeysV1Controller()
            : this(null)
        {
        }

        public WebTammDevicesSecurityKeysV1Controller(IMdmUnitOfWork uow)
             : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Search device security keys
        /// </summary>
        /// <version>1</version>
        /// <param name="companyId">Company Id</param>
        /// <param name="hesTarget">Hes plugin target , see <see cref="MdmHesPluginTarget"/></param>
        /// <param name="service">Service, See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceSecurityKeysV1Filters"/></param>      
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="SecurityKeyV1"/> that matched the search criteria</returns>
        [Route("{companyId}/{hesTarget}/{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<DeviceSecurityKeysSearchOnHesOutcomeV1>))]
        public TrnWebApiResult Search(string companyId, MdmHesPluginTarget hesTarget, MdmServiceKind service, [FromUri] DeviceSecurityKeysV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new DeviceSecurityKeysV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.TammMobile.DeviceSecurityKeys.SearchForWebTammApi(companyId, hesTarget, service, filters, settings);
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