using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Hes.LoadProfiles
{
    [SwaggerTag("WfmTammMobileQuarterHourLoadProfilesV1", AddToDocument = true, Description = @"Tamm Mobile: Quarterly-hour load profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/quarterhourloadprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileQuarterHourLoadProfilesV1Controller : MdmAuthorizedController<IQuarterHourLoadProfileV1UnitOfWork>
    {
        public WfmTammMobileQuarterHourLoadProfilesV1Controller()
            : this(null)
        {
        }

        public WfmTammMobileQuarterHourLoadProfilesV1Controller(IQuarterHourLoadProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override IQuarterHourLoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(context);
        }

        /// <summary>
        /// Creates a dataset of Quarterly-hour load profiles
        /// </summary>
        /// <version>1</version>
        /// <param name="requests">Quarterly-hour load profile to create</param>
        /// <param name="settings">See <see cref="TrnDataItemOutcomeSettings"/></param>
        /// <returns>The enqueued list of <see cref="QuarterHourLoadProfileRawDataV1"/></returns>
        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataSet(IEnumerable<QuarterHourLoadProfileRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.QuarterHourLoadProfileV1Service.CreateForDataSet(requests, MdmExternalDataSource.Mobile, settings);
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