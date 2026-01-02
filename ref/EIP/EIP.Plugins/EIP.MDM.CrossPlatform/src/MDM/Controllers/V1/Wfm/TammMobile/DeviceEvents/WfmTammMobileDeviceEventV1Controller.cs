using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.DeviceEvents
{
    [SwaggerTag("WfmTammMobileDeviceEventV1", AddToDocument = true, Description = @"Tamm Mobile: Device Events")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/deviceevents", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileDeviceEventV1Controller : MdmAuthorizedController<IDeviceEventV1UnitOfWork>
    {
        public WfmTammMobileDeviceEventV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileDeviceEventV1Controller(IDeviceEventV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceEventV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceEventV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates a dataset of Device Event
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">Device Events to create</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The enqueued list of <see cref="DeviceEventRawDataV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataSet(IEnumerable<TammMobileDeviceEventRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.DeviceEventV1Service.CreateForTammMobileDataSet(requests, settings);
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