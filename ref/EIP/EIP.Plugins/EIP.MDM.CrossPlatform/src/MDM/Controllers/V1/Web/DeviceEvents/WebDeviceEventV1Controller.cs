using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Web.DeviceEvents
{
    [SwaggerTag("WebDeviceEventV1", AddToDocument = true, Description = "Device events")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "web/deviceevents", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WebDeviceEventV1Controller : MdmAuthorizedController<IDeviceEventV1UnitOfWork>
    {
        public WebDeviceEventV1Controller()
            : this(null)
        {
        }

        public WebDeviceEventV1Controller(IDeviceEventV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceEventV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceEventV1UnitOfWork(context);
        }

        /// <summary>
        /// Search supply points
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="filters">See <see cref="DeviceEventV1Filters"/></param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="DeviceEventV1"/> that matched the search criteria</returns>
        [Route("{service}")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<IEnumerable<DeviceEventV1>>))]
        public TrnWebApiResult Search(MdmServiceKind service, [FromUri] DeviceEventV1Filters filters, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    var constraints = new DeviceEventV1Constraints() { Service = service };
                    filters = filters ?? new DeviceEventV1Filters();
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.DeviceEventV1Service.SearchForApi(constraints, filters, settings);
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