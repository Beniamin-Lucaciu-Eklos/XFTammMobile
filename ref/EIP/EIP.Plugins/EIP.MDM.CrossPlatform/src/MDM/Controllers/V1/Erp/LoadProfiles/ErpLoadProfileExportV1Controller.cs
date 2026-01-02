using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operations;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.LoadProfiles
{
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/loadprofiles/export", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpLoadProfileExportV1Controller : MdmAuthorizedController<ILoadProfileV1UnitOfWork>
    {
        public ErpLoadProfileExportV1Controller()
            : this(null)
        {
        }

        public ErpLoadProfileExportV1Controller(ILoadProfileV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ILoadProfileV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetLoadProfileV1UnitOfWork(context);
        }
        /// <summary>
        /// Unlock load profiles to export
        /// </summary>
        /// <param name="request">Criteria to export, see <see cref="LoadProfileExportRequestV1"/></param>
        /// <param name="service">Service kind, see <see cref="MdmServiceKind"/></param>
        /// <param name="granularity">Load profile granularity, see <see cref="MdmLoadProfileGranularity"/></param>
        /// <param name="erpCode">Erp code</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>List of <see cref="OperationInfoV1"/> that matched the search criteria</returns>
        [Route("{service}/{granularity}/{erpCode}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<OperationInfoV1>))]
        public TrnWebApiResult EnqueueExport(MdmServiceKind service, MdmLoadProfileGranularity granularity, string erpCode, LoadProfileExportRequestV1 request, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();
                    request = request ?? new LoadProfileExportRequestV1();

                    var outcome = UnitOfWork.LoadProfileService.EnqueueExport(request, service, granularity, erpCode, settings);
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