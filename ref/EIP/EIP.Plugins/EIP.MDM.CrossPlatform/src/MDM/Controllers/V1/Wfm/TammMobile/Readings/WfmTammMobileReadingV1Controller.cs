using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.Readings
{
    [SwaggerTag("WfmTammMobileReadingV1", AddToDocument = true, Description = @"Tamm Mobile: Readings")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/readings", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileReadingV1Controller : MdmAuthorizedController<IReadingV1UnitOfWork>
    {
        public WfmTammMobileReadingV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileReadingV1Controller(IReadingV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IReadingV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetReadingsV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates a dataset of Readings
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">Readings to enqueue</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The enqueued list of <see cref="ReadingRawDataV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataSet(IEnumerable<TammMobileReadingRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var uploadSettings = TrnUploadDataSettings.Build(settings);
                    uploadSettings.TypeRequestUpload = TrnTypeUploadEnums.Scheduler;
                    uploadSettings.RequestId = Guid.Empty;

                    var outcome = UnitOfWork.ReadingV1Service.CreateForTammMobileDataSet(requests, uploadSettings);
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