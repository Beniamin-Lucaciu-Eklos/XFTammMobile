using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using System.Web.Http.Description;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.SecurityKeys
{
    /// <summary>
    /// Wfm: device security keys
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/securitykeys", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileSecurityKeysV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public WfmTammMobileSecurityKeysV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileSecurityKeysV1Controller(IMdmUnitOfWork uow)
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
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceSecurityKeysV1WfmFilters"/></param>   
        /// <param name="deviceSecurityKeysRequest">See <see cref="TammMobileDeviceSecurityKeysRequestV1"/></param>   
        /// <returns>List of <see cref="SecurityKeyV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<SecurityKeyV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] DeviceSecurityKeysV1WfmFilters filters, [FromUri] TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    filters = filters ?? new DeviceSecurityKeysV1WfmFilters();

                    var outcome = UnitOfWork.TammMobile.DeviceSecurityKeys.SearchForWfmApi(service, filters, deviceSecurityKeysRequest);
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