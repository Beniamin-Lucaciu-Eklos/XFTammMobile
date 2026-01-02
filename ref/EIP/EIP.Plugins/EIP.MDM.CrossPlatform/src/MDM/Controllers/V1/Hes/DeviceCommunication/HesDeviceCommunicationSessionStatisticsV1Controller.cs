using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.DeviceCommunication
{
    [SwaggerTag("HesDeviceCommunicationSessionStatisticsV1", AddToDocument = true, Description = @"Hes: Device communication session statistics")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "hes/devicecommunicationsessionstatistics", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class HesDeviceCommunicationSessionStatisticsV1Controller : MdmAuthorizedController<IDeviceCommunicationSessionStatisticsV1UnitOfWork>
    {
        public HesDeviceCommunicationSessionStatisticsV1Controller()
            : this(null)
        {
        }

        public HesDeviceCommunicationSessionStatisticsV1Controller(IDeviceCommunicationSessionStatisticsV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IDeviceCommunicationSessionStatisticsV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetDeviceCommunicationSessionStatisticsV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates a dataset of Device Communication Session Statistics
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">Device Communication Session Statistics Raw Data to create</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The enqueued list of <see cref="DeviceCommunicationSessionStatisticsRawDataV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<DeviceCommunicationSessionStatisticsRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataSet(IEnumerable<DeviceCommunicationSessionStatisticsRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.DeviceCommunicationSessionStatisticsV1Service.CreateForDataSet(requests, settings);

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