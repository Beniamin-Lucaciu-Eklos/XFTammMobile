using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.DeviceData
{
    [SwaggerTag("HesDeviceDataV1", AddToDocument = true, Description = @"Hes: Device Data")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "hes/devicedata", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class HesDeviceDataV1Controller : MdmAuthorizedController<IDeviceDataV1UnitOfWork>
    {
        public HesDeviceDataV1Controller()
            : this(null)
        {
        }

        public HesDeviceDataV1Controller(IDeviceDataV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceDataV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceDataV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates a dataset of Device Data
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">Device Raw Data to create</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The enqueued list of <see cref="DeviceRawDataV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<DeviceRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataSet(IEnumerable<DeviceRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.DeviceDataV1Service.CreateForDataSetApi(requests, MdmExternalSoftware.TerranovaHes, settings);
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