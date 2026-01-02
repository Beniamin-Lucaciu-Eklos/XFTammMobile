using NSwag.Annotations;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Web;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Wfm.TammMobile.LoadProfiles
{
    [SwaggerTag("WfmTammMobileHourlyLoadProfilesV1", AddToDocument = true, Description = @"Tamm Mobile: Hourly load profiles")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "wfm/tammmobile/hourlyloadprofiles", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class WfmTammMobileHourlyLoadProfilesV1Controller : MdmAuthorizedController<IHourlyLoadProfileV1UnitOfWork>
    {
        public WfmTammMobileHourlyLoadProfilesV1Controller()
            :base(null)
        {
        }

        public WfmTammMobileHourlyLoadProfilesV1Controller(IHourlyLoadProfileV1UnitOfWork uow)
            : base(uow)
        {
        }

        public override IHourlyLoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetHourlyLoadProfileV1UnitOfWork(context);
        }

        [Route("dataset/")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<List<TrnDataItemOutcome<TammMobileHourlyLoadProfileRawDataV1>>>))]
        public TrnWebApiResult EnqueueForDataset(IEnumerable<TammMobileHourlyLoadProfileRawDataV1> requests, [FromUri] TrnDataItemOutcomeSettings settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings ??= new TrnDataItemOutcomeSettings();

                    var outcome = UnitOfWork.HourlyLoadProfileV1Service.CreateForTammMobileDataSet(requests, MdmExternalDataSource.Mobile, settings);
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